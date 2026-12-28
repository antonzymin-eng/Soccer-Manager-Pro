# Moving time forward: design proposal

**Created:** December 27, 2026 · **Version:** 0.2\
**Status:** DIRECTION SET by the owner on December 27, 2026 (section 9). The numbers are proposals. No specification or code changes yet.\
**Purpose:** Replaces one click per day with "continue until something matters", tells you what happened, and sets one order for the end of a season.\
**Based on:** design 4 of the [game design map](game-design-map.md); gaps G123, G124, G127 and the first part of G098 in the
[gap analysis](football-manager-gap-analysis.md#7-gap-register); your decisions M-6 to M-8. It uses the calendar in the [youth design](youth-growth-facilities-design.md#3-the-ukrainian-season-y-1-y-2).

## 1. In short

- **One Continue button** runs to the next thing that needs you.
- **Each day makes one list of what happened.** The news page, the stopping rule and later the inbox all read that list.
- **The calendar never stops twice for the same thing,** and everything from one day comes in one stop.
- **You can skip to a date** when you want a faster season.
- **The end of a season has one fixed order,** so contracts, retirements, youth and money cannot clash.
- **Each career has its own saves.** Starting a new one no longer overwrites the last.

## 2. What is wrong today

| Problem | Effect |
| --- | --- |
| One click moves one day | The measured season took 267 day clicks. A full year would take about 335 |
| Nothing stops the calendar except a match | You could miss a bid or an injury |
| Nothing tells you what happened | Home shows one line, and it is lost when you load |
| All careers share one autosave | A new career overwrites the old one without a warning |

The career code can already run to the next match (`AdvanceToNextFixtureDay`), but the game does not use it.

## 3. What a day does

1. The day runs in the fixed order the career already has.
2. Each part reports what happened as short records: the day, the kind, the player or club, and a few numbers. No sentences are saved, so the text can be translated.
3. The records join one list for that day.
4. One rule reads the list and decides whether to stop.
5. The news page shows the list.

**Every part writes to this list and nowhere else.** The gap analysis found seven separate ways of telling the player something. New systems add kinds of record, not new lists.

## 4. When the calendar stops

| What | Kind of stop |
| --- | --- |
| Your match day | You choose when to play. Your team and plan are checked first |
| A player you picked is injured or banned | **Needs an answer:** take the suggested replacement or choose one |
| A bid for your player | **Needs an answer,** or put it off. It is asked again on its last day, and then no answer means no. On the last day of the window it needs an answer that day |
| A contract | One page on July 1, January 1 and the day after your last match, listing everyone in his last season. You can put it off until June 30 |
| A player or club answers your offer | Tells you, with the price or wage they want if it is no |
| A player asks to leave | **Needs an answer** |
| The board acts, or warns that the club is in trouble | Tells you |
| Youth intake day | Tells you, and opens the list |
| The last three days of the transfer window | Tells you, once a day |
| The day after your last match, and July 1 | Season review and new season (section 6) |

- **Everything from one day comes together,** with the answers needed first.
- **It asks once.** The same injury, bid or ban does not stop the calendar again, except for the last-day reminder and the check before a match.
- **Nothing is answered behind your back,** except where the table gives a deadline.
- **You can add stops** in settings, such as any injury at your club, or a free agent you follow. You cannot remove the ones above (M-7).

**How often is that?**

| Stops a season | Estimate |
| --- | ---: |
| Matches | 30 |
| Picked players injured or banned | About 20 |
| Bids and requests to leave | About 5 |
| Contract pages, intake day, window, season change | About 9 |
| **Total** | **About 65,** instead of 335 clicks |

The injury figure comes from today's rate of about 780 a season for 20 clubs, or 39 a club, with half of them falling on the eleven. It must be measured in the new season. Many will happen in a match and join that day's stop.

**Length of a season (M-6):** with 5 to 8 minutes for each match day and 2 to 3 for the other stops, the stops take about 4 to 6 hours. Transfers and looking around add to that, so 5 to 8 hours is realistic, but only play will show it.

## 5. Skipping ahead

**"Skip to…"** offers the next match, a date, the opening of the window, or the end of the season. By default it still stops for everything in section 4.

**A faster skip** is a choice in the skip window, off by default: **"let my assistant handle it"** (N-1). The assistant:

- picks replacements and plays the matches with your main plan;
- refuses every bid, except where the board decides;
- makes no signings and renews nobody;
- leaves requests to leave open until you are back, with no effect meanwhile;
- always stops for the season review, so no contract runs out unseen.

You then get one summary of what happened. The assistant uses the same rules as other clubs for the team, so the result is the same as if you had accepted every suggestion.

**Skipping never changes results.** The same choices give the same career, whether you go day by day or jump. Progress is shown, and you can stop at any day.

## 6. The end of the season, in one order

The other designs each change something in June. This is the only order, for every club:

| When | Step |
| --- | --- |
| The day after the last round | 1. Final table and place money. 2. Club standing moves, and the season enters each manager's record. 3. Retiring players announce it. 4. Season figures close, and analyst reports are written once they exist. 5. **Season review:** contracts, promotions and releases. The calendar stops |
| Until June 30 | You can renew, promote and release. Other clubs do the same on their planning days |
| June 30, at the end of the day | 6. The season's records are stored, while everyone is still listed. 7. Retired players leave. 8. Contracts that ran out end. 9. Youngsters who are 20 and not promoted leave. 10. Empty places are filled from the youth group, then from free agents, up to the smallest legal squad. 11. The owner covers any debt and the season's books close |
| July 1 | 12. New fixtures. 13. Board target, transfer budget and wage limit. 14. New foreign players. 15. The window opens, and clubs start to plan |

- **Retirements come before youth places are filled,** because the youth design fills the places they leave.
- **Contracts end before that as well,** so a club never counts a player who has gone.
- **Budgets come last,** after the debt is settled and the wages of those who left are gone.
- **The last round is between June 4 and 11,** so you always have at least 19 days for the review.

**Pre-season friendlies wait** for match tiredness (W2). Until matches cost or build fitness, a friendly would do nothing.

## 7. News and saves

**News page, first version:** the list from section 3, newest first, with filters for your club, transfers and the league. Items that need an answer stay on top until they are answered. It keeps one season. It holds your results, injuries, bans,
bids and deals, contracts, intake, retirements, board and money messages, and the league's champion and biggest transfers. Each item opens the player, club or match it is about.

This is the first part of #46's inbox, without talks and morale. Press, stories and scouting add kinds later.

**Saves:**

- **Each career has its own folder and name,** with three rolling autosaves and any number of saves of your own. The fast simulation's match files live in the same folder, so cleaning up one career can never touch another. This must therefore be built before the match record.
- **The game saves by itself** after each match day, on the first of each month, after July 1, and when you leave. You can also leave without saving.
- **Overwriting or deleting always asks first.**
- **Your earlier choice stands:** a transfer alone does not trigger a save.

## 8. What changes elsewhere

| Part | Change |
| --- | --- |
| #30 Season | Collects the day's list; the stopping rule; the season order in section 6 (FR-SN-029, 031); running to the next stop beside `AdvanceDays` and `AdvanceToNextFixtureDay` (FR-SN-010, 032). A save may still land on any day (FR-SN-024) |
| #46 News | First part only: the saved list and its kinds, extended from five sources (its `SourceTag`) to all of those above. Its rules on whole numbers and no saved text stand (FR-NW-003, 008) |
| #28, #31, #40, #41, #42, #44, #45 | Each reports its events. #30 turns them into records, so none of them needs to know #46 |
| #38 Client | Continue, Skip to, the news page, the season review, and opening a player, club or match from any item |
| Client save code | Folders for each career, rolling autosaves, names, and the question before overwriting |

**Order of work:** 1. separate saves for each career, which can go first because it is a fault today. 2. The day's list and the stopping rule. 3. Continue and Skip to, with the new calendar. 4. The season order, with contracts and youth in part 2. 5. The news page.

### How we will know it works

| Check | Pass |
| --- | --- |
| Same career either way | Day by day, Continue and Skip to give identical saves with the same choices |
| Save and load | At any stop, loading asks the same questions and gives the same results |
| No missed answer | In 30 automatic seasons, nothing that needs an answer passes without one or its deadline |
| No double stop | The same event never stops the calendar twice, except for the reminder |
| Number of stops | 45 to 80 in a season with automatic choices |
| Speed | From one match to the next in under 2 seconds, and a whole season in under 60, on your PC |
| Season change | No club is under 18 players on July 1, and no player is in two places |
| Saves | Two careers never touch each other's files |

## 9. Owner decision

Given on December 27, 2026 (roadmap D-23).

| ID | Question | Decision |
| --- | --- | --- |
| N-1 | When you skip ahead, may your assistant answer for you, if you switch it on? | **Yes, off by default.** It picks replacements, refuses bids and still stops for the season review. This is an exception to M-7, for skipping only |

## 10. Critique

- **The number of stops is an estimate.** Injuries are the largest unknown, and the season is changing under them.
- **Twenty stops for injuries may annoy.** If the measured number is higher, the best cure is to leave more places open for automatic choice, which never stops the calendar.
- **Refusing every bid can cost money.** That is the price of a fast skip, and the summary lists what was refused.
- **The season order touches many parts at once.** It should be built as one piece with one long test, not as each part arrives.
- **The speed limits are guesses.** The fast simulation needs about a quarter of a second for a round in the prototype, but nobody has timed a full career day with 16 clubs acting.
- **Old saves will not load** after this change. That is allowed until release readiness (D-10).

## Version history

| Version | Date | Notes |
| --- | --- | --- |
| 0.2 | December 27, 2026 | The owner agreed N-1 as suggested. After reading all the designs together: season records and reports join the season order, match files live in the career folder, and the last day of the window needs same-day answers. |
| 0.1 | December 27, 2026 | First draft, for owner review |
