# Pinned-host Unity validation — PM-2 branch head `239fdead`

**Captured:** December 10, 2026, 05:12–07:29 UTC (December 9, 21:12–23:29 local).\
**Created:** December 10, 2026.\
**Purpose:** The D-01a host evidence for branch `claude/confident-ptolemy-q5kkq1` at its final head `239fdead`
(Unity 6000.4.9f1 compile, and EditMode filtered to the three test assemblies the branch changes), and a
38-round Career Home season in a built player that checks the open PM-2 item "live league-wide discipline"
through the Unity client.\
**Host:** the owner's Windows 11 machine (i5-9300H), Unity 6000.4.9f1 (f7258d6eebbe), Mono, batch mode and a
Win64 player. This is the certified host. The owner's open Editor was not used.\
**Source:** `239fdeadbfc99fb95c974b9990b87d634fe187da` (`src` tree `a752bc36`); it contains `main` at `78445940`.
`source-identity.txt` gives every tree hash, the worktree layout, and the times and exit codes of every run.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`.

## Result

| Check | Result |
| --- | --- |
| Compile at `239fdead`, empty `Library` | `Tundra build success`, **0 `error CS`**, 75 `TacticalDirector.*` assemblies, only the six known warnings (`compile.txt`) |
| EditMode, `TacticalDirector.ClientApp.Tests` | 308: 304 passed / **0 failed** / 4 skipped (opt-in diagnostics and the env-gated PM-2 probe) |
| EditMode, `TacticalDirector.ShotMechanics.Tests` | 102: 89 passed / **0 failed** / 1 existing inconclusive (BM-007) / 12 skipped (Stage 0+1 integration stubs); `SV004` passes |
| EditMode, `MatchEngine.Tests` filtered to the changed files' fixtures | 14: 10 passed / **0 failed** / 4 skipped (env-gated pilot and diagnostic); `sim_match_engine_shot_outcomes` passes (79 s) |
| Win64 player build with the scratch driver | `Build Finished, Result: Success.`, 0 `error CS` |
| Career Home season in the player | **38 matchdays** resolved through Career Home's own button, managed fixture through the engine; `Start next season` rolled to Season 2; no exception |
| League-wide discipline in that season | **62 bans** issued to **55 players** at **all 20 clubs**; **116 ban-matches served**, every one with the player **not fielded**; **0** players fielded while suspended; at most 8 suspended at once |

D-01a scope (roadmap §5.1, *Host evidence scope per PR*): every source-affecting head owes a compile; EditMode is
owed for the changed assemblies only, and for `MatchEngine.Tests` only the fixtures covering the changed files,
because the branch changes no simulation behaviour or save layout. `editmode-summary.txt` lists both commands,
counts, non-passing cases, skips by fixture and each case in the changed files.

## Career Home season

The scratch driver (`career-probe-driver.cs.txt`, compiled into the test player only) clicked the real UGUI
buttons through `Button.onClick`: New career → `Select Thorncliff United` → Start career, then Career Home's
action button until `Start next season` was offered (38 × `Resolve matchday (on Career Home)` and 267 ×
`Advance one day`), then `Start next season` once. The round mode is the production default
(`ManagedThroughEngine`). The season took 114 minutes, about 3.0 minutes per round including the day steps.

After every matchday the driver read the autosave the client had just written, with its own read-only
`CareerSaveSlots`, and logged one `DISCIPLINE` line (`player-transcript.txt`). A ban is issued when a player's
`BanMatchesRemaining` rises between consecutive autosaves and served when it falls. "Fielded" means the player's
`AppearanceState` was re-recorded in that round with its newest bit set; appearances are written only for the
starting eleven (#30 Appendix B), so an unchanged state means the player did not start.

**Positive control for "fielded" (Linux .NET shim, not Unity, not archived):** the same rule run against
`CareerSession` in `QuickSimAll` for 12 rounds counted 220 fielded players every round (20 clubs × 11), counted
all 17 newly banned players as fielded (cards are earned on the pitch) and none of the 29 served ban-matches.
So the rule detects a starter, and its zero for suspended players is not vacuous.

Screens at season end (dumps in `player-transcript.txt`): the league table shows Thorncliff United (you) 18th,
P38 W6 D1 L31, 108–315, 19 points, matching the status line "Position 18 | Rounds 38/38"; the status line
carries the board target ("position 10 or better. Objective off track."). After `Start next season` the status
reads "Season 2 … Rounds 0/38 / Last action: New season started".

### What this run does not show

- **The roll's board outcome is not on screen.** Career Home shows the target and its live status, not the
  season-1 objective verdict or job-security change; this run did not read them from the save.
- **Tie-breaks** were not checked in the player. The session-layer probe on this branch
  (`../pm2-checks-20261210/`) checks FR-SN-007 ordering.
- **Owner play and S1's participant round** are people, not this run. PM-2 acceptance stays open on them.
- **Scale.** The managed club conceded 315 goals in 38 matches. This is the known engine/quick-sim scale
  mismatch accepted as a PM-2 limitation by D-17, not a discipline result.

## Method

`Unity.exe -batchmode -nographics -quit` compiled a sparse detached worktree with no `Library`. The first
attempt ran without Git LFS content (`td_mxcsr.dll` was a pointer) and without the S0 contract document; its
EditMode run failed on exactly those gaps (`compile.txt`). Both were added, `Library` was deleted, and the
compile and both EditMode runs were repeated; only the repeated runs are recorded. A third batch process built
the Win64 player with the driver in `Assets/CareerProbe/`. The player save directory
`<persistentDataPath>/careers` did not exist before the run and was deleted after hashing (`save-hashes.txt`).
Host paths in every file are replaced by `<worktree>`, `<log-dir>`, `<player-dir>` and `<persistentDataPath>`.

| File | What it is |
| --- | --- |
| `source-identity.txt` | Commit, tree hashes, worktree layout and changes, times and exit codes |
| `compile.txt` | Compile excerpt: errors, warnings, build summary, assembly count; the superseded first attempt |
| `editmode-summary.txt` | Commands, counts, non-passing cases, skips, the cases in the changed files |
| `editmode-client-shot-results.xml.xz` | NUnit 3.5 XML, ClientApp + ShotMechanics |
| `editmode-matchengine-results.xml.xz` | NUnit 3.5 XML, the filtered MatchEngine fixtures |
| `player-transcript.txt` | Driver log: clicks, per-matchday `DISCIPLINE` lines, UI dumps, `SUMMARY` |
| `player-run.log.xz` | The player's own log |
| `save-hashes.txt` | The save directory after the run |
| `career-probe-driver.cs.txt` | The scratch driver. It is not part of `src` and was not committed as code. |
