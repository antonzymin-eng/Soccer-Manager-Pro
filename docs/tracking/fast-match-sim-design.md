# Fast match simulation and player match statistics

**Created:** December 25, 2026 · **Version:** 0.4\
**Status:** DIRECTION APPROVED. The owner approved S-1 to S-4 as recommended on December 25, 2026, and set
S-5 and S-6 the same day. The constants and the spec amendments (phase P0) are not approved yet, and nothing here is implemented.\
**Purpose:** Sets out how career matches should be simulated so that they are quick, score realistically and
produce player statistics good enough for team analysis and scouting.\
**Source:** Owner play findings 10 and 11 in [pm2-owner-play-notes.md](pm2-owner-play-notes.md), and the owner's
analytics requirement of December 25, 2026.\
**Code read at:** `f87c1915`.

## 1. Owner decisions

S-1 to S-4 were approved as recommended on December 25, 2026. S-5 and S-6 are the owner's own
requirements from the same day.

| ID | Question | Decision | What it changes |
| --- | --- | --- | --- |
| S-1 | Should every match nobody watches use the fast sim, **including the owner's own**? | Yes | Amends FR-SN-013b, which sends the managed club's match through the full engine. Interactive career matches are deferred until staff ships (D-11), so until then **no career match would use the full engine**. |
| S-2 | What should both sims be tuned to? | Real football figures, separately for each sim | Replaces the current rule (KD-8 in [league-bootstrap-design.md](league-bootstrap-design.md)) that fits the quick-sim to the full engine. D-17 stops being a blocker for career scores. |
| S-3 | How much match history should a save keep? | Every player's line for every match this season, then season totals only | Approved at an estimate of 0.3 MB a season. S-5 raises that, and S-6 replaces it for the current season. |
| S-4 | When should this be built? | Straight after PM-2, before PM-3's transfer screens | Transfers need statistics to judge players by. The order of the work after PM-3 (D-15) is still open. |
| S-5 | What must the fast sim produce? | **All the advanced analytics used in the real world for player and team analysis and comparison** | The sim records located events, not only totals (F-1, F-2). Section 6 lists the coverage. |
| S-6 | What does S-5 keep in the save? | **Every event of every match for the current season.** When the next season starts, it is tabulated and carried over as history, and the raw events are dropped | About 15 to 21 MB by the end of a season, then roughly 0.2 MB for each past season (section 7). |

## 2. The problem

- **Two sims, two scales.** The managed club's match runs through the full engine, at about 10 goals a match in the
  November 24 capture. The other nine use the quick-sim, at about 2.7. The owner found the score too high in 4 of 5 matches.
- **Time.** One full-engine match took 2:00 to 2:17 in the acceptance run, and at least 3 minutes by the owner's estimate.
- **No statistics from either sim.** The quick-sim draws a score and cards. The full engine publishes pass attempts, but
  no shot, completed-pass or tackle events (#37 section 7.2). Running every match through the full engine would
  therefore cost about 20 minutes a round and still not supply scouting data.

## 3. What was tested

A throwaway prototype ([source](fast-match-sim-prototype.cs.txt)) played 3,800 matches: ten full seasons on ten leagues
from the game's own `LeagueBootstrap`, with the lineups `SquadRating` selects. It ran on .NET 8 on the owner's PC.
The constants were set by hand in two passes. **It shows the approach can work; it does not calibrate it.**
It covers basic statistics only. Player movement, located events and advanced metrics required by S-5 have not been prototyped.

| Per match, both teams | Prototype | Reference |
| --- | ---: | --- |
| Time | 0.48 ms | 10 ms budget (roadmap C1) |
| Goals | 2.73 | about 2.7 |
| Home / draw / away | 42 / 21 / 37% | to be sourced |
| Shots / on target | 22.5 / 7.8 | to be sourced |
| Expected goals | 2.61 | should track goals |
| Passes / completion | 749 / 83% | to be sourced |
| Tackles won / interceptions | 27 / 24 | to be sourced |
| Fouls / yellows / reds | 22.2 / 3.4 / 0.44 | about 22 / 3.5 / 0.25 |

- **It agrees with today's quick-sim across mismatches.** With the home side 3 rating points stronger, the prototype gives
  2.41–0.58 and the quick-sim 2.63–0.58. At equal strength they give 1.15–1.04 and 1.37–1.11.
- **Totals add up.** Player goals equalled the score in every match. Three home clubs' matches (57) were replayed and matched.
- **Attributes show through, imperfectly.** The table gives the average correlation within one season for players with
  900 minutes or more. That is the useful property for scouting: statistics are evidence, not a readout of the attribute.

| Attribute and statistic | Correlation |
| --- | ---: |
| Passing and pass completion, outfield | 0.79 |
| Reflexes and share of shots saved, goalkeepers | 0.58 |
| Finishing and goals per 90, forwards | 0.54 |
| Tackling and tackle success, defenders | 0.51 |
| Finishing and goals above expected, per shot, forwards | 0.36 |

Known faults to fix in the real version: too many red cards, too few draws and too small a home advantage for a real
league, goalkeepers taking shots, and nearly every goal having an assist. Unity will be slower than .NET 8; that is unmeasured.

## 4. Options considered

| Option | Speed | Useful statistics | Verdict |
| --- | --- | --- | --- |
| A. Speed up the full engine and use it for everything | About 39 s a match in the last Linux profile, or about 15 s without the replay records | None until shot, pass and tackle events exist | Rejected for background matches |
| B. Keep today's score draw and share invented statistics among players | Instant | Statistics follow the score; they never explain it | Rejected: weak evidence for scouting |
| **C. Simulate each possession** | About 0.5 ms in the prototype | Score and statistics come from the same events | **Recommended** |

## 5. Design

### F-1. One match record, filled by both sims

The record has three layers. Each layer is calculated from the one above it, so they cannot disagree.

1. **Events.** Every on-ball action and every pressure: time, player, action, start and end position in metres, result,
   body part, how closely the player was pressed, open play or set piece, the receiver, and how many opponents the ball
   went past. Real event data has the same shape: [SPADL](https://socceraction.readthedocs.io/en/stable/documentation/spadl/spadl.html),
   the open format that analysts use, records player, start and end position, action, result and body part. Positions use
   the pitch coordinates of Ball Physics #1.
2. **Player lines.** One line of counts per player per match. Team figures are sums of those lines and of the events.
3. **Metrics.** Rates, models and comparisons, calculated when a screen needs them.

The record sits in a small new assembly below both sims. It cannot live in `match-analytics`, because no sim assembly may
reference that (FR-AN-015). Metric definitions belong to #37, so a statistic means the same whichever sim played the match.
A statistic that a sim cannot supply is marked **not recorded**, never shown as zero.

### F-2. Possession-level fast sim

It replaces the score formula in `RoundResolutionModel` for fast matches. For each match:

1. Take the available eleven and bench after injuries and suspensions, as today.
2. Rate each team's control, pressing, threat and defending from its players, weighted by position.
3. Play about 175 possessions, open play and set pieces. Each is a chain of passes, carries, take-ons, crosses, duels and
   pressures that ends in a shot, a lost ball, a stoppage or a foul.
4. Move all 22 players before every action, which is every second or two of play. Each heads for the place that the
   formation, the phase of play and the ball ask for, and can go no further than their speed and the time elapsed allow.
   Those positions decide who can receive, who presses, which lines a pass breaks and how many opponents it takes out.
5. Choose the players involved by position and attributes, and write the event.
6. Every five minutes, reduce condition by Stamina and Work Rate, consider substitutions, and re-rate the teams.
7. The score is the count of goals scored in those shots, plus own goals.

Statistics are therefore causes of the score, not decoration added afterwards.

**Two core formulas.** The coefficients are prototype values, provisional `[GT]`, and not approved. Attributes are on the
1–20 scale; results are probabilities from 0 to 1.

- **Pass completed:** `P = 1 / (1 + exp(-x))`, where
  `x = 1.62 + 0.07 × (0.6 × Passing + 0.4 × Decisions − 11) + 0.07 × (control − opposing press) + zone`.
  `zone` is +0.45 in the team's own third, 0 in midfield and −0.62 in the final third. *Example:* Passing 14, Decisions 12,
  equal teams, midfield: `x = 1.62 + 0.07 × 2.2 = 1.774`, so `P = 0.855`.
- **Goal from a shot:** `P = min(0.92, xG × exp(0.045 × (S − 11) − 0.035 × (K − 14)))`. For a close-range shot,
  `S = 0.7 × Finishing + 0.3 × Composure`. For the keeper, `K = 0.5 × Reflexes + 0.25 × Handling + 0.25 × One-vs-One`.
  `xG` runs from 0.01 to 0.75. *Example:* xG 0.12, S 14.1 and K 15 give `0.12 × exp(0.1045) = 0.133`.

**Not in the first version:** tactics (careers have no tactics screen yet), formations other than the current default,
injuries during a match, and extra time. The team ratings are where tactics would later act.

### F-3. Repeatability

- Each match has its own SplitMix64 sequence, started from the existing fixture key. Matches in a round can therefore be
  played in any order with the same result (T-SN-CAL-003c).
- No `System.Random` and no clock. Saved numbers are whole numbers; xG is stored in thousandths.
- Playing on from a save must give the same results as never having saved.

### F-4. Who uses the records

- **Fixtures and results:** past scores with scorers (play-test finding 6).
- **Squad and player screens:** appearances, goals, assists, average rating and form.
- **Comparison and analysis screens:** player against player, against the league at that position, and team against team (section 6).
- **Scouting (#32):** attributes of other clubs' players stay hidden behind ranges, while match statistics are public. The
  player judges talent from both.
- **Discipline, injuries and training:** cards and minutes from the record replace today's separate card draw and
  started-or-not flag. Their own rules do not change.

### F-5. The full engine

It remains for the standalone match and for interactive career matches when they arrive. It needs three separate pieces of work:

1. **Find why scoring rose.** Balanced matches averaged 2.70 goals at `95ffc31` (August) and 10.28 at `45d32d1`
   (November). Replaying fixed seeds at commits between the two can narrow down when it changed. This is measurement, so
   the tuning freeze (KD-W1) allows it. Two recorded defects are worth checking first, though neither is shown to be the
   cause: keepers rushing at long shots instead of diving, and formation slots moving only about a tenth as far as the ball.
2. **Publish the events of F-1** so it can fill the same record. #37 section 7.2 lists the first of them: shots, completed
   passes, tackles and saves.
3. **Speed.** About 24 of 39 seconds in the last Linux profile went on per-tick saving and hashing. Skipping that for
   unwatched matches needs an amendment to #16. Under S-1 this stops being urgent.

## 6. Analytics coverage

**Source** says how a figure is made: **E** counted from events, **M** calculated by a model over events, **P** estimated by a
physical model on top of the simulated movement. **Main drivers** are the attributes that must show through in the
figure. Without a driver a statistic would be noise, so each one needs at least one.

### 6.1 Players

| Area | Statistics | Source | Main drivers |
| --- | --- | --- | --- |
| Shooting | goals, shots, on target, blocked, distance, body part, big chances and misses, goals from set pieces and penalties, conversion | E | Finishing, Long Shots, Heading, Composure |
| Shot quality | xG, non-penalty xG, xG per shot, post-shot xG, goals minus xG | M | Positioning, Anticipation, Finishing |
| Creating | assists, key passes, big chances created, passes into the box, through balls, crosses and accuracy, shot-creating and goal-creating actions | E | Vision, Passing, Crossing |
| Creation quality | xA, xG chain, xG build-up | M | Vision, Decisions |
| Passing | attempts and completion by short, medium and long, by third and under pressure; progressive passes, passes into the final third, switches, line-breaking passes, opponents bypassed, long balls | E | Passing, Technique, Decisions |
| Passing skill | pass completion above expected | M | Passing |
| Carrying and dribbling | carries, carry distance, progressive carries, carries into the final third and the box, take-ons and success, dispossessed, miscontrols, fouls won | E | Dribbling, Pace, Agility, First Touch |
| Receiving | touches by area, touches in the box, progressive passes received, receptions between the lines and under pressure, offsides | E | Positioning, Anticipation, First Touch |
| Off-ball runs | runs by type (in behind, overlap, underlap, into the box, support, dropping off), runs found by a pass, runs leading to a shot | E | Anticipation, Pace, Work Rate |
| Defending | tackles and success, by third; interceptions, blocks, clearances, recoveries, ground and aerial duels, times dribbled past, fouls, cards, errors leading to a shot | E | Tackling, Marking, Heading, Strength |
| Pressing | pressures, by third, pressures that win the ball, counter-pressures | E | Work Rate, Aggression, Stamina |
| Ball value | expected threat added by passes and carries, total action value | M | Decisions, Passing, Dribbling |
| Goalkeeping | saves, save share, post-shot xG faced, goals prevented, crosses claimed, punches, sweeper actions and their distance, distribution by length, launch share | E, M | Reflexes, Handling, Aerial, One-vs-One, Kicking |
| Physical | distance, high-speed distance (20–25 km/h), sprint distance (above 25 km/h), sprints, top speed, accelerations | P | Pace, Acceleration, Stamina, Work Rate |
| Summary | minutes, position played, match rating 0.0 to 10.0, form | E, M | all |

### 6.2 Teams

| Area | Statistics | Source |
| --- | --- | --- |
| Results | xG for and against, xG difference, expected points, results by game state (leading, level, behind) and by 15 minutes | E, M |
| Control | possession, field tilt, final-third and box entries, passes per possession, tempo, directness | E |
| Building up | sequences of ten or more passes, build-up attacks, direct attacks, fast breaks, share of attacks by left, centre and right | E |
| Pressing | PPDA, high turnovers and the shots and goals they lead to, average height of defensive actions | E |
| Set pieces | corners, free kicks and throw-ins: shots, xG and goals, for and against | E, M |
| Shape | average positions, pass network, team width and depth, heatmaps, shot maps, pass maps | E |

### 6.3 Comparison

- **Per 90 minutes**, with minutes always shown. Players below a minimum, provisionally 900 minutes, are marked as a small sample.
- **Percentile among players in the same position group**, in the same league and season.
- **Adjusted for possession** for defensive counts, because a team without the ball has more chances to defend.
- **Role profiles**, similar-player search, trends over matches, and home, away and opponent-strength splits.
- **Team rank and league average** beside every team figure.

### 6.4 Definitions to fix

Data companies define some of these differently, so #37 must name one definition for each before building. The proposed
starting point is [Opta's published definitions](https://theanalyst.com/articles/opta-football-stats-definitions). Two examples:

- **Progressive pass:** a completed pass in the attacking two-thirds that moves the ball at least 25% closer to goal.
  *Example:* attacking the goal at x = 105 m, a pass from (60, 34) to (80, 34) cuts the distance from 45 m to 25 m. That
  is 44% closer, so it counts.
- **PPDA (passes allowed per defensive action):** opponent passes outside the pressing team's own defensive third, divided
  by the pressing team's fouls, tackles, interceptions, challenges and blocked passes there. It has no upper limit; with no
  defensive actions it is not recorded. *Example:* 240 passes and 24 actions give 10.0. Lower means a stronger press.

**Field tilt** has no agreed definition. The proposal is a team's share of both teams' completed final-third passes. The
speed bands above follow [SkillCorner's](https://skillcorner.com/articles/skillcorner-open-data-4-visualising-off-ball-runs).

### 6.5 Limits

- **Movement is in steps, not continuous.** Most published statistics, such as expected goals, progressive passes and PPDA,
  come from event data: a list of actions with their positions. The fast sim produces that list directly. Clubs also buy
  tracking data, which records every player many times a second. The fast sim places the players once per action instead, so
  runs, spacing and control of space are known at each action but not between them.
- **Physical figures are partly modelled.** Movement between actions gives a base distance. Running that starts and ends
  between two actions is missed, so a model adds it from position, condition, Work Rate and Stamina. The screens should say so.
- **Model values need fitting to this game.** xG, xA, expected threat and action value use fixed tables, fitted once on
  generated leagues and then locked. They must use only what an analyst could see, never the shooter's hidden attributes.
- **Some attributes may show in no statistic,** such as Concentration, Teamwork and Balance. P0 must give each a driver or accept that only scouting reveals it.

## 7. Saves

Estimates for one season of 380 matches, before compression:

| Kept during the season | Size |
| --- | ---: |
| Every event: 380 matches × 2,000 to 3,000 events × 16 bytes | 12 to 18 MB |
| Player lines: about 11,400, at about 120 bytes | 1.4 MB |
| Positions of all 22 players at every shot: about 25 shots a match, 4 bytes a player | 0.8 MB |
| Shot details, at 20 bytes, and season touch maps | 0.3 MB |
| **Total by the end of a season** | **about 15 to 21 MB** |

- The owner's save is 0.12 MB today. Football Manager saves shared online are around 100 to 165 MB, and long careers are
  reported at 500 MB to more than 1 GB. These are players' figures; no official average was found.
- **At the start of the next season** the data is tabulated: season totals for every player and team, touch maps, and results
  with scorers. That is roughly 0.2 MB a season, so about 4 MB after 20 seasons. The raw events are then dropped.
- Positions between shots are used to work out statistics and are not saved. Keeping them would add about 70 to 100 MB a season.
- **Size grows with the number of leagues.** Ten leagues at full detail would need roughly 150 to 210 MB. When more leagues are
  added (#43), decide again which ones keep every event.
- Every autosave writes the whole file, so saving time must be measured in the Unity player.
- The season save format version rises. Existing careers would stop loading, which D-10 allows for now. **The owner's
  current test career would be lost.**

## 8. Order of work

| Phase | Content | Done when |
| --- | --- | --- |
| P0 | Owner decisions (done December 25); amend #30 (FR-SN-013a, 013b, section 3.4.1) and #37 (its two permitted inputs, its no-saving rule FR-AN-020, and a definition for every metric in section 6); source the real-football reference figures | Text approved |
| P1 | Match record, season totals and saving, with the existing quick-sim supplying only goals and cards | Save and resume tests pass |
| P2 | Possession sim with located events beside the current one, switched off | Section 9 checks pass for every **E** statistic |
| P3 | The models: xG, xA, expected threat, action value, goals prevented, physical output, ratings | Section 9 checks pass for every **M** and **P** statistic |
| P4 | Switch careers to it; past scores and basic player statistics appear in the client | Owner plays five matchdays |
| P5 | Player comparison, team analysis, shot maps, heatmaps and pass networks in the client | Owner can compare two players and prepare for an opponent |
| P6 | Full engine: find the scoring cause, add events, fill the same record | Both sims pass the same checks |

P1 to P5 do not depend on P6. PM-3's transfer screens need P1 to P4 and the player comparison from P5.

## 9. Checks before it is switched on

The bands are set in P0, before calibration, and measured on leagues not used for tuning.

1. **Realism:** every statistic in section 6 falls inside a sourced band, for the league and for each position group. One that
   cannot be sourced is listed as unverified, not passed.
2. **Strength:** goals for and against by rating gap fall inside bands sourced from real leagues.
3. **Signal:** every player statistic correlates with its main drivers, and repeats from one half of a season to the other,
   within set limits. Tests cover home and away teams separately. Too high would give hidden attributes away; too low
   would make the statistics useless.
4. **Consistency:** player lines sum to the score, minutes are right after substitutions and red cards, and shots on
   target equal saves plus goals plus shots cleared off the line. Every line and team figure can be rebuilt from the events.
5. **Repeatability:** any match order, and save then resume, give identical records.
6. **Speed:** 10 ms a match or less in the Unity player on the owner's PC, so a round takes about a tenth of a second. The
   prototype's 0.48 ms does not include player movement or located events, so this must be measured again.
7. **Coverage:** an automatic check fails if any statistic in section 6 is missing or always zero.

## 10. Risks

- **Two sims can drift apart.** They share one record and one set of checks, but a team could still do better in one than the
  other. This matters once a player can choose to watch or skip a match.
- **Players may feel their choices do not matter** until tactics feed the fast sim. Careers have no tactics today, so nothing is lost now.
- **More numbers to tune.** Calibration must use a fixed set of targets, not taste.
- **S-5 makes this a much larger job than the first draft.** The phases let basic statistics reach careers before every screen is built.
- **Too much on screen.** Hundreds of figures can hide the useful ones. Screens should lead with a few per position and keep the rest one step away.

## Version history

| Version | Date | Change |
| --- | --- | --- |
| 0.4 | December 25, 2026 | S-6 decided: every event of the current season is kept, then tabulated. All 22 players now move before each action. Save estimate and limits rewritten. |
| 0.3 | December 25, 2026 | Added S-5 (full real-world analytics) and proposed S-6. New section 6 (coverage), located events, larger save estimate and extra phases. |
| 0.2 | December 25, 2026 | Recorded the owner's approval of S-1 to S-4. |
| 0.1 | December 25, 2026 | First draft, with prototype results. |
