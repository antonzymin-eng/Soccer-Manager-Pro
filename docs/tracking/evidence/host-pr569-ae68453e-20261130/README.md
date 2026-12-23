# Pinned-host Unity validation — PR #569 career save digest on load (`ae68453e`)

**Captured:** November 30, 2026, 14:44–14:57 UTC.\
**Created:** November 30, 2026.\
**Purpose:** Close the two pinned-host checks that
[`career-save-body-not-verified-on-load`](../../open-issues.md#career-save-body-not-verified-on-load) was waiting on:
a Unity 6000.4.9f1 compile and EditMode run of the `CareerSaveSlots` v1.10 fix, and a repeat of the flipped-byte
Continue check from [`host-cd3c7b99-20261119`](../host-cd3c7b99-20261119/README.md#finding-outside-this-change)
in a real player.\
**Host:** the owner's Windows 11 machine, Unity 6000.4.9f1 (f7258d6eebbe), Mono. This is the certified host.\
**Source:** `ae68453e` on `claude/career-save-digest-on-load`. Its `src` tree equals that of the code commit
`1245f081`, because `ae68453e` changes only documents. `source-identity.txt` gives the tree hashes, times and exit codes.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`.

## Result

| Check | Result |
| --- | --- |
| Compile at `ae68453e`, empty `Library` | `Tundra build success` (1,150 of 1,203 items), **0 `error CS`**, 75 `TacticalDirector.*` assemblies for 75 asmdefs, exit 0. The three known warnings appear, none in `client-app`. |
| EditMode, `TacticalDirector.ClientApp.Tests` | 307: 304 passed / **0 failed** / 0 inconclusive / 3 skipped (the existing opt-in diagnostics), 451 s, exit 0 |
| The two cases this PR adds | `CareerSaveSlotsTests.Load_RefusesASaveWhoseBytesNoLongerMatchItsSidecar` and `CareerSessionTests.Continue_WithASaveThatNoLongerMatchesItsSidecar_MarksItDamaged_AndThenPicksTheNextSlot` both **passed** |
| Win64 player build with the scratch driver | `Build Finished, Result: Success.`, 0 `error CS` |
| Flipped-byte Continue check in the player | **Passed.** Details below. |

## Flipped-byte check

The player started with no save directory. Pass 1 clicked New career, Select Thorncliff United, Start career and
Save to manual slot 1, then quit. That left two byte-identical saves: the autosave (sequence 1) and manual slot 1
(sequence 2), whose sidecars both recorded the same `saveDigest`. Outside the game, one byte of `manual-1.tdsave` was
flipped (offset 58,400 of 116,800, `0x00` → `0x01`). Its sidecar was not touched.

Pass 2 relaunched the player and clicked the real buttons:

| Step | What the player showed |
| --- | --- |
| Main Menu | Continue career enabled; manual slot 1 is the latest slot, so it is Continue's target. |
| First Continue | Stayed on Main Menu with the reason: "Could not load Manual1: Slot Manual1's save does not match the digest its sidecar records; the file has changed since it was written." |
| Load career picker | "Manual slot 1: Damaged or unreadable - cannot load" (button disabled); "Autosave: Ready \| Thorncliff United \| Season 1, day 0, round 0/38, position 20"; slots 2 and 3 Empty. |
| Back, second Continue | Career Home for Thorncliff United, "Last action: Career resumed", Season 1, day 0. Continue moved on to the autosave. |

After the pass, `manual-1.slot` had been set aside as `manual-1.slot.damaged` with unchanged bytes, so
`RestoreDamaged` can still find it. `manual-1.tdsave` was unchanged since the flip, and the autosave pair was untouched.
Neither player log contains an exception. At `cd3c7b99` the same kind of edit loaded through Continue without error;
this run did not rebuild the pre-fix code to reload this particular file.

## Method

`Unity.exe -batchmode -nographics -quit` compiled a new full detached worktree that had no `Library`. A second batch
process ran `-runTests -testPlatform EditMode -assemblyNames TacticalDirector.ClientApp.Tests`. This PR changes
only `src/client-app`, so this is the D-01a scope: a compile of the whole project plus EditMode for the changed
assembly. Then the scratch driver in `career-probe-driver.cs.txt` was copied into `Assets/CareerProbe/`, and a third
batch process built a Win64 player (`-buildWindows64Player`). The driver does nothing unless the player is started
with `-careerProbe`. It clicks UGUI buttons through `Button.onClick`, the same handlers a mouse click runs, and
dumps every active UI text after each step. The scene was not changed, because Career is already on at startup.

The Unity MCP tools did not load in this session, so the owner's open Editor was not used. Every step ran in batch
mode or in the built player. The save directory
`%USERPROFILE%\AppData\LocalLow\DefaultCompany\System XI\careers` did not exist before the run and was removed
afterwards. Host paths in the NUnit XML are replaced by `<worktree>` and `<log-dir>`; nothing else in it is altered.

| File | What it is |
| --- | --- |
| `source-identity.txt` | Commits, tree hashes, worktree layout and changes, and the times and exit codes of every run |
| `compile.txt` | Excerpt of the compile log: errors, build summary, assembly count, warnings |
| `editmode-results.xml.xz` | NUnit 3.5 XML for `TacticalDirector.ClientApp.Tests` |
| `editmode-summary.txt` | Command, counts, the two new cases, the career fixtures, and the three skips with reasons |
| `player-transcript.txt` | Both player passes: clicks and UI text dumps |
| `save-hashes.txt` | SHA-256 of the save directory before the flip, after it and after pass 2, plus both sidecars |
| `career-probe-driver.cs.txt` | The scratch driver compiled into the test player. It is not part of `src` and was not committed. |

## Version History

| Version | Date | Notes |
| --- | --- | --- |
| 1.0 | November 30, 2026 | Created: pinned-host compile, ClientApp EditMode and player flipped-byte check for PR #569 at `ae68453e`; all pass. |
