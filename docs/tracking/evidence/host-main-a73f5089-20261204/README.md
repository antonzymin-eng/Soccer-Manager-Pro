# Pinned-host Unity validation — full EditMode on main (`a73f5089`)

**Captured:** December 4, 2026, 21:29–22:19 UTC.\
**Created:** December 4, 2026.\
**Purpose:** Show that `main` itself, not only the PR branches that were evidenced one at a time, has zero
Unity EditMode failures once PRs #568 (`TickHeartbeatEvent` reserved byte) and #569 (career save digest on
load) are both merged. This is the once-per-host-cycle full run on `main` that
`path-to-playable-roadmap.md` §5.1 D-01a keeps outside the per-PR gate.\
**Host:** the owner's Windows 11 machine with Unity 6000.4.9f1 (f7258d6eebbe), Mono. This is the certified
determinism host.\
**Source:** main at commit `a73f5089969b7a8c39c9af260f6ca52a154f34ea` (the merge of PR #572), `src` tree
`d197b3f1d2ece0166e4847de94562774e26252a4`. PR #572 changed only documents and evidence, so the `src` tree is
the one main had after #568 and #569. `Assets/Scripts` is a directory junction to that worktree's own `src`.
`source-identity.txt` gives the tree hashes, the run order, times and exit codes.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`.

## Result

| Check | Result |
| --- | --- |
| Compile, empty `Library` | `Tundra build success` (23.93 s, 1,150 of 1,203 items), **0 `error CS`**, 179 `Csc` invocations, exit 0, only the three known warnings |
| EditMode, every assembly, no filter | 5,180 results: 4,930 passed / **0 failed** / 3 inconclusive / 247 skipped, 2,831.8 s, exit 2 (inconclusives only) |
| Source porcelain | `git status --short --untracked-files=no` 0 lines after both runs |

All 37 test assemblies report 0 failed (`editmode-summary.txt`). The three inconclusives are the existing ones,
with the same messages as in [`host-heartbeat-e8d007aa-20261124`](../host-heartbeat-e8d007aa-20261124/README.md):

- `EventBusWiringSmokeTests.Boot_PublishOnePerSpec_DrainTick_SerializeLedger_DigestStable`: golden digest not
  pinned yet, by design. The observed digest is still `de1e5d82…2faa6`.
- `MatchEngineTackleTests.ATackleFoulIsGivenAsASlideTackleAndNotJudgedTwice`: 24 connecting challenges against
  the `> 30` floor (won=5 loose=15 foul=4).
- `BodyMechanicsTests.BM007_PoorMechanicsHighPower_StumbleTriggered`: the test inputs cannot produce a score
  below the stumble threshold.

Against the November 24 heartbeat run (5,178 / 4,928 / 0 / 3 / 247), the only change is two more passing
cases in `TacticalDirector.ClientApp.Tests` (305 → 307, 302 → 304 passed). They are the two locks PR #569 added:
`CareerSaveSlotsTests.Load_RefusesASaveWhoseBytesNoLongerMatchItsSidecar` and
`CareerSessionTests.Continue_WithASaveThatNoLongerMatchesItsSidecar_MarksItDamaged_AndThenPicksTheNextSlot`.
Every other assembly has the same counts in both runs.

Unity exits with code 2 whenever a run has an inconclusive result, even with no failures; the log line is
"Test run completed. Exiting with code 2 (Failed). One or more tests failed." The XML records 0 failed.

## Method

`Unity.exe -batchmode -quit -nographics` compiled a new full detached worktree of `origin/main`, which had no
`Library`. One test process followed on the same worktree: `-runTests -testPlatform EditMode` with no
`-assemblyNames` and no `-testFilter`. No Editor was attached to the worktree (the owner's Editor stayed open
on the main checkout), Unity MCP was not used, diagnostic switches stayed at their defaults, and no project
asset, scene or setting changed. The worktree and its `Library` were removed afterwards.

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

## Version History

| Version | Date | Notes |
| --- | --- | --- |
| 1.0 | December 4, 2026 | Initial host evidence for main `a73f5089`: clean Unity compile; full EditMode 4,930 passed / 0 failed / 3 inconclusive / 247 skipped. |
