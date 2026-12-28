# Youth and growth model

**Created:** December 26, 2026\
**Purpose:** Backs the figures in [`youth-growth-facilities-design.md`](../../youth-growth-facilities-design.md).\
**Status:** A rough model in Python, not a measurement of the game. No game code, build or test was run.

- `youth_model.py` holds the model. Run `python3 youth_model.py`. It takes about five seconds and prints `output.txt` exactly.
- `output.txt` holds the results: six cases (A to F) over 30 seasons and eight seeds, then single-player and academy checks.

**What it models:** 16 clubs whose starting strength runs from +3 to −3 rating points, a yearly intake of six at each club, growth, decline,
retirement, promotion to the senior squad and release at 20.

**What it leaves out:** transfers, injuries, bans, matches, training, playing time, and the 1 to 20 limit on single attributes. Growth is applied four
times a year, not daily. Clubs pick the best-rated player in each line, using a 1-4-4-2 formation. A season is a full year.

**What it assumes:** the size and spread of the gap between arrival and potential, the 2% of exceptional prospects, and the growth rate were
chosen to meet the owner's target, not taken from football data. The level that newcomers reach is calibrated so that the league's average holds steady (cases A and F).
Cases B to E reuse case A's level.
