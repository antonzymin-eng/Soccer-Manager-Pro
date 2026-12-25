# Area reports behind the Football Manager gap analysis

> **Created:** December 25, 2026
> **Purpose:** The eight area reports that [`football-manager-gap-analysis.md`](../football-manager-gap-analysis.md) was built from. Use them for file and line citations, FM sources and detail on one gap.
> **Status:** Working analysis, kept as written. The consolidated document wins wherever they differ.

| File | Area | Items |
|---|---|---|
| [`ENG.md`](ENG.md) | Match engine realism in open play | 26 |
| [`TAC.md`](TAC.md) | Tactics and matchday control | 28 |
| [`SET.md`](SET.md) | Set pieces, match rules, events and statistics | 33 |
| [`PPL.md`](PPL.md) | People, morale, Living World, media and inbox | 25 |
| [`WLD.md`](WLD.md) | World, competitions, career, board and database | 34 |
| [`DEV.md`](DEV.md) | Player model, training, youth, staff, medical and facilities | 27 |
| [`MKT.md`](MKT.md) | AI clubs, transfers, contracts, scouting and finance | 35 |
| [`UXP.md`](UXP.md) | Presentation, interface, onboarding, saves and platform | 35 |

## Read these with care

- **They predate the owner's decisions D-18 and D-19** and did not read open PRs #599 and #601 to #603. Their "no owner" labels and "recommend" columns do not reflect those.
- **Baseline.** They read the branch of open PR #600 at `a0275ee`. Where a report calls that `main`, it is wrong; `main` was at `f87c1915`.
- **Recommendations, sizes and orders are the reports' own suggestions.** Nobody has approved them.
- **"The brief" and "established already"** refer to shared working notes that are not kept here.

**Known errors, corrected in the consolidated document**

| Report | Says | Correct |
|---|---|---|
| `UXP.md` | The Transfers and Club Finances screens are live | They have no page in the Unity game |
| `WLD.md` | Found no record of the 315-day season against a 365-day year | ERR-028-018 already records it as an open owner decision |
| `MKT.md` | Data scouting is blocked by missing match events | Shots, passes, headers and saves are published; tackles and pass completion are missing |

The three-season takeover figure in `MKT.md` comes from a rough model outside the game. It is not evidence of how the game plays.

## Version history

| Version | Date | Notes |
|---|---|---|
| 1.0 | 2026-12-25 | Initial set. |
