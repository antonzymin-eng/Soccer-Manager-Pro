# Transfer market model

**Created:** December 27, 2026\
**Purpose:** Backs the figures in [`clubs-and-transfers-design.md`](../../clubs-and-transfers-design.md).\
**Status:** A rough model in Python, not a measurement of the game. No game code, build or test was run.

- `market_model.py` holds the model. Run `python3 market_model.py`. It takes about 25 seconds on four cores and prints `output.txt` exactly.
- `output.txt` holds five cases (A to E) over 30 seasons and eight seeds. Case A is the proposal.

**What it models:** 16 clubs with squads, youth groups, contracts, wages, income, four kinds of board, a summer window of nine weekly rounds, free agents
and foreign buyers and sellers. Growth, intake and retirement follow the [youth model](../youth-growth-model-20261226/README.md).

**What it leaves out:** matches, injuries, morale, a human manager, haggling, requests to leave, manager standing, the 12 positions and a player's personality.

**Where it is rougher than the design:**

- A player refuses a club only if it is more than 150 standing points below his own and he starts there. The design's score has more parts.
- Half of the players who are much too good for their club do not renew.
- Wages always equal the normal figure for the rating. Youth players get 80%.
- League places come from team level plus chance.

**What it assumes:** the sums of money, the board figures and the foreign clubs' interest were chosen so that clubs stay solvent and the market stays active. They do not
come from football data. The level of newcomers was set so that the league's average holds steady in case A, and the other cases reuse it.
