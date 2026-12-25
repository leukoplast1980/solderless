/*
 * Solderless - the chip reads that go on whatever tab is shown: the access
 * log (for the Chip tab's Log) and the scope's trace (so the last seconds
 * are there when the Scope opens), and while the Chip tab is shown the
 * registers its Registers section shows. Each read waits for the chip to
 * finish the batch of instructions it is running, a few milliseconds while
 * it is busy: done here, on a thread of their own, the UI thread no longer
 * waits. The UI takes what was read with take...() and only draws; while
 * the Chip tab is shown it hears of every change (onChipChange).
 * Copyright (C) 2026 The Solderless authors. GPL-3.0-or-later.
 */
package io.github.leukoplast1980.solderless.vm

import android.os.Handler
import android.os.HandlerThread
import android.os.Looper
import android.os.SystemClock
import java.util.concurrent.atomic.AtomicBoolean

class ChipReader(private val handle: Long) {

    /** Register writes as NativeVm.accessRead gives them: [lost] then [n] entries of 12 ints */
    class Writes(val lost: Int, val n: Int, val raw: IntArray)

    /** Scope trace events as NativeVm.traceRead gives them (5 ints each, from index 2) */
    class Trace(val n: Int, val raw: IntArray)

    /** Words read at [addrs] (as given to [watch]) */
    class Words(val addrs: IntArray, val values: IntArray)

    private val thread = HandlerThread("chip-reader").apply { start() }
    private val handler = Handler(thread.looper)

    private val accessBuf = IntArray(1 + 12 * 1024)
    private val traceBuf = IntArray(2 + 5 * TRACE_CHUNK)
    private val busBuf = IntArray(BUS_INTS * BUS_CHUNK)

    private val writes = ArrayList<Writes>()
    private val traces = ArrayList<Trace>()
    private val busEvents = ArrayList<IntArray>()

    /** The emulated time at the last trace read, ns */
    @Volatile var traceNowNs = 0L
        private set

    /** The scope traces pins (set by the Scope), and whether it is on screen (read more often) */
    @Volatile var scopeTracing = false
    @Volatile var scopeVisible = false

    /** The Chip tab is shown: the access log and the watched words are read every tick */
    @Volatile var chipVisible = false

    /** Runs on the UI thread when a read while [chipVisible] found something new */
    @Volatile var onChipChange: (() -> Unit)? = null

    /** The words last read at the addresses given to [watch], or null */
    @Volatile var words: Words? = null
        private set

    /** The board is shown (the Board tab, or parts pinned over the other tabs): its state is
     * read every tick, and [onBoardChange] runs on the UI thread when it changed */
    @Volatile var boardVisible = false
    @Volatile var onBoardChange: (() -> Unit)? = null
    private class TimedBoard(val atMs: Long, val raw: IntArray)
    @Volatile private var boardRead: TimedBoard? = null
    private val boardPending = AtomicBoolean(false)
    private val boardNotify = Runnable { boardPending.set(false); onBoardChange?.invoke() }

    /** Copies the board state into [into] if it was read in the last 100 ms; false if not */
    fun recentBoard(into: BoardState): Boolean {
        val b = boardRead ?: return false
        if (SystemClock.uptimeMillis() - b.atMs >= 100) return false
        System.arraycopy(b.raw, 0, into.raw, 0, BoardState.SIZE)
        return true
    }

    /** The chip's state, read every fourth tick while [chipVisible], and when (uptime ms) */
    private class Timed(val atMs: Long, val s: Snapshot)
    @Volatile private var snap: Timed? = null

    /** The chip's state if read in the last 200 ms, else null */
    fun recentSnapshot(): Snapshot? = snap?.takeIf { SystemClock.uptimeMillis() - it.atMs < 200 }?.s

    @Volatile private var watched: IntArray? = null
    private val main = Handler(Looper.getMainLooper())
    private val changePending = AtomicBoolean(false)
    private val notify = Runnable { changePending.set(false); onChipChange?.invoke() }

    private var running = false
    private var tick = 0

    private val loop = object : Runnable {
        override fun run() {
            if (!running) return
            tick++
            val chip = chipVisible
            var changed = false
            if (chip || tick % 4 == 0) changed = readWrites()
            if (chip) changed = readWords() || changed
            if (chip && tick % 4 == 0) snap = Timed(SystemClock.uptimeMillis(), Snapshot(NativeVm.snapshot(handle)))
            if ((scopeVisible && tick % 2 == 0) || (scopeTracing && tick % 8 == 0)) readScope()
            if (boardVisible && readBoard() && boardPending.compareAndSet(false, true)) main.post(boardNotify)
            if (changed && chip && changePending.compareAndSet(false, true)) main.post(notify)
            handler.postDelayed(this, TICK_MS)
        }
    }

    /** Reads while the app is in front */
    fun setRunning(on: Boolean) = handler.post {
        if (on == running) return@post
        running = on
        handler.removeCallbacks(loop)
        if (on) handler.post(loop)
    }

    /** Reads the words at these addresses while the Chip tab is shown (null: none) */
    fun watch(addrs: IntArray?) {
        if (addrs == null) words = null
        watched = addrs
    }

    private fun readWrites(): Boolean {
        val n = NativeVm.accessRead(handle, accessBuf)
        if (n <= 0 && accessBuf[0] == 0) return false
        val copy = accessBuf.copyOf(1 + 12 * maxOf(n, 0))
        synchronized(writes) { writes += Writes(accessBuf[0], maxOf(n, 0), copy) }
        return true
    }

    /** True if the board state changed (its time aside) */
    private fun readBoard(): Boolean {
        val raw = IntArray(BoardState.SIZE)
        NativeVm.boardRead(handle, raw)
        val last = boardRead
        boardRead = TimedBoard(SystemClock.uptimeMillis(), raw)
        if (last == null) return true
        for (i in 0 until BoardState.SIZE - 2) if (raw[i] != last.raw[i]) return true
        return false
    }

    private fun readWords(): Boolean {
        val addrs = watched ?: return false
        val values = NativeVm.peekWords(handle, addrs)
        val last = words
        if (last != null && last.addrs === addrs && last.values.contentEquals(values)) return false
        words = Words(addrs, values)
        return true
    }

    private fun readScope() {
        while (true) {
            val n = NativeVm.traceRead(handle, traceBuf)
            traceNowNs = (traceBuf[1].toLong() shl 32) or (traceBuf[0].toLong() and 0xFFFFFFFFL)
            if (n > 0) {
                val copy = traceBuf.copyOf(2 + 5 * n)
                synchronized(traces) { traces += Trace(n, copy) }
            }
            if (n < TRACE_CHUNK) break
        }
        while (true) {
            val n = NativeVm.busRead(handle, busBuf)
            if (n > 0) {
                val copy = busBuf.copyOf(BUS_INTS * n)
                synchronized(busEvents) { busEvents += copy }
            }
            if (n < BUS_CHUNK) break
        }
    }

    /** The register writes read since the last call, oldest first */
    fun takeWrites(): List<Writes> = synchronized(writes) { ArrayList(writes).also { writes.clear() } }

    /** The scope's trace events read since the last call, oldest first */
    fun takeTraces(): List<Trace> = synchronized(traces) { ArrayList(traces).also { traces.clear() } }

    /** The bus events read since the last call (BUS_INTS ints each), oldest first */
    fun takeBusEvents(): List<IntArray> = synchronized(busEvents) { ArrayList(busEvents).also { busEvents.clear() } }

    companion object {
        private const val TICK_MS = 25L
        const val TRACE_CHUNK = 4096
        private const val BUS_CHUNK = 2048
        /** ints per bus event, as NativeVm.busRead packs them (BusEv.INTS) */
        const val BUS_INTS = 6
    }
}
