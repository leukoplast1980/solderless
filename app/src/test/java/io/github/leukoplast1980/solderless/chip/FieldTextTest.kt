package io.github.leukoplast1980.solderless.chip

import org.junit.Assert.assertEquals
import org.junit.Test
import java.util.Locale

class FieldTextTest {

    @Test
    fun wordIsTwoHexHalves() {
        val values = listOf(0L, 1L, 0xABFFFFFFL, 0x12345678L, 0x80000000L, 0xFFFFFFFFL, -1L, 0x1_0000_BEEFL)
        for (v in values)
            assertEquals("%04X %04X".format(Locale.ROOT, (v ushr 16) and 0xFFFF, v and 0xFFFF), FieldText.word(v))
    }
}
