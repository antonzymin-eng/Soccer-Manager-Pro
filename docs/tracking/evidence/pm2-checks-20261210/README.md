# PM-2 milestone checks — Career Home season, save/resume, determinism

> **Created:** December 10, 2026 · **Purpose:** record the focused review of the three PM-2 exit criteria
> (`path-to-playable-roadmap.md` §1) on the production default `RoundResolutionMode.ManagedThroughEngine`.
> **Source:** branch `claude/confident-ptolemy-q5kkq1` at `cb4bf40` (v1.0 runs) and `4d5f886` (v1.1 runs) plus the env-gated probe
> `src/client-app/tests/PilotPm2ResumeProbeTests.cs` (v1.1 fails on a byte difference or a season violation; v1.2 also refuses a `resume` with no `TD_PM2_COMPARE` or one inside its own `TD_PM2_DIR`; v1.3 reads the baseline before the run, requires an empty final slot and rejects unknown phases). **Toolchain:** Linux, .NET SDK 8.0.134. **Non-certifying:**
> not the frozen lane, not Unity, not the pinned host. The files here are its raw output.

## Result: session-layer evidence only — PM-2 acceptance stays open

> **Corrected December 10, 2026 after Codex's review of `4d5f886`.** The first version of this README and its changelog
> entry said all three PM-2 exit criteria hold. The probe calls `CareerSession.Progress()` directly, so it shows what
> the **session layer** does. It does not exercise the Unity Career Home controls, the result and table refresh, the
> Unity save/load flow, final-head host acceptance, owner play or the S1 participant round, all of which the roadmap
> requires for PM-2. Those remain open.

| PM-2 exit criterion | What this probe shows (Linux, session layer) | What remains open |
|---|---|---|
| 1. A season completes end-to-end from Career Home with the managed fixture engine-simulated | `CareerSession` in `ManagedThroughEngine` (seed `0xC3C4`, club 3) played 38 rounds, 38 engine-played managed fixtures, every club P38, season complete and rolled; 0 invariant violations | The same season through the Unity Career Home, its result and table refresh, and host acceptance |
| 2. Save mid-season → quit → resume is byte-identical to the uninterrupted run | Probe v1.1: saved after round 3, resumed in a **fresh process**, played to round 6; the final save (117,648 bytes) is **byte-identical** to an uninterrupted process's, by direct comparison inside the probe; a second uninterrupted process matches by `cmp`. **Negative control:** comparing against the round-3 save fails the probe ("final save differs byte-for-byte"), so the check can fail | The Unity save/load flow and quit on the pinned host |
| 3. Table tie-breaks, board objectives and suspensions are live | Per-round and end-of-season table invariants and FR-SN-007 order hold; the roll's objective outcome (13th vs target 10th, not met, job security 1000 → 640) matches the table. **Suspensions were not observed**: the probe never sees a ban earned, a player excluded or a ban served. The discipline thresholds match #44 §3.2, and `SeasonLoopDisciplineTests` covers ban serving at the season-loop layer | Live league-wide discipline in the client check — **shown on the pinned host December 10, 2026** in a built player at `239fdead`: 38 Career Home matchdays, 62 bans at all 20 clubs, 116 ban-matches served unfielded, none fielded while suspended ([`host-pm2-239fdead-20261210`](../host-pm2-239fdead-20261210/README.md)) |

No defect was found in what the probe exercises. Existing CI covers criterion 2 only in `QuickSimAll`
(`CareerSessionTests.ResumedCareer_ContinuesExactlyAsTheUninterruptedOne`) or for one round of a four-club league in one
process (`SeasonLoopTests.sim_CancelledManagedRoundReplaysExactlyFromThePreRoundSave`); this check adds the production
engine path across a process boundary, outside CI.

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

- `v11_straight_a.txt`, `v11_saved_at_round3.txt`, `v11_resumed_compared.txt`, `v11_resumed_negative_control.txt` — probe v1.1 (full SHA-256, direct byte comparison; the negative control fails by design).
- `resume_straight_a.txt`, `resume_straight_b.txt` — v1.0 (16-hex digest prefixes): two uninterrupted processes, 6 rounds.
- `resume_saved_at_round3.txt` — the process that saved after round 3 and exited.
- `resume_resumed_process.txt` — a fresh process that resumed that save and played rounds 4–6.
- `season_engine_managed.txt` — the full engine-managed season and roll.
- `season_quicksim.txt` — the same season in `QuickSimAll` (table and roll contracts, fast).

Reproduce (after `python3 tools/dotnet-ci/generate_projects.py` and a Release build of
`src/client-app/tests/client-app-tests.gen.csproj`):
`TD_PM2_PROBE=straight|save|resume|season TD_PM2_DIR=<slot dir> TD_PM2_OUT=<file> [TD_PM2_ROUNDS=6 TD_PM2_SAVE_AT=3] [TD_PM2_QUICK=1] [TD_PM2_COMPARE=<other process's manual-2.tdsave>] dotnet test src/client-app/tests/client-app-tests.gen.csproj -c Release --no-build --filter "FullyQualifiedName~Pm2ResumeProbe_Run"`.
Run `resume` with the same `TD_PM2_DIR` as the `save` phase, in a separate process, and with `TD_PM2_COMPARE` set to the
final `manual-2.tdsave` of a `straight` run that used a **different** `TD_PM2_DIR`.

**Probe v1.2 (review of `3073a57`).** Before v1.2 a `resume` run passed with `TD_PM2_COMPARE` unset (nothing was compared),
and passed trivially when it pointed at the run's own `manual-2.tdsave`, which the run writes before comparing. v1.2 fails
`resume` without `TD_PM2_COMPARE`, and fails any phase whose `TD_PM2_COMPARE` resolves inside its own `TD_PM2_DIR`
(full path, case-insensitive), before playing a round. It also passes the `TD_PM2_QUICK` mode to `CareerSession.Resume`,
which takes the mode from its caller; v1.1 resumed a `QUICK` save in `ManagedThroughEngine`. The archived v1.1 runs are
unaffected: they ran in `ManagedThroughEngine` and compared against `dirA/manual-2.tdsave`, a separate slot directory.
Checked on Windows (.NET SDK 8.0.425, `QUICK`, 2 rounds, save after round 1, not archived): no compare, self-compare and
self-compare through `../DIRB` each fail before any round; a separate baseline passes (117,088 bytes identical); the
round-1 save as baseline fails; `straight` without a compare passes; unset `TD_PM2_PROBE` skips.

**Probe v1.3 (Codex review of `f1d7dd0`).** The v1.2 path check compares path text, so a symlink or junction outside
`TD_PM2_DIR` that points into it could still compare the run's own fresh save with itself; and a mistyped phase such
as `resmue` fell through to `StartNew` and passed without comparing. v1.3 rejects any phase other than `straight`,
`save`, `resume` and `season`; reads `TD_PM2_COMPARE` before the slot store opens or anything is written, and compares
against those bytes; and fails if the run's own final slot (`manual-2`, or `manual-1` for `save`) already holds a save.
The baseline therefore cannot be this run's output, nor a stale output left in its own slot, whatever the alias. It does
not resolve links itself: those APIs are .NET 6+, and Unity compiles this file. **Each run now needs a fresh slot
directory**, and a `resume` directory is used up once its run writes `manual-2` (re-run the `save` phase to retry).
Checked on Windows (.NET SDK 8.0.425, `QUICK`, not archived): `resmue` fails; a repeat `straight` into the same directory
fails; with a junction `link` → the resume directory, `link/manual-2.tdsave` fails as unreadable before the run and
`link/manual-1.tdsave` fails as different; after that run, a repeat `resume` in the same directory fails on the stale
`manual-2`; a fresh save/resume pair against a separate `straight` passes (117,088 bytes identical); `season` passes.
