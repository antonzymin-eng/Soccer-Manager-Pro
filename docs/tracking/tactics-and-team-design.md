# Your tactics and team: design proposal

**Created:** December 26, 2026 · **Version:** 0.3\
**Status:** DIRECTION SET by the owner on December 26, 2026 (section 9). The numbers are proposals. No specification or code changes yet.\
**Purpose:** Lets you pick your team and set your tactics in a career, and makes every match start from them.\
**Based on:** design 2 of the [game design map](game-design-map.md); gaps G020, G021, G023, G024 and G036 in the [gap analysis](football-manager-gap-analysis.md#7-gap-register);
the [rating and positions design](position-rating-design.md). The fast simulation (D-18) and People are in open PR #603, so details taken from them can still change.

## 1. In short

- **You pick the eleven and the bench.** Any place you leave open is filled automatically with the best choice.
- **You keep up to three plans,** each with a formation and settings. The team starts with the main one.
- **You decide in advance what happens when you are losing or winning,** because nobody manages the match live yet.
- **You only see settings that work.** A control appears once the simulation uses it and it passes a balance test.
- **Every match starts the same way,** for your club and all others.

## 2. What is wrong today

| Problem | Effect |
| --- | --- |
| Career matches never receive a tactic | Both sides play a neutral 4-4-2, although #30 (FR-SN-013b) requires the manager's tactics |
| The team is picked for you | An earlier decision (DC-07), which D-20 replaces once this design is agreed |
| There are two ways to set up a match | The demo skips tiredness, and the career skips tactics |
| No AI club makes a substitution or reacts to the score in a career | Opponents play the same way whatever happens |
| Six tactical settings are saved but never read by the full engine | Showing them would mislead you |

## 3. Your team

**Each of the eleven places is either picked by you or open.** A new career starts with all places open, so you can play without touching the page.

1. Your picks stay in their places.
2. The open places go to the best remaining eleven overall, by the selection rule in the rating design.
3. The bench has seven places and works the same way: your picks first, then one keeper, one player from each outfield group, and the best left over.

**Your team stays from match to match** until you change it. The page shows, for each place, the player's stars there, his condition, and a warning if he knows the position less than 70%.

| What happens | What the game does |
| --- | --- |
| A player you picked for the eleven is injured or banned | The calendar stops, suggests the best replacement and waits for you (M-7, M-8). It asks once, when it happens, and checks again before the match |
| He is on the bench, or was chosen automatically | The place is refilled, and a line in the match preview says so. The calendar does not stop |
| He becomes available again | You are told. The replacement keeps the place until you change it |
| He is sold or his contract ends | His place opens |
| You put an outfield player in goal | Allowed, with a warning |
| Fewer than eleven players are available | The short-squad rule in the rating design applies |

The game never swaps one of your eleven without asking. **A player who is tired is not replaced for you either;** you see his condition and decide.

## 4. Your plans

**A plan is a formation and a set of settings.** You can keep up to three and name them. Only the main plan has a picked team. This avoids choosing three elevens before each match.

**First set of controls:**

| Control | Choices |
| --- | --- |
| Formation | 4-4-2, 4-3-3, 4-2-3-1 |
| Style | Balanced, Possession, Counter Attack, Gegenpress, Park the Bus. Choosing one fills in the settings below, and you can then change them. Your formation stays |
| Settings | Mentality, tempo, width, passing, pressing, defensive line |
| Substitutions | Early, normal or late |

These are the settings the fast simulation is designed to use. **Not in the first set:**

| Left out | Why | When |
| --- | --- | --- |
| Instructions and roles for one player | Neither simulation is planned to use them all | The step after this one, a few at a time, each with its own test |
| Duty | It swings goals too much in the full engine. The map leans towards dropping it | With the full-engine work |
| Set-piece takers | Saved today, but no match reads them | Design 5 |
| More formations, different shapes with and without the ball | Three formations must first be balanced | Depth |

**During a match,** you choose one answer for losing and one for winning:

| Choice | Meaning |
| --- | --- |
| Let the team react (the start setting) | The same rules AI managers use |
| Keep to the plan | Nothing changes except substitutions |
| Switch to another plan | At a minute you choose, from 45 to 85 in steps of five, if you are losing (or winning) then or later |

After a switch the players on the pitch are placed in the new formation by the selection rule. If the score turns round, the team returns to the main plan. It can switch at most twice in a match,
so it does not flip back and forth.

*Example:* the main plan is a balanced 4-2-3-1. For losing, you choose the plan "All in", a 4-4-2 with high pressing, from minute 70. You go behind in minute 62, so the switch comes at 70. You equalise at 78,
and the team goes back to the main plan at the next five-minute step, 80. That was the second change, so a goal against you at 85 changes nothing.

**Substitutions follow the shared rules:** tiredness first, then the plan. You cannot name them in advance in the first version.

## 5. Other clubs

**All clubs use one set of rules, and each club decides for itself** (M-2). Its manager prefers a formation, the game picks the best eleven for it, and his style and squad decide the preset, as PR #603 describes.
AI clubs save no plan, because the same inputs always give the same answer.

**Your club gets no hidden help or handicap.** With everything left open and "let the team react", it plays exactly like an AI club with the same squad, manager style and main plan. The one difference is that you choose the main plan yourself.

**Your own manager starts with a neutral style.** You are not asked for one when a career starts, as PR #603 first proposed. Your plans say how you play, and the style only fills the gaps, such as when "let the team react" acts.

## 6. One way to start a match

Every match, in either simulation and for both sides, starts from one record: eleven players with their positions, the bench, the plan, the answers for losing and winning, and each player's tiredness and familiarity.

| Step | Owner |
| --- | --- |
| Store your plans, picks and answers | #30 Season, in the career save |
| Say what a tactic contains | #21, unchanged |
| Choose players for open places | #27, the selection rule |
| Decide for a club nobody controls | #26 |
| Build the record and hand it to a match | #30, one method for all matches |
| Show and edit | Client screens, which change it only through #30 |

- **It is an input, so results still repeat.** The same save and the same plan give the same match. The record is fixed when the match starts.
- **Checks when you save the team:** eleven different players from your club, one place each, all available. A wrong team is refused with a reason, never quietly corrected.
- **If you change club,** your plans go with you and your picks are cleared.
- **Old careers will not load** after this landing. That is allowed until release readiness (D-10).
- **Long automatic test careers** accept each suggested replacement, so they never wait for a person.

## 7. What changes elsewhere

| Part | Change |
| --- | --- |
| #30 Season | FR-SN-013b says how your tactics reach a match. New requirements for the stored plans, the picks, the stop when a pick is unavailable, and the one starting record. Appendix B for the save |
| #27 Player data | FR-SQ-026: selection accepts places that are already filled |
| #26 Presets | Uses your answers for losing and winning in place of its own rule. Substitution rules, as a new requirement |
| #38 Client | The Team and Tactics pages, using the selection input its section 7 waits for |
| #44 Discipline, #41 Injuries | Text only: a ban or injury can now affect a player you picked |
| Fast simulation (PR #603) | Its section F-2 leaves your tactics out of the first version. They must be in before careers switch to it (its phase P4) |
| Full engine | Nothing now. It takes the same record when it is used in careers |

**Order of work:** 1. the stored plans, picks and starting record in #30, with tests. 2. The Team page. 3. The Tactics page, once the fast simulation passes the tests below. Steps 1 and 2 need the rating
landings, but not the fast simulation. Both pages are built in UI Toolkit (D-16).

## 8. How we will know it works

| Check | Pass |
| --- | --- |
| Nothing picked | Exactly the same eleven, bench and results as an AI club with the same squad, manager style and main plan |
| Your picks | Always in the places you chose, in every test career |
| Save, load and play on | Same results as without saving |
| Unavailable pick | The career never plays on without your answer, and never asks twice for the same absence |
| **No formation is best** | Equal squads, each formation against each, 2,000 matches per pairing: average goal difference within 0.15 a match, and goals within 10% of 4-4-2 |
| **No style is best** | Same test for the five styles: none beats all four others, and none is more than 0.15 goals a match better than their average |
| Every setting does something | One step up moves its own statistic the expected way, such as more pressing winning the ball higher, and has a cost |
| Extreme settings | The most attacking and most defensive mixes stay inside the same limits when averaged over equal opponents |
| Home and away | Every test above is run both ways round |

The limits are proposals. Over 2,000 matches chance alone moves the average goal difference by about 0.04, so 0.15 is a real difference.

## 9. Owner decisions

Given on December 26, 2026.

| ID | Question | Decision |
| --- | --- | --- |
| T-1 | Your rule from November 10, 2026 blocks formation controls until marking in the full engine is fixed. Careers will use the fast simulation. May you choose a formation in careers once **that** simulation passes the balance test? | **Yes.** The block stays for matches in the full engine. There, 4-2-3-1 still nearly doubles a team's goals |
| T-2 | Up to three plans, with a switch when you are losing or winning? | **Yes.** It is your only influence during a match until you can manage it live |
| T-3 | Should instructions and roles for single players wait for the step after this one? | **Yes.** They should arrive only when they do something |

## 10. Critique

- **Everything here rests on a simulation that is not built.** If a setting fails its test, it stays hidden, and the first set could be smaller than the table in section 4.
- **A formation could work in careers and not in live matches.** Live matches must therefore wait until the full engine passes the same tests.
- **The automatic team may be hard to beat,** because it uses the exact rating that you see only as stars. Your advantage comes from condition, future matches and developing players, which the automatic choice ignores.
- **The calendar could stop often** in a season with many injuries. The count per season should be measured. If it is too high, a setting could accept suggestions automatically, but that would change M-8.
- **Three plans and two answers are more to explain** than one tactic. The start settings must be good enough to ignore the rest.
- **The balance limits are averages.** A formation may still suit one squad much better than another. That is wanted.

## Version history

| Version | Date | Notes |
| --- | --- | --- |
| 0.3 | December 27, 2026 | Your own manager starts with a neutral style. |
| 0.2 | December 26, 2026 | The owner agreed T-1 to T-3 as suggested. |
| 0.1 | December 26, 2026 | First draft, for owner review |
