# Player rating and positions: design proposal

**Created:** December 26, 2026 · **Version:** 0.8\
**Status:** DIRECTION SET by the owner on December 26, 2026 (section 10). The exact rules were approved on December 28, 2026, in the [amendment draft](position-rating-amendment-draft.md), which wins where the two differ. Part 1 is being built.\
**Purpose:** Gives the game one answer to "how good is this player in this position?", used by team selection, growth, AI clubs, prices and screens.\
**Based on:** design 1 of the [game design map](game-design-map.md); gaps G028, G065 and G066 in the [gap analysis](football-manager-gap-analysis.md#7-gap-register).
Figures come from a [rough model](evidence/position-rating-model-20261226/README.md), not from the game.

## 1. In short

- **Twelve positions** replace four, so a left back and a right back are no longer the same thing.
- **One rating for each player in each position,** using only the attributes that matter there. You see it as stars.
- **Almost every outfield player knows at least one other position.**
- **Playing out of position weakens all his mental attributes,** in the rating and in the match. A big change can also hurt his morale.
- **Teams are picked for the formation they play,** as the best eleven overall.
- **The weights are my judgement.** Section 8 says how they get checked.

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

**Each player has his own familiarity with every position,** from 0% to 100%. It is stored with him, so training and matches can raise it later. It is made in two steps:

1. **What his main position teaches him.** A centre back starts with 100% at CB, 65% at DM, 60% at either full-back place and 15% at ST. The full table is in the appendix.
2. **What he has learned himself.** Most outfield players start with one to three nearby positions raised to between 75% and 95%, so two centre backs can differ.

| Other positions an outfield player knows (75% or more) | None | One | Two | Three or more |
| --- | ---: | ---: | ---: | ---: |
| Share of players in the model | 3% | 26% | 35% | 36% |

Keepers know only their own position.

## 4. The rating

`rating = sum(weight × attribute) ÷ sum(weights)`

Each position has its own weights from 0 to 5. A centre back's highest are Positioning and Tackling (5), then Strength and Heading (4).

**Away from his position, all his mental attributes drop,** by up to half: Decisions, Vision, Composure, Anticipation, Work Rate, Aggression, Positioning, Concentration and Teamwork (the last two once matches use them).
His physical and technical attributes, such as pace, passing and heading, are unchanged.

`mental attribute used = attribute × (50% + 50% × familiarity)`

*Example:* a centre back has 10 in everything, except 15 in Tackling, Positioning, Strength and Heading.

| Used at | Familiarity | Positioning counts as | Rating |
| --- | ---: | ---: | ---: |
| CB | 100% | 15.0 | **12.3** |
| DM | 65% | 12.4 | 10.4 |
| LB | 60% | 12.0 | 10.3 |
| ST | 15% | 8.6 | 9.6 |

At CB the weights add up to 40. Those four attributes hold 18 of the 40 and are 5 points above the rest, so the rating is 10 + 5 × 18 ÷ 40 = 12.25.

**An attribute counts only once matches use it.** Match code does not read Crossing, Marking, Concentration or Teamwork today, so they start with no weight. Otherwise you could pay for a
great marker who defends no better. Their planned weights switch on when the simulation used in careers reads them.

**What the rating is not:** it never decides a result. Matches use the attributes. The rating only predicts how useful they are.

**Players' overall level** is the rating in his main position. #28's ability becomes this same number on its existing 0 to 10,000 scale, so there is one rating, not two.

**On screen, ability is shown as half a star to five stars,** as the [art direction](../design/art/art-direction-v1.md) already plans. Attributes stay as numbers from 1 to 20.

- Three stars is the average of your current best eleven, and one star is 1.5 rating points. The same player shows fewer stars at a stronger club.
- The team page shows stars for the place he is put in. Lists show them for his main position.
- Exact ratings appear nowhere, and lists sort by whole or half stars, so the hidden number does not leak. Prices on screen are rounded for the same reason.

| Stars in your own squad (model) | 1 to 1.5 | 2 | 2.5 | 3 | 3.5 | 4 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| First eleven | 0% | 2% | 21% | 43% | 29% | 5% |
| Everyone else | 20% | 40% | 30% | 9% | 1% | 0% |

With the exact rules of the amendment draft, players are closer together: 56% of the first eleven show three stars, and nearly everyone else two to three.

A typical starter at a club 3 rating points stronger shows five stars, and at one 3 points weaker he shows one.

## 5. Picking the team

1. Every available player is rated for each of the eleven places in the formation.
2. The game picks the eleven with the highest total. Ties are settled by a fixed order, so the same squad always gives the same team.
3. The bench is one keeper, at least one player from each outfield group, then the best left over.

| Check on 600 invented squads | 4-4-2 | 4-3-3 | 4-2-3-1 |
| --- | ---: | ---: | ---: |
| Team rating, best eleven overall | 11.58 | 11.61 | 11.56 |
| Filling one place at a time | 11.45 | 11.45 | 11.41 |
| Today's choice, always for a 4-4-2 | 11.07 | 11.01 | 10.93 |
| Players used away from their main position | 2.1 | 2.1 | 3.3 |
| Starters below 70% familiarity | 4% | 2% | 2% |

Most of those moves are small, such as a left midfielder on the left wing. "Best" here is judged by the new rating itself, so the table shows a difference in choice, not extra wins.

**A missing line no longer stops a team.** Someone else fills in and the team gets weaker. With no centre backs at all the model's eleven drops by only 0.3, which looks too forgiving; see section 8.
Today a banned player can be brought back when nobody else plays in his line. That would stop: unavailable players come back only if too few others are left to fill the matchday squad. If no keeper is fit, an outfield player goes in goal, at a rating of about 5. That part waits for the fast simulation: until then one keeper still comes back early.

This rule picks AI teams, and yours until you change it. Your own choices belong to design 2 and always win.

## 6. Morale

**Starting a match in a place he hardly knows can upset a player.** Below 70% familiarity he minds; from 70% up he does not.

`morale hit = (70 − familiarity) ÷ 10 × reaction`, in points out of 100, where `reaction = 2 − relationship − man management`

Relationship and man management both run from 0 to 1, and 0.5 is neutral. Man management is the manager's attribute from 1 to 20, divided by 20, so 10 is neutral. So the reaction is 1 for a neutral manager, near 0 for a trusted one who handles people well, and near 2 for the opposite.

| Morale lost, in points out of 100 | One match | Five weeks in a row |
| --- | ---: | ---: |
| Centre back up front, good manager and relationship (0.9 each) | 1 | 3 |
| Centre back up front, neutral | 6 | 15 |
| Centre back up front, poor (0.1 each) | 10 | 20, the limit |
| Left back on the left wing, neutral | 2 | 5 |
| Centre back at left back, neutral | 1 | 2 |
| Central midfielder in defensive midfield | 0 | 0 |

*Example:* a centre back up front has 15% familiarity. With a neutral manager he loses (70 − 15) ÷ 10 × 1 = 5.5 points.
In the [morale design](morale-reasons-design.md), losing a match as favourites costs about the same. The hit fades by 5% a day.

**It becomes one more remembered reason** in the morale design, with its own name, so a player can say why he is unhappy. The same rule applies at every club.

**Three pieces are missing:**

| Piece | Today | Proposed owner |
| --- | --- | --- |
| The player's relationship with his manager | Nobody owns it. #33 covers players with each other, and Living World (#22) covers the manager with people who are not players | #33, linked to the manager's person ID so it ends when either leaves |
| Man management | #34 staff have Motivating and Discipline, but no such attribute, and managers have no attributes yet | #34: one attribute from 1 to 20 for every manager and staff member, your own manager included |
| Morale changing results | No approved design does this | Design 6 in the map |

**Timing:** this lands with morale, after PM-3. Until then only the mental drop applies. Match records must store each player's position and his familiarity that day; the [fast simulation design](fast-match-sim-design.md) stores both.
Morale comes before staff in the map's order after PM-3, so the attribute for managers must arrive with morale, not wait for the rest of #34.

## 7. What changes elsewhere

| Part | Change |
| --- | --- |
| #27 Player data | Owns positions, weights, familiarity, the rating and the selection rule. New players are created for one of the twelve positions, each as strong as the others on average, with one strength and one weakness each. Keepers get low outfield skills, outfield players low keeping skills |
| #28 Growth | Uses the #27 rating as its ability. Replacements keep the exact position |
| #30 Season | Its rules for short squads get simpler. Transfers still refuse to leave a club without cover in each group |
| Match engine and fast simulation | Both turn the formation into positions and lower the mental attributes by the same #27 rule at kick-off |
| Old quick simulation | Keeps its plain average until the fast simulation replaces it |
| #31 Prices | Read the new rating from landing 1 (R-7). The other price changes stay in PM-3 part 2 |
| #33 Morale, #34 Staff | The morale rule in section 6, with design 6 |
| Screens | Stars replace the ability number shown today |

**Effect on the youth and growth design:** its tables in rating points keep their meaning, but the model behind them used the plain average and must be run again before Y2.
Attributes with no weight in a position cost nothing under this rating. That design must say how they change, or a striker's tackling would never move, or would rise for free.

**Later:** players learn positions by training and playing there. Roles such as poacher (G031) could adjust the weights. Height, build and preferred foot (S-13) can adjust the rating. Form, morale and tiredness (S-08) join the same kick-off step.

### Order of work

| Landing | Content |
| --- | --- |
| 1 | Positions, familiarity, rating, player creation, save format, prices, stars on the existing screens, team selection for a 4-4-2, bench and short-squad rules |
| 2 | The kick-off step in the full engine. The fast simulation uses it from its first version |

The formation really played comes with design 2, because no career can choose one before then.

Careers saved before landing 1 will not load. That is allowed until release readiness (D-10). Requirements to amend include FR-SQ-007, 008, 012 to 014 and 026 in #27,
FR-PG-010 and §3.1.2 to §3.2 in #28, F9 and the availability rules in #30, and rules KD-L1 to KD-L3 of the lineup design. The exact text is in the [amendment draft](position-rating-amendment-draft.md), which lists where it differs from this design.

## 8. How we will know it works

| Check | Pass |
| --- | --- |
| Same squad, any listing order | Same eleven |
| Average new player | Rates the same in every position, within 0.2 |
| A stronger attribute with weight | Never lowers a rating |
| Outfield players better somewhere else | By a quarter of a point: under 10% (6.9% in the [later check](evidence/position-rating-amendment-20261228/README.md)). By half a star: under 2% (0.5%). By any amount it is 15% |
| Outfield players who know another position | At least 95% |
| Automatic teams | Under 5% of starters below 70% familiarity when nobody is missing |
| **Weights predict results** | In the fast simulation, raise one position by a rating point in several ways, such as pace only or tackling only. Each should improve goal difference by a similar amount. Weights that fail are changed |
| Losing a whole line | Costs clearly more in matches than losing one player. If not, the drop out of position gets steeper |
| Full engine | Goals, shots and cards stay in their current range after both landings |

The check that weights predict results matters most and cannot be run before the fast simulation exists. Until then the weights are provisional.

## 9. Critique

- **Weights could be wrong.** They follow football sense, not data. The risk is limited, because the rating does not decide results, but AI clubs would pick and buy by it.
- **The penalty may still be too soft for places that lean on physical skills.** A centre back loses about 1.5 rating points, or one star, at full back and 2.4 up front.
- **Lower Aggression has a side effect.** Players out of position may commit fewer fouls, not more. Matches must show whether that looks right.
- **Stars hide small differences.** Two players half a star apart can be almost equal, and stars shift as your own team improves. FM works the same way.
- **Results will shift** when selection changes, so recorded test results must be renewed at both landings. This is a new input, not tuning of the frozen match settings.
- **Stars for other clubs' players are exact until scouting exists.** After PM-3 they should become a range.
- **The morale numbers have not been tried in a season.** They are sized against the effect of a defeat in the morale design, which no season has tested.

## 10. Owner decisions

Given on December 26, 2026.

| ID | Decision | Section |
| --- | --- | --- |
| R-1 | Almost all players have some familiarity with one or more positions besides their own | 3 |
| R-2 | Ability is shown as stars | 4 |
| R-3 | Playing out of position affects all mental attributes | 4 |
| R-4 | It also affects morale, above all after a drastic change, depending on the player's relationship with the manager and the manager's man management | 6 |
| R-5 | Every manager and staff member has man management as one of his attributes | 6 |
| R-6 | New players vary within their position. A shorter centre back is weaker in the air but still a good centre back. Given December 28, 2026 | 7 |
| R-7 | Prices use this rating from the first landing. Given December 28, 2026 | 7 |

**Can wait for design 6:** the starting value for your own manager, and whether experience improves it. I lean towards a background you choose, then experience.

## Appendix: weights and starting familiarity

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

Starting familiarity in percent, before what he has learned himself. Between keeper and any other position it is 0.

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
| 0.8 | December 28, 2026 | The amendment draft is approved (D-25). |
| 0.7 | December 28, 2026 | Newer star figures noted, and rounded prices, after the second review. |
| 0.6 | December 28, 2026 | Two landings instead of three, after the first review of the amendment draft. |
| 0.5 | December 28, 2026 | Owner's answers R-6 and R-7. The check on players better elsewhere measures the gap. |
| 0.4 | December 28, 2026 | Links the amendment draft. No rule changed. |
| 0.3 | December 26, 2026 | Man management is an attribute of every manager and staff member. |
| 0.2 | December 26, 2026 | Owner's answers: familiarity with other positions for almost everyone, all mental attributes drop, morale effect, stars. Model re-run. |
| 0.1 | December 26, 2026 | First draft, for owner review |
