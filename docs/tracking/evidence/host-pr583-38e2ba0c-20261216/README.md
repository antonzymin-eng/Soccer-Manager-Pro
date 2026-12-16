# Pinned-host Unity validation — PR #583 head `38e2ba0c`

**Captured:** December 16, 2026, 14:52–15:29 UTC.\
**Created:** December 16, 2026.\
**Purpose:** The D-01a host evidence PR #583 owed before merge: a Unity 6000.4.9f1 compile, and EditMode for the two assemblies the branch changes, at the branch head.\
**Host:** the owner's Windows 11 machine, Unity 6000.4.9f1 (f7258d6eebbe), Mono, batch mode. This is the certified host. The owner's open Editor was not used.\
**Source:** `38e2ba0c66dcfd3060e7c96e8bf219a722905e27` (`src` tree `e4dc1df6`), which contains `main` at `28ae0835`. `source-identity.txt` gives every tree hash, the worktree layout, and run times and exit codes.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by `tools/dotnet-ci/check_evidence_manifests.py`.

## Result

| Check | Result |
| --- | --- |
| Compile, empty `Library` | `Tundra build success`, **0 `error CS`**, 75 `TacticalDirector.*` assemblies, only the six known warnings (`compile.txt`) |
| EditMode, `TacticalDirector.CollisionSystem.Tests` (whole assembly) | 53: 44 passed / **0 failed** / 9 skipped (existing integration stubs). All four `CollisionTraceSeamTests` pass, including the exact-ceiling case added at this head |
| EditMode, `TacticalDirector.MatchEngine.Tests` (whole assembly) | 1,182: 1,156 passed / **0 failed** / 1 existing inconclusive / 25 skipped (opt-in diagnostics). The eight `MatchEngineCollisionTraceTests` cases that run by default pass |

The inconclusive case is `ATackleFoulIsGivenAsASlideTackleAndNotJudgedTwice`: 22 connecting challenges against its
`> 30` floor, the same value as the December 10 host run. Unity exits 2 because of it; `failed` is 0.

Against the previous whole-assembly host run (`../host-p1c-20261210/`, head `f0aa983f`), no `MatchEngine.Tests` case
changed result or disappeared. The branch adds 11 cases: 8 pass and 3 are opt-in skips (`editmode-summary.txt`).

## What this run does not show

- **Full-match digest neutrality on Unity.** The two `ArmedTrace_FullMatch_LeavesEveryDigestUnchanged` cases need
  `TD_COLLISION_TRACE_FULL=1`, which was not set. On this host, trace neutrality rests on the shorter default digest
  cases (kick-off to each team). The full-match checks have passed only on the non-certifying Linux shim.
- **The P-3 localization instrument** (`P3KickoffLocalizationTests`) compiled but was skipped; it is opt-in.
- **Performance, and a player build.** Neither was run.

## Files

| File | Content |
| --- | --- |
| `source-identity.txt` | Commit, tree hashes, worktree layout, run times and exit codes |
| `compile.txt` | Unity version, build summary, assembly count, warnings |
| `editmode-summary.txt` | Commands, totals, non-passing cases, skips, the added cases, the comparison with December 10 |
| `editmode-collision-results.xml.xz`, `editmode-matchengine-results.xml.xz` | The full NUnit 3.5 XML of each run |
| `run-editmode.sh.txt` | The script that ran each EditMode assembly |

Host paths in every file are replaced by `<worktree>` and `<log-dir>`.
