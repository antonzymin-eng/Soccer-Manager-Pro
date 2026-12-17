# Per-team goals behind the ERR-008-030 Unity failure — base `8ceb65ac` vs head `23c29277`

**Captured:** December 17, 2026, 19:02–19:10 UTC.\
**Created:** December 17, 2026.\
**Amended:** December 17, 2026, after Codex's review of `6c7b170a`. The attribution wording now states only what the trace shows: where play first visibly diverged, not which action changed or whether the fix converted any shot. The two trace archives moved to Git LFS; their bytes and SHA-256 values are unchanged.\
**Purpose:** Codex's review of the host receipt (`../host-audit-3ea196ef-20261217/`) asked which side
scored the extra goals before anyone changes the `sim_match_engine_shot_outcomes` ceiling or approves an
exception. The scenario reports only the four-seed total. This probe splits that total by seed and
team on the pinned host, and finds where each base/head pair first visibly diverges.\
**Host:** the owner's Windows 11 machine, Unity 6000.4.9f1, Mono, batch mode. The owner's open Editor was not used.\
**Source:** head `23c29277` (the `src` tree is identical to `3ea196ef`) and base `8ceb65ac`. `source-identity.txt` has the details.\
**Integrity:** `SHA256SUMS` covers every other file in this directory.

## Instrument

`ShotGoalProbe.cs.txt` is an untracked editor probe, run with `-executeMethod`. It is not part of
the branch. It replays the scenario's four windows exactly as `MatchEngineShotOutcomeScenarios.PlayOne`
does:

- the same four seeds;
- 64,800 ticks each, one `RunTick()` per tick;
- goals counted as `HomeScore` / `AwayScore` deltas.

The scenario's deflection observer is internal and only observes, so the probe leaves it out.

**Check:** the head totals 11 goals, a mean of 2.75 per window. That is the exact value the failing
predicate reports.

With `-traceDir`, the probe also writes the ball position after every tick as float bit patterns
(`ball-trace-*.tar.xz`). The traced runs give the same goals as the untraced runs. `divergence.py.txt`
reproduces `divergence.tsv` from these files.

## Result

| Seed | Base `8ceb65ac` home–away | Head `23c29277` home–away | First base/head divergence |
| --- | ---: | ---: | --- |
| `0x0005107705107705` | 2–0 | 4–0 | tick 14,918 (248.6 s) |
| `0x0F1E2D3C4B5A6978` | 1–1 | 1–1 | tick 37,941 (632.4 s), after both goals |
| `0x00000000D1A6D05E` | 0–0 | 1–1 | tick 29,444 (490.7 s) |
| `0x5EED000000000003` | 0–1 | 2–1 | tick 13,666 (227.8 s) |
| **Total** | **3–2 = 5 (1.25 per window)** | **8–3 = 11 (2.75 per window)** | |

Home scores at x = 105 and away at x = 0 in every goal recorded here.

**Where play first visibly diverges.** In all four seeds the first difference in the ball's position
is at the end the away team attacks:

- **Position:** the ball is 17–21 m from the x = 0 goal line, inside the width of the penalty area, just outside its 16.5 m line.
- **The kick:** in three seeds the ball lifts from rest height (0.11 m) to about 0.2 m on that tick,
  a kick. In `0x0F1E…` it stays on the ground.
- **What the trace does not identify:** which action changed there. ERR-008-030 changes only how the
  away side's shot target is chosen, and the location fits that, but the ball trace records position,
  not actions. Identifying the action needs shot-contact logging, which the probe cannot read (the
  counter is internal).

**Which side gained the goals:**

- **Home: +5.** Every extra home goal comes at least 8,403 ticks (140 s) after the first visible
  divergence in its match.
- **Away: +1**, in `0x00000000D1A6D05E`, 702 ticks (11.7 s) after the first visible divergence.
- **`0x5EED000000000003`:** the away goal scored at the base is also scored at the head, 11 ticks
  later.

## What this shows and what it does not

- **The probe could not attribute the extra goals to the changed shot aim.** The trace shows where
  play first visibly diverged and when each goal came; it cannot show which action changed or whether
  any changed shot was converted. Measuring direct conversion needs a paired Unity run with
  shot-contact logging.
- **The failing predicate is sensitive to divergence.** Moving any decision in a four-window,
  18-minute corpus re-rolls everything after it. The base total of 1.25 per window sits well under the
  2.4 ceiling, and the head's 2.75 sits above it. Neither is a rate estimate: these are four windows
  of one scenario.
- **Not shown:** the P-3 scoring effect, a goal rate with uncertainty, or the Linux values for this
  scenario. Nothing here changes the ceiling, the fix or any test; the disposition is still owed.

## Files

| File | Content |
| --- | --- |
| `ShotGoalProbe.cs.txt` | The probe (untracked editor script) |
| `goals-base-8ceb65ac.tsv`, `goals-head-23c29277.tsv` | Goals per seed and team, with the tick of each goal, and the totals |
| `ball-trace-base.tar.xz`, `ball-trace-head.tar.xz` | Ball position after every tick, per seed (float bit patterns x y z) |
| `divergence.py.txt`, `divergence.tsv` | The divergence analysis and its output |
| `source-identity.txt` | Commits, worktree, run times and exit codes |
