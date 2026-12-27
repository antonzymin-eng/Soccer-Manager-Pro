# Pinned-host Unity validation — PR #600 head `300b69f9`

**Captured:** December 26, 2026, 21:26–21:42 UTC.\
**Created:** December 26, 2026.\
**Purpose:** The host evidence PR #600 (Competition Structure #43 T0, T1 and the T2 foundation) owed before merge: a Unity 6000.4.9f1 compile, and EditMode for the four assemblies that use the new Competition assembly, at the branch head.\
**Host:** the owner's Windows 11 machine, Unity 6000.4.9f1 (f7258d6eebbe), Mono, batch mode. This is the certified host. The owner's Editor and checkout were not used.\
**Source:** `300b69f98e10ed52813e3be8fa8651af86fcbad3` (`src` tree `29b5b3f8`), which contains `main` at `49ca4fd7`. `source-identity.txt` gives every tree hash, the worktree layout, and run times and exit codes.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by `tools/dotnet-ci/check_evidence_manifests.py`.

## Result

| Check | Result |
| --- | --- |
| Compile, empty `Library` | Two worktrees, both `Tundra build success`, **0 `error CS`**, 80 `TacticalDirector.*` assemblies, only the six known warnings (`compile.txt`) |
| EditMode, `TacticalDirector.Competition.Tests` (whole assembly) | 36: 36 passed / **0 failed** |
| EditMode, `TacticalDirector.SeasonSave.Tests` (whole assembly) | 592: 588 passed / **0 failed** / 4 skipped (opt-in diagnostics) |
| EditMode, `TacticalDirector.ClientApp.Tests` (whole assembly) | 322: 318 passed / **0 failed** / 4 skipped (opt-in diagnostics) |
| EditMode, `TacticalDirector.Discipline.Tests` (whole assembly) | 151: 151 passed / **0 failed** |

Together: 1,101 cases, 1,093 passed, 0 failed, 0 inconclusive, 8 skipped. Every Unity process exited 0. Nothing was rerun.

Against the December 22 host run at `f87c1915` (`../host-pm2-accept-f87c1915-20261222/`, whose `src` tree equals that
of `main` `49ca4fd7`), no case in the three existing assemblies changed result or disappeared. The branch adds 52 cases
and all pass: 36 in the new Competition assembly, 15 in SeasonSave and 1 in ClientApp, the version 8 career that
continues and upgrades to version 9 (`editmode-summary.txt`).

## What this run does not show

- **Save-byte neutrality on Unity.** `SingletonLeague_PreservesVersion8SaveBytesThroughSeasonRollover` (T-CP-NEU-001)
  compares the nine original save blocks with their pre-#43 digests across a season. It is compiled only outside Unity,
  because its reference digests were captured on Linux. That claim rests on the non-certifying Linux shim alone, and
  is why ClientApp has 318 passes here and 319 there.
- **The other assemblies' tests.** They compiled, but only the four above ran. `MatchEngine.Tests` was not run.
- **Performance, and a player build.** Neither was run.

## Files

| File | Content |
| --- | --- |
| `source-identity.txt` | Commit, tree hashes, worktree layout, run times and exit codes |
| `compile.txt` | Unity version, build summary, assembly count and warnings for both compiles |
| `editmode-summary.txt` | Commands, totals, skips, the added cases, the comparisons with December 22 and with Linux |
| `editmode-competition-results.xml.xz`, `editmode-seasonsave-results.xml.xz`, `editmode-clientapp-results.xml.xz`, `editmode-discipline-results.xml.xz` | The full NUnit 3.5 XML of each run |
| `run-editmode.sh.txt` | The script that ran each EditMode assembly |

Host paths in every file are replaced by `<worktree>` and `<log-dir>`.
