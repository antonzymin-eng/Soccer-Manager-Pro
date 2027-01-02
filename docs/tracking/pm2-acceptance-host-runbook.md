# PM-2 Acceptance — Pinned-Host Runbook

**Created:** December 12, 2026 · **Version:** 0.20\
**Purpose:** One host booking that covers PM-2 acceptance checklist items 2 and 3
([roadmap §5.1a](path-to-playable-roadmap.md#51a-working-sequence-to-early-access--november-2-2026), *PM-2 acceptance
checklist*): the final-head Career Home season with visible tie-break ordering, and quit-and-resume through the Unity
client. It records how to run them and what counts as a pass. It decides nothing and does not accept PM-2.\
**Status:** RUN December 22, 2026, at `f87c1915`: `season`, `resume-a` and `resume-b` each returned `PASS` (exit 0) on
the first attempt, and the whole EditMode suite had 0 failures ([receipt](evidence/host-pm2-accept-f87c1915-20261222/README.md)).
Checklist items 2 and 3 are done for that head. Repeat this runbook only if the owner chooses a later acceptance head.
The mockup layout of the career screens (December 27 to 31, 2026) is newer than that head, so its receipt does not show the
new screens. Driver v2.12 follows the new layout; no acceptance run with it has been made.
Unity compiles the driver only with the module that §4.3 step 1 adds; `check-driver.sh` stubs `ScreenCapture`, so its
`HARNESS OK` does not show that gap.

## 1. What this run covers, and what it does not

| Checklist item | Covered here | How |
| --- | --- | --- |
| 1. Squad/selection and availability screens | No (done) | Merged in UGUI December 21, 2026 (PR #595, `ed642d33`); pinned-host checks passed at `1b7c8810` ([receipt](evidence/host-pm2-1b7c8810-20261221/README.md)). Choose an acceptance head at or after `ed642d33`. |
| 2. Final-head pinned-host season, with visible tie-break ordering | **Yes** (done at `f87c1915`) | Driver mode `season` (§4.3) |
| 3. Unity quit-and-resume on the acceptance build | **Yes** (done at `f87c1915`) | Driver modes `resume-a` then `resume-b` (§4.4) |
| 4. Owner play | No | Owner session after this run passes |
| 5. S1 participant round | No | S1 Gates B–I |

The season-end board verdict is a recorded verification gap, not a requirement (roadmap §5.1a). The `season` mode
dumps Career Home after the roll, but does not check the verdict.

**Host-free checks already in CI (run them before booking the host):**

- `CareerEngineResumeTests.sim_ResumedEngineCareer_ContinuesExactlyAsTheUninterruptedOne`: an in-process
  `ManagedThroughEngine` career saved after round 1 and resumed matches the uninterrupted career by state, snapshot
  and save bytes. The resumed career writes to the empty Manual slot 3, so a failed write cannot pass. About 70 s
  on one Linux run, and 3 min 24 s in Codex's environment.
- `CareerStandingsOrderTests.RenderedStandings_FollowTheTieBreakOrder_OnEveryPageAfterEveryRound`: the cells that
  `CareerScreenText.WriteTableRow` renders, on every standings page after every round of a `QuickSimAll` season,
  follow FR-SN-007. On the December 12 Linux run, the season produced
  185 adjacent points ties: 155 settled by goal difference, 22 by goals for, 8 by ClubId. The test fails unless all
  three keys settle at least one tie.
- The env-gated cross-process probe `PilotPm2ResumeProbeTests` ([evidence](evidence/pm2-checks-20261210/README.md)).

The host run adds what those cannot show: UGUI shows those cells, and a resume survives a real player-process quit.

## 2. Inputs

- **Acceptance head:** the commit to accept, chosen by the owner (normally `main` after the last PM-2 landing).
  Record its full SHA. A run on any other commit is evidence for that commit only.
- **Driver:** [`tools/pm2-acceptance/CareerAcceptanceProbe.cs.txt`](../../tools/pm2-acceptance/CareerAcceptanceProbe.cs.txt) v2.12.
  Run `bash tools/pm2-acceptance/check-driver.sh` at the acceptance head before booking (exit 0, `HARNESS OK`).
  It rebuilds the client assemblies on every run and prints the commit it checked; record that line.
- **Probe directories:** every player run gets a **new, empty** `-probeDir`, including a retry. The driver refuses a
  non-empty one: it writes nothing and exits with code 2, so an old `PASS` cannot survive a failed retry.
- **Player exit codes:** 0 = `PASS`: the mode finished, every check passed and no evidence is pending; 3 =
  `INCOMPLETE`: no check failed, but some evidence is pending (a flagged truncation, or a tie-break key that no
  displayed tie exercised); 1 = `FAIL`: a check failed, the run stalled or the driver faulted; 2 = refused to start.
  Every finished or failed run writes `<probeDir>/<mode>.result`, whose first line is `PASS`, `INCOMPLETE: ...` or
  `FAIL ...`. `INCOMPLETE` lists its reasons separated by `; `, each in a fixed form: `truncation: flagged=F
  captured=C skipped=S` and `tie-break evidence: no displayed tie settled by ...`. A `season` run closes in one of
  two ways only: `PASS` with exit code 0, or `INCOMPLETE` with exit code 3 once every reason it names is cleared
  under §4.3 step 5. `FAIL` never closes. The resume modes never return `INCOMPLETE`.
- **Stall deadline:** `-stallMinutes` (default 15). Only a change the player could see counts as progress: the
  driver's phase, the Career Home status line (day, round, season) or the standings heading. Clicks do not count,
  so a button that does nothing (a paging control that leaves the page unchanged, a missing button, a `Working...`
  that never clears) runs into the deadline. The driver then dumps the screen, writes `FAIL` and quits.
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

Measured December 22, 2026, at `f87c1915`: compile 2 min; the whole EditMode suite 35 min as two parallel processes;
player build 1 min; `season` 84 min; `resume-a` 19 min; `resume-b` 7 min.

Book about five to six hours of exclusive host time. A run that ends early is not a reason to skip a step.

## 4. Procedure

### 4.0 Protect the host's own career saves

The player writes to `<persistentDataPath>/careers`, the same folder as any real career on the host. Choose one:

- **Preferred: a dedicated Windows user profile** for the run, whose `careers` folder holds nothing of the owner's; or
- **Move and restore.** Before step 4.3, move the existing `careers` folder (if any) to a dated backup **outside**
  `persistentDataPath`, and record each file's SHA-256 (`save-backup-hashes.txt`). After the last player run, **on
  success and on failure alike**, hash and delete the test `careers` folder, move the backup back, and re-hash it.
  The two hash lists must match; record both in the evidence. If the run is interrupted, restore before anything
  else.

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

1. Copy the driver to `Assets/CareerProbe/CareerAcceptanceProbe.cs` (never commit it). Add
   `"com.unity.modules.screencapture": "1.0.0"` to `dependencies` in the throwaway worktree's `Packages/manifest.json`
   (never commit it; record the diff): the project does not include that built-in module, and without it the driver
   stops with `CS0103` on `ScreenCapture`. Build the Win64 player in a
   third batch process, for example with `-buildWindows64Player <player-dir>/SystemXI.exe`. Record the exact
   command. Pass: `Build Finished, Result: Success.`, 0 `error CS`.
2. `<persistentDataPath>/careers` must not exist or must be empty (§4.0).
3. Run `SystemXI.exe -careerProbe season -probeDir <log-dir>/season-1`, with the player's own log beside it. Run
   the player **with graphics**, not with `-batchmode` or `-nographics`: the driver's screenshots (below) need a
   rendered frame.
4. **Pass** when every item holds:
   - **the outcome is one of:** (a) exit code 0, with `season.result` starting `PASS`; or (b) exit code 3, with
     `season.result` starting `INCOMPLETE`, and **every** reason it names cleared under step 5. In both cases
     `player-probe.log` has no `FAIL `, `STALL` or `PROBE EXCEPTION` line. Keep the driver's raw `season.result`
     and log unchanged, and record the exit code; §4.5 says how the committed copies redact host paths without
     changing any recorded outcome. Record a clearing only in `truncation-review.md` and the evidence
     `README.md`, never by editing a result file or log;
   - 38 matchdays were resolved through Career Home's own button, and every matchday advanced the autosave's round
     count. An operation the client catches and shows as an error is not an exception, so the outcome is checked:
     a matchday that does not advance the autosave dumps the screen and ends the run `FAIL` at once;
   - the `ROLL` line passed: after `Start next season`, the autosave is one season on with 0 rounds played, Career
     Home shows that season with `Rounds 0/38`, and `Start next season` is no longer offered;
   - `SUMMARY` shows `standingsReadbacks=38` and `readbacksWithFailures=0`. Each readback read every row in its
     displayed top-to-bottom order, taken from the rows' laid-out coordinates (not the hierarchy, and never sorted
     by the printed Pos; rows that overlap on screen fail), checked that the rows are numbered
     from 1 to 20 without a gap, matched every row to the autosave's table, and held FR-SN-007
     on the screen's own values;
   - every cell and the standings heading were read while they rendered: the driver sweeps the table's own scroll view at each
     position of the page around it, and a cell counts only if it is active, opaque, of non-zero size and wholly
     inside every enclosing viewport at some position. The sweep restores the scroll position;
   - **Truncation:** `SUMMARY` reports `truncatedCells`, which counts data cells and headings. A nonzero count
     adds the reason `truncation: flagged=F captured=C skipped=S`. Unity's visible-character count is not yet proven
     on this screen, so it is not a `FAIL`, and the screen dumps cannot settle it, because they record raw label
     text. **The driver therefore captures each flagged cell or heading when it detects it:** it scrolls to the
     position where the item renders, writes `shot-<n>.png` to the probe directory (at most 12 per run), waits up to
     5 s for the file, logs `written=True` or `written=False`, and restores the scroll position. `captured` counts
     the files written; `skipped` counts items past the limit. Step 5 says how to settle it;
   - **Tie-break evidence:** the `TIEBREAK-EVIDENCE` line. `complete` means the screen showed at least one tie
     settled by each key. `incomplete: ...` names the keys this randomly seeded season never needed, and adds the
     reason `tie-break evidence: ...`. A season with no displayed points tie at all is also incomplete. Step 5 says
     how to settle it;
   - `fieldedWhileSuspended=0`. Record bans issued, clubs reached and ban-matches served, as on December 10;
   - the `minutes=` figure is the new measured season time.
5. **Settling an `INCOMPLETE` result.** Every other pass condition in step 4 must already hold. The result line can
   name more than one reason. **Each reason is cleared on its own terms, and checklist item 2 closes for this head
   only when every reason named in the result line has been cleared.** Clearing one reason never clears another,
   and no reason waives a pass condition. Record each reason's disposition (cleared and how, or open) in the
   evidence `README.md`:
   - **`truncation:` (accepted after review).** This is the only route by which a truncation flag can be accepted
     without a repeat run. It needs all of: `captured` equal to `flagged`; `skipped=0`; and a file
     `truncation-review.md` in the evidence. That file has one row per screenshot: the file name, the flagged item
     (from its `SCREENSHOT` and `TRUNCATED` lines), the verdict `whole` or `cut off`, the reviewer and the date. If
     every verdict is `whole`, record visible standings for this run as **accepted after review**, citing that
     file. If any verdict is `cut off`, `captured` is less than `flagged`, or `skipped` is not 0, visible standings
     acceptance stays pending: fix the cause and repeat the `season` run.
   - **`tie-break evidence:`.** The run cannot settle this, because the season's seed decides which ties occur.
     Record visible tie-break evidence as incomplete for the named keys. The fixed-seed CI lock
     (`CareerStandingsOrderTests`) covers all three keys below the UI. Checklist item 2's visible tie-break part
     stays open for those keys until the owner either accepts the CI lock for them, recorded in the roadmap, or a
     repeat run shows them.
   For example, `INCOMPLETE: tie-break evidence: no displayed tie settled by ClubId; truncation: flagged=1
   captured=0 skipped=0` leaves item 2 open twice over. The truncation needs a repeat run (nothing was captured), and
   the ClubId gap needs the owner's decision or a repeat run. A repeat run is judged afresh on all of steps 4 and 5.

### 4.4 Quit and resume

The New Career seed comes from the client's entropy (`ClientShellBehaviour.CreateCareerSeed`), so a separate
uninterrupted player run cannot rebuild the same career. Process 1 therefore plays straight through and also writes
the mid-season save; process 2 is a fresh player process that loads that save.

1. Empty `<persistentDataPath>/careers` again.
2. Run `SystemXI.exe -careerProbe resume-a -probeDir <log-dir>/resume-a-1 -resumeAt 5 -resumeTo 8`. It saves to manual
   slot 1 after matchday 5, plays on to matchday 8 in the same process, saves to manual slot 2, copies both saves
   into its probe directory and quits. It fails if manual slot 3 holds a save. Pass: exit code 0 and
   `resume-a.result` starts with `PASS`.
3. **Snapshot `careers` after `resume-a` passes.** Copy the whole folder to `<log-dir>/careers-after-resume-a-1`
   and record each file's SHA-256 in `careers-after-resume-a-1.sha256`. This snapshot holds manual slots 1 and 2, an
   empty slot 3 and the autosave, exactly as process 2 must find them. Do not edit it.
4. **Do not touch `careers`.** Run `SystemXI.exe -careerProbe resume-b -probeDir <log-dir>/resume-b-1
   -baselineDir <log-dir>/resume-a-1 -resumeAt 5 -resumeTo 8`. It refuses to start unless the baseline run passed and
   manual slot 3 is empty. It loads manual slot 1 through Load career, plays matchdays 6–8, saves to **manual slot
   3**, and compares those bytes. Process 1's save stays in slot 2, so a write that fails cannot be mistaken for
   the resumed result. Save bytes do not depend on the slot: the slot and its sequence number are in the sidecar.
5. **Pass:** exit code 0 and `resume-b.result` starts with `PASS`. Its `RESUME` line shows `identical=True` (process
   2's save is byte-identical to process 1's uninterrupted save) and `negativeControlDiffers=True` (it differs from
   the mid-season save, so the comparison can fail). Each `ROUNDS` line shows the expected round count.
6. **Retries.** Every attempt gets a new probe directory, and every attempt's files are kept.
   - **`resume-b` retry** (`resume-b-2`, ...): a failed attempt may have written slot 3, and a retry refuses to start
     while slot 3 is occupied. First move that attempt's `careers` folder to `<log-dir>/careers-after-resume-b-<n>`
     (keep it, and hash it). Then restore `careers` from the snapshot of **the `resume-a` attempt named by
     `-baselineDir`**: `careers-after-resume-a-<k>` for `-baselineDir <log-dir>/resume-a-<k>`. Check the restored
     hashes against `careers-after-resume-a-<k>.sha256`, then rerun step 4 with a new probe directory and that same
     `-baselineDir`. A snapshot from another attempt holds a different career. `resume-b` refuses to start unless
     manual slots 1 and 2 match the `-baselineDir` copies byte for byte, so a wrong restore fails at once and is not
     reported as a resume mismatch.
   - **`resume-a` retry** (`resume-a-2`, ...): move the current `careers` aside the same way, start again from an
     empty `careers` at step 1, and take a new snapshot (`careers-after-resume-a-2`). A later `resume-b` uses that
     attempt's directory as `-baselineDir`.
7. Hash every save into `save-hashes.txt`, then finish §4.0's restore.

### 4.5 Evidence

1. Directory: `docs/tracking/evidence/host-pm2-accept-<sha8>-<yyyymmdd>/`, laid out like
   [`host-pm2-239fdead-20261210`](evidence/host-pm2-239fdead-20261210/README.md): `README.md` with a result table,
   `source-identity.txt`, compile and EditMode excerpts, `player-probe.log` for each mode, the driver as
   `career-acceptance-probe.cs.txt`, `save-hashes.txt` and `SHA256SUMS`, plus any `shot-<n>.png` and the
   `truncation-review.md` of §4.3 step 5. Record each player run's exit code in `source-identity.txt`.
   **Raw files and committed copies.** The driver writes real host paths into `player-probe.log` (for example the
   save directory and `-baselineDir`). The raw `player-probe.log` and `<mode>.result` of every run stay unchanged
   on the host, archived outside the repository with the rest of `<log-dir>`. Before redacting, record each raw
   file's SHA-256 in `raw-hashes.txt`, naming each file by its path relative to `<log-dir>` (no host path), and
   commit that file. The committed copies differ from the raw files only in host paths, which
   are replaced with `<worktree>`, `<log-dir>`, `<player-dir>`, `<persistentDataPath>` and `<baseline-dir>`.
   Every outcome stays as recorded: result lines, `FAIL`/`STALL`/`PROBE EXCEPTION` lines, counts, save hashes,
   timestamps and the order of lines. Check this by diffing each raw file against its copy: only path text may
   differ. The diff's removed lines contain the original host paths, so **`redaction.diff.txt` is host-only:**
   save it in `<log-dir>` beside the raw files, outside the repository, and never commit it. The committed
   `README.md` records only that the path-only comparison passed: which files were compared, that every differing
   line differed only in path text, and the number of such lines per file. `SHA256SUMS` covers the committed
   copies.
2. Register the directory in `tools/dotnet-ci/check_evidence_manifests.py`, and update the expected count in
   `tools/tests/test_evidence_manifests.py`.
3. Update the roadmap's PM-2 checklist: items 2 and 3 move to done for that head only if every pass condition holds
   (§4.2, §4.3 step 4, §4.4 step 5). For the `season` run, step 4's outcome must be (a) `PASS` or (b) an
   `INCOMPLETE` whose every reason is cleared. The evidence `README.md` states which, quotes the driver's original
   result line (it carries no host path), and gives each reason's disposition. A failure is recorded as measured, with its log line; it is
   not retried silently.

## 5. If something fails

- **Compile or EditMode failure:** stop. File it against the acceptance head. Do not run the player.
- **Driver fault** (`PROBE EXCEPTION`, a button not found, a `STALL` caused by the driver): a driver fault is not
  a product result. Fix the driver, bump its version, rerun `check-driver.sh`, and rerun the mode in a new probe
  directory. Record both attempts. A `STALL` on a `Working...` that never clears is a product hang until shown
  otherwise.
- **Product failure** (a standings mismatch, an order violation, a suspended player fielded, a resume byte
  difference): keep every file and stop. This blocks PM-2 acceptance at that head and needs an open issue.

## Version History

| Version | Date | Change |
| --- | --- | --- |
| 0.19 | December 31, 2026 | Driver v2.11 reads the league table in the client's own column arrangement, whatever the player has saved, and puts the player's arrangement back. Pass conditions unchanged. |
| 0.20 | January 1, 2027 | Driver v2.12 puts the player's column arrangement back on every quit, also when a run is refused. Pass conditions unchanged. |
| 0.17 | December 31, 2026 | Driver v2.9 loads manual slot 1 with the Load button on its card. Pass conditions unchanged. |
| 0.18 | December 31, 2026 | Driver v2.10 reads the season by its years ("2026/27"). After the roll Career Home must name a later season; the saved season number must still rise by exactly one. |
| 0.16 | December 30, 2026 | Driver v2.8 follows the owner's review of Career Home: the matchday button has a number, the standings state no row range, the managed club has no "(you)" and rows have a form cell. Instead of the heading, the row numbers must run from 1 to 20. |
| 0.15 | December 27, 2026 | Driver v2.7 follows the mockup career layout: club list, saves in the Menu popup, and a standings card that scrolls inside the page. The December 22 receipt covers the older layout. Pass conditions unchanged. |
| 0.14 | December 22, 2026 | Run at `f87c1915`, all modes `PASS`: status, scope table and measured times. §4.3 step 1 adds the `screencapture` module, which the first player build showed was missing. Pass conditions and driver v2.6 unchanged. |
| 0.13 | December 21, 2026 | Item 1 merged (PR #595, `ed642d33`); the scope table and status say so. Status records `HARNESS OK` from `check-driver.sh` at `ed642d33`; Unity has still not compiled the driver. |
| 0.12 | December 21, 2026 | Codex review of `04abf4a5`: item 1 points to the Squad and Availability host receipt; items 2 and 3 still run after the screens merge. |
| 0.11 | December 16, 2026 | Codex review of `b8f5470` (PR #584, P3): `redaction.diff.txt` holds the original host paths, so it is host-only, saved in `<log-dir>` beside the raw files and never committed. The committed README records only that the path-only comparison passed, per file, with the count of differing lines. `raw-hashes.txt` names files relative to `<log-dir>` and is committed. |
| 0.10 | December 16, 2026 | Codex review of `6ecbe10` (PR #584, P3): step 4's "unchanged" and §4.5's path redaction no longer conflict. The raw log and result files stay unchanged on the host, archived outside the repository with their SHA-256 in `raw-hashes.txt`. The committed copies replace only host paths, every recorded outcome is preserved, and `redaction.diff.txt` shows the difference. |
| 0.9 | December 16, 2026 | Codex review of `45596b7` (PR #584): one closure rule everywhere. A `season` run closes with `PASS` (exit 0) or with an `INCOMPLETE` (exit 3) whose every reason step 5 has cleared, in the Inputs exit-code note, §4.3 step 4 and §4.5. The driver's original result file, exit code and log are kept unchanged, and the README quotes the original result line. |
| 0.8 | December 16, 2026 | Codex review of `0f0c256` (PR #584): step 5 requires every reason in the result line to be cleared on its own before checklist item 2 closes. The closing sentence that let a run with a tie-break reason count for the rest of step 4 is removed, with a worked example of two reasons. Harness: screenshot timing is asserted (driver v2.6 unchanged). |
| 0.7 | December 16, 2026 | Codex review of `8e6dead` (PR #584): driver v2.6 waits up to 5 s for each screenshot file and gives `INCOMPLETE` reasons a fixed form. New §4.3 step 5 settles each reason: truncation is *accepted after review* only with every flagged item captured, nothing skipped and a recorded review of each screenshot; the tie-break evidence gap stays open for the named keys until the owner accepts the CI lock or a repeat run shows them. This removes the conflict with the `PASS` and exit-code-0 rule. |
| 0.6 | December 16, 2026 | Codex review of `6ceb5f3` (PR #584): driver v2.5. A matchday that does not advance the autosave ends the run `FAIL`. Rows are ordered by their laid-out coordinates, and overlapping rows fail. Headings get the truncation check. Flagged items are captured with screenshots when detected, so the player must run with graphics; this replaces reopening the matchday, which the rest of the season overwrites. |
| 0.5 | December 14, 2026 | Codex review of `458d740` (PR #584): driver v2.4. The stall timer resets only on visible progress, so a paging button that does nothing times out. `INCOMPLETE` (exit code 3) for flagged truncation or incomplete tie-break evidence, with visible standings acceptance pending until a screenshot or a repeat run settles it. A `resume-b` retry restores the snapshot of the attempt named by `-baselineDir`, and the driver refuses mismatched slots. |
| 0.4 | December 14, 2026 | Codex review of `e45acfb` (PR #584): driver v2.3 reads each cell only while it renders in the scroll viewport; a `careers` snapshot after `resume-a`, restored for each `resume-b` retry with the failed attempt kept; `check-driver.sh` always rebuilds. |
| 0.3 | December 14, 2026 | Codex review of `5f0be99` (PR #584): driver v2.2 verifies every matchday and the season roll by their outcome, so an operation error the client catches cannot pass. |
| 0.2 | December 12, 2026 | Codex review of `4e736d8`: driver v2.1 and `check-driver.sh`; a new probe directory per run and exit codes; resume-b saves to the empty slot 3 with `-baselineDir`; displayed-order and heading checks; per-key tie-break evidence; the stall deadline; §4.0 save protection with a restore on success and failure. |
| 0.1 | December 12, 2026 | Created with driver v2.0 and the two host-free locks. Not yet run on the host. |
