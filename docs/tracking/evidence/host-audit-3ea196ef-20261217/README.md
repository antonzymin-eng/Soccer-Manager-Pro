# Pinned-host Unity validation — `codex/match-engine-audit-findings` head `3ea196ef`

**Captured:** December 17, 2026, 17:38–18:16 UTC.\
**Created:** December 17, 2026.\
**Purpose:** The pinned-host verification the ERR-008-030 fix still needed ([follow-up](../collision-grounded-review-20261216/p3-shot-placement-follow-up.md)): a Unity 6000.4.9f1 compile and EditMode for the two assemblies the branch changes, at the branch head. Then same-session attribution runs at the base `8ceb65ac`.\
**Host:** the owner's Windows 11 machine, Unity 6000.4.9f1 (f7258d6eebbe), Mono, batch mode. This is the certified host. The owner's open Editor was not used.\
**Source:** `3ea196efb9f715b3db2678d97c8369e52fd1238e` (`src` tree `7485416d`), whose merge base with `main` is `8ceb65ac`. The only `src` changes are `OptionGenerator.cs` and `MatchEngineShotOutcomeTests.cs`, both from `0b1b9232`. `source-identity.txt` gives every tree hash, the worktree layout, and run times and exit codes.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by `tools/dotnet-ci/check_evidence_manifests.py`.

## Result: not host-cleared

**The branch is not host-cleared.** One existing acceptance lock fails on Unity because of the branch.

| Check | Result |
| --- | --- |
| Compile, empty `Library` | `Tundra build success`, **0 `error CS`**, 75 `TacticalDirector.*` assemblies, only the six known warnings (`compile.txt`) |
| EditMode, `TacticalDirector.DecisionTree.Tests` (whole assembly) | 158: 154 passed / **0 failed** / 4 skipped (existing BAL-DT stubs). Identical, case by case, to the base `8ceb65ac` run in the same session |
| EditMode, `TacticalDirector.MatchEngine.Tests` (whole assembly) | 1,188: 1,161 passed / **1 failed** / 1 existing inconclusive / 25 skipped (opt-in diagnostics). All six new `DecisionTreeShot_AimsAtSameCanonicalPostForMirroredAttackers` cases pass |

### The failure

`MatchEngineShotOutcomeTests.sim_match_engine_shot_outcomes` fails one of its nine predicates,
`goal-rate-below-pre-fix-sanity-ceiling`:

- **Measured:** `meanGoalsPerWindow = 2.75`. This is 11 goals over the scenario's four seeds of 64,800 ticks each.
- **Ceiling:** `MaxMeanGoalsPerWindow = 2.4`.
- **Why the ceiling exists:** the scenario's version history describes it as a loose sanity ceiling that the July pre-fix engine (about 3.1 per window) fails. It pins no calibration claim.

The branch causes the failure:

- **Base passes:** the same fixture passes at the base `8ceb65ac` on this host, in the same session and worktree.
- **The failure repeats:** a repeat at the head fails again with the same value, 2.75.
- **Previous host run passed:** the case also passed in the December 16 host run at `38e2ba0c` ([receipt](../host-pr583-38e2ba0c-20261216/README.md)).
- **Only the fix changed:** the one production change between base and head is ERR-008-030's canonical shot placement in `OptionGenerator.cs`.

The fix sends the away attacker's shot to the canonical far post. On these four Unity seeds that
raises the total goal count past the ceiling.

**Platform split:** the branch records the Linux PR-equivalent gate as passing with zero failures
on the same `src` tree. So this predicate passes on the non-certifying .NET 8 shim and fails on the
certified Unity Mono host. Unity and the shim give different full-match trajectories for the same
seed (expected until Stage 5+), and this host run governs. The Linux goal count was not re-measured here.

**Disposition is owed, not made here.** The choices are:

- revisit the ceiling: a test-threshold change, which needs an owner decision under KD-W1;
- revisit the fix;
- or accept that the corrected away aim scores more often and record why the sanity bound moves.

Nothing in this run changes code or tests.

### The inconclusive case

`ATackleFoulIsGivenAsASlideTackleAndNotJudgedTwice` is inconclusive, as on December 10 and December 16.
Its count of connecting challenges is 24 against a `> 30` floor; it was 22 on both earlier runs.
Unity exits 2 for the whole-assembly run because of the failure and the inconclusive case.

## What this run does not show

- **The Linux goal rate for the same scenario.** It was not re-run, so the size of the platform gap on this predicate is unknown.
- **Which seeds gained goals.** The scenario reports only the four-seed mean on failure.
- **The P-3 scoring effect on Unity.** The matched shot-placement repeat ran on the Linux shim only.
- **Opt-in diagnostics.** No `TD_*` variable was set, so all 25 opt-in cases were skipped, including `PilotShotGkTraceTests`.
- **Performance, and a player build.** Neither was run.

## Files

| File | Content |
| --- | --- |
| `source-identity.txt` | Commit, tree hashes, worktree layout, run times and exit codes |
| `compile.txt` | Unity version, build summary, assembly count, warnings |
| `editmode-summary.txt` | Commands, totals, non-passing cases, skips, the added cases, the comparison with December 16, the attribution runs |
| `editmode-decisiontree-results.xml.xz`, `editmode-matchengine-results.xml.xz` | NUnit 3.5 XML of the whole-assembly runs at the head |
| `base-editmode-decisiontree-results.xml.xz`, `base-shotoutcome-results.xml.xz` | NUnit 3.5 XML of the base `8ceb65ac` runs |
| `head-repeat-shotoutcome-results.xml.xz` | NUnit 3.5 XML of the repeat of the failing fixture at the head |
| `run-editmode.sh.txt` | The script that ran each EditMode assembly, and the filtered-run variant |

Host paths in every file are replaced by `<worktree>` and `<log-dir>`.
