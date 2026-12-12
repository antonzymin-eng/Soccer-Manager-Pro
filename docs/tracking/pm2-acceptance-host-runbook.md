# PM-2 Acceptance — Pinned-Host Runbook

**Created:** December 12, 2026 · **Version:** 0.1\
**Purpose:** One host booking that covers PM-2 acceptance checklist items 2 and 3
([roadmap §5.1a](path-to-playable-roadmap.md#51a-working-sequence-to-early-access--november-2-2026), *PM-2 acceptance
checklist*): the final-head Career Home season with visible tie-break ordering, and quit-and-resume through the Unity
client. It records how to run them and what counts as a pass. It decides nothing and does not accept PM-2.\
**Status:** READY TO RUN once an acceptance head is chosen. The driver has been type-checked on Linux
against the real assemblies; it has not yet been compiled by Unity.

## 1. What this run covers, and what it does not

| Checklist item | Covered here | How |
| --- | --- | --- |
| 1. Squad/selection and availability screens | No | Not built yet. Run this after they merge, or the run must be repeated. |
| 2. Final-head pinned-host season, with visible tie-break ordering | **Yes** | Driver mode `season` (§4.3) |
| 3. Unity quit-and-resume on the acceptance build | **Yes** | Driver modes `resume-a` then `resume-b` (§4.4) |
| 4. Owner play | No | Owner session after this run passes |
| 5. S1 participant round | No | S1 Gates B–I |

The season-end board verdict is a recorded verification gap, not a requirement (roadmap §5.1a). The `season` mode
dumps Career Home after the roll, but does not check the verdict.

**Host-free checks already in CI (run them before booking the host):**

- `CareerEngineResumeTests.sim_ResumedEngineCareer_ContinuesExactlyAsTheUninterruptedOne`: an in-process
  `ManagedThroughEngine` career saved after round 1 and resumed matches the uninterrupted career by state, snapshot
  and save bytes. About 70 s on the Linux shim.
- `CareerStandingsOrderTests.RenderedStandings_FollowTheTieBreakOrder_OnEveryPageAfterEveryRound`: the cells that
  `CareerScreenText.WriteTableRow` renders, on every standings page after every round of a `QuickSimAll` season,
  follow FR-SN-007. On the December 12 Linux run, the season produced 185 adjacent points ties: 155 settled by goal
  difference, 22 by goals for, 8 by ClubId.
- The env-gated cross-process probe `PilotPm2ResumeProbeTests` ([evidence](evidence/pm2-checks-20261210/README.md)).

The host run adds what those cannot show: UGUI shows those cells, and a resume survives a real player-process quit.

## 2. Inputs

- **Acceptance head:** the commit to accept, chosen by the owner (normally `main` after the last PM-2 landing).
  Record its full SHA. A run on any other commit is evidence for that commit only.
- **Driver:** [`tools/pm2-acceptance/CareerAcceptanceProbe.cs.txt`](../../tools/pm2-acceptance/CareerAcceptanceProbe.cs.txt) v2.0.
- **Host:** the owner's pinned Windows machine, Unity 6000.4.9f1 (f7258d6eebbe), Mono. Do not use the owner's open
  Editor.

## 3. Time plan

| Step | Expected | Basis |
| --- | --- | --- |
| Import and compile, empty `Library` | ~2 min | December 10: 70 s |
| EditMode (§4.2) | ~10–15 min | December 10: 7 min for ClientApp and ShotMechanics |
| Player build | ~1–2 min | December 10: 61 s |
| `season` | **171–228 min** | One measured run, 114 min (December 10), with the 1.5–2× allowance |
| `resume-a` (8 matchdays) + `resume-b` (3 matchdays) | ~35–70 min | About 3 min per round including day steps, with the same allowance |

Book about five to six hours of exclusive host time. A run that ends early is not a reason to skip a step.

## 4. Procedure

### 4.1 Worktree

1. Create a new detached worktree at the acceptance head. Sparse paths: `/Assets/ /Packages/ /ProjectSettings/ /src/`
   and `/docs/design/ux-s0-binding-contracts.md` (read by `S0ContentContractTests`).
2. Pull Git LFS content for those paths **before** the first Unity launch. On December 10 the first attempt ran with
   `td_mxcsr.dll` still a pointer and without the contract document, and its EditMode run failed on exactly those
   gaps.
3. Create the `Assets/Scripts` junction to `<worktree>/src` as in earlier host runs. Delete `Library` if present.
4. Record every tree hash and `git status --short` in `source-identity.txt`.

### 4.2 Compile and EditMode

1. `Unity.exe -batchmode -nographics -quit -projectPath <worktree> -logFile <log-dir>/compile.log`. Pass: `Tundra
   build success`, **0 `error CS`**, only known warnings.
2. EditMode, `TacticalDirector.ClientApp.Tests`, whole assembly. It includes both new locks. Then any other
   assembly owed under D-01a for the commits since the last host-cleared head. Pass: **0 failed**; list every skip
   and inconclusive by fixture.

### 4.3 Season with visible tie-break ordering

1. Copy the driver to `Assets/CareerProbe/CareerAcceptanceProbe.cs` (never commit it). Build the Win64 player in a
   third batch process, for example with `-buildWindows64Player <player-dir>/SystemXI.exe`. Record the exact
   command. Pass: `Build Finished, Result: Success.`, 0 `error CS`.
2. Back up and then empty `<persistentDataPath>/careers`. It must not exist, or must be empty, before the run.
3. Run `SystemXI.exe -careerProbe season -probeDir <log-dir>/season`, with the player's own log in that directory too.
4. **Pass** when every item holds:
   - `season.done` reads `PASS`, and `player-probe.log` has no `FAIL ` or `PROBE EXCEPTION` line;
   - 38 matchdays were resolved through Career Home's own button, and `Start next season` rolled to Season 2;
   - `SUMMARY` shows `standingsReadbacks=38` and `readbacksWithFailures=0`. Every readback had 20 rows over three
     pages, each matching the autosave's table, and FR-SN-007 held on the screen's own values;
   - `pointsTies > 0` and `byGD > 0`, so the tie-break check is not vacuous (the driver fails otherwise);
   - `fieldedWhileSuspended=0`. Record bans issued, clubs reached and ban-matches served, as on December 10;
   - the `minutes=` figure is the new measured season time.

### 4.4 Quit and resume

The New Career seed comes from the client's entropy (`ClientShellBehaviour.CreateCareerSeed`), so a separate
uninterrupted player run cannot rebuild the same career. Process 1 therefore plays straight through and also writes
the mid-season save; process 2 is a fresh player process that loads that save.

1. Empty `<persistentDataPath>/careers` again.
2. Run `SystemXI.exe -careerProbe resume-a -probeDir <log-dir>/resume -resumeAt 5 -resumeTo 8`. It saves to manual slot
   1 after matchday 5, plays on to matchday 8 in the same process, saves to manual slot 2, copies both saves into the
   probe directory and quits. Pass: `resume-a.done` reads `PASS`.
3. **Do not touch `careers`.** Run `SystemXI.exe -careerProbe resume-b -probeDir <log-dir>/resume -resumeAt 5
   -resumeTo 8` with the same probe directory. It loads manual slot 1 through Load career, plays matchdays 6–8,
   saves to manual slot 2 and compares the bytes.
4. **Pass:** `resume-b.result` starts with `PASS`. Its `RESUME` line shows `identical=True` (process 2's final save
   is byte-identical to process 1's uninterrupted save) and `negativeControlDiffers=True` (the final save differs
   from the mid-season save, so the comparison can fail). Each `ROUNDS` line shows the expected round count.
5. Hash every save, then delete `careers` (`save-hashes.txt`), as on December 10.

### 4.5 Evidence

1. Directory: `docs/tracking/evidence/host-pm2-accept-<sha8>-<yyyymmdd>/`, laid out like
   [`host-pm2-239fdead-20261210`](evidence/host-pm2-239fdead-20261210/README.md): `README.md` with a result table,
   `source-identity.txt`, compile and EditMode excerpts, `player-probe.log` for each mode, the driver as
   `career-acceptance-probe.cs.txt`, `save-hashes.txt` and `SHA256SUMS`. Replace host paths with `<worktree>`,
   `<log-dir>`, `<player-dir>` and `<persistentDataPath>`.
2. Register the directory in `tools/dotnet-ci/check_evidence_manifests.py`, and update the expected count in
   `tools/tests/test_evidence_manifests.py`.
3. Update the roadmap's PM-2 checklist: items 2 and 3 move to done for that head only if every pass condition above
   holds. A failure is recorded as measured, with its log line; it is not retried silently.

## 5. If something fails

- **Compile or EditMode failure:** stop. File it against the acceptance head. Do not run the player.
- **Driver fault** (`PROBE EXCEPTION`, a button not found, a stalled phase): a driver fault is not a product
  result. Fix the driver, bump its version, and rerun the mode. Record both attempts.
- **Product failure** (a standings mismatch, an order violation, a suspended player fielded, a resume byte
  difference): keep every file and stop. This blocks PM-2 acceptance at that head and needs an open issue.

## Version History

| Version | Date | Change |
| --- | --- | --- |
| 0.1 | December 12, 2026 | Created with driver v2.0 and the two host-free locks. Not yet run on the host. |
