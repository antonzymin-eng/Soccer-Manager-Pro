# Pinned-host Unity validation — PR #577 head `35f4cc93` (#441 `ERR-010-007`)

**Captured:** December 8, 2026, 00:42–01:45 UTC (December 7, 16:42–17:45 local).\
**Follow-up captured:** December 8, 2026, 16:33–16:40 UTC (the revised full-match regression).\
**Second follow-up captured:** December 8, 2026, 22:11–22:54 UTC (PR head `657de028`).\
**Created:** December 7, 2026.\
**Purpose:** The D-01a host evidence for PR #577 (Stage 0 header takeoff outside the proximity range,
`ERR-010-007`): Unity 6000.4.9f1 compile, EditMode for the two changed assemblies (whole MatchEngine, since
the PR changes simulation behaviour), the FR-PO-052 capstone capture against a same-session base control, and a
six-seed probe of the one failure.\
**Host:** the owner's Windows 11 machine (i5-9300H), Unity 6000.4.9f1 (f7258d6eebbe), Mono, batch mode. This is
the certified host. The owner's open Editor was not used.\
**Source:** head `35f4cc93be13d2a2926de125cea0b260841b2fca` (`src` tree `cce0b05f`) and base
`79d439a6c016c05834d4020b19b55e4aed403928` (`src` tree `bb70ed5e`). `source-identity.txt` gives every tree hash.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`.

## Result

| Check | Result |
| --- | --- |
| Compile, head and base, empty `Library` | **0 `error CS`**, 179 `Csc` invocations and 75 TacticalDirector assemblies each, only the six known warnings (`compile.txt`) |
| EditMode, HeadingMechanics + whole MatchEngine, unfiltered | 1,256 results: 1,220 passed / **1 failed** / 34 skipped / 1 existing inconclusive, 2,037 s, exit 2 |
| `TacticalDirector.HeadingMechanics.Tests` | 96: 81 passed / 0 failed / 15 skipped |
| `TacticalDirector.MatchEngine.Tests` | 1,160: 1,139 passed / **1 failed** / 19 skipped / 1 inconclusive |
| PR fixtures | `MatchEngineGkHeadingTests` 44/45 (the failure below), `HeadingAimCompositionTests` 10/10, `GkHeadingIntentSourceTests` 25/25, `MatchEngineGkHeadingScenarioTests` 1/1 |
| Snapshot fixtures | `MatchEngineSnapshotSchemaTests` 30/30, `MatchEngineSnapshotRestoreTests` 20/20, `MatchEngineSnapshotDigestReferenceTests` 1/1 |
| FR-PO-052 capstone, six rounds per arm | head p50 **0.2163** / p99 **0.7056** ms against base 0.2160 / 0.7029 ms: **+0.2% / +0.4%**, inside the +5% FR-PO-031 band; all 12 runs passed |
| Source porcelain | `git status --short` 0 lines before and after the EditMode run, and after the probe was removed |

**This run does not clear PR #577 for merge.** Its own full-match regression fails on the governing host.
The December 8 follow-up below revises that regression and passes it on both runtimes. PR head `657de028`
then replaced it with the staged contact gate, which passes on this host (second follow-up).

### The failure

`MatchEngineGkHeadingTests.sim_match_engine_header_trigger_reaches_contact_in_full_match` plays seed
`0x0F1E2D3C4B5A6978` to full time and requires at least one header that was committed outside
`HeaderTriggerRangeM` to be prepared and executed. Under Unity Mono it reaches full time with **0 prepared and 0
executed** such headers. On the Linux .NET shim the same seed produced one, at frame 23014
([`local-six-seed.txt`](../header441-err010007-20261207/local-six-seed.txt)).

The six-seed probe (`probe441-*`) ran the test's counting rule over all six frozen #441 seeds on this head:

| Seed | Linux .NET (PR receipt) | Unity Mono (this run) |
| --- | --- | --- |
| `0x0F1E2D3C4B5A6978` | 1 executed, committed outside range | **0** (27 commits, none outside range) |
| `0x00000000D1A6D05E` | 0 | 1 executed, committed inside range |
| `0x0000000000000001` | 0 | 1 executed, committed outside range (frame 268772) |
| `0x00000000ABCDEF12` | 0 | 0 |
| `0x0000000099887766` | 1 executed, committed outside range (frame 13115) | 1 executed, committed outside range (frame 272537) |
| `0x000000005A5A5A5A` | 1 executed | 0 |
| **Total** | **3** | **3** |

The mechanism works under Mono: two of the six matches execute a header that was committed outside the old
proximity range, the case the PR adds (the PR records that its regression fails at the base). The failure is the test's choice of evidence. It asserts a
one-per-match event on a single seed, and Unity Mono and the .NET shim already play different matches from the
same seed (an October 2026 host comparison found them first differing at tick 5, by 1 ulp in agent movement). Seed `0x0000000099887766` produces an
outside-range header on both runtimes in this pair of runs; this run does not establish that it will stay so
under later engine changes.

### Existing non-passes

The inconclusive case is the existing `ATackleFoulIsGivenAsASlideTackleAndNotJudgedTwice` (`connected > 30`
unmet, 22 here). The 19 MatchEngine skips are the env-gated diagnostic instruments plus
`MatchEngineMarkingTests`' existing deferral, and the 15 HeadingMechanics skips are
`HeadingMechanicsIntegrationTests` (`editmode-summary.txt` lists them by fixture).

## Follow-up: the regression across the six frozen seeds (December 8)

The PR branch revises `sim_match_engine_header_trigger_reaches_contact_in_full_match`. It plays the six frozen
seeds in their frozen order, each from kickoff to full time, and stops after the first match that prepares and
executes a header committed outside `HeaderTriggerRangeM`. The counting rule is unchanged, and the assertions apply
to the totals. Only the test file changed, so the PR's production code and this receipt's compile, EditMode and
FR-PO-052 results still apply.

| Run | Result | Seeds played |
| --- | --- | --- |
| Unity 6000.4.9f1, `MatchEngineGkHeadingTests`, head plus the revised file | 45/45 passed, 344 s, 0 `error CS` | `0x0F1E2D3C4B5A6978` 0/0, `0x00000000D1A6D05E` 0/0, `0x0000000000000001` 1 prepared / 1 executed |
| Linux shim, `run-gate.sh --fast`, same fixture | 45/45 passed, gate PASSED | — |
| Linux shim, the one test with detailed output | passed, 1 min 57 s | `0x0F1E2D3C4B5A6978` 1 prepared / 1 executed |

The Unity counts match the six-seed probe above. The revised test was run in the same head worktree with the file
copied in, then the worktree was restored (`git status --short` 0 lines). Only the heading fixture was rerun under
Unity, not the whole `MatchEngine.Tests` assembly: no other file changed. The test still needs one such header in
the six frozen matches on each runtime, and engine changes can move it.

## Second follow-up: PR head `657de028` (December 8)

`657de028` removes the full-match regression. The mirrored staged case
`HeaderForecast_PicksReachableReceiverOverNearerPlayer_AndExecutesAfterRestore` becomes the contact gate, and
the opt-in `header-reachability` census reports the outside-proximity rows. Against `35f4cc93`, only
`MatchEngineGkHeadingTests.cs` and `HeaderReachabilityDiagnosticTests.cs` change in the Unity trees, both in
`TacticalDirector.MatchEngine.Tests`. The head worktree was checked out at `657de028` (`src` tree `af9e67e9`)
and Unity recompiled it.

| Run | Result |
| --- | --- |
| EditMode, whole `TacticalDirector.MatchEngine.Tests`, no diagnostic variables | 1,159: 1,139 passed / **0 failed** / 19 skipped / 1 existing inconclusive, 1,903 s, 0 `error CS`, exit 2 |
| Staged gate, home and away | both passed |
| Opt-in census, `TD_HEADER441_DIAGNOSTIC=1` | passed, 585 s, all six matches to full time, `replicaMismatchFrames=0` |

The inconclusive case is the same tackle-share test as above (22 connecting challenges, `> 30` unmet). The census
under Unity Mono, per seed (outside-proximity commits / prepared / executed; all headers executed):

| Seed | All headers executed | Outside proximity |
| --- | --- | --- |
| `0x0F1E2D3C4B5A6978` | 0 | 0 / 0 / 0 |
| `0x00000000D1A6D05E` | 1 | 0 / 0 / 0 |
| `0x0000000000000001` | 1 | 2 / 1 / 1 |
| `0x00000000ABCDEF12` | 0 | 0 / 0 / 0 |
| `0x0000000099887766` | 1 | 2 / 1 / 1 |
| `0x000000005A5A5A5A` | 0 | 0 / 0 / 0 |
| **Aggregate** | **3** (162 commits) | **4 / 2 / 2** |

These agree with the six-seed probe above. The Linux shim census recorded in the PR reports 4 / 3 / 3. The
worktree's `git status --short` was 0 lines after the EditMode run.

## FR-PO-052

Head and base ran in one session as sparse empty-`Library` worktrees, alternating which arm ran first each
round, at `TD_PERF_RUN_COUNT=100` (`measure.sh.txt`, `perf-summary.txt`, `results/`). Head against base is
+0.2% at p50 and +0.4% at p99, so the PR adds no measurable per-tick cost. Both arms read about 7% (p50) and
15% (p99) below the December 4 certified numbers, whose `src` equals this base; the session-to-session spread
recorded in `open-issues.md#fr-po-031-band-inside-host-noise` covers that, so the certified baseline is not
changed.

A first set of 12 runs is discarded (`setA-runs-invalid.txt`): the worktrees were checked out with Git LFS
smudging off, so `src/deterministic-sim/native/td_mxcsr.dll` was a pointer file, every run logged
`Failed to load ... td_mxcsr.dll` and the harness test failed on that error. The LFS objects were then pulled
and all 12 runs above were repeated. The EditMode run and the probe used the pulled DLL.

## Method and its limits

- The head worktree's first import exited 1 before compiling on a transient `Library/PackageCache` rename lock
  (EPERM); the relaunch imported and compiled cleanly.
- The host was not idle: the owner's Editor stayed open on the main checkout. `runs.txt` records the CPU load
  sampled after each perf run.
- The probe was an untracked test file (`probe441-Probe441Tests.cs.txt`) added to the head worktree after the
  EditMode run, run once and deleted with its `.meta`. It counts the same `Commit`/`Prepared`/`Executed`
  reachability samples as the failing test, using `Executed` samples instead of `HeaderExecutedEvent`.
- No base-arm EditMode control was run: the failing test does not exist at the base, and the PR's own Linux receipt
  records it failing there.

## Files

| File | What it is |
| --- | --- |
| `source-identity.txt` | Commits, trees, worktree layout, porcelain counts, host |
| `compile.txt` | Import and compile per arm |
| `runs.txt` | One line per import, perf run, EditMode run and probe, as the scripts wrote them |
| `perf-summary.txt` | Per-run table, per-arm medians and the comparisons above |
| `results/perf-<arm>-r<n>.xml` | NUnit 3.5 results for each valid perf run; the p50/p99 line is in `<output>`; host paths redacted |
| `setA-runs-invalid.txt` | The discarded first capture set and why |
| `editmode-results.xml.xz` | NUnit 3.5 results of the two-assembly EditMode run; host paths redacted |
| `editmode-summary.txt` | Assembly totals, non-passing cases, skips by fixture, PR and snapshot fixtures |
| `probe441-Probe441Tests.cs.txt`, `probe441-results.xml.xz`, `probe441-lines.txt` | The six-seed probe source, its NUnit result and its per-seed counts |
| `import.sh.txt`, `measure.sh.txt` | The scratch scripts that ran the imports and the perf session |
| `fix-gkheading-summary.txt` | December 8 follow-up: Unity and Linux results and per-seed counts for the revised regression |
| `fix-gkheading-results.xml.xz` | NUnit 3.5 results of the Unity `MatchEngineGkHeadingTests` run; host paths redacted |
| `linux-fullmatch-detailed.txt.xz` | Linux detailed console output of the revised test; host paths redacted |
| `fix-unity.sh.txt` | The scratch script that ran the Unity follow-up |
| `h657-summary.txt` | Second follow-up: totals, non-passing cases, the staged gate and the census rows at `657de028` |
| `h657-editmode-results.xml.xz`, `h657-census-results.xml.xz` | NUnit 3.5 results of the two `657de028` runs; host paths redacted |
| `h657.sh.txt` | The scratch script that ran them |

## Version History

| Version | Date | Notes |
| --- | --- | --- |
| 1.0 | December 7, 2026 | Created: PR #577 pinned-host compile, EditMode, FR-PO-052 capture and six-seed probe at `35f4cc93`. |
| 1.1 | December 8, 2026 | Follow-up: the revised six-seed full-match regression passes under Unity and on the Linux shim. |
| 1.2 | December 8, 2026 | Second follow-up: PR head `657de028`, whole MatchEngine EditMode (0 failed) and the opt-in census under Unity. |
