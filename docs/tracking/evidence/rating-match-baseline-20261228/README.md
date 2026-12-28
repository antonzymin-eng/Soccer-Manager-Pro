# Forty matches before the rating and positions work

**Created:** December 28, 2026\
**Purpose:** The "before" half of the match check in the [rating and positions amendment](../../position-rating-amendment-draft.md) (section 9), and the ranges the "after" runs must stay in.\
**Status:** Recorded before any code of part 1. The ranges are PROPOSED and need the owner's approval.

- `before.csv` has one row per match, written by `RatingMatchBaselineDiagnosticTests` (ClientApp.Tests), built from this branch in Release.
- `before-summary.txt` is the summary of that run, with a few figures that are reported but not judged. The stronger club wins by 6.3 goals on average.
- `compare.py` prints the summary of one run, or compares two and says `PASS` or `STOP AND REPORT`.
- **How it was played:** 20 generated clubs, 20 pairings, each at both grounds, fixed seeds, rested players, standard tactics. No careers, injuries or substitutions by managers.
- **It repeats:** the whole set was played twice, and all 40 matches had the same ball path.
- **Limits:** Linux, not the pinned Windows and Unity machine, so compare only runs from the same kind of machine. Forty matches show only large changes.

To play them again: `TD_RATING_BASELINE_OUT=/abs/folder TD_RATING_BASELINE_SHARD=0/4 dotnet test -c Release --filter RatingMatchBaseline`, once for each of the four parts (0/4 to 3/4), then join the four files in match order.

## Result and proposed ranges

| Measure | Today | Error of the average | Proposed range | Real football, roughly |
| --- | ---: | ---: | ---: | ---: |
| Goals a match | 10.6 | 0.7 | 7.5 to 13 | 2.7 |
| Shots a match | 37.3 | 1.6 | 30 to 44 | 25 |
| Yellow cards a match | 1.2 | 0.2 | 0.5 to 2 | 4 |
| Red cards a match | 0.25 | 0.07 | 0 to 0.5 | 0.2 |
| Keepers' passes completed | 61% | 1.2 | 55% to 67% | 60% to 80% |

**The ranges guard against change, not against today's faults.** The full engine already scores about four times too many goals, which is known (roadmap D-17) and frozen until the match engine work (KD-W1). The real-football column is general knowledge for orientation, not a source.
Each range reaches about 2.5 to 4 standard errors of the difference between two runs, on both sides, so ordinary luck stays inside. A run also stops if it moves more than 2.5 standard errors from the one before.

A pass completed means the next player in control is a team-mate. An opponent, a restart, another kick or the passer himself counts as not completed.
