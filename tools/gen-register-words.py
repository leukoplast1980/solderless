#!/usr/bin/env python3
"""Generate Forth constants for every register, from the data the app already ships.

    python3 tools/gen-register-words.py [-o OUT] [--fields]

The names come from data/g431rb-registers.json - the same file the Registers view
reads - so nothing here is a new fact about the chip.  It only puts the names the app
already displays into the language the app teaches:

    $40021000 constant RCC
    RCC $08 + constant RCC_CFGR

Registers only by default: 63 peripherals and every register they contain is a few
hundred constants, which a G431RB's flash can afford.  --fields also emits one constant
per bitfield (its bit offset), which is four thousand-odd words and worth having only if
you want to write to fields by name rather than with masks.
"""
import argparse
import json
import os

HERE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(HERE, "data", "g431rb-registers.json")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("-o", "--out", default=os.path.join(HERE, "app", "src", "main",
                                                        "assets", "registers.fs"))
    ap.add_argument("--fields", action="store_true",
                    help="also emit a constant per bitfield (bit offset)")
    args = ap.parse_args()

    data = json.load(open(SRC))
    blocks = data["blocks"]
    peripherals = sorted(data["peripherals"], key=lambda p: p["name"])

    lines = [
        "\\ Register names for the STM32G431RB, generated from data/g431rb-registers.json",
        "\\ by tools/gen-register-words.py - do not edit by hand, regenerate instead.",
        "\\",
        "\\ These are the names the Registers view shows, in the language you write.",
        "\\ Each constant is the register's ADDRESS, so `RCC_CFGR @` reads it and",
        "\\ `RCC_CFGR !` writes it, exactly like the literal addresses in the tour.",
        "\\",
        "\\ Registers only: every field constant would be some four thousand more words,",
        "\\ which is a lot of flash on a 128 KB part.  Run the generator with --fields if",
        "\\ you want them.",
        "",
    ]
    n_per = n_reg = n_field = 0
    for p in peripherals:
        name = p["name"]
        base = p["base"]
        lines.append("\\ %s starts at $%X" % (name, base))
        lines.append("$%X constant %s" % (base, name))
        seen = set()
        for reg in blocks.get(p["block"], []):
            rname = "%s_%s" % (name, reg["n"])
            if rname in seen:
                continue
            seen.add(rname)
            lines.append("%s $%X + constant %s" % (name, reg["o"], rname))
            n_reg += 1
            if args.fields:
                for f in reg.get("f") or []:
                    lines.append("%s %d constant %s" % (rname, f["b"], rname + "_" + f["n"]))
                    n_field += 1
        lines.append("")
        n_per += 1

    os.makedirs(os.path.dirname(args.out), exist_ok=True)
    open(args.out, "w").write("\n".join(lines) + "\n")
    print("%s: %d peripherals, %d registers, %d field constants"
          % (args.out, n_per, n_reg, n_field))


if __name__ == "__main__":
    main()
