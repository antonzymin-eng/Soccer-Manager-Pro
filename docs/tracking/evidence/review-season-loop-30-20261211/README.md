# Spec audit — Season & Competition Loop #30

> **Created:** December 11, 2026 · **Purpose:** record the first spec audit after the shot → goalkeeper review pilot, checking #30's spec against its code and against measurement. Non-certifying (Linux, .NET SDK 8.0.134). No ERR filed; no production code or spec text changed.

Date: 2026-12-11. Tree: branch `claude/gallant-archimedes-0j73r8` at `74635667` (= `origin/main`), production code unmodified.
Scope: the 11 files of `docs/specs/season-competition-loop/` against `src/season-save/` (and the
`client-app` career consumers). Chosen as the first spec on the PM-2 path; it has an assembly, so
roadmap C6 allows hardening it now.

Evidence bar (carried over from the pilot): a finding is **CONFIRMED** only if a failing test, a measurement or a
programmatic check reproduces it. Findings were checked against KD-W1 (no tuning of unwired subsystems),
D-17 (quick-sim constants kept for PM-2) and C6 (no hardening ahead of an assembly).

Baseline gate (targeted, non-PR-equivalent): `bash tools/dotnet-ci/run-gate.sh --test-filter
"FullyQualifiedName~TacticalDirector.SeasonSave|FullyQualifiedName~TacticalDirector.ClientApp.Tests.Career"`
built the whole tree, then ran `SeasonSave.Tests` **569 passed / 0 failed / 4 skipped** and `ClientApp.Tests` (career filter)
**102 passed / 0 failed**.

## Findings

| ID | Sev | Verdict | Finding | Evidence |
|---|---|---|---|---|
| SN-1 | Medium | CONFIRMED (measurement) | **Every club gets the same board objective, so job security only measures squad strength.** `League.DefaultObjective()` sets "finish at or above (N+1)/2" (10th of 20) for every managed club, and the roll never re-derives it. The generated league has a strength ramp (starting-XI mean rating ~13.7 at the top, ~7.5 at the bottom on all three seeds). `BoardState.EvaluateAtSeasonEnd` adds +150‰ when the objective is met and −120‰ per place short, clamped to [0, 1000]. Appendix A describes `DEFAULT_OBJECTIVE_POSITION` as a per-club `[GT]`; the code value is one league-size-derived number. #45 §7 leaves objective authorship to #30, so the rule is #30's to define. Career Home shows both the objective and job security, so PM-2 play exposes this. | `ReviewSn30BoardObjectiveTests` (env-gated `TD_REVIEW_SN30=1`), 3 seeds × 20 managed clubs × 3 seasons, `QuickSimAll`: `board_objective_3seeds.csv`. Strength ranks 1–8 met the objective in **24 of 24** club-seasons per season and sat at **1000‰ throughout** (saturated at the clamp). Ranks 13–20 met it in **1 of 72** club-seasons; after three seasons **22 of 24** were at **0‰**, and ranks 15–20 were at 0‰ in **18 of 18**. |
| SN-2 | Medium | CONFIRMED (programmatic) | **The quick-sim and board arithmetic that ship are not in the spec.** §3.4.1 calls the quick-sim only "a scoreline drawn from the sub-stream, keyed on (seed, seasonNumber, roundIndex, home, away)". The shipped model is in no #30 file: λ = clamp(BaseGoals·exp(slope·edge), λmin, λmax) with edge = rating difference + home advantage, an inverse-CDF Poisson capped at `MAX_GOALS_PER_SIDE`, and the fixture-key, substream, match-seed and season-roll-seed derivations. The same goes for §3.5 (b)'s job-security update. **14 `SeasonLoopConstants` members appear in no #30 file**, including the five fitted quick-sim `[GT]`s that D-17 keeps and whose λmax clamp caused the November 24 refit failure. Their only description is the League Bootstrap design supplement (KD-7/KD-8), which the root CLAUDE.md says is not a spec. Separately, §3.4.1 calls the mode choice "a `SeasonState`/config dial", but `RoundResolutionMode` is a constructor argument: it is not serialized, and #30 never names it (#54 §2 already records "never named"). | `check_spec.py` §3 lists the 14 constants; `RoundResolutionModel.cs` (`Resolve`, `Lambda`, `PoissonInverseCdf`, `MatchSeedFor`); `BoardState.EvaluateAtSeasonEnd`; `SeasonLoop.DeriveNextSeasonSeed`. |
| SN-3 | Medium | CONFIRMED (programmatic) | **FR-SN-021's signature, which the spec calls its "single normative copy", is stale for the fifth time.** `SeasonSaveManager.Save` has a twelfth parameter, `transfersOrNull` (#31 T1, ERR-030-054, frame v8), that FR-SN-021 omits. §2.2 also has no `TransfersState` bullet, while §4.3 describes one. This is the same recurring class as ERR-030-028/032/035/049: each subsystem that wires into the save root leaves §2 one landing behind. | `check_spec.py` §4 (code 12 parameters, spec 11; difference `transfersOrNull`); `section-2.md` has no `TransfersState`. |
| SN-4 | Low | CONFIRMED (static) | **§3.1.1 names the wrong source for the fixture-label permutation.** The spec says it is "drawn once from the season RNG sub-stream (`DOMAIN_TAG_SEASON_LOOP`)". The code runs a SplitMix64 Fisher–Yates shuffle straight from the season seed (identity at seed 0); from season 2 that seed comes from `DeriveNextSeasonSeed` with its own `SEASON_ROLL_SEED_DOMAIN`, and the `0x22` tag is not involved. The schedule is still deterministic and is serialized (KD-5), so saves are unaffected. Only the spec text is wrong. | `FixtureScheduler.Permute`; `SeasonLoop.cs:1385–1386`, `1590–1597`. |
| SN-5 | Low | CONFIRMED (programmatic/static) | **Stale or contradictory text, no behaviour impact:** (a) §1.1 (line 37) still says "nothing in #30 is built yet", although the outline v0.3 corrected the same sentence. (b) §3.4 (line 950) says `EmitMatchOutcome` "records the event in season state", which contradicts ERR-030-013 and §4.6 (the record is the transient `SeasonLoop.MatchOutcomes`). (c) Appendix A (line 52) lists `SUBSYSTEM_ORDINAL_SEASON_LOOP` as a `[CROSS]` code mirror "allocated at approval", but ERR-030-012 deliberately left it unallocated, and no ordinal 84 exists in code. (d) section-3.md has two `## 3.7` headings. (e) T-SN-DET-003 (§5, line 78) tests "save mid-roll → restore", but §3.5 says there is no observable save point inside the roll. (f) Code comment, not spec: the `RoundResolutionModel` class summary still says calibration is "NOT DONE, and blocked upstream", although the constants were fitted on August 12 (their own comment in `SeasonLoopConstants.cs` says so). | `check_spec.py` §5–§6; `check_spec_output.txt`. |

**Verified, no finding:**
- The §3.1 pseudocode reproduces Appendix C exactly, and T-SN-FIX-001 locks it.
- §3.4.1's quick-sim card arithmetic checks out: 0.99 yellows and 0.176 reds per fixture, 1.71 yellows over 38 starts, and P(≥5 yellows) = 2.69%.
- Appendix B's season-block layout matches `SeasonStateCodec` field for field.
- FR-SN-032 (single writer) holds: `SeasonLoop.State` exposes the object, but every mutator is `internal`.
- All 13 test methods that §5 and §9.2 cite by name exist.

**Not filed:**
- The engine/quick-sim scoring scale mismatch is D-17's accepted PM-2 limitation.
- The optional `ManagedClubId` (FR-SN-013b) and the `JobSecurity` band (FR-SN-014) wait on #54 and #45 T2, which have no assembly, so C6 applies.

## Scorecard

- 5 findings: 3 Medium, 2 Low. All 5 are confirmed; 1 rests on measurement and 4 on programmatic or static checks.
- No High was found, and no finding is a runtime correctness defect.
- Compared with the pilot: the pilot traced a live match-engine chain and found a High behaviour defect (P-1). This audit's #30 code is heavily locked (569 tests), and its weaknesses sit where the spec and code have parted company: shipped arithmetic with no normative home, and text that trails each landing. SN-1 is the one football-plausibility result.
- Cost: one targeted gate run (cold whole-tree build plus the two suites; SeasonSave alone took 4 min 45 s), one 3-second measurement, and reading.

## Caveats

- SN-1 used `QuickSimAll`. Under the production default `ManagedThroughEngine`, the managed club's matches go through the engine, which scores ~11 goals/match (D-17), so actual PM-2 positions differ. The measurement establishes the rule's behaviour across club strengths, not the PM-2 distribution.
- Nothing acts on job security yet (#54 tenure is unbuilt), so today SN-1 is a displayed verdict, not a sacking.
- Changing the objective rule is a design decision, not a constant tweak. Whether a stature-aware objective counts as a `[GT]` under KD-W1 is for the owner to decide.
- §5 rows identified only by ID (e.g. T-SN-SAVE-001..006) are not cited by ID in test code, so their mapping to specific tests was not mechanically verified.

## Suggested next steps (not done)

1. SN-1: get an owner decision on how the objective is set (for example from the club's preseason strength rank, re-derived at each roll), then make the spec (FR-SN-014/015, Appendix A) and the code agree in one commit.
2. SN-2: a spec-text-only back-propagation that writes the shipped quick-sim model, key derivations and board update into §3.4.1, §3.5 (b) and Appendix A, with units, ranges and a worked example. Code is the reference, and no constant changes (D-17, KD-W1).
3. SN-3: refresh FR-SN-021 and §2.2 for #31, and add `check_spec.py` §4's signature comparison to `tools/doc-consistency-check.py` so the class stops recurring.
4. SN-4 and SN-5: one #30 documentation pass with version-history rows.

## Reproduction

```bash
python3 -I docs/tracking/evidence/review-season-loop-30-20261211/check_spec.py
python3 tools/dotnet-ci/generate_projects.py
TD_REVIEW_SN30=1 dotnet test src/season-save/tests/season-save-tests.gen.csproj \
  --filter "FullyQualifiedName~ReviewSn30BoardObjective" --logger "console;verbosity=detailed"
```
