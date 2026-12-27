# Pinned-host Unity validation — PR #601 head `caabfc27`

**Captured:** December 27, 2026, 01:54–01:56 UTC (the evening of December 26, host time).\
**Created:** December 26, 2026.\
**Purpose:** The host evidence PR #601 (Personalities, Morale & Squad Dynamics #33 T0 and T0b) owed before merge: a Unity 6000.4.9f1 compile, and EditMode for the new HumanSystems assembly, at the branch head.\
**Host:** the owner's Windows 11 machine, Unity 6000.4.9f1 (f7258d6eebbe), Mono, batch mode. This is the certified host. The owner's Editor and checkout were not used.\
**Source:** `caabfc27ce2e731ad70d86139e34638c1764fa00` (`src` tree `882a75f9`), which contains `main` at `1b722ea9`. `source-identity.txt` gives every tree hash, the worktree layout, and run times and exit codes.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by `tools/dotnet-ci/check_evidence_manifests.py`.

## Result

| Check | Result |
| --- | --- |
| Compile, empty `Library` | `Tundra build success`, **0 `error CS`**, 82 `TacticalDirector.*` assemblies, only the six known warnings, none in `src/human-systems` (`compile.txt`) |
| EditMode, `TacticalDirector.HumanSystems.Tests` (whole assembly) | 36: 36 passed / **0 failed** / 0 skipped |

Both Unity processes exited 0. Nothing was rerun. The Linux shim passes the same 36 cases at this head.

The PR adds 44 files under `src` and changes no existing one. The rest of `src` is the tree that the PR #600 host run
compiled and partly tested (`../host-pr600-300b69f9-20261226/`).

## What this run does not show

- **The other assemblies' tests.** They compiled, but only `HumanSystems.Tests` ran. No other assembly references
  HumanSystems.
- **Morale in a season.** Nothing calls the assembly yet. The save block (#33 T1) and season wiring (T2) do not exist.
- **The PR's 20-season figures and deliberate-fault checks.** Neither was repeated here.
- **Performance, and a player build.** Neither was run.

## Files

| File | Content |
| --- | --- |
| `source-identity.txt` | Commit, tree hashes, worktree layout, run times and exit codes |
| `compile.txt` | Unity version, build summary, assembly count and warnings |
| `editmode-summary.txt` | Command, totals, every case, and the comparison with Linux |
| `editmode-humansystems-results.xml.xz` | The full NUnit 3.5 XML of the run |
| `run-editmode.sh.txt` | The script that ran the EditMode assembly, the same as in the PR #600 receipt |

Host paths in every file are replaced by `<worktree>` and `<log-dir>`.
