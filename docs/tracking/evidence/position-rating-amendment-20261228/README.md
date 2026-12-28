# Rating and positions amendment check

**Created:** December 28, 2026\
**Purpose:** Backs the figures in the [amendment draft](../../position-rating-amendment-draft.md) and the ageing table in the [growth design](../../youth-growth-facilities-design.md).\
**Status:** Two scripts with invented players, not measurements of the game. No game code, build, test or match was run.

- `amendment_check.py` holds the draft's whole-number rating, starting attributes, strength and weakness, familiarity draws and selection rule. It also checks selection against every possible choice in 300 small cases. `python3 -I amendment_check.py` takes about 15 seconds and prints `output.txt` exactly.
  Section 3 of its output is the source of the draft's Appendix C table.
- `ageing_model.py` follows one average player in each position from 24 to 38 under the proposed ageing rule. It also follows created players at average and weak clubs. It reads the rating from the first script. `python3 -I ageing_model.py` prints `ageing_output.txt` exactly.

**Differences from the [first model](../position-rating-model-20261226/README.md):** players vary by up to 4 in each attribute, as the game does today, with no general quality step, and each has one strength and one weakness.
Starting attributes always rise with the weight. The four attributes that matches do not read yet start at their planned level.

**What they leave out:** benches, substitutes, short squads, potential, injuries and matches. Growth is only part 1's simple rule, and prices only an average at peak age. Ageing uses decimals here, and the game will need a whole-number rule. Python's random numbers stand in for the game's.
