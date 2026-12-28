# Youth model on the new rating, with a wider spread

**Created:** December 28, 2026\
**Purpose:** Backs section 4 of [`youth-growth-facilities-design.md`](../../youth-growth-facilities-design.md): how widely youngsters differ at weak, average and strong academies.\
**Status:** A rough model in Python, not a measurement of the game. No game code was run.

- `spread_model.py` runs seven ways to spread arrivals. Run `python3 -I spread_model.py`. It takes about 40 seconds on four cores and prints `output.txt` exactly.
- `output.txt` holds the results. Option A is the design before the change, and option F was chosen.

**How it differs from the [first youth model](../youth-growth-model-20261226/README.md):** it uses that model's clubs, promotions and growth, and replaces three things. Every position averages 11 points, as on the new rating.
Players age by the curves of the [ageing model](../position-rating-amendment-20261228/README.md), with a personal turning point and mental gains after 26. A new career's older players start already aged. The lines `U21`, `gap` and `level` mean the same as there.

**What it leaves out:** transfers, injuries, matches, training, playing time and single attributes. Each player ages like the average player of his position.

**What it assumes:** the spreads were chosen to meet the owner's aim while keeping strong clubs strong. No figures for real academies were found.
