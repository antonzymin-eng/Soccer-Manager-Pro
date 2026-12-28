# Rating and positions amendment check

**Created:** December 28, 2026\
**Purpose:** Backs the figures in the [amendment draft](../../position-rating-amendment-draft.md).\
**Status:** A script with invented squads, not a measurement of the game. No game code, build, test or match was run.

- `amendment_check.py` holds the draft's whole-number rating, starting attributes, familiarity draws and selection rule. Run `python3 -I amendment_check.py`. It takes a few seconds and prints `output.txt` exactly.
- `output.txt` holds eight checks. Section 3 is the source of the draft's Appendix C table.

**Differences from the [first model](../position-rating-model-20261226/README.md):** players vary by up to 4 in each attribute, as the game does today, with no general quality step. Starting attributes always rise with
the weight. The four attributes that matches do not read yet start at their planned level.

**What it leaves out:** benches, substitutes, short squads, growth, prices and matches. Python's random numbers stand in for the game's.
