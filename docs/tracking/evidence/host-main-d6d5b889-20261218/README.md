# Pinned-host Unity validation — full EditMode on main (`d6d5b889`)

**Captured:** December 18, 2026, 17:30–18:21 UTC.\
**Created:** December 18, 2026. **Amended:** December 18, 2026 (v1.1), to attach the rerun at `e8d15d0f`.\
**Purpose:** The once-per-host-cycle full EditMode run on `main` that `path-to-playable-roadmap.md` §5.1 D-01a keeps
outside the per-PR gate. The previous one was [`host-main-a73f5089-20261204`](../host-main-a73f5089-20261204/README.md).
Since then PRs #574 and #577 (#441), #579 (shot/keeper review pilot), #580 (P1c), #583 (collision trace seam, P-3 instrument),
#584 (PM-2 acceptance prep) and #586 (ERR-008-030 with its certified-Unity goal-rate exception) have merged. Their host
evidence was graded per PR. #584's two `ClientApp.Tests` locks (`CareerEngineResumeTests`,
`CareerStandingsOrderTests`) had compiled under Unity in the PR #586 host build but had not run there.\
**Host:** the owner's Windows 11 machine with Unity 6000.4.9f1 (f7258d6eebbe), Mono. This is the certified
determinism host.\
**Source:** main at commit `d6d5b889d0febad38e1ec38e70c239740845160e` (the merge of PR #586), `src` tree
`10df2d15281ab31eca3430063bcbb83564e70f51`. `Assets/Scripts` is a directory junction to that worktree's own `src`.
`source-identity.txt` gives the tree hashes, the worktree layout, the run order, times and exit codes.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`.

## Result: one failure, a Unity test timeout; fixed and rerun at `e8d15d0f`

The full run below is the record for `main` at `d6d5b889` and is kept unchanged. The [rerun](#rerun-at-e8d15d0f) at the
PR head that adds the missing timeout passes, so the failure does not survive the fix.

| Check | Result |
| --- | --- |
| Compile, empty `Library` | `Tundra build success` (30.55 s, 1,150 of 1,203 items), **0 `error CS`**, 179 `Csc` invocations, 75 `TacticalDirector.*` assemblies, exit 0, only the three known warnings (`compile.txt`) |
| EditMode, every assembly, no filter | 5,240 results: 4,982 passed / **1 failed** / 3 inconclusive / 254 skipped, 2,936.96 s, exit 2 |
| Source porcelain | `git status --short --untracked-files=no` 0 lines after both runs |

36 of the 37 test assemblies report 0 failed (`editmode-summary.txt`).

### The failure

`ClientApp.Tests.CareerEngineResumeTests.sim_ResumedEngineCareer_ContinuesExactlyAsTheUninterruptedOne` (PR #584)
fails with *"Timeout value of 180000 ms was exceeded. If this is intended, increase the timeout value using a
TimeoutAttribute."* The XML records a duration of 298.8 s. (It records 0 asserts for every case in this run, all 4,982 passes
included, so that count says nothing here.) The test plays engine-managed career
rounds, saves, resumes and compares state, snapshot and save bytes. It has no `[Timeout]`, so Unity's default
180-second per-test limit applies. The runbook records about 70 s on Linux and 3 min 24 s in Codex's environment.

This is a harness limit, not a determinism result. Unity timed out before reporting a comparison result, so the run
shows neither that a resumed engine career matches the uninterrupted one under Unity Mono nor that it diverges. The
Editor log narrows how far it got: its stack traces show engine output from all three rounds the test plays
(`PlayRound` at line 36 for round 1 of the uninterrupted career, 1,027 logged messages; line 45 for its round 2, 941;
line 58 for the resumed round, 941). The log does not show whether the state, snapshot and save-byte comparisons after
line 58 ran. The same limit was met on
October 9, 2026 by the real-engine SeasonSave tests, which carry `[Timeout(7200000)]` for it
(`SeasonLoopDisciplineTests`, `SeasonLoopScenarioTests`). The test's other half, `CareerStandingsOrderTests`, passes.

### The inconclusives

The three are the existing ones from the December 4 run, with the same messages:

- `EventBusWiringSmokeTests.Boot_PublishOnePerSpec_DrainTick_SerializeLedger_DigestStable`: golden digest not
  pinned yet, by design. The observed digest is still `de1e5d82…2faa6`.
- `MatchEngineTackleTests.ATackleFoulIsGivenAsASlideTackleAndNotJudgedTwice`: 24 connecting challenges against
  the `> 30` floor (won=5 loose=15 foul=4), unchanged. Its `missed` count moved from 77 to 87.
- `BodyMechanicsTests.BM007_PoorMechanicsHighPower_StumbleTriggered`: the test inputs cannot produce a score
  below the stumble threshold.

Unity exits with code 2 whenever a run has a failed or inconclusive result; the log line is "Test run completed.
Exiting with code 2 (Failed). One or more tests failed."

### Other checks this run settles

- **#584's standings lock on Unity.** `CareerStandingsOrderTests.RenderedStandings_FollowTheTieBreakOrder_OnEveryPageAfterEveryRound`
  passes (0.75 s). `PilotPm2ResumeProbeTests.Pm2ResumeProbe_Run` is skipped, as an env-gated probe.
- **The ERR-008-030 exception on merged `main`.** `MatchEngineShotOutcomeTests.sim_match_engine_shot_outcomes` passes
  (74.4 s) and prints `meanGoalsPerWindow=2.75 totalGoals=11 ceiling=2.40 perSeedHomeAway=4-0,1-1,1-1,2-1
  certifiedUnity=true … exception=applied(ERR-008-030, owner-approved)`. That is the same total as the PR #586 host
  runs, now on the merged tree.

### Against the December 4 run

December 4 gave 5,180 / 4,930 / 0 / 3 / 247. No case present in both runs changed result. Five assemblies changed
counts; every other assembly is identical:

| Assembly | December 4 | December 18 | From |
| --- | --- | --- | --- |
| `ClientApp.Tests` | 307: 304 passed / 3 skipped | 310: 305 passed / **1 failed** / 4 skipped | #584 (two locks), #579 (PM-2 resume probe, skipped by default) |
| `CollisionSystem.Tests` | 49: 40 / 9 skipped | 53: 44 / 9 skipped | #583 (`CollisionTraceSeamTests`) |
| `HeadingMechanics.Tests` | 90: 75 / 15 skipped | 96: 81 / 15 skipped | #574, #577 (`HeadingAimCompositionTests` cases) |
| `MatchEngine.Tests` | 1,153: 1,115 / 1 inconclusive / 37 skipped | 1,195: 1,151 / 1 inconclusive / 43 skipped | #574, #577, #579, #583, #586; the two `HeaderTrigger_BallLeavesHeadRange_NewEpisodeCommitsAgain` cases are gone, replaced in #577 |
| `PerceptionSystem.Tests` | 69: 54 / 15 skipped | 74: 59 / 15 skipped | #580 (`PerceptionGeometryCacheTests`) |

<a id="rerun-at-e8d15d0f"></a>

## Rerun at `e8d15d0f`: the timeout fix passes

**Source:** `e8d15d0f8c65af8641c7b02d01a0f4e2d37cdf61`, `src` tree `d5a5b8c485f70d3d116c83bd2c242ac4e582ea91`. Its only
`src`, `Packages`, `ProjectSettings` or `Assets` change against `d6d5b889` is `CareerEngineResumeTests.cs` v1.2, which adds
`[Timeout(7200000)]` (the value the real-engine SeasonSave tests carry). Later commits on the PR change only
documents and evidence, so this is the PR head's source tree. `rerun-e8d15d0f-source-identity.txt` has the details.

**Captured:** December 18, 2026, 18:46–19:03 UTC, on the same host and the same sparse worktree, moved to `e8d15d0f`
with its `Library` deleted first. Graded per roadmap §5.1 D-01a: a compile, then EditMode for the changed assembly.

| Check | Result |
| --- | --- |
| Compile, empty `Library` | `Tundra build success` (33.26 s, 1,150 of 1,203 items), **0 `error CS`**, 179 `Csc` invocations, 75 `TacticalDirector.*` assemblies, exit 0, the same three warnings |
| EditMode, `TacticalDirector.ClientApp.Tests` (whole assembly) | 310: 306 passed / **0 failed** / 0 inconclusive / 4 skipped, 928.80 s, exit 0 |
| Source porcelain | 0 lines after both runs |

- `CareerEngineResumeTests.sim_ResumedEngineCareer_ContinuesExactlyAsTheUninterruptedOne` **passes in 396.7 s**. Under
  Unity Mono, a `ManagedThroughEngine` career saved after round 1 and resumed in the same process matches the
  uninterrupted career by season state, snapshot, round-2 result and byte-identical save. This is in-process parity
  only. PM-2 checklist item 3, the two-process quit-and-resume through the Unity player, is still open.
- The 310 `ClientApp.Tests` cases are the same as in the full run above. The resume test is the only one whose result
  changed (Failed → Passed). The four skips are the env-gated diagnostics (`PilotPm2ResumeProbeTests`,
  `S0MovementDiagnosticTests`, two `S0SimThroughputDiagnosticTests`).
- The full 37-assembly suite was not rerun. The change touches one test attribute in one assembly, and the next
  scheduled full run on `main` will cover it.

## Method

`Unity.exe -batchmode -quit -nographics` compiled a new detached worktree of `origin/main` with no `Library`. The
worktree was sparse: everything except `docs/tracking/evidence/`, with Git LFS objects pulled for `src/**` and
`Assets/**`. One test process followed on the same worktree: `-runTests -testPlatform EditMode` with no
`-assemblyNames` and no `-testFilter`. No Editor was attached to the worktree (the owner's Editor stayed open on the
main checkout), Unity MCP was not used, no `TD_*` environment switch was set (diagnostics at their defaults), and no
project asset, scene or setting changed.

The Editor logs are kept with licensing, machine-identifier and player-connection/LAN-address lines removed and
local paths replaced by `<home>` / `<worktree>` / `<log-dir>`. The NUnit XML has the same path replacement,
written as `&lt;worktree&gt;` so that it stays well-formed; nothing else in it is altered.

| File | What it is |
| --- | --- |
| `source-identity.txt` | Commit, parent and tree hashes; worktree layout; run order, times and exit codes |
| `compile.txt` | Excerpt of the compile log |
| `compile-editor-log.txt.xz` | The full redacted compile Editor log |
| `editmode-results.xml.xz` | NUnit 3.5 XML for the full EditMode run |
| `editmode-editor-log.txt.xz` | The full redacted Editor log of that run |
| `editmode-summary.txt` | Per-assembly counts and every non-passed case with its message |
| `rerun-e8d15d0f-source-identity.txt` | The rerun's commit and tree hashes, worktree, run order, times and exit codes |
| `rerun-e8d15d0f-compile-editor-log.txt.xz` | The full redacted compile Editor log of the rerun |
| `rerun-e8d15d0f-editmode-results.xml.xz` | NUnit 3.5 XML for the rerun's `ClientApp.Tests` EditMode |
| `rerun-e8d15d0f-editmode-editor-log.txt.xz` | The full redacted Editor log of that run |

## Version History

| Version | Date | Notes |
| --- | --- | --- |
| 1.0 | December 18, 2026 | Initial host evidence for main `d6d5b889`: clean Unity compile; full EditMode 4,982 passed / 1 failed / 3 inconclusive / 254 skipped. The failure is `CareerEngineResumeTests` exceeding Unity's 180 s default timeout before reporting a comparison result. |
| 1.1 | December 18, 2026 | Rerun at `e8d15d0f` (`[Timeout(7200000)]`): clean compile; `ClientApp.Tests` 306 passed / 0 failed / 4 skipped; the resume test passes in 396.7 s. The full run's record is unchanged. |
