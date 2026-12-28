# Ukrainian season calendar check

> **Created:** December 26, 2026
> **Purpose:** keep a calendar check made for section 3 of the
> [youth, growth and facilities design](../../youth-growth-facilities-design.md).
> **Status:** paused. Nothing here is approved, and the game does not use it.

`calendar_check.py` tests whole-number date conversion against Python's calendar for 200 years, then
compares a trial 30-round, Saturday-only season with five reported 2026/27 dates. Its output is in
`output.txt`. Run it with `python3 calendar_check.py`.

**Result:** four of the five dates match. Round 30 falls on Saturday, June 5, 2027, one day after the
reported June 4.

The first version of the design's trial calendar restarted on February 20 and ended on May 29. Version
0.3 of the design follows this check instead.

**Limits:**

- The reported dates come from web search summaries of the
  [league's announcement](https://upl.ua/ua/news/view/11646), which could not be opened from here.
- Only rounds 1, 16, 17, 27 and 30 were compared. The free weeks in between are a guess, except that
  rounds 4 and 5 (August 29 and September 5) were also reported on those dates.

## Version history

| Version | Date | Change |
|---|---|---|
| 1.0 | December 26, 2026 | First version. |
| 1.1 | December 26, 2026 | The design now follows this check. |
