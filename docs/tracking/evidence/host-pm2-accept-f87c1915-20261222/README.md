# Pinned-host PM-2 acceptance run: main `f87c1915`

**Captured:** December 23, 2026, 02:47–05:26 UTC (December 22, 18:47–21:26 local).\
**Created:** December 22, 2026.\
**Purpose:** The host evidence for PM-2 acceptance checklist items 2 and 3 ([roadmap §5.1a](../../path-to-playable-roadmap.md#51a-working-sequence-to-early-access--november-2-2026)):
a final-head Career Home season with visible tie-break ordering, and quit-and-resume through two real player
processes. Procedure: [PM-2 acceptance host runbook](../../pm2-acceptance-host-runbook.md) v0.13.\
**Host:** the owner's Windows 11 machine (i5-9300H), Unity 6000.4.9f1 (f7258d6eebbe), Mono. The owner's open Editor
was not used.\
**Source:** `f87c19158dade6a481538c5cb69b0233c5813079` (`src` tree `ac1be945`), the acceptance head the owner approved.
It was still the head of `origin/main` when the season ended.\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`.

## Result: every pass condition holds at `f87c1915`

| Check (runbook section) | Result |
| --- | --- |
| Driver check (§2) | `HARNESS OK`, exit 0 (`check-driver.txt`) |
| Compile, empty `Library` (§4.2) | Two worktrees, both `Tundra build success`, **0 `error CS`**, 78 `TacticalDirector.*` assemblies, only the known warnings (`compile.txt`) |
| EditMode, the whole suite (§4.2) | 38 test assemblies, 5,265 cases: 5,026 passed, **0 failed**, 3 inconclusive, 236 skipped (`editmode-summary.txt`) |
| Player build (§4.3) | First build **failed**; second build `Build Finished, Result: Success.`, 0 `error CS`. See *Deviations* |
| `season` (§4.3) | **`PASS`, exit code 0**, first attempt |
| `resume-a` (§4.4) | **`PASS`, exit code 0**, first attempt |
| `resume-b` (§4.4) | **`PASS`, exit code 0**, first attempt |

This is evidence for `f87c1915` only. It does not accept PM-2: owner play (item 4) and S1's participant round
(item 5) are still open.

## Season with visible tie-break ordering

The driver's original result, unredacted (it carries no host path):

```text
PASS
SUMMARY matchdays=38 daySteps=267 minutes=84.0 banEvents=67 distinctBannedPlayers=61 distinctClubsWithABan=20 banMatchesServed=119 servedNotFielded=119 fieldedWhileSuspended=0 peakSuspended=7 standingsReadbacks=38 readbacksWithFailures=0 truncatedCells=0 pointsTies=202 byGD=174 byGF=19 byClubId=9 failures=0
TIEBREAK-EVIDENCE complete
ROLL savedSeason 0->1 ok=True
```

The outcome is runbook §4.3 step 4 (a), `PASS`. No `INCOMPLETE` reason exists, so step 5 did not apply: no cell was
flagged as truncated and no screenshot was taken.

- **Matchdays.** 38 `ROUNDS` lines, each with `played` equal to `expected`: every matchday advanced the autosave.
- **Table on screen.** After every matchday the driver read all 20 rows from the UGUI text in displayed order. All 38
  `STANDINGS` lines show `rows=20 matchesSave=True`, and the rows follow FR-SN-007.
- **Tie-breaks.** 202 adjacent pairs on screen were level on points: 174 settled by goal difference, 19 by goals for
  and 9 by ClubId. Counts are per matchday, so a pair level for several weeks counts each week. All three keys
  already appeared on matchday 1 (6, 4 and 7).
- **Discipline.** 67 bans to 61 players at all 20 clubs; 119 ban-matches served, each with the player not fielded;
  no suspended player fielded.
- **Roll.** `Start next season` moved the save and the screen to Season 2, `Rounds 0/38`, and the button went away.
- **Time.** 84.0 minutes, about 2.2 minutes per round including day steps (December 10: 114 minutes at `239fdead`).

The managed club, Thorncliff United, was 5th at the end, against a target of 10th or better.

## Quit and resume

Process 1 (`resume-a`) started a new career, saved to manual slot 1 after matchday 5, played on to matchday 8, saved to
manual slot 2 and quit. Process 2 (`resume-b`), a new player process started a second later, loaded slot 1 through
Load career, played matchdays 6–8 and saved to slot 3. Its result line, with the hashes shortened here:

```text
RESUME resumed=70ADD6AA… (118115 bytes) baseline=70ADD6AA… (118115 bytes) identical=True negativeControlDiffers=True
```

The resumed save is byte-identical to the uninterrupted one. The negative control, the matchday 5 save
(`59140312…`, 117,779 bytes), differs, so the comparison can fail. Every `ROUNDS` line in both logs shows the
expected count. `save-hashes.txt` lists the save folder after each step: process 2 left slots 1 and 2 unchanged.

## Deviations and limits

1. **The driver did not compile against the project as committed.** The first player build stopped with
   `CareerAcceptanceProbe.cs(466,17): error CS0103: The name 'ScreenCapture' does not exist in the current context`.
   `Packages/manifest.json` does not include the built-in module `com.unity.modules.screencapture`, and
   `check-driver.sh` stubs that type, so it could not see the gap. The module was added to `Packages/manifest.json`
   in the throwaway worktree only; Unity then added `com.unity.modules.imageconversion` to the lock file. The driver
   is byte-identical to v2.6. The owner approved running that player before it was started. **The accepted
   player therefore differs from a plain `f87c1915` build by those two modules, the driver, and
   `UnityConnectSettings.asset` `m_Enabled`, which Unity sets during a player build** (also on December 10).
   `player-build.txt` has both builds and the full diff. No game source differs.
2. **EditMode ran as two processes**, `MatchEngine.Tests` in one worktree (`-nographics`) and the other 37 assemblies
   in another (Direct3D 11), at the same commit and side by side. It was one run of each; nothing was rerun. The 38
   assemblies are all the test assemblies Unity built.
3. **The 3 inconclusive cases are known.** They are the same three, with the same messages, as in the last full run at
   [`d6d5b889`](../host-main-d6d5b889-20261218/README.md): the unpinned EventBus digest, BM-007, and the
   tackle-foul sample (24 connecting challenges against the 30 it needs).
4. **18 cases that were skipped at `d6d5b889` ran and passed here.** They are the `[Explicit]` descriptive cases in
   `MatchEngineMarkingTests`; naming the assembly on the command line runs them. They assert no outcome, so they add
   nothing to the pass count's meaning.
5. **Saves.** The run used the owner's own Windows account, not the separate profile the runbook prefers. `careers`
   did not exist before the season, so nothing of the owner's had to be moved or restored. Each test folder was
   copied, hashed and compared before it was deleted, and none is left.
6. **Not checked:** the season-end board verdict (a recorded gap, not a PM-2 requirement), screen appearance beyond
   the driver's text and truncation checks, and any behaviour under a person's own play.

## Redaction

The raw logs, results and saves stay on the host, outside the repository; `raw-hashes.txt` has their SHA-256. The six
committed player files were compared line by line with the raw files, and every differing line differs only in path
text. Line endings are kept as the driver wrote them (mixed).

| File | Lines | Lines that differ |
| --- | --- | --- |
| `season-1/player-probe.log` | 966 | 1 |
| `season-1/season.result` | 4 | 0 |
| `resume-a-1/player-probe.log` | 283 | 1 |
| `resume-a-1/resume-a.result` | 1 | 0 |
| `resume-b-1/player-probe.log` | 208 | 1 |
| `resume-b-1/resume-b.result` | 2 | 0 |

## Files

| File | What it is |
| --- | --- |
| `source-identity.txt` | Commit, tree hashes, worktrees, and the times and exit code of every process |
| `check-driver.txt` | Output of `tools/pm2-acceptance/check-driver.sh` |
| `compile.txt` | Compile excerpts for both worktrees |
| `editmode-summary.txt` | Counts per assembly, inconclusive cases, skips by fixture |
| `editmode-rest-results.xml.xz`, `editmode-matchengine-results.xml.xz` | NUnit 3.5 XML of the two halves |
| `player-build.txt`, `player-build.sha256.txt` | Both builds and the worktree diff; hashes of the built player |
| `season-1/`, `resume-a-1/`, `resume-b-1/` | The driver's log and result for each mode |
| `save-hashes.txt` | The save folder after each step |
| `raw-hashes.txt` | SHA-256 of the raw files on the host |
| `career-acceptance-probe.cs.txt` | Driver v2.6 as compiled into the player |
| `tool-run-acc-f87c1915.sh.txt`, `tool-run-acc-player-f87c1915.sh.txt` | The scripts that ran EditMode and the player |

## Version History

| Version | Date | Notes |
| --- | --- | --- |
| 1.0 | December 22, 2026 | Created. |
