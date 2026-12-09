# Review pilot — shot and goalkeeper chain

> **Created:** December 9, 2026 · **Purpose:** retain the pilot review's findings and raw measurement summaries. Non-certifying (Linux, .NET SDK 8.0.134). No ERR filed; no production code changed.


Date: 2026-12-09. Tree: branch `claude/confident-ptolemy-q5kkq1` (= current main HEAD at session start), production code unmodified.
Toolchain: Linux, .NET SDK 8.0.134 (Ubuntu archive). This is **non-certifying**: it is not the frozen lane, Unity, or the pinned host.

Evidence bar (agreed before the run): a finding counts as **CONFIRMED** only if a failing test or a measurement reproduces it.
Spec-text defects count as confirmed when a programmatic check reproduces them.
Findings were checked against owner decisions KD-W1, KD-3 (shot speed), D-03 (Recovering keeper) and D-17.

## Findings

| ID | Sev | Verdict | Finding | Evidence |
|---|---|---|---|---|
| P-1 | High | CONFIRMED (failing test + counterfactual) | **The keeper rushes at shots in flight.** The W1 rush veto is `SaveArmed`, which arms only within 16.5 m of the goal line (`GkSaveTriggerRangeM`). Most shots are struck from more than 22 m, so `RushArmed` (`GkHeadingIntentSource.cs:107`) solves an intercept on the in-flight shot and the keeper enters `Rushing`. `Rushing` has no transition to `Diving`, so the keeper never dives. `gk-rush-trigger-design.md` §2.3 predicted exactly this regression and assumed the veto covered it. | (1) `Pilot_GoalBoundLongShot_DoesNotArmRush` fails for both home and away (20 m/s shot from 22 m: `SaveArmed=False`, `RushArmed=True`). (2) 24 matches: the keeper was observed in `Rushing` during the first 0.2 s after the strike in 69% of shot episodes. That count includes keepers already rushing when the shot was struck, so it is an upper bound on rush-on-shot transitions (see the measurement note below). Rushed shots convert at 0.336, others at 0.068. The keeper dived on 9 of 214 goals. (3) Counterfactual, 12 matched seeds (tracer v1.2, authoritative): vetoing the rush for loose balls travelling goalward at ≥15 m/s cuts scoreboard goals per match from 9.33 to 3.92 (11 of 12 lower); goals attributed to shot episodes per shot fall from 110 / 407 = 0.270 to 44 / 537 = 0.082 (scoreboard 112 / 407 = 0.275 → 47 / 537 = 0.088). Airborne episodes rise from 61 to 394. This measures the broad veto, not a targeted fix. |
| P-2 | Low | CONFIRMED mechanism (trace); mostly downstream of P-1 | **A shot that reaches a keeper caught in `Rushing` is resolved as outfield First Touch (#4).** A heavy touch keeps about (1−q)×retention of the incoming velocity and displaces the ball along its travel direction, so it rolls on into the net at 4–5 m/s. #4 deliberately allows keeper *foot control* at Stage 0 (`IsGoalkeeper` unused), so this is not a #4 defect. The gap is that nothing routes a goal-bound shot at a non-saving keeper to #11. | Three traced goals each show the ball reaching the keeper's position, a step change to about 1/3 speed on the same heading, a 1.5–2 m forward displacement in one stride, then a roll into the goal. Baseline: in 151 of 214 goals the ball passed within 1 m of the keeper. Counterfactual (P-1 vetoed): balls passed within 1 m of the keeper on 309 shots and only 3 became goals, so the independent impact is small. Revisit after P-1 is fixed. |
| P-3 | Medium | PLAUSIBLE (measured, not localized) | **Home-side scoring advantage** after controlling for squad strength. | 12 seed pairs with squads swapped between home and away: side effect +1.96 goals/match (SD 2.43, t≈2.8, 8 of 12 positive). The home side also leads in the counterfactual (29–18). The p-value is uncorrected, and more seeds are needed before this is filed. It repeats the ERR-008-002 class. |
| S-1 | Medium | CONFIRMED (programmatic) | #6 §3.2.4, §3.2.9 ("canonical implementation form"), §3.2.10 and §3.2.12 still state `V_FLOOR = 10` and omit the KickPower ceiling term the code uses. Appendix A was updated to 24 by ERR-006-004; the body was not. | `check_examples.py`. The §3.2.11 boundary table matches neither its own formula (rows 2–4 are off by 0.4–2.5 m/s) nor the shipped code. Example: shipped code gives 17.4 m/s for "poor finisher, full fatigue, half power" against the spec band [8, 12]. |
| S-2 | Low | CONFIRMED (static) | The #6 §3.6.9 `DeterministicHash` (shifts 15/13, 24-bit mask, "Knuth") differs from the shipped hash (SplitMix32 finalizer, full 32-bit). `ErrorDirectionMatchSeed` is hard-coded to 0 with a "Stage 1" TODO, and the error log has no entry for either. | Diff of spec §3.6.9 against `ShotErrorCalculator.cs:91`. |
| S-3 | Low | CONFIRMED (programmatic) | Arithmetic slips in the §3.6.8 worked examples: base error 4.0 should be 3.825 at Finishing 1, the pressure penalty 1.72 should be 1.54 (the example ignores Composure), and body shape 1.06 should be 1.053. | `check_examples.py` |

**Not filed** (intentional or already recorded):
- Shot speeds are compressed to 20–26 m/s. This is the KD-3 deferral in the shot-speed design.
- Shots are long-range (mean 24 m, almost none inside 11.5 m). Close-chance creation already owns this.
- A Recovering keeper cannot act. This is owner decision D-03.
- The "lottery" in handling quality is already recorded in gk-contact-rate §7.
- The away-keeper mirror in the shot adapter was checked and is correct.

## Pilot scorecard

- 6 findings: 1 High, 2 Medium, 3 Low. 5 are confirmed and 1 (P-3) is plausible. One initial claim was corrected during review: P-2 was first framed as a #4 contract breach and High severity. The counterfactual showed it is mostly downstream of P-1.
- Expansion bar ("≥1 High confirmed by measurement, or ≥50% of findings confirmed"): **met**.
- Why earlier passes missed P-1: they measured contact rate, catch conversion and reaction windows, but never logged the keeper's state at the strike tick. This is the gate-level dormancy class that `match-engine-wiring-backlog.md` §1.1 says static sweeps cannot see.
- Cost: about 55 full matches (about 50 s each on 4 cores) plus reading. Wall time was about 2 h.

## Caveats

- The counterfactual threshold (15 m/s goalward) is arbitrary and it is not a proposed fix. It also vetoes rushes at hard through-balls and passes, whose effect on scoring can go either way, so it does not bound what a targeted rush-on-shot fix would do.
- The counterfactual raised shots from 34 to 45 per match (football ≈ 25). Fixing P-1 exposes the existing volume and creation residuals rather than solving realism.
- KD-W1: P-1 and P-2 are correctness and contract defects, which are allowed. Any new threshold they need is a `[GT]` and must wait for the calibration pass, or use a geometry-derived (non-`[GT]`) rule.
- Squads come from `RosterGenerator` with the diagnostic template, as in the existing instruments.

## Suggested next steps (not done)

1. File an ERR entry for P-1 (#11 / engine W1 trigger precedence), with the spec and the fix landing together. Re-measure P-2 after the fix.
2. Adopt `Pilot_GoalBoundLongShot_DoesNotArmRush` as a regression test, mirrored for home and away.
3. Pre-register a larger squad-swap run for P-3 before diagnosing it.
4. Fix S-1 to S-3 in one #6 doc pass, with version-history rows.

## Measurement notes (added December 9, 2026, after Codex's cross-review)

- **The 69% rush figure.** `PilotShotGkTraceTests` v1.0 sets its rush flag when the defending keeper's state is `Rushing` at any sampled tick in the first 12 ticks after the strike. It does not check the state before the strike, so a keeper already rushing when the shot was struck also counts. The next measurement should capture the keeper's state immediately before the strike, time-stamp any transition into `Rushing` at or after contact, and count pre-existing rushes separately.
- **The counterfactual.** The patch vetoes the rush for any loose ball moving goalward at ≥ 15 m/s, which includes fast through-balls and passes as well as shots. Its effect (goals 9.33 → 3.92 per match over 12 matched seeds, 11 of 12 lower; shots 407 → 537) is the effect of that broad intervention. It is not an upper bound for P-1: the veto also changes keeper behaviour against through-balls and passes, which can move scoring in either direction. A targeted rush-on-shot fix has not been measured.
- **Shot diagnostic.** The pilot quoted on-target crossings and fast-contact counts from `ShotOutcomeDiagnosticTests` v1.4 in conversation only. That instrument's attribution was defective (fixed in v1.5/v1.6); no finding in this report depends on it.

## Re-measurement with tracer v1.2 (December 9, 2026, after Codex's reviews of `31c58b2` and `e4d369e`)

Tracer v1.0 ignored restart cues. v1.1 added a restart boundary but resolved restarts after sampling the tick, missed the kickoff after a goal by the other team, and treated every restart on a strike tick as preceding the strike. v1.2 resolves goals and restarts **before** sampling each tick, closes the episode at any restart including that kickoff, and treats only a foul free kick as preceding a same-tick strike (fouls are applied in Resolve before the shot executors; boundary restarts are adjudicated after them). `baseline_24_v12.txt` and `counterfactual_12_v12.txt` are authoritative; the v1.0 and v1.1 files are kept for the record.

| 24 baseline matches | v1.0 | v1.2 |
|---|---|---|
| Shot episodes; goals attributed to a shot episode; scoreboard goals | 848; 214; 217 | 848; 214; 217 |
| Episodes closed by a restart | — | 119 |
| Keeper in `Rushing` at the end of the tick before the strike | not measured | 0 |
| Keeper in `Rushing` from the strike tick to 0.2 s after it; goals attributed / those shots | 584 observed; 196 / 584 = 0.336 | 583; 196 / 583 = 0.336 |
| Neither; goals attributed / those shots | 264; 18 / 264 = 0.068 | 265; 18 / 265 = 0.068 |
| Goals with the ball within 1 m of the keeper | 151 | 151 |
| Episodes with the keeper airborne | 142 | 141 |

| 12 matched seeds, baseline → veto | v1.0 | v1.2 |
|---|---|---|
| Scoreboard goals per match | 9.33 → 3.92 | 9.33 → 3.92 (11 of 12 seeds lower) |
| Goals attributed to shot episodes / shots | 110 / 407 = 0.270 → 45 / 537 = 0.084 | 110 / 407 = 0.270 → 44 / 537 = 0.082 |
| Scoreboard goals / shots | 112 / 407 = 0.275 → 47 / 537 = 0.088 | 112 / 407 = 0.275 → 47 / 537 = 0.088 |
| Episodes with the keeper airborne | 62 → 394 | 61 → 394 |

**What this does and does not show.** The restart handling changes none of the conclusions. No keeper was in `Rushing` at the end of the tick before a strike. The tracer cannot establish that every observed rush began after contact: the keeper's 10 Hz tactical tick, which commits rushes, runs in the AI phase of the same 60 Hz tick before the shot executors, so a rush entered on the strike tick may precede contact. The earlier claim that all 584 rushes began after the strike, and its explanation that shots are struck from 20–28 m, are withdrawn; goals were logged from shots as close as 11.5 m.

## Known tracer limits (frozen at v1.2)

`PilotShotGkTraceTests` is frozen at v1.2 with two recorded limits, neither expected to move the reported figures materially:

- **Offside free kick on a strike tick.** Any `FreeKick` on the tick of a new strike is treated as preceding it, which is right for a foul (applied in Resolve before the shot executors) but wrong for an offside free kick (awarded in first touch, after them). In that case the new episode stays open and the tracer can sample the restart-placed ball. It needs the ball received offside on the very tick it is struck. `ShotOutcomeDiagnosticTests` v1.8 shares this limit.
- **One tick past the window.** Sampling runs before the 3-second timeout check, so an episode can include keeper-state and proximity observations from one tick (1/60 s) beyond 3 s. The 0.2-second rush count has its own guard and is unaffected.

## Files

- `baseline_24.txt` — 12 seeds × {normal, squad-swapped}, current tree.
- `counterfactual_12.txt` — 12 seeds with the experimental rush veto applied (tracer v1.0).
- `baseline_24_v11.txt`, `counterfactual_12_v11.txt` — the same runs with tracer v1.1 (superseded).
- `baseline_24_v12.txt`, `counterfactual_12_v12.txt` — the same runs with tracer v1.2 (authoritative).
- `counterfactual-rush-veto.patch` — that veto, exactly as run (env-gated `TD_PILOT_CF=1`). Not for merge. `7844594` lacks the tracer, so check out the commit that last changed this README (`git log -1 --format=%H -- docs/tracking/evidence/review-pilot-shot-gk-20261209/README.md`), which has the same `MatchEngine.cs` and tracer v1.2, then `git apply --check` and `git apply` the patch and rebuild.
- `check_examples.py` — §3.2.11 / §3.6.8 worked-example recomputation.

Reproduce (from that commit): `python3 tools/dotnet-ci/generate_projects.py`, then `TD_PILOT_TRACE=1 TD_PILOT_SEEDS=<hex,...> [TD_PILOT_SWAP=1] [TD_PILOT_CF=1 after applying the patch] dotnet test src/match-engine/tests/match-engine-tests.gen.csproj -c Release --filter "FullyQualifiedName~PilotShotGkTrace_Report"`. The narrower filter matters: a broad `PilotShotGkTrace` filter also selects the two `Pilot_GoalBoundLongShot_DoesNotArmRush` cases, which fail by design on the current tree.
