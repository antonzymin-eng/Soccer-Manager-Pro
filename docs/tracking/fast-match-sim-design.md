# Fast match simulation and player match statistics

**Created:** December 25, 2026 · **Version:** 0.7\
**Status:** DIRECTION APPROVED. The owner approved S-1 to S-4 as recommended on December 25, 2026, and set
S-5 to S-10 and S-12 to S-15 the same day. S-11 is open. The constants and the spec amendments (phase P0) are not approved yet, and nothing here is implemented.\
**Purpose:** Sets out how career matches should be simulated so that they are quick, score realistically and
produce player statistics good enough for team analysis and scouting.\
**Source:** Owner play findings 10 and 11 in [pm2-owner-play-notes.md](pm2-owner-play-notes.md), and the owner's
analytics requirement of December 25, 2026.\
**Code read at:** `f87c1915`.

## 1. Owner decisions

S-1 to S-4 were approved as recommended on December 25, 2026. S-5 to S-10 and S-12 to S-14 are the owner's own
requirements from the same day, and S-15 was approved then too; how each is met is a proposal. S-11 is waiting for the owner.

| ID | Question | Decision | What it changes |
| --- | --- | --- | --- |
| S-1 | Should every match nobody watches use the fast sim, **including the owner's own**? | Yes | Amends FR-SN-013b, which sends the managed club's match through the full engine. Interactive career matches are deferred until staff ships (D-11), so until then **no career match would use the full engine**. |
| S-2 | What should both sims be tuned to? | Real football figures, separately for each sim | Replaces the current rule (KD-8 in [league-bootstrap-design.md](league-bootstrap-design.md)) that fits the quick-sim to the full engine. D-17 stops being a blocker for career scores. |
| S-3 | How much match history should a save keep? | Every player's line for every match this season, then season totals only | Approved at an estimate of 0.3 MB a season. S-5 raises that, and S-6 replaces it for the current season. |
| S-4 | When should this be built? | Straight after PM-2, before PM-3's transfer screens | Transfers need statistics to judge players by. The order of the work after PM-3 (D-15) is still open. |
| S-5 | What must the fast sim produce? | **All the advanced analytics used in the real world for player and team analysis and comparison** | The sim records located events, not only totals (F-1, F-2). Section 6 lists the coverage. |
| S-6 | What does S-5 keep in the save? | **Every event of every match for the current season** | About 6.5 MB a league by the end of a season, compressed (section 7). S-10 sets how long it is kept. |
| S-7 | How close must the fast sim be to the full engine? | **Very close, in both results and data**, whatever form the design takes | Both sims share one record, one set of manager decisions and one set of targets, and are compared directly (F-5, section 9). |
| S-8 | Should teams react during a match? | **Yes.** Formation and behaviour change with the score, with what is at stake in the league, and with results elsewhere | Matches that overlap are played side by side (F-3). Managers decide from the live table (F-2a). |
| S-9 | Which clubs keep full data? | **Every club** | The managed club gets no special treatment. |
| S-10 | How long is match data kept? | **Between five and ten seasons**, so that 20 to 30 active leagues stay practical. After that, season totals and an analyst report remain. When a player retires, only his season totals remain | Section 7 proposes ten seasons: the newest five in full, the older five in a lighter form. |
| S-11 | Does time pass within a day? | **Open.** Proposal: yes, on days that need it | F-6: kick-off times now, transfer deadline day with PM-3. |
| S-12 | Does the manager shape how a team plays? | **Yes.** Each manager's style and preferences affect the team during a match | F-2a. |
| S-13 | How can a footballer's past form be looked up? | An **analytics agency**, reached through scouting, supplies his past data and analyst reports on his best and worst points, including reports from past seasons | F-7. |
| S-14 | What does a manager keep when changing clubs? | **A personal shortlist**, which the new club's scouts can be asked to update | F-8. |
| S-15 | Are rival managers people who move between clubs? | **Yes** | F-9. A style belongs to the manager and leaves with him, and S-14 covers every manager. #54 rules this out today (FR-MC-020 and 021), so it needs an amendment. |

S-2 and S-7 fit together only once the full engine scores realistically. It averages about 10 goals a match today, so
**the fast sim must not copy it.** Both are tuned to real football, and the engine's fault is fixed before they are compared.

## 2. The problem

- **Two sims, two scales.** The managed club's match runs through the full engine, at about 10 goals a match in the
  November 24 capture. The other nine use the quick-sim, at about 2.7. The owner found the score too high in 4 of 5 matches.
- **Time.** One full-engine match took 2:00 to 2:17 in the acceptance run, and at least 3 minutes by the owner's estimate.
- **No statistics from either sim.** The quick-sim draws a score and cards. The full engine publishes pass attempts, but
  no shot, completed-pass or tackle events (#37 section 7.2). Running every match through the full engine would
  therefore cost about 20 minutes a round and still not supply scouting data.

## 3. What was tested

Two throwaway prototypes ran on .NET 8 on the owner's PC, with leagues from the game's own `LeagueBootstrap`.
**They show that the approach can work; they do not calibrate it.**

- **First** ([source](fast-match-sim-prototype.cs.txt)): possessions without movement. It gave 0.48 ms a match, 2.73 goals, and
  scores close to today's quick-sim across mismatches. The owner judged its design too thin, and the second replaces it.
- **Second** ([source](fast-match-sim-prototype-2.cs.txt)): the design in section 5. Twenty-two players move twice a second for the
  whole match, every action has a position, and managers react. Its constants were set by hand in about a dozen passes.

The table below comes from 2,280 matches on six leagues that were not used for tuning. The analytics and the league-reaction figures
also come from unused leagues. The style, speed and size figures come from a league that was used for tuning.

| Per match, both teams | Second prototype | Reference |
| --- | ---: | --- |
| Goals, home and away | 1.46 and 1.25 | about 2.7 in total |
| Home / draw / away | 42 / 26 / 32% | to be sourced |
| Shots / on target / xG | 27.8 / 9.2 / 2.64 | to be sourced |
| Passes / completion | 910 / 84% | to be sourced |
| Progressive passes | 145 | to be sourced |
| Tackles won / interceptions | 22 / 22 | to be sourced |
| Fouls / yellows / reds | 20.3 / 2.6 / 0.17 | about 22 / 3.5 / 0.25 |
| Distance run by each team's outfield players | 102 km | to be sourced |
| Events recorded | 2,330 | 2,000 to 3,000 estimated |

### Playing styles

Each club was given one of the game's five existing tactic presets, chosen from its squad. To find what a style is worth on
its own, the same squad played on both sides, with one style against Balanced, 200 times each.

| Preset | xG for and against | Points a match | Possession |
| --- | ---: | ---: | ---: |
| Park the Bus | 0.94 and 0.77 | 1.45 | 52% |
| Counter Attack | 1.31 and 1.01 | 1.64 | 47% |
| Balanced | 1.31 and 1.31 | 1.34 | 50% |
| Possession | 1.20 and 1.40 | 1.14 | 54% |
| Gegenpress | 1.78 and 1.27 | 1.58 | 48% |

Points carry a margin of about ±0.2. This test found a fault that league averages had hidden: at one stage the league showed
2.7 goals and sensible results, while Park the Bus created 0.07 xG a match and Gegenpress almost 3. It is now a required check.

### Reacting to the league

The same 433 matches, all level after 70 minutes, were continued four times with different news about what the home club needed.

| Home club's situation | Won / drew / lost | Goals for and against after 70 minutes |
| --- | ---: | ---: |
| Nothing at stake | 24 / 57 / 19% | 0.35 and 0.28 |
| A draw is enough | 24 / 57 / 18% | 0.37 and 0.27 |
| Must win to stay up | 32 / 45 / 22% | 0.58 and 0.42 |
| Already safe whatever happens | 18 / 67 / 16% | 0.24 and 0.22 |

Desperate teams win more often and take more risk, and safe teams ease off. **"A draw is enough" changed almost nothing**,
which is a gap to fix.

### Managers

The game's three existing manager characters were compared from the same positions. Each match was identical for an hour; then only the home
manager's character changed.

| Home team after 60 minutes | Aggressive: xG for, goals against | Pragmatic | Balanced |
| --- | ---: | ---: | ---: |
| One goal down (312 matches) | 0.53, 0.48 | 0.40, 0.47 | 0.46, 0.49 |
| One goal up (356 matches) | 0.56, 0.49 | 0.45, 0.39 | 0.48, 0.42 |

An aggressive manager creates more when behind, and avoided defeat in 29% of those matches against 21% for a pragmatic one. When ahead he concedes
more, but the lead was held in 75 to 77% of matches with all three. The existing characters differ only in aggression, caution and
patience, so S-12 needs more than they offer (F-2a).

### Analytics

Correlations are the average within one season, for players with 900 minutes or more. **Half to half** compares odd rounds with
even rounds. It shows whether a figure says something lasting.

| Statistic | With its main attribute | Half to half |
| --- | ---: | ---: |
| Pass completion above expected, and Passing | 0.69 | 0.83 |
| Tackle success, and Tackling (defenders) | 0.58 | 0.27 |
| Pressures per 90, and Work Rate (midfielders) | 0.59 | 0.93 |
| Take-on success, and Dribbling (midfielders) | 0.50 | 0.26 |
| Goals per 90, and Finishing (forwards) | 0.37 | 0.93 |
| Goals minus xG per shot, and Finishing (forwards) | 0.28 | 0.02 |
| Interceptions per 90, and Anticipation (defenders) | 0.03 | 0.55 |

Team styles repeat well from half to half: possession 0.95, PPDA 0.86, field tilt 0.91.

### Speed, size and repeatability

- **21 to 27 ms a match** on one core, so about a quarter of a second for a round. A full season took 3.9 seconds on six cores.
- **14.1 MB of events a season**, or 9.0 MB with each match compressed separately. Opening one stored match took 0.2 ms.
- **5.9 MB with a tighter layout,** measured later on one season of 380 matches: positions to 10 cm, times and positions stored as changes, each
  match still compressed separately. The old layout gave 9.6 MB for the same matches.
- A season gave an identical fingerprint on one core and on six. The final day, played in reverse order, was also identical.

### Known faults

- Interceptions ignore Anticipation, and goals above xG do not repeat.
- Possession differs too little between styles, and the Possession preset earns the fewest points.
- Line-ups never rotate, which makes the half-to-half figures look better than they will be.
- There are no own goals and no injuries during a match.
- Unity's speed is unmeasured. The full engine was not compared, because its scoring is not usable yet.

## 4. Options considered

| Option | Speed | Useful statistics | Verdict |
| --- | --- | --- | --- |
| A. Speed up the full engine and use it for everything | About 39 s a match in the last Linux profile, or about 15 s without the replay records | None until shot, pass and tackle events exist | Rejected for background matches |
| B. Keep today's score draw and share invented statistics among players | Instant | Statistics follow the score; they never explain it | Rejected: weak evidence for scouting |
| C. Simulate possessions without movement | 0.5 ms | Totals only; positions would be guesses | Rejected: too thin for S-5 |
| **D. Move every player twice a second, with outcomes from tuned probabilities** | 21 to 27 ms | Score, positions and statistics come from the same events | **Recommended** |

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

### F-2. The fast sim

It replaces the score formula in `RoundResolutionModel` for fast matches. The full engine simulates the ball's flight, body
movement and contact 60 times a second. The fast sim keeps the players, the positions and the decisions, but takes the result
of each action from a tuned probability. That is where the time is saved.

1. Take the available eleven and bench after injuries and suspensions, as today, and place them in the club's formation.
2. **Move all 22 players twice a second for the whole match**, whether or not anything happens to the ball. Each heads for the place
   that formation, phase of play, ball, line height and marking ask for. Pace, Acceleration and condition limit how far they get.
   Attackers make runs behind the defence, held back by the offside line.
3. The player on the ball looks at who is really free. Each option is weighed by the chance of completing it (distance, defenders
   in the way, pressure, skill) and by what it gains, coloured by the team's style.
4. Work out the result from the positions and attributes, and write the event. Tackles, crosses, corners, free kicks,
   penalties, throw-ins and offsides all have their own rules.
5. Every five minutes, managers decide (F-2a). Substitutions follow tiredness and the plan.
6. The score is the count of goals scored in those shots, plus own goals.

Statistics are therefore causes of the score, not decoration added afterwards.

**Two core formulas.** The coefficients are prototype values, provisional `[GT]`, and not approved. Attributes are on the
1–20 scale; results are probabilities from 0 to 1. Condition scales each attribute between 0.82 and 1; the examples use fresh players.

- **Pass completed:** `P = 1 / (1 + exp(-x))`, where
  `x = 2.35 + 0.08 × (0.55 × Passing + 0.2 × Technique + 0.25 × Vision − 11) + 0.26 × min(space, 6) − 0.052 × length − lane − pressure`.
  `space` is metres from the receiver to the nearest opponent, and `length` is 3.5 to 58 m. `lane` is
  `0.78 × max(0, 2.2 − metres from the nearest defender to the pass line)`, or 0.30 for passes over 32 m, and `pressure` applies when an opponent is within 3 m
  of the passer. Smaller terms for home side, through balls and the receiver's touch are in the source. *Example:* skill 13, space
  4 m, length 20 m, clear lane and no pressure give `x = 2.35 + 0.16 + 1.04 − 1.04 = 2.51`, so `P = 0.925`.
- **Goal from a shot:** `P = min(0.93, xG × exp(0.042 × (S − 11.5) − 0.042 × (K − 13.5)))`. For a shot from inside 18 m,
  `S = 0.7 × Finishing + 0.3 × Composure`. For the keeper,
  `K = 0.45 × Reflexes + 0.2 × Handling + 0.15 × One-vs-One + 0.2 × Positioning`. `xG` runs from 0.008 to 0.85 and depends on
  distance, angle, header or foot, pressure and defenders in the way. *Example:* xG 0.12, S 14.5 and K 15.5 give
  `0.12 × exp(0.042) = 0.125`.

**Not in the first version:** the owner's own tactics (careers have no tactics screen yet, so the owner's club is run by the same
manager rules as the others; the owner should be able to pick its style when starting a career), injuries during a match, and extra time.

### F-2a. How teams behave

**The two sims must share these decisions (S-7).** The game already has most of them for the full engine, so the fast sim uses
the same data and the same code, not a second version:

- the five tactic presets, seven mentalities, and pressing, line, width, tempo and passing settings of #25 and #26;
- the three formations: 4-4-2, 4-3-3 and 4-2-3-1;
- the manager personalities and the rule in `ManagerAdaptation` that moves a team up or down the preset ladder by score and time.

**What is new,** for both sims:

- **The manager's style (S-12).** Aggression, caution and patience exist today. Each manager also gets a preferred preset, preferred formations,
  an attitude to substitutions (early or late, attacking or safe) and **flexibility**, from 0 to 1: how far he adapts to the players he has.
- **The plan before a match.** Every preset is scored by `fit = flexibility × squad + (1 − flexibility) × preference`, all from 0 to 1, and the highest
  is chosen. *Example:* the squad suits Counter Attack (0.8) more than Possession (0.4), and the manager prefers Possession (1.0) to Counter Attack
  (0.3). At flexibility 0.3, Possession wins by 0.82 to 0.45. At 0.8, Counter Attack wins by 0.70 to 0.52.
- **The plan during a match.** The same style sets how soon he reacts, how far he goes and which formation he turns to. Two managers in the same
  situation should not always do the same thing.
- **Formation change.** Late in a match, a team that needs a goal brings on a forward and changes shape. One protecting a result adds a midfielder.
- **Stakes.** Each decision asks what this result would do to the club's league position: win, draw or lose, given every other
  score at that moment. That gives a goal difference to aim for and a level of urgency from 0 to 1. Urgency rises over the last
  few rounds and as the match runs out. A club that nothing can change eases off.
- **Results elsewhere.** The scores used are live. If a rival falls behind and a draw becomes enough, the team stops chasing. If
  the rival equalises, it has to go again.

*Example:* on the last day a club is 18th, one point behind 17th, and drawing. While 17th is also drawing, a win would save the club,
so its aim is +1, urgency is full and it pushes players forward. If 17th falls behind, a draw brings the clubs level on points and
goal difference decides. If 17th takes the lead, a win is no longer enough, but the club keeps attacking in case 17th is pegged back.

FR-TP-008 in #26 allows the ladder rule to see only the team's own score, time, preset and manager. **Stakes, live scores, formation
changes and the wider manager style therefore need an amendment to #26,** which owns `ManagerProfile`. The list of what matters (title, European places, promotion,
relegation) comes from the competition's own rules (#43), not from this sim.

### F-3. Matches that overlap, and repeatability

- **Every fixture has a kick-off day and time (F-6).** Most rounds are spread out. In the final rounds all kick off together, as in real leagues.
- Matches that overlap are played side by side in five-minute steps. A manager knows the results already finished and the live
  scores of matches in progress, but not matches still to come.
- All scores are published at the start of a step, before any manager decides. The order in which the computer plays the
  matches therefore cannot matter, and they can use several processor cores.
- Each match has its own SplitMix64 sequence, started from the existing fixture key. No `System.Random` and no clock.
- T-SN-CAL-003c says a match depends only on its own key. It must now read: its key, the table before the round and the
  scores at each step.
- Playing on from a save must give the same results as never having saved.
- Stored events are the truth and are never recalculated. .NET and Unity can round decimals differently, so equality is
  promised within one build, and must be tested in the Unity player.

### F-4. Who uses the records

- **Fixtures and results:** past scores with scorers (play-test finding 6).
- **Squad and player screens:** appearances, goals, assists, average rating and form.
- **Comparison and analysis screens:** player against player, against the league at that position, and team against team (section 6).
- **Scouting (#32):** attributes of other clubs' players stay hidden behind ranges, while match statistics are public. The
  player judges talent from both.
- **Discipline, injuries and training:** cards and minutes from the record replace today's separate card draw and
  started-or-not flag. Their own rules do not change.

### F-5. The full engine

It remains for the standalone match and for interactive career matches when they arrive. S-7 asks the fast sim to give very
similar results and data. That cannot be tested yet, and it needs four separate pieces of work:

1. **Find why scoring rose.** Balanced matches averaged 2.70 goals at `95ffc31` (August) and 10.28 at `45d32d1`
   (November). Replaying fixed seeds at commits between the two can narrow down when it changed. This is measurement, so
   the tuning freeze (KD-W1) allows it. Two recorded defects are worth checking first, though neither is shown to be the
   cause: keepers rushing at long shots instead of diving, and formation slots moving only about a tenth as far as the ball.
2. **Publish the events of F-1** so it can fill the same record. #37 section 7.2 lists the first of them: shots, completed
   passes, tackles and saves.
3. **Speed.** About 24 of 39 seconds in the last Linux profile went on per-tick saving and hashing. Skipping that for
   unwatched matches needs an amendment to #16. Under S-1 this stops being urgent.
4. **Compare the two.** Play the same fixtures, with the same squads and tactics, through both sims. Compare averages and spreads of
   every statistic in section 6, and what each style and each reaction is worth. Single matches will differ; the pattern over
   many must not. A difference outside the agreed limit is a fault in one of them.

**When the player can watch a match,** it joins the live scores like any other. The rest of the round is played in step with it.

### F-6. Time within a day (proposal, S-11)

**The game has no clock within a day today.** Its smallest step is one world day, a whole round shares one day, and the transfer
window is a first and last day (#31 section 3.5). Kick-off times appear only in mockups. No plan covers a deadline day.

- **The day stays the basic step.** Training, recovery, contracts and the rest keep running once a day, as now.
- **A day can hold a timetable:** a list of moments, each with a time in minutes from midnight and a fixed order for ties.
  Kick-offs, full times and the closing of a window are moments. The time is game time, saved with the career, never the PC's clock.
- **Ordinary days still pass in one step.** The clock appears only on days with something to follow. *Matchday:* results arrive in
  kick-off order, and on the last day all scores move together with the live table. *Deadline day:* the window closes at a set
  hour, for example 23:00. The day moves an hour at a time, or to the next bid, reply or medical that needs an answer. Clubs
  become more willing to deal as time runs out, and a deal not finished by the hour fails.
- The player can always choose to skip to the end of the day. The outcome uses the same rules.

It belongs to #30, which owns the calendar. #31's `IsWindowOpen` would then take a time as well as a day. **Kick-off times are needed
by the fast sim (P2). Deadline day would come with PM-3's transfers** and needs its own design for how clubs behave.

### F-7. Analyst reports (S-13)

- **At the end of every season, each player with enough minutes gets a report:** his best and worst figures against players in the same position, the change
  from the season before, his best and worst matches, and how much playing time it rests on.
- **It is written once and never changed.** It says what an analyst could see at the time, so an old report can turn out to be wrong about a player.
  It must be written before that season's events are removed.
- **It uses only public match statistics.** Hidden attributes never reach it, so it adds to a scout's view and does not replace it.
- It stores numbers and references, and the screen turns them into sentences. #32 already requires this for scout reports (FR-SC-026).
- **The agency** is a service in the scouting screens. A manager asks about a player and receives his past data and reports. Proposal:
  season totals are free for everyone, a report costs a fee, and reports on the club's own players are free. The fee belongs to #40.
- Reports are removed when the player retires (S-10).

### F-8. The manager's shortlist (S-14)

- **The list belongs to the manager, not the club.** It holds the players, the manager's notes and order, and the last scout report on each with its date.
- **After a change of club,** the manager keeps the reports as they were. The old club's scouts stop working for him.
- **One request sends the whole list to the new club's scouts.** They work through it in his order, at the speed their quality allows, and each finished
  player gets a new date. Anyone already at the new club is known fully and leaves the list. Without a club the list stays but cannot be updated.
- Retired players leave the list.

**Three things stand in the way,** all in approved specs that have no code yet:

1. #32 stores no shortlist (FR-SC-026).
2. #32's knowledge never goes out of date: a range always follows the player's current ability (FR-SC-010). **There would be nothing to
   update.** Dated reports that stay as written are listed there as a later extension, and this needs them.
3. #32 allows one scouting job at a time, so a list needs a queue. Its rule for changing club also has to run (#32 section 7.2).

A plain list with public statistics can come with PM-3's transfer screens. Updating it needs scouting (#32), staff (#34) and job changes (#54).

### F-9. Rival managers (S-15)

- **Every club has a named manager,** and some managers are out of work. Each has an age, a style (F-2a), a career record and a shortlist. Reputation is
  worked out from the record and never stored, as #54 already requires (FR-MC-013).
- **They are judged by the same rule as the player.** A board loses patience with a rival for the same reasons. Rivals can also resign, be hired away by a
  bigger club, or retire, and new managers replace those who retire.
- **A vacancy exists because someone left.** The club chooses among managers who are free or can be tempted, by reputation and by how well their style suits
  the squad. The player competes with them for the same jobs.
- **The style moves with the manager.** The old club starts playing like its next manager, with a squad built for the last one. *Example:* a Gegenpress
  manager joins a slow squad. With low flexibility he presses anyway and struggles; with high flexibility he waits until he has the players.
- **A rival's shortlist** guides which players his club tries to buy, so he may return for players he knows. AI clubs know every player's real
  ability today (FR-SC-025), so a rival's list needs no scouting.

**Two steps:**

1. **With the fast sim (P2):** every club gets a named manager who owns the style, and nobody changes jobs. Saving the style with the manager from the start
   avoids moving it later.
2. **With #54's job market:** sackings, moves, retirement and new managers. Rival shortlists come with transfers between AI clubs.

**What has to change:** #54 owns these people, their careers and the decision to end a job, and FR-MC-020 and 021 are replaced. #54 expected #22 to
supply rival managers later; #22 would record what happened instead of deciding it. #45 judges only the player's club today and must cover every club.
The meaning of a style stays with #26, and #54 holds which manager has which one.

**Main risk:** too many or too few sackings. The yearly number per league needs a sourced real-football range and a check over several seasons.

## 6. Analytics coverage

**Source** says how a figure is made: **E** counted from events, **M** calculated by a model over events, **P** measured
from the simulated movement. **Main drivers** are the attributes that must show through in the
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

- **Movement is twice a second, not continuous.** Clubs buy tracking data that records every player 10 to 25 times a second. Two
  positions a second are enough for distance, sprints, runs, spacing and shape. They are not enough for body shape or footwork.
- **Physical figures come from that movement,** so no separate model is needed. Acceleration counts are the exception: half-second
  steps smooth them, so they are estimated and the screens should say so.
- **Model values need fitting to this game.** xG, xA, expected threat and action value use fixed tables, fitted once on
  generated leagues and then locked. They must use only what an analyst could see, never the shooter's hidden attributes.
- **Some attributes may show in no statistic,** such as Concentration, Teamwork and Balance. P0 must give each a driver or accept that only scouting reveals it.

## 7. Saves

One season of 380 matches in one league, for every club (S-9), with the tighter layout from section 3:

| Kept | Compressed |
| --- | ---: |
| Every event, measured | 5.9 MB |
| Positions of all 22 players at every shot, measured | 0.4 MB |
| Player lines: about 60 figures for each player in each match, measured | 0.2 MB |
| **Full season** | **about 6.5 MB** |
| **Lighter season:** player lines, goals, shots, cards, substitutions, fouls and corners | **about 0.55 MB** |

The owner's save is 0.12 MB today. Football Manager saves shared online are around 100 to 165 MB, and long careers are
reported at 500 MB to more than 1 GB. These are players' figures; no official average was found.

### How long data is kept (S-10)

The owner's range is five to ten seasons with 20 to 30 leagues. Sizes assume leagues of 20 clubs, and count the current season as one:

| Choice | 20 leagues | 30 leagues |
| --- | ---: | ---: |
| Five seasons in full | 650 MB | 975 MB |
| **Newest five in full, the five before in the lighter form (recommended)** | **705 MB** | **1.06 GB** |
| Ten seasons in full | 1.3 GB | 1.95 GB |

The recommended choice reaches ten seasons for about 8% more than five. In seasons six to ten a player's figures for every match, the goals and the shot
maps can still be opened. Pass maps, heatmaps and new kinds of analysis cannot. A setting can change both numbers.

**After ten seasons** the season totals and the analyst reports (F-7) remain. They add an estimated 5 to 8 MB a season for 20 to 30 leagues, before compression.

**When a player retires,** his match lines, reports and scouting notes are removed at the season change, and his season totals stay. His actions stay inside the
matches until those are removed by age, for two reasons:

- **They belong to other players too.** A pass has a receiver and a tackle has an opponent, and team figures are sums of all of them. In a test that removed
  a quarter of the players, none of the 380 matches was left intact.
- **They save less than it seems.** With retirement at about 36, roughly a quarter of the data in a ten-season window belongs to retired players, and about a tenth in
  a five-season window. Removing their actions would save up to that share, and damage every match to do it. **The window does most of the work.**

### How it is stored

- **Finished matches are written once, in a block for each matchday.** A save lists the blocks it needs. An autosave then writes only the new block and the
  small changing part. Otherwise, late in a season with 30 leagues, every autosave would rewrite almost 200 MB.
- **Saves of the same career share blocks.** A block's name includes a fingerprint of its content, so saves that split get separate blocks. A block is
  deleted only when no save uses it.
- **A missing or damaged block must not stop the career loading.** Those matches show their results and say the details are unavailable.
- Files moved to another PC must include the blocks, so the game needs an export that collects them.
- Season totals are kept in the save itself, so ordinary screens never wait for a block.

### Other limits

- Positions between shots are used to work out statistics and are not saved. Twice a second, they would add roughly 180 to 360 MB a season.
- **Time grows with the number of leagues too.** Thirty leagues are 300 matches on a full matchday: about 7 seconds on one core or 3 on six at the
  prototype's speed. Unity's speed is unmeasured. The game has one league today, and more depend on #43.
- Saving time must be measured in the Unity player. A match is compressed only once, which took about 1.3 ms with the old layout.
- The season save format version rises. Existing careers would stop loading, which D-10 allows for now. **The owner's
  current test career would be lost.**

## 8. Order of work

| Phase | Content | Done when |
| --- | --- | --- |
| P0 | Owner decision S-11; amend #30 (FR-SN-013a, 013b, section 3.4.1, kick-off times, T-SN-CAL-003c), #26 (FR-TP-008 and `ManagerProfile`: stakes, live scores, formation changes, manager style), #54 (FR-MC-020 and 021: one named manager for each club) and #37 (its two permitted inputs, its no-saving rule FR-AN-020, and a definition for every metric in section 6); source the real-football reference figures | Text approved |
| P1 | Match record, season totals, saving, matchday blocks, the ten-season window and the retirement rule, with the existing quick-sim supplying only goals and cards | Save, resume, season-change and retirement tests pass, including a career longer than the window |
| P2 | Fast sim beside the current one, switched off: movement, located events, styles, reactions, kick-off times and overlapping matches, and a named manager for every club (F-9, step 1) | Section 9 checks pass for every **E** and **P** statistic, for styles and for reactions |
| P3 | The models: xG, xA, expected threat, action value, goals prevented, ratings | Section 9 checks pass for every **M** statistic |
| P4 | Switch careers to it; past scores and basic player statistics appear in the client | Owner plays five matchdays |
| P5 | Player comparison, team analysis, shot maps, heatmaps, pass networks and analyst reports (F-7) in the client | Owner can compare two players, read an old report and prepare for an opponent |
| P6 | Full engine: find the scoring cause, add events, fill the same record, use the same stakes and live scores | Both sims pass the same checks **and the direct comparison in F-5** |

**The agency's fee, the shortlist (F-8) and managers changing jobs (F-9, step 2) are not in these phases.** They belong to the transfer, scouting and career
work, and need amendments to #32, #40, #45 and #54.
Season-end reports must start no later than the first season that can leave the window.

P1 to P5 do not depend on P6, but **S-7 is not met until P6 is done.** Finding the scoring cause can start at any time. PM-3's transfer screens need P1 to P4 and the player comparison from P5.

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
5. **Repeatability:** any match order, any number of cores, and save then resume, give identical records.
6. **Speed:** the target needs changing. The prototype takes 21 to 27 ms a match on .NET 8, over the 10 ms budget in roadmap C1. Proposal:
   50 ms a match in the Unity player on the owner's PC, which is half a second a round on one core. A round takes at least 3 minutes today.
7. **Coverage:** an automatic check fails if any statistic in section 6 is missing or always zero.
8. **Styles:** with the same squad on both sides, every preset falls inside a set range for xG, points and possession. League averages can look
   right while a style is broken (section 3).
9. **Reactions:** level matches continued with different stakes must differ in the expected direction, for home and away teams. With
   stakes switched off, late results must stay close to real figures, because too strong a reaction creates too many draws.
10. **Managers (S-12):** from the same position, managers with different styles must act and score differently, and one manager must stay
    recognisable with different squads.
11. **Closeness (S-7):** the comparison in F-5, once the full engine scores realistically.

## 10. Risks

- **Two sims can drift apart.** They share one record, one set of manager decisions and one set of checks, but a club could still do better in one
  than the other. This matters once a player can choose to watch or skip a match. Every later change to the engine needs the comparison run again.
- **S-7 depends on the engine's scoring fault,** whose cause is unknown.
- **Players may feel their choices do not matter** until their own tactics feed the fast sim. It is built to take them; the career tactics screen is what is missing.
- **Late drama can be overdone.** If every last day has teams throwing players forward, it stops feeling special. The strength of reactions is a tuning value.
- **More numbers to tune.** Calibration must use a fixed set of targets, not taste.
- **S-5 makes this a much larger job than the first draft.** The phases let basic statistics reach careers before every screen is built.
- **Too much on screen.** Hundreds of figures can hide the useful ones. Screens should lead with a few per position and keep the rest one step away.

## Version history

| Version | Date | Change |
| --- | --- | --- |
| 0.7 | December 25, 2026 | S-15 decided by the owner: rival managers are people who move between clubs. Added F-9, and a named manager for every club in P2. |
| 0.6 | December 25, 2026 | S-10 decided by the owner: a window of five to ten seasons, then totals and analyst reports, with a player's detail removed at retirement. Section 7 rewritten with a tighter layout and sizes for 20 to 30 leagues; season archives replaced by matchday blocks. Added S-12 to S-14 (manager style, analyst reports, shortlist), F-7 and F-8, a manager test, and S-15 (rival managers) as an open question. |
| 0.5 | December 25, 2026 | Second prototype: players move twice a second, clubs have styles, and managers react to score, stakes and live results. Added S-7 to S-9, and S-10 (season archives) and S-11 (time within a day) as open proposals. F-2a and F-6 are new; sections 3, 7 and 9 rewritten. |
| 0.4 | December 25, 2026 | S-6 decided: every event of the current season is kept, then tabulated. All 22 players now move before each action. Save estimate and limits rewritten. |
| 0.3 | December 25, 2026 | Added S-5 (full real-world analytics) and proposed S-6. New section 6 (coverage), located events, larger save estimate and extra phases. |
| 0.2 | December 25, 2026 | Recorded the owner's approval of S-1 to S-4. |
| 0.1 | December 25, 2026 | First draft, with prototype results. |
