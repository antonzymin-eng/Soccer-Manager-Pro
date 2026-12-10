# PM-2 milestone checks — Career Home season, save/resume, determinism

> **Created:** December 10, 2026 · **Purpose:** record the focused review of the three PM-2 exit criteria
> (`path-to-playable-roadmap.md` §1) on the production default `RoundResolutionMode.ManagedThroughEngine`.
> **Source:** branch `claude/confident-ptolemy-q5kkq1` at `cb4bf40` plus the env-gated probe
> `src/client-app/tests/PilotPm2ResumeProbeTests.cs`. **Toolchain:** Linux, .NET SDK 8.0.134. **Non-certifying:**
> not the frozen lane, not Unity, not the pinned host. Asserts nothing; the files here are its raw output.

## Result: no defect found; one coverage gap closed by measurement

| PM-2 exit criterion | Existing CI coverage | This check | Result |
|---|---|---|---|
| 1. A season completes end-to-end from Career Home with the managed fixture engine-simulated | `SeasonLoopCareerTests.AWholeSeason_PlaysWithTheCareerWired` (season loop, not `CareerSession`) | `CareerSession.StartNew` (seed `0xC3C4`, club 3), 38 rounds in `ManagedThroughEngine`, then `StartNextSeason` | **Holds.** 38 rounds, 38 engine-played managed fixtures, every club P38, season complete, rolled. 0 violations |
| 2. Save mid-season → quit → resume is byte-identical to the uninterrupted run | `CareerSessionTests.ResumedCareer_ContinuesExactlyAsTheUninterruptedOne` (**QuickSimAll only**, one process); `SeasonLoopTests.sim_CancelledManagedRoundReplaysExactlyFromThePreRoundSave` (engine, four-club league, one round, one process) | Engine-managed `CareerSession`, 6 rounds; save after round 3 in one process, **resume in a fresh process**, compare with an uninterrupted process | **Holds.** Per-round season-snapshot SHA-256, managed scores and the final save file (`07CE0F38…`) identical. Two uninterrupted processes also identical |
| 3. Table tie-breaks, board objectives and suspensions are live | `LeagueTableTests`, `SeasonLoopDisciplineTests`, roll tests | Per-round and end-of-season table invariants; FR-SN-007 order; objective at the roll; discipline constants against the spec | **Holds.** Every round: each club Played +1, points +0/1/3, league W = L, D even, GF = GA. Season end: P38, Pts = 3W + D, GD = GF − GA, order Points → GD → GF → ClubId. Roll: final position 13 vs target 10, not met, job security 1000 → 640, consistent with the table. Discipline thresholds 5 / 1 / 1 / 2 match #44 §3.2 and its appendices |

## Observations (not defects)

- **D-17 is visible in the table.** Over the engine-managed season the managed club's matches averaged **11.05 goals**
  (195–225) against **2.97** for the rest of the league. D-17 accepts this as a known PM-2 limitation; P-1
  (`open-issues.md#gk-rush-on-shot`) is one recorded cause.
- `SeasonLoop.EnginePlayedFixtures` restarts at 0 after a resume. It is a diagnostic counter and is not saved, which
  is why the save bytes still match.
- The first engine-season run (not archived) mis-stepped through the season roll because the probe advanced until
  `PlayMatchday`; the per-round invariants for season 1's 38 rounds held, and the probe was fixed to stop at
  `StartNextSeason` before the re-run archived here.

## Coverage note

No CI test runs PM-2 criterion 2 on the production engine path through `CareerSession`, or across a process boundary.
The cross-process check above took ~8 minutes (6 engine rounds per arm). A cheaper in-process `CareerSession`
engine-mode resume lock (two rounds, save, one round) would cover most of it in a scenario or nightly slot; it was
not added in this pass.

## Files

- `resume_straight_a.txt`, `resume_straight_b.txt` — two uninterrupted processes, 6 rounds.
- `resume_saved_at_round3.txt` — the process that saved after round 3 and exited.
- `resume_resumed_process.txt` — a fresh process that resumed that save and played rounds 4–6.
- `season_engine_managed.txt` — the full engine-managed season and roll.
- `season_quicksim.txt` — the same season in `QuickSimAll` (table and roll contracts, fast).

Reproduce (after `python3 tools/dotnet-ci/generate_projects.py` and a Release build of
`src/client-app/tests/client-app-tests.gen.csproj`):
`TD_PM2_PROBE=straight|save|resume|season TD_PM2_DIR=<slot dir> TD_PM2_OUT=<file> [TD_PM2_ROUNDS=6 TD_PM2_SAVE_AT=3] [TD_PM2_QUICK=1] dotnet test src/client-app/tests/client-app-tests.gen.csproj -c Release --no-build --filter "FullyQualifiedName~Pm2ResumeProbe_Run"`.
Run `resume` with the same `TD_PM2_DIR` as the `save` phase, in a separate process.
