# Position rating model

**Created:** December 26, 2026\
**Purpose:** Backs the figures in [`position-rating-design.md`](../../position-rating-design.md).\
**Status:** A rough model in Python, not a measurement of the game. No game code, build, test or match was run.

- `rating_model.py` holds the positions, weights, familiarity, selection rule, star scale and morale rule. Run `python3 rating_model.py`. It takes about 20 seconds and prints `output.txt` exactly.
- `output.txt` holds nine checks, first with the attributes that match code reads today, then with all 31.

**What it models:** squads of 23 with the game's 3 keepers, 8 defenders, 7 midfielders and 5 forwards, at strengths from −3 to +3. Each player varies by position, by a small general
quality step, by up to 3 points in each attribute, and by the extra positions he has learned.

**What it leaves out:** learning positions, preferred foot, injuries, benches, and matches. The keeper's place is only ever filled by a keeper.

**Read with care:** "best" is judged by the proposed rating itself, so section 3 shows how much today's selection differs from the new rating, not how many more matches a team would win.
The weights, familiarity, star scale and morale figures are football judgement. They were not taken from data.
