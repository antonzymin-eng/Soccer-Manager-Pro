# Player rating and positions: design proposal

**Created:** December 26, 2026 · **Version:** 0.1\
**Status:** PROPOSAL for owner review. No specification or code changes yet.\
**Purpose:** Gives the game one answer to "how good is this player in this position?", used by team selection, growth, AI clubs, prices and screens.\
**Based on:** design 1 of the [game design map](game-design-map.md); gaps G028, G065 and G066 in the [gap analysis](football-manager-gap-analysis.md#7-gap-register).
Figures come from a [rough model](evidence/position-rating-model-20261226/README.md), not from the game.

## 1. In short

- **Twelve positions** replace four, so a left back and a right back are no longer the same thing.
- **One rating for each player in each position,** from 1 to 20, using only the attributes that matter there.
- **Playing out of position costs something,** in the rating and in the match, by the same rule.
- **Teams are picked for the formation they play,** as the best eleven overall.
- **The weights are my judgement.** Section 7 says how they get checked. Three questions for you are in section 9.

## 2. What is wrong today

| Problem | Effect |
| --- | --- |
| The rating is the plain average of 31 attributes | A striker's rating counts his goalkeeping. It picks teams, decides quick results and sets prices |
| Growth uses a second rating | #28 weights three outfield attributes by position, so two numbers describe one player |
| Four positions: keeper, defender, midfielder, forward | Any defender may be picked at left back or centre back |
| The eleven is always chosen for a 4-4-2 | A 4-3-3 or 4-2-3-1 gets the wrong mix of players |

## 3. Positions

**The list:** goalkeeper (GK), left and right back (LB, RB), centre back (CB), defensive, central and attacking midfielder (DM, CM, AM), left and right midfielder (LM, RM),
left and right winger (LW, RW), and striker (ST). These cover every place in the three formations. The two wide places in a 4-2-3-1 count as LW and RW.
There are no wing backs yet, because no formation has them. The list can grow.

**The four old groups stay.** Each position belongs to one, and squad rules such as "at least three keepers" go on using them.

**Each player has a main position, and some have a second one.** I suggest about one outfield player in four. The second counts as 90% suitable. Learning a new position in training comes later.

**Suitability** runs from 0% to 100% and depends only on where he is used and what he knows. A centre back is 100% suited to CB, 65% to DM, 60% to either full-back place and 15% to ST.
With a second position, the better of the two figures counts. The full table is in the appendix.

## 4. The rating

`rating = sum(weight × attribute) ÷ sum(weights)`

Each position has its own weights from 0 to 5. A centre back's highest are Positioning and Tackling (5), then Strength and Heading (4).

**Away from his position, a player reads the game less well.** Three attributes drop, by up to half: Decisions, Anticipation and Positioning. His pace, passing and heading are unchanged.

`reading attribute used = attribute × (50% + 50% × suitability)`

*Example:* a centre back has 10 in everything, except 15 in Tackling, Positioning, Strength and Heading.

| Used at | Suitability | Positioning counts as | Rating |
| --- | ---: | ---: | ---: |
| CB | 100% | 15.0 | **12.3** |
| DM | 65% | 12.4 | 10.8 |
| LB | 60% | 12.0 | 10.6 |
| ST | 15% | 8.6 | 10.1 |

At CB the weights add up to 40. Those four attributes hold 18 of the 40 and are 5 points above the rest, so the rating is 10 + 5 × 18 ÷ 40 = 12.25.

**An attribute counts only once matches use it.** Match code does not read Crossing, Marking, Concentration or Teamwork today, so they start with no weight. Otherwise you could pay for a
great marker who defends no better. Their planned weights switch on when the simulation used in careers reads them. Marking and Concentration then drop out of position too, as does Teamwork.

**What the rating is not:** it never decides a result. Matches use the attributes. The rating only predicts how useful they are.

**Players' overall level** is the rating in his main position. #28's ability becomes this same number on its existing 0 to 10,000 scale, so there is one rating, not two.

## 5. Picking the team

1. Every available player is rated for each of the eleven places in the formation.
2. The game picks the eleven with the highest total. Ties are settled by a fixed order, so the same squad always gives the same team.
3. The bench is one keeper, at least one player from each outfield group, then the best left over.

| Check on 600 invented squads | 4-4-2 | 4-3-3 | 4-2-3-1 |
| --- | ---: | ---: | ---: |
| Team rating, best eleven overall | 11.61 | 11.63 | 11.59 |
| Filling one place at a time | 11.46 | 11.45 | 11.44 |
| Today's choice, always for a 4-4-2 | 11.17 | 11.11 | 11.04 |
| Players used away from their main position | 2.4 | 2.3 | 3.5 |

Most of those moves are small, such as a left midfielder on the left wing. "Best" here is judged by the new rating itself, so the table shows a difference in choice, not extra wins.

**A missing line no longer stops a team.** Someone else fills in and the team gets weaker. With no centre backs at all the model's eleven drops by only 0.3, which looks too forgiving; see section 7.
Today a banned player can be brought back when nobody else plays in his line. That would stop: unavailable players come back only if too few others are left to fill the matchday squad. If no keeper is fit, an outfield player goes in goal, at a rating of about 5.

This rule picks AI teams, and yours until you change it. Your own choices belong to design 2 and always win.

## 6. What changes elsewhere

| Part | Change |
| --- | --- |
| #27 Player data | Owns positions, weights, suitability, the rating and the selection rule. New players are created for one of the twelve positions, each as strong as the others on average. Keepers get low outfield skills, outfield players low keeping skills |
| #28 Growth | Uses the #27 rating as its ability. Replacements keep the exact position |
| #30 Season | Its rules for short squads get simpler. Transfers still refuse to leave a club without cover in each group |
| Match engine and fast simulation | Both turn the formation into positions and lower the reading attributes by the same #27 rule at kick-off |
| Old quick simulation | Keeps its plain average until the fast simulation replaces it |
| #31 Prices | Move to the new rating with the other price changes in PM-3 part 2, so prices change once. Until then a price can disagree with the rating shown |
| Screens | One rating from 1 to 20 with one decimal, for the main position on lists and for the chosen place on the team page |

**Effect on the youth and growth design:** its tables in rating points keep their meaning, but the model behind them used the plain average and must be run again before Y2.
Attributes with no weight in a position cost nothing under this rating. That design must say how they change, or a striker's tackling would never move, or would rise for free.

**Later:** roles such as poacher (G031) could adjust the weights. Height, build and preferred foot (S-13) add to suitability. Form, morale and tiredness (S-08) join the same kick-off step.

### Order of work

| Landing | Content |
| --- | --- |
| 1 | #27 and #28: positions, rating, suitability, player creation, save format |
| 2 | Team selection for the real formation, bench, short-squad rules |
| 3 | The kick-off step in the full engine. The fast simulation uses it from its first version |

Careers saved before landing 1 will not load. That is allowed until PM-3 ends (D-10). Requirements to amend include FR-SQ-007, 008, 012 to 014 and 026 in #27,
FR-PG-010 and §3.1.2 to §3.2 in #28, F9 and the availability rules in #30, and rules KD-L1 to KD-L3 of the lineup design. The exact text comes after you have agreed this draft.

## 7. How we will know it works

| Check | Pass |
| --- | --- |
| Same squad, any listing order | Same eleven |
| Average new player | Rates the same in every position, within 0.2 |
| A stronger attribute with weight | Never lowers a rating |
| Players better somewhere other than their main position | Under 10% (7% in the model) |
| **Weights predict results** | In the fast simulation, raise one position by a rating point in several ways, such as pace only or tackling only. Each should improve goal difference by a similar amount. Weights that fail are changed |
| Losing a whole line | Costs clearly more in matches than losing one player. If not, the drop out of position gets steeper |
| Full engine | Goals, shots and cards stay in their current range after landings 2 and 3 |

The fifth check matters most and cannot be run before the fast simulation exists. Until then the weights are provisional.

## 8. Critique

- **Weights could be wrong.** They follow football sense, not data. The risk is limited, because the rating does not decide results, but AI clubs would pick and buy by it.
- **The penalty may be too soft.** Only three attributes drop at first, and a centre back at full back loses 1.3 points on average. That is less than the gap between many squads.
- **Results will shift** when selection changes, so recorded test results must be renewed at landings 2 and 3. This is a new input, not tuning of the frozen match settings.
- **Second positions are not in the model.** They would make squads slightly more flexible than the table in section 5 shows.
- **Showing exact ratings leaves no mystery.** Scouting, after PM-3, is where other clubs' players should become uncertain.

## 9. Questions for you

| # | Question | Proposal |
| --- | --- | --- |
| R-1 | Should some players start with a second position? | Yes, about one outfield player in four |
| R-2 | How should ability be shown? | A number from 1 to 20 with one decimal. FM shows stars compared with your own squad, which hides more |
| R-3 | How much should playing out of position hurt? | The moderate rule in section 4, made steeper if matches show it is too soft |

## Appendix: weights and suitability

Left and right share one row. "Once used" gives the planned weights of the attributes that matches do not read yet.

| Position | 5 | 4 | 3 | 2 | 1 | Once used |
| --- | --- | --- | --- | --- | --- | --- |
| **Goalkeeper** | Reflexes, Handling | Positioning, Aerial, One vs One | — | Agility, Decisions, Composure, Anticipation, Throwing, Kicking | Acceleration, Balance, Strength, Passing | Concentration 2 |
| **Full backs** | — | Pace, Stamina, Tackling | Acceleration, Anticipation, Work Rate, Positioning | Agility, Passing, Technique, Dribbling, Decisions, First Touch | Balance, Strength, Heading, Vision, Composure, Aggression | Crossing 3, Marking 3, Concentration 2, Teamwork 2 |
| **Centre back** | Positioning, Tackling | Strength, Heading | Decisions, Anticipation | Pace, Acceleration, Passing, Composure, Aggression | Agility, Balance, Stamina, Technique, Work Rate, First Touch | Marking 5, Concentration 3, Teamwork 1 |
| **Defensive midfielder** | — | Passing, Decisions, Anticipation, Positioning, Tackling | Strength, Stamina, Work Rate | Technique, Vision, Composure, Aggression, First Touch | Pace, Acceleration, Agility, Balance, Long Shots, Heading | Marking 3, Concentration 2, Teamwork 3 |
| **Central midfielder** | Passing | Stamina, Decisions, Vision | Technique, Work Rate, First Touch | Long Shots, Dribbling, Composure, Anticipation, Positioning, Tackling | Pace, Acceleration, Agility, Balance, Strength, Finishing, Aggression | Marking 1, Concentration 1, Teamwork 3 |
| **Wide midfielders** | — | Pace, Acceleration, Stamina, Dribbling | Passing, Technique, Work Rate, First Touch | Agility, Decisions, Vision | Balance, Strength, Finishing, Long Shots, Composure, Anticipation, Positioning, Tackling | Crossing 4, Marking 1, Teamwork 2 |
| **Attacking midfielder** | Vision | Passing, Technique, First Touch | Finishing, Long Shots, Dribbling, Decisions, Composure | Pace, Acceleration, Agility, Balance, Stamina, Anticipation | Work Rate | Teamwork 1 |
| **Wingers** | Pace, Dribbling | Acceleration | Agility, Technique, Finishing, First Touch | Balance, Stamina, Passing, Long Shots, Decisions, Vision, Composure, Anticipation | Work Rate | Crossing 3 |
| **Striker** | Finishing | Pace, Acceleration, Composure, Anticipation | Strength, Dribbling, Heading, First Touch | Agility, Balance, Technique, Long Shots, Decisions | Stamina, Passing, Vision | — |

Suitability in percent. Between keeper and any other position it is 0.

| Main position | LB | RB | CB | DM | CM | LM | RM | AM | LW | RW | ST |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| **LB** | 100 | 60 | 60 | 40 | 30 | 70 | 40 | 20 | 50 | 30 | 10 |
| **RB** | 60 | 100 | 60 | 40 | 30 | 40 | 70 | 20 | 30 | 50 | 10 |
| **CB** | 60 | 60 | 100 | 65 | 40 | 20 | 20 | 15 | 10 | 10 | 15 |
| **DM** | 40 | 40 | 65 | 100 | 85 | 40 | 40 | 50 | 25 | 25 | 10 |
| **CM** | 30 | 30 | 40 | 85 | 100 | 55 | 55 | 75 | 40 | 40 | 25 |
| **LM** | 70 | 40 | 20 | 40 | 55 | 100 | 70 | 55 | 90 | 65 | 35 |
| **RM** | 40 | 70 | 20 | 40 | 55 | 70 | 100 | 55 | 65 | 90 | 35 |
| **AM** | 20 | 20 | 15 | 50 | 75 | 55 | 55 | 100 | 70 | 70 | 60 |
| **LW** | 50 | 30 | 10 | 25 | 40 | 90 | 65 | 70 | 100 | 80 | 60 |
| **RW** | 30 | 50 | 10 | 25 | 40 | 65 | 90 | 70 | 80 | 100 | 60 |
| **ST** | 10 | 10 | 15 | 10 | 25 | 35 | 35 | 60 | 60 | 60 | 100 |

## Version history

| Version | Date | Notes |
| --- | --- | --- |
| 0.1 | December 26, 2026 | First draft, for owner review |
