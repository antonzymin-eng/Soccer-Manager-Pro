# Pinned-host Unity checks — PM-2 Squad and Availability screens (`1b7c8810`)

**Captured:** December 21, 2026, 18:03–19:31 UTC (10:03–11:31 on the host's Pacific clock), with no code change
between the batch and interactive parts.\
**Created:** December 21, 2026. **Amended:** December 21, 2026 (v1.1, Codex review of `04abf4a5`): the 200% capture
wording, the arrow-key limit and the runner's exit status are stated exactly; no result changed.\
**Purpose:** the pinned-host checks that
[`interactive-unity-client-design.md` §5-P7 "PM-2 season inspection screens"](../../interactive-unity-client-design.md#pm-2-season-inspection-screens)
requires before PM-2 checklist item 1 (roadmap §6) can close: compile in Unity 6000.4.9f1, then from the tracked
career scene at 100% and 200% text scale reach both openers with Tab and Shift+Tab, open each page with Enter, read
the lists with the arrow keys, leave by Back and by Escape separately with focus returning to the matching opener,
reopen each page, and check entry focus on New Career, Load Career and Career Home. The screens are built in UGUI under
the [PM-2 release recorded by T1](../../ui-toolkit-presentation-design.md#41-pm-2-dependency-and-fallbacks).\
**Host:** the owner's Windows 11 machine with Unity 6000.4.9f1 (f7258d6eebbe), Direct3D 11, a 1920×1080 display at
100% Windows scaling. This is the certified host.\
**Source:** `codex/pm2-ugui-season-screens` at `1b7c8810ef8203c4acb5699c406d46d9e520e95b`, which sits on main
`3f302409` (the PR #594 merge). `src` tree `6476d187b3fb413093580af06d9c829ab090baed`. The run used a detached
worktree with an empty `Library` and `Assets/Scripts` as a junction to its own `src`. `git status` showed no tracked
change after each batch run and after the interactive Editor closed (`source-identity.txt`).\
**Integrity:** `SHA256SUMS` covers every other file in this directory and is verified by
`tools/dotnet-ci/check_evidence_manifests.py`. The PNG captures are stored through Git LFS.\
**Redaction:** Unity logs and NUnit XML have the worktree, log directory and home paths replaced with `<worktree>`,
`<log-dir>` and `<home>`. Licensing, machine-identifier and player-connection/LAN lines are dropped. They are stored
LF-normalised and `xz`-compressed. The helper scripts (`tool-*.txt`) have the same paths replaced, plus `<scratch>`
and `<captures>`. In every viewport capture the box x 1100–1365, y 0–551 is filled with flat grey: the raw screen grab
there showed the Claude desktop app's computer-use status panel, which sat over the Editor and is not game output. The
same states were also read through the computer-use tool's own screenshots, which hide other apps. At 100% no game
content reaches the box. At 200% the box hides the right end of rows and region borders above y 552; in `200-04` and
`200-05` that includes the end of the lineup preview note's first line. The full note was read in the tool's own
screenshot, which is not stored here, so those two captures show the note only in part.

## Result: every listed check passes

| Check | Result |
| --- | --- |
| Compile, empty `Library` | PASS: exit 0, **0 `error CS`**, Tundra success (41.78 s), only the three known warnings (`compile.txt`) |
| EditMode `ClientApp.Tests` + `SeasonSave.Tests`, Direct3D 11 | **890 passed / 0 failed / 8 skipped** of 898 (`test-summary.txt`). The 8 skips are diagnostics behind their own `TD_*` switches |
| The branch's new and changed fixtures | All pass: `CareerScreenTextTests` 19, `ClientCareerCoordinatorTests` 50, `ClientScreenFlowCareerTests` 8, `ClientScreenVisibilityTests` 8, `ClientScreensTests` 3, `AppearanceRecordTests` 24 |
| `CareerEngineResumeTests` (engine career resume) | PASS in 468.7 s, inside its `[Timeout(7200000)]` |
| Entry focus: New Career, Load Career, Career Home | Heading focused on entry, at 100% and at 200% |
| Squad and Availability, 100% and 200% | Openers reached by Tab and Shift+Tab; Enter opens each page with its heading focused; title, club, rows and current data readable; **Escape** and **Back** each return to Career Home with the ring on the matching opener; each page reopens. Career Home is hidden while either page is open and shows again on return |
| Console and Editor log during Play Mode | **No error, no exception.** 100% pass: 0 errors, 101 warnings, all match-engine diagnostics logged while matchday 1 resolved. 200% pass: 0 warnings, 0 errors |

## Batch run

`run-pm2-1b7c8810.sh` (`tool-run-pm2-1b7c8810.sh.txt`) refuses to start unless HEAD is `1b7c8810`, the tree is
clean, `Library` is absent, the LFS-tracked `td_mxcsr.dll` is real and no `TD_*` switch is set. It compiles in batch
mode, then runs the two test assemblies the branch changes with Direct3D 11. It records Unity's exit code for each step
(`exit=` in `source-identity.txt`) but then exits with the status of its last logging command, so the runner itself
returns 0 after an EditMode failure. This run's pass rests on the recorded `exit=0` and on the NUnit XML (0 failed),
not on the runner's status. Anyone reusing it should exit with Unity's code. The whole EditMode suite was not run here;
the last full run on main is [`host-main-d6d5b889-20261218`](../host-main-d6d5b889-20261218/README.md).

## Play Mode

The tracked `Assets/Scenes/Scene.unity` (Career enabled) ran with **Play Maximized** at 1366×768, shown at 1×. The
Game view sat at physical (277,191) (`tool-grab.ps1.txt`, `tool-snappm2.ps1.txt`). Each capture reports the bounding
box of the keyboard ring colour (`#9ed6ff`) found by `tool-pix.ps1.txt`, in viewport pixels. Keys came from Claude's
computer-use tool as OS-level input after one click on empty canvas gave the Game view focus; every action after that
click was keyboard input. Saves went to an isolated `persistentDataPath` (product name changed in the scratch worktree
only; see `source-identity.txt`).

### 100% text

| Step | Observed | Ring box | Capture |
| --- | --- | --- | --- |
| Start | Main Menu; "No loadable career save" notice | — | `100-00-menu` |
| Tab, Enter on **New career** | New Career opens with its heading focused | (242,14)–(1063,47) | `100-01-new-career-entry` |
| Tab ×2, Enter on **Select Ashford Town**, Shift+Tab ×2 to **Start career**, Enter | Career Home opens with its heading focused | (15,14)–(1063,47) | `100-02-career-home-entry` |
| Tab ×2 | Ring on **Squad** | (15,187)–(1061,230) | `100-03-squad-opener-tab` |
| Enter | **Squad** opens with its heading focused: club, automatic XI (11 players, with the availability preview note) and 13 other squad players | (15,14)–(1063,47) | `100-04-squad-entry` |
| Tab ×4 | Back to Career Home → Starting XI region → Squad players region → wraps to Back | — | — |
| Shift+Tab, **Escape** | Career Home, ring on **Squad** | (15,187)–(1061,230) | `100-05-squad-escape-returns` |
| Enter, Tab, Enter on **Back to Career Home** | Squad reopens; Back returns to Career Home with the ring on **Squad** | (15,187)–(1061,230) | `100-06-squad-back-returns` |
| Tab, Enter | **Availability** opens with its heading focused: club, "No current injuries.", "No current league suspensions." | (15,14)–(1063,47) | `100-07-availability-entry` |
| Tab ×4, Shift+Tab | Back → Injuries region → League suspensions region → wraps to Back; Shift+Tab to League suspensions | — | — |
| **Escape** | Career Home, ring on **Availability** | (15,236)–(1060,279) | `100-08-availability-escape-returns` |
| Enter, Tab, Enter on **Back to Career Home** | Availability reopens; Back returns with the ring on **Availability** | (15,236)–(1060,279) | `100-09-availability-back-returns` |
| Advance one day ×6 | Day 6: Career Home reads "Injured players: 1" | — | — |
| Open Availability | "Robert Sanchez \| Defender \| Minor injury (recovery days left: 3)" | (15,14)–(1063,47) | `100-10-availability-day6-injury` |
| Escape, Shift+Tab, Enter | Squad lists the same player and status under other squad players; the XI is unchanged | (15,14)–(1063,47) | `100-11-squad-day6-injury` |
| Back, advance to day 7, **Resolve matchday** | While the round resolves, Squad and Availability render disabled and focus moves to the heading | (15,14)–(1063,47) | `100-12-matchday-busy-openers-disabled` |
| Tab while busy | Skips every disabled control, including both openers, and lands on the league table | (15,377)–(1095,621) | `100-13-busy-tab-skips-openers` |
| Round 1 resolved, Shift+Tab ×6, Enter | Availability: the same injury, recovery days left now 1 | (15,14)–(1063,47) | `100-14-availability-after-md1` |
| Escape, save to manual slot 1, Return to Main Menu, Load career | Load Career opens with its heading focused; autosave and slot 1 both read day 7, round 1/38, position 4 | (242,14)–(1063,47) | `100-15-load-career-entry` |
| Load slot 1, open Squad | Career Home heading focused after the load; Squad shows the restored injury (1 day left) | (15,14)–(1063,47) | `100-16-squad-after-load` |

The recovery count fell from 3 to 1 between day 6 and the end of round 1, across one day step and the matchday. This
run records what the pages show; it does not check the medical model's day accounting.

### 200% text

S0 Screens Behaviour > Text Scale was set to 2 in the Inspector (unsaved) and Play Mode restarted. The career came
from manual slot 1, so the injury was current data throughout.

| Step | Observed | Ring box | Capture |
| --- | --- | --- | --- |
| Tab, Enter on **New career** | Heading focused | (15,14)–(1063,79) | `200-01-new-career-entry` |
| Back, Tab ×3, Enter on **Load career** | Heading focused | (15,14)–(1063,79) | `200-02-load-career-entry` |
| Load slot 1 | Career Home heading focused | (15,14)–(1063,79) | `200-03-career-home-entry` |
| Tab ×2, Enter on **Squad** | Heading focused; the page is taller than the viewport | (15,14)–(1063,79) | `200-04-squad-entry` |
| Tab ×2, Down ×2 | Focusing the Starting XI region scrolls it into view: all 11 players are readable. The note's first line runs under the masked box | (15,159)–(1351,766) | `200-05-squad-xi-region` |
| Tab, Down ×2 | The other-players region scrolls fully into view: all 13 players, including the injury line | (15,200)–(1351,766) | `200-06-squad-roster-region` |
| **Escape** | Career Home, ring on **Squad** | (15,320)–(1058,382) | `200-07-squad-escape-returns` |
| Enter, Tab, Enter on **Back to Career Home** | Squad reopens; Back returns with the ring on **Squad** | (15,320)–(1058,382) | `200-08-squad-back-returns` |
| Tab, Enter on **Availability** | Heading focused; the injury and the empty suspensions line are readable | (15,14)–(1063,79) | `200-09-availability-entry` |
| Tab ×2, Down, Tab, **Escape** | Injuries and suspensions regions take focus in turn; Escape returns to Career Home, ring on **Availability** | (15,388)–(1058,450) | `200-10-availability-escape-returns` |
| Enter, Tab, Enter on **Back to Career Home** | Availability reopens; Back returns with the ring on **Availability** | (15,388)–(1058,450) | `200-11-availability-back-returns` |
| Leave Play Mode | Console: six Unity AI *"NoSubscription"* info lines, 0 warnings, 0 errors | — | `console-after-200` |

At both scales each region fits the viewport once focused, so Down had nothing further to scroll. Tab brought each list
into view, and every row was read on screen at its region's focused position. **Arrow-key scrolling inside a region
taller than the viewport was not exercised**: no region here was that tall.

**Not covered here.** Keys came from the computer-use tool, not a person's keyboard. No controller was attached. The
run used the 1366×768 layout only; the November layout audit at 1920×1080 and 2560×1440 was not repeated. No
suspension occurred in this career, so the suspensions list was seen only in its empty state. Arrow-key scrolling within
a region taller than the viewport was not exercised. The whole EditMode suite
was not run; this run covers the two test assemblies the branch changes.

## Files

| File | What it is |
| --- | --- |
| `source-identity.txt` | Commit and tree hashes, worktree layout, run order, UTC times, exit codes, porcelain counts, Editor settings |
| `compile.txt` | Compile result and the three warnings |
| `test-summary.txt` | Assembly totals, skipped tests and the branch's fixtures from the NUnit XML |
| `compile-editor-log.txt.xz` | Compile run Editor log |
| `editmode-results.xml.xz`, `editmode-editor-log.txt.xz` | The EditMode run |
| `interactive-editor-log.txt.xz` | Editor log for both Play Mode passes |
| `captures/100-*.png`, `captures/200-*.png` | The Play Mode steps at 1366×768, 1×, panel box masked |
| `captures/console-after-200.png` | Console after the 200% pass |
| `tool-run-pm2-1b7c8810.sh.txt` | The batch runner |
| `tool-grab.ps1.txt`, `tool-snappm2.ps1.txt`, `tool-pix.ps1.txt` | Viewport capture and ring-box report |
