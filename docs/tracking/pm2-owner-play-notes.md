# PM-2 Owner Play — Session Notes

**Created:** December 24, 2026 · **Version:** 0.5\
**Purpose:** Records the owner's findings during PM-2 acceptance checklist item 4 (owner play). It decides nothing and
does not accept PM-2.\
**Status:** Played to matchday 5. No pass or fail verdict recorded yet.\
**Build:** clean Win64 player from `f87c1915`, without the acceptance driver.\
**Career:** Ashford Town, Season 1.

## Findings

| # | Screen | Owner's finding | What the code at `f87c1915` shows |
| --- | --- | --- | --- |
| 1 | New career | Club buttons should show the club name only, not "Select {club}". | Label `ui.career.select`. |
| 2 | New career | Start career should be pinned to the bottom; only the club list should scroll. | The whole page is one scroll view, and Start career follows the club list. |
| 3 | Menus | The layout is not right. Menus should be fixed in place, and the main game window should not scroll. | Career Home is also one scroll view: summary, progress button, results, squad links, schedule, saves and table in a single column. |
| 4 | Matchday | The wait could not be told apart from a crash. The owner estimates at least 3 minutes. | The only feedback is the fixed text "Working... Please wait". The December 22 run measured 2:00 to 2:17 for each of matchdays 1–8. |
| 5 | Calendar | It does not show much. | It lists one week at a time, and most days read "No club fixture". |
| 6 | Fixtures | Played matches should show their score. | Rows show only "Played". Only the latest round's scores are kept, and they are not restored after a load, so this also needs stored results. **Built December 30, 2026** (ERR-030-062). |
| 7 | Fixtures | The list should scroll instead of using Earlier, Upcoming and Later buttons. | Eight fixtures per page. Paging was added so that keyboard users could reach every row at 200% text size; a scrolling list must keep that. |
| 8 | Fixtures | Each fixture needs a matchday number and a date, not a count of days since the career began. | The round number is already in the fixture data. The career has no calendar date, only a day count. |
| 9 | Career Home | The owner did not see a "Next" line. | It exists, as the last line of the summary text at the top of Career Home. Treated as a visibility problem. |
| 10 | Results | The owner's match finished 13-4; no other score in the round looked unrealistic. | Known limitation D-17 (`pm2-quick-sim-scale-mismatch`): the managed match uses the match engine (about 10 goals per match), and the rest use the quick-sim (about 2.7). Matchday 2 was a 1-3 defeat, and the owner found every score that round realistic. After matchday 5 the owner judged the score too high in 4 of their 5 matches. |
| 11 | Simulation | The owner's matches cannot each take this long, but the other matches must still produce statistics good enough for player and team analysis and for scouting. | The quick-sim produces a score and cards only. The match engine publishes no shot, completed-pass or tackle events, so it cannot supply those statistics either (#37 section 7.2). |
| 12 | All career screens | The layout is nothing like the initial mockups. | The mockups in `docs/design/ui-mockups/` use a fixed top navigation bar, date and Continue button. None of them covered New Career, Career Home or Fixtures when this was raised; drafts of all three were added on December 25. The career screens are UGUI, and their UI Toolkit rebuild (T2, T3) is proposed for after PM-2 acceptance. |
| 13 | Whole game | There is no way to exit the game. | No career or menu control closes the game. "Return to Main Menu (without saving)" is the nearest one. This was known as S0-B-006 in `docs/design/ux-s0-pm1-journey.md`, which deferred it and left the desktop window close as the only exit. The build starts in full screen. |
| 14 | Whole game | There is no options menu. | No settings screen or settings store exists. Localization & Accessibility (#49) defers its options to Wave 8. |

## Checks that passed

- The game got through matchdays 1 and 2. The autosave recorded round 2 of 38 on day 14, with no exceptions in the log.
- The league table appears to match the round 1 results (owner's check).
- The fixture list works. One suspension was shown.
- Matchday 5 was reached: round 5 of 38, day 35, 15th place. The log had no exceptions when checked on December 25.
- Saving and quitting work (owner's report). The manual save and the autosave carry the same save digest.

## Still to check

- Whether the position, table and round were unchanged after loading the manual save. The owner did not say so explicitly.
- Whether the suspended player missed matchday 2.
- The owner's pass or fail verdict.

## Version History

| Version | Date | Change |
| --- | --- | --- |
| 0.5 | December 30, 2026 | Finding 6 is built. |
| 0.4 | December 25, 2026 | Added findings 13 and 14, and updated finding 12 for the new mockups. |
| 0.3 | December 25, 2026 | Added matchday 5, the save check and findings 11 and 12. |
| 0.2 | December 24, 2026 | Added matchday 2. |
| 0.1 | December 24, 2026 | Created with the findings through matchday 1. |
