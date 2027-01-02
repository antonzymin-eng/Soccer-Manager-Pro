# Fast match simulation and player match statistics

**Created:** December 25, 2026 · **Version:** 0.16\
**Status:** DIRECTION APPROVED. The owner approved S-1 to S-4 as recommended on December 25, 2026, and set
S-5 to S-15 the same day. The constants and the spec amendments (phase P0) are not approved yet, and nothing here is implemented.\
**Purpose:** Sets out how career matches should be simulated so that they are quick, score realistically and
produce player statistics good enough for team analysis and scouting.\
**Source:** Owner play findings 10 and 11 in [pm2-owner-play-notes.md](pm2-owner-play-notes.md), and the owner's
analytics requirement of December 25, 2026.\
**Code read at:** `f87c1915`.

## 1. Owner decisions

S-1 to S-4 were approved as recommended on December 25, 2026. S-5 to S-10 and S-12 to S-14 are the owner's own
requirements from the same day, and S-11 and S-15 were approved then too; how each is met is a proposal.

| ID | Question | Decision | What it changes |
| --- | --- | --- | --- |
| S-1 | Should every match nobody watches use the fast sim, **including the owner's own**? | Yes | Amends FR-SN-013b, which sends the managed club's match through the full engine. Interactive career matches are deferred until staff ships (D-11), so until then **no career match would use the full engine**. |
| S-2 | What should both sims be tuned to? | Real football figures, separately for each sim | Replaces the current rule (KD-8 in [league-bootstrap-design.md](league-bootstrap-design.md)) that fits the quick-sim to the full engine. D-17 stops being a blocker for career scores. |
| S-3 | How much match history should a save keep? | Every player's line for every match this season, then season totals only | Approved at an estimate of 0.3 MB a season. S-5 raises that, and S-6 replaces it for the current season. |
| S-4 | When should this be built? | Straight after PM-2, before PM-3's transfer screens | Transfers need statistics to judge players by. The order of the work after PM-3 (D-15) is still open. |
| S-5 | What must the fast sim produce? | **All the advanced analytics used in the real world for player and team analysis and comparison** | The sim records located events, not only totals (F-1, F-2). Section 6 lists the coverage. |
| S-6 | What does S-5 keep in the save? | **Every event of every match for the current season** | About 6.6 MB a league by the end of a season, compressed (section 7). S-10 sets how long it is kept. |
| S-7 | How close must the fast sim be to the full engine? | **Very close, in both results and data**, whatever form the design takes | Both sims share one record, one set of manager decisions and one set of targets, and are compared directly (F-5, section 9). |
| S-8 | Should teams react during a match? | **Yes.** Formation and behaviour change with the score, with what is at stake in the league, and with results elsewhere | Matches that overlap are played side by side (F-3). #30 turns the live table into each club's aim and urgency (F-2a). |
| S-9 | Which clubs keep full data? | **Every club** | The managed club gets no special treatment. |
| S-10 | How long is match data kept? | **Between five and ten seasons**, so that 20 to 30 active leagues stay practical. After that, season totals and an analyst report remain. When a player retires, only his season totals remain | Section 7 proposes ten seasons: the newest five in full, the older five in a lighter form. The retirement rule is met by what can be shown: his other figures and reports are no longer available, and no finished match is rewritten. |
| S-11 | Does time pass within a day? | **Yes, on days that need it** | F-6: kick-off times within a matchday now, a set closing hour for the transfer window with PM-3, and the hour-by-hour deadline day later. |
| S-12 | Does the manager shape how a team plays? | **Yes.** Each manager's style and preferences affect the team during a match | F-2a. |
| S-13 | How can a footballer's past form be looked up? | An **analytics agency**, reached through scouting, supplies his past data and analyst reports on his best and worst points, including reports from past seasons | F-7. |
| S-14 | What does a manager keep when changing clubs? | **A personal shortlist**, which the new club's scouts can be asked to update | F-8 and the [career world design](career-world-design.md). |
| S-15 | Are rival managers people who move between clubs? | **Yes** | F-8 and the [career world design](career-world-design.md), which extends this to all staff. A style belongs to the manager and leaves with him, and S-14 covers every manager. #54 rules this out today (FR-MC-020 and 021), so it needs an amendment before managers can change clubs. |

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

The table below comes from 2,280 matches on six leagues held back from tuning. The analytics, league-reaction and manager figures also use held-back
leagues. The style, season-time and size figures use the tuning league, the time per match comes from the two held-back results runs, and the live-score test
uses the tuning league with three others.

**Runs.** The commands were recovered from the session record; the source names each mode.

- results table: `cal 3 SEED 90000` and `cal 3 SEED 91000`;
- styles: `style 200`, seed 1000 (the tuning league);
- league reactions `react 1500` and managers `mgr`: seed 3000; the manager run's match count was not recorded;
- analytics: `signal 3 SEED 92000`; the earlier two-league run was `signal 2`, seeds 2000 and 2001;
- live scores: `final 25`, seeds 1000 to 1003;
- season and sizes: `season 1` and `store`, seed 1000.

The constants of each tuning step were not logged, nor whether the held-back leagues were run once or more often, so **it cannot be proved that those runs were
independent of tuning.** Calibration must log both.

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
its own, the same squad played on both sides, both in 4-4-2 with manager reactions off, one preset against Balanced, 200 times each.

| Preset | xG for and against | Points a match | Possession |
| --- | ---: | ---: | ---: |
| Park the Bus | 0.94 and 0.77 | 1.45 | 52% |
| Counter Attack | 1.31 and 1.01 | 1.64 | 47% |
| Balanced | 1.31 and 1.31 | 1.34 | 50% |
| Possession | 1.20 and 1.40 | 1.14 | 54% |
| Gegenpress | 1.78 and 1.27 | 1.58 | 48% |

Points carry a margin of about ±0.2. **Park the Bus has the wrong sign on possession:** 52%, more than Balanced, where a deep block should have clearly less.
This test also found a fault that league averages had hidden: at one stage the league showed 2.7 goals and sensible results, while Park the Bus created
0.07 xG a match and Gegenpress almost 3. It is now a required check.

### Reacting to the league

The same 433 matches, all level after 70 minutes, were continued four times with different news about what the home club needed.

| Home club's situation | Won / drew / lost | Goals for and against after 70 minutes |
| --- | ---: | ---: |
| Nothing at stake | 24 / 57 / 19% | 0.35 and 0.28 |
| A draw is enough | 24 / 57 / 18% | 0.37 and 0.27 |
| Must win to stay up | 32 / 45 / 22% | 0.58 and 0.42 |
| Already safe whatever happens | 18 / 67 / 16% | 0.24 and 0.22 |

In F-2a's terms, "nothing at stake" is an aim with urgency 0 and "already safe" is the aim "none". Desperate teams win more often and take more risk, and
safe teams ease off. **"A draw is enough" changed almost nothing**, which is a gap to fix.

**Live scores (S-8) are not yet shown to work.** One test played final days with the stakes read three ways. For teams that needed a goal at 70 minutes,
over the last 27 minutes:

| Stakes read from | Teams | Goals for and against | Margin |
| --- | ---: | ---: | ---: |
| Live scores | 69 | 0.28 and 0.58 | ±0.13 and ±0.18 |
| The table before the round | 94 | 0.45 and 0.50 | ±0.14 and ±0.15 |
| No stakes | 101 | 0.26 and 0.39 | ±0.10 and ±0.12 |

The margins are two standard errors. The gap between the first two rows is within them, but live scores did worse, the opposite of what was wanted. The groups
are not identical, because each way of reading the stakes decides for itself who needs a goal.

### Managers

The game's three existing manager characters were compared from the same positions. Each match was identical for an hour; then only the home
manager's character changed.

| Home team after 60 minutes | Aggressive: xG for, goals against | Pragmatic | Balanced |
| --- | ---: | ---: | ---: |
| One goal down (312 matches) | 0.53, 0.48 | 0.40, 0.47 | 0.46, 0.49 |
| Level (499 matches) | 0.57, 0.42 | 0.52, 0.40 | 0.53, 0.39 |
| One goal up (356 matches) | 0.56, 0.49 | 0.45, 0.39 | 0.48, 0.42 |

An aggressive manager creates more when behind, and avoided defeat in 29% of those matches against 21% for a pragmatic one. When ahead he concedes
more, but the lead was held in 75 to 77% of matches with all three. **These effects are weak.** Two standard errors are about 5 points and 0.07 goals, so
each gap is only just outside chance, and level matches show no clear difference (won or drawn 78, 75 and 78%). The existing characters differ only in
aggression, caution and patience, so S-12 needs more than they offer (F-2a).

### Analytics

Correlations are the average over three leagues, one season each. **With its main attribute** uses players with 900 minutes or more. **Half to half** compares
odd rounds with even rounds, for players with 700 minutes or more in each. It shows whether a figure says something lasting. Player counts were not
recorded, so no margin is given.

| Statistic | With its main attribute | Half to half |
| --- | ---: | ---: |
| Pass completion above expected, and Passing | 0.69 | 0.83 |
| Tackle success, and Tackling (defenders) | 0.58 | 0.27 |
| Pressures per 90, and Work Rate (midfielders) | 0.59 | 0.93 |
| Take-on success, and Dribbling (midfielders) | 0.50 | 0.26 |
| Goals per 90, and Finishing (forwards) | 0.37 | 0.93 |
| Goals minus xG per shot, and Finishing (forwards) | 0.28 | 0.02 |
| Interceptions per 90, and Anticipation (defenders) | 0.03 | 0.55 |
| Top speed, and Pace | 1.00 | 1.00 |

Team styles repeat well from half to half: possession 0.95, PPDA 0.86, field tilt 0.91. An earlier two-league run gave half-to-half figures of 0.40 for tackle
success and 0.19 for take-on success, against 0.27 and 0.26 here, and −0.09 for goals minus xG, so treat single figures as rough.

### Speed, size and repeatability

- **23 to 24 ms a match** on one core, so about a quarter of a second for a round. A full season took 3.9 seconds on six cores and 9.1 on one, the second while
  another test was running.
- **14.1 MB of events a season** as 16-byte records. With each match compressed separately, that was 9.6 MB by row and 9.0 MB by column. Opening one stored
  match took 0.2 ms.
- **5.9 MB with a tighter layout** (Deflate, by column), measured later on a season of 380 matches: positions to 10 cm, times and positions stored as changes,
  each match still compressed separately. The fair comparison is with 9.0 MB.
- A season gave an identical fingerprint on one core and on six. The final day, played in reverse order, was also identical.

### Known faults

- **Top speed gives away hidden Pace exactly** (1.00). It must depend on more than Pace: Acceleration, freshness, how often a match calls for a flat-out run,
  and some variation from match to match.
- Park the Bus has more of the ball than Balanced. Possession differs too little between styles, and the Possession preset earns the fewest points.
- Live scores are not shown to work, and "a draw is enough" changes almost nothing.
- **Cards are under the reference figures,** yellows by about a quarter and reds by about a third, so bans would become rarer once cards come from matches
  (F-4). This must be tuned before P4.
- Interceptions ignore Anticipation. Goals above xG do not repeat, which check 3 allows.
- Line-ups never rotate, which makes the half-to-half figures look better than they will be.
- There are no own goals and no injuries during a match.
- Unity's speed is unmeasured. The full engine was not compared, because its scoring is not usable yet.

## 4. Options considered

| Option | Speed | Useful statistics | Verdict |
| --- | --- | --- | --- |
| A. Speed up the full engine and use it for everything | About 35 s a match in the latest Linux timing, or about 11 s without the replay records | None until shot, pass and tackle events exist | Rejected for background matches |
| B. Keep today's score draw and share invented statistics among players | Instant | Statistics follow the score; they never explain it | Rejected: weak evidence for scouting |
| C. Simulate possessions without movement | 0.5 ms | Totals only; positions would be guesses | Rejected: too thin for S-5 |
| **D. Move every player twice a second, with outcomes from tuned probabilities** | 23 to 24 ms | Score, positions and statistics come from the same events | **Recommended** |

## 5. Design

### F-1. One match record, filled by both sims

The record has three layers:

1. **Captured while the match runs.** The table below lists it. Whatever cannot be worked out later is measured at the moment it happens. Real event data
   has much the same shape: [SPADL](https://socceraction.readthedocs.io/en/stable/documentation/spadl/spadl.html), the open format that analysts use, records
   player, start and end position, action, result and body part. Positions use the pitch coordinates of Ball Physics #1. Each is cut to the stored
   10 cm as it is captured, before any figure is worked out from it.
2. **Lines.** One line of figures per player per match, and one per team.
3. **Metrics.** Rates, models and comparisons, calculated when a screen needs them.

**Credited minutes** are defined here once. Stoppage time is not credited: a full match is 90, and extra time adds up to 30. A substitute is credited with the
part of that time he was on for. Every per-90 figure and the career formulas use credited minutes.

**Intensity** is a player's distance and sprints per minute actually on the pitch, stoppage time included, against a fixed table for each position, from 800 to
1,200 per mille, and 1,000 when he was never on the pitch. It is not recorded when he was on the pitch and has no recorded distance. P2 sets the table and W2 of
the [career world design](career-world-design.md) tunes it.

Lines and metrics are worked out from the first layer, so they cannot disagree with it. The movement totals are copied to the lines as they are,
because the positions behind them are not saved.

Every statistic in sections 6.1 and 6.2 is supplied by one of these, and the comparisons in 6.3 by lines and season totals. **New** means the prototype
does not record it.

| The record holds | Statistics it supplies |
| --- | --- |
| **Match header** (new): competition id, kick-off time, elevens, benches, positions played (which shows who played in goal), how familiar each man was with his place, formations | minutes and position played (with substitutions and red cards), form, home, away and opponent splits |
| **Events:** time, player, other player, action, start and end position, result, body part (new beyond a header flag), open play or set piece. New actions: miscontrols, punches, claims, sweeper actions, blocked passes, own goals, shots cleared off the line | goals, shots, on target, blocked, distance, body part, set-piece and penalty goals, conversion; assists, key passes, passes into the box, crosses, shot- and goal-creating actions; passes by length and third, progressive passes, final-third passes, switches, long balls; everything in the Carrying, Defending and Pressing rows; touches, progressive passes received, offsides; saves, save share, claims, punches, sweeper actions, distribution, launch share; team control, building up, pressing, set pieces and results by game state; average positions, pass network, heatmaps and maps, all from where actions happen |
| **Context of an event,** measured as it happens: distance to the nearest opponent (new as a distance), opponents bypassed, ball played behind the last line or not; for a pass (new): opposing lines broken, receiver between the lines or not, his distance to the nearest opponent, and the nearest defender to the pass line | passes and receptions under pressure, opponents bypassed, line-breaking passes, receptions between the lines, through balls |
| **Run events** with a type (new), start, end (new) and whether a pass found the run (new) | runs by type, runs found by a pass, runs leading to a shot |
| **Shot placement** (new): where the ball crosses the goal line, across and up, in metres | post-shot xG |
| **Positions of all 22 at every shot** | input to xG |
| **Movement totals** (new as saved data): for each player, distance, high-speed and sprint distance, sprints, top speed, accelerations (new) and intensity (new, defined above); for each team and five-minute step, average width and depth (new), with and without the ball | the Physical row; team width and depth |
| **Models** (P3) over the rows above | xG in every form, xG difference, expected points, big chances made, missed and created; xA, xG chain and build-up; pass completion above expected; expected threat and action value; goals prevented; match rating |

**The record and the code of every metric sit together in one new assembly,** in the Data tier of #20 section 3.5.2, below both sims and `season-save`. They
cannot live in `match-analytics`, because no sim assembly may reference that (FR-AN-015). #37 owns the text of each definition and stays the view layer, so a
statistic means the same whichever sim played the match. A statistic that a sim cannot supply is marked **not recorded**, never shown as zero.

**Season totals** are columns, and new ones are only ever added at the end. A figure added later is not recorded for earlier seasons, and neither is any
modelled figure before P3. They are whole numbers: modelled figures in thousandths (xG 0.12 is 120) and ratings in tenths, 0 to 100, with fractions dropped.
A player's row is keyed by player, club and competition, and a team's by club and competition. The competition is 0 for today's league; the match header
carries its id.

A figure over several matches or rows is combined like this:

- A rating or any other average (intensity, team width and depth, the height of defensive actions) is stored as a sum and a count, never as the average.
  A rating counts the rated matches (one with no credited minutes has no rating), and intensity counts the matches in which he was on the pitch.
- A maximum, such as top speed, combines by the maximum.
- Every other column is summed. Rates (percentages, per 90, per shot, PPDA) are worked out from the combined counts.
- If any match it should count did not record a figure, the combined figure is not recorded.

### F-2. The fast sim

It replaces the score formula in `RoundResolutionModel` for fast matches. The full engine simulates the ball's flight, body
movement and contact 60 times a second. The fast sim keeps the players, the positions and the decisions, but takes the result
of each action from a tuned probability. That is where the time is saved.

1. Take the available eleven and bench after injuries and suspensions, as today, and place them in the manager's formation (F-2a). **A player used away from
   his position loses part of his mental attributes** by one rule in #27, which the full engine also uses. Every formula below, and squad fit, takes the
   attributes after that rule. #27 needs its position and familiarity change first ([rating and positions design](position-rating-design.md)).
2. **Move all 22 players twice a second for the whole match**, whether or not anything happens to the ball. Each heads for the place
   that formation, phase of play, ball, line height and marking ask for. Pace, Acceleration and freshness limit how far they get.
   Attackers make runs behind the defence, held back by the offside line.
3. The player on the ball looks at who is really free. Each option is weighed by the chance of completing it (distance, defenders
   in the way, pressure, skill) and by what it gains, coloured by the team's style.
4. Work out the result from the positions and attributes, and write the event. Tackles, crosses, corners, free kicks,
   penalties, throw-ins and offsides all have their own rules. **A shot is drawn in two parts** (not in the prototype): the shooter's skill sets where it
   goes, then the keeper's skill decides whether he saves it. Post-shot xG and goals prevented mean something only if the place comes before the result.
5. Every five minutes, managers decide (F-2a). Substitutions follow freshness and the plan.
6. The score is the count of goals scored in those shots, plus own goals.

Statistics are therefore causes of the score, not decoration added afterwards.

**The core formulas,** as in the prototype. Coefficients are provisional `[GT]` and not approved. Attributes are on the 1–20 scale, distances are in metres and
results are probabilities from 0 to 1. Freshness runs from 1, the best, to 0. It scales each attribute by `0.82 + 0.18 × freshness` (Composure under
pressure and the penalty formula excepted) and top speed by `0.86 + 0.14 × freshness`, so it takes up to 18% and 14%. The prototype stopped freshness at
0.35. That floor does not carry over: in crowded weeks, low condition and staying on must keep costing something. Calibration must confirm the change. The
examples use fresh players.

- **Pass completed:** `P = 1 / (1 + exp(−x))`, where
  `x = 2.35 + 0.08 × (0.55 × Passing + 0.2 × Technique + 0.25 × Vision − 11) + 0.02 × (receiver's First Touch − 11) + 0.26 × min(space, 6)`
  `− 0.052 × length − lane − pressure − through + home`.
  - `length`, 3.5 to 58 m, runs from the passer to where the ball is aimed. `space` is from that point to the nearest opponent.
  - `lane = w × max(0, 2.2 − d)`. For each opponent between 8% and 100% of the way along, take his distance from the pass line less 0.018 m for each metre
    along it; `d` is the smallest. `w` is 0.78 for passes up to 32 m and 0.30 for longer ones. A clear lane (`d` of 2.2 or more) costs nothing.
  - `pressure = 0.36 × max(0, 3 − r) × (1.35 − 0.035 × Composure)`, where `r` is from the passer to the nearest opposing outfield player.
  - `through` is 0 unless the ball is played to a runner. Then it is `0.25 − 1.2 × (h / 9, kept between −1 and 1.2)`, where `h` is how many metres higher than
    Balanced the opponents set their line.
  - `home` is +0.07 for the home side and −0.07 for the away side.

  *Example:* a home player with skill 13, a receiver with First Touch 11, space 4 m, length 20 m, a clear lane and nobody within 3 m:
  `x = 2.35 + 0.16 + 0 + 1.04 − 1.04 + 0.07 = 2.58`, so `P = 0.930`. With an opponent 1 m away and Composure 10, pressure is 0.72 and `P = 0.865`.
- **xG:** first `1 / (1 + exp(−y))`, where `y = −0.85 + 1.60 × angle − 0.115 × distance`, less 1.05 for a header. `angle` is the goal mouth seen from the ball, in
  radians; `distance` is to the centre of the goal. It is then multiplied by 0.80 for a foot shot with an opponent within 2 m; in open play against a deep line
  by `1 − 0.25 × (−h / 9, kept between 0 and 1)`; and by 0.86 for each defender in the way, at most three. The result is kept between 0.008 and 0.85. A direct
  free kick starts from 0.055. *Example:* a central foot shot from 11 m, with none of these, has angle 0.642 and xG 0.252.
- **Goal from a shot,** averaged over where the shot may go: `P = min(0.93, xG × exp(0.042 × (S − 11.5) − 0.042 × (K − 13.5)))`.
  `S = 0.7 × A + 0.3 × Composure`, where `A` is Heading for a header, Long Shots for other shots from more than 18 m out from the goal line, and Finishing
  otherwise. `K = 0.45 × Reflexes + 0.2 × Handling + 0.15 × One-vs-One + 0.2 × Positioning`. *Examples:* xG 0.12, S 14.5 and K 15.5 give
  `0.12 × exp(0.042) = 0.125`. A header with Heading 15 and Composure 12 has S 14.1, and against the same keeper gives 0.123.
- **Penalty:** `P = 0.77 + 0.008 × (Finishing − 13) − 0.008 × (Reflexes − 13)`, kept between 0.5 and 0.93. Its xG is recorded as 0.77.

**The owner's own team and tactics go in before careers switch over (P4).** The [tactics and team design](tactics-and-team-design.md) sets them out. Until then the sim runs beside the old one, and the
owner's club follows the same manager rules as the others. The owner's manager starts with a neutral style, and no style is asked for when a career starts.

**Not in the first version:** injuries during a match, and extra time.

### F-2a. How teams behave

**The two sims must share these decisions (S-7).** The game already has most of them for the full engine, so the fast sim uses
the same data and the same code, not a second version:

- the five tactic presets of #26, built from #21's settings: seven mentalities, pressing, line, width, tempo and passing;
- the three formations: 4-4-2, 4-3-3 and 4-2-3-1. Each preset carries a formation too (4-4-2 in all five), which is ignored: applying a preset keeps the
  manager's chosen formation;
- the manager personalities and the rule in `ManagerAdaptation` that moves a team up or down the preset ladder by score and time.

`ManagerAdaptation` and `ManagerProfile` stay in `match-engine`, where they are today, and the fast sim's assembly references it (same tier, no cycle, FR-CS-046a).
Rules both sims need are added there beside the old ones; the stakes calculation is not one of them (below). **The engine's behaviour and snapshot stay
unchanged until P6.**

**What is new,** for both sims:

- **The manager's style (S-12).** Aggression, caution and patience exist today. Each manager also gets a preference for each preset, preferred formations,
  an attitude to substitutions (early or late, attacking or safe) and **flexibility**: how far he adapts to the players he has. Flexibility and the other style
  values are whole numbers from 0 to 1,000, held in People (F-8).
- **The plan before a match.** The formation and starting eleven are picked first (P0 sets how a manager picks the formation). Every preset is then scored
  by `fit = (flexibility × squad + (1,000 − flexibility) × preference) / 1,000`, and the highest is chosen. A tie goes to the higher preference, then the
  earlier preset in #26's order. The prototype did not do this: it chose a preset from squad strengths and chance.
  - `preference`, 0 to 1,000, is the manager's number for that preset. His favourite has the highest, the earlier preset on a tie.
  - `squad`, proposed `[GT]`, is `500 + 4 × ((E − L) − (C − CL))`. It measures what suits the players rather than how good the club is; the gain of 4 puts
    it on a scale comparable with `preference`. All four averages are over the ten outfield starters, in hundredths of an attribute point: `E` what the
    preset relies on at this club, `L` the average of `E` over the league's clubs, `C` all attributes at this club and `CL` the average of `C`. #30 works
    out `L` and `CL` before each round and passes them in. Counter Attack relies on Pace and Acceleration; Possession on Passing, Technique and First
    Touch; Gegenpress on Work Rate, Stamina and Aggression; Park the Bus on Tackling, Marking and Positioning. Balanced is always 500.
  - So that weaker clubs lean defensive, Park the Bus also adds `(CL − C) / 2`. This strength term is a proposal `[GT]`. Every division in these formulas
    drops the fraction, toward zero.
  - A script with the league generator's constants, drawing each of a manager's five preferences evenly from 0 to 1,000, found that at flexibility 0,
    300, 500, 800 and 1,000 he picks his favourite 100, 82, 66, 34 and 20% of the time, and the best-suited preset (highest `squad`) 20, 31, 42, 77 and
    100%; 20% is chance. At 1,000 every preset is still chosen at every strength from −3 to +3, Park the Bus by about 45% of the weakest and 9% of the
    strongest.

  *Example:* a generated club scores `squad` 756 for Counter Attack, 440 for Possession, 500 for Balanced, 424 for Park the Bus and 288 for Gegenpress.
  Its manager's preferences are 900 for Possession, 300 for Counter Attack and 200 for the rest. At flexibility 300, Possession wins by 762 to 436. At
  800, Counter Attack wins by 664 to 532.
- **The plan during a match.** The same style sets how soon he reacts, how far he goes and which formation he turns to. Two managers in the same
  situation should not always do the same thing.
- **Formation change.** Late in a match, a team that needs a goal brings on a forward and changes shape. One protecting a result adds a midfielder.
- **Stakes.** At each five-minute step, #30 works out what a win, draw or loss would do to each club's league position. It uses its own live table, in
  FR-SN-007 order, from the results already finished and the scores of matches in progress; matches still to come are unknown. It passes each club two
  values: **the aim**, the goal difference to aim for (a whole number) or "none", and **the urgency**, a whole number from 0 to 1,000 that rises over the
  last few rounds and as the match runs out. P0 sets both formulas. They make three states:
  - **An aim with urgency 0:** play on score and time alone. This covers early rounds, matches with no league table (cup ties, friendlies) and stakes
    switched off; the last two pass an aim of 0, which is then ignored.
  - **"None" with urgency 0:** nothing that matters can change for the club, and it eases off.
  - **An aim with urgency above 0:** chase it or protect it.

  "None" is stored as its own value, which no goal difference can take, and only comes with urgency 0.
- **Results elsewhere.** Because the scores are live, the two values move with them. If a rival falls behind and a draw becomes enough, the aim drops and
  the team stops chasing. If the rival equalises, it has to go again.

Those two values are all that #26, the fast sim and the engine take. They never see a table or another match's score.

*Example:* on the last day a club is 18th, one point behind 17th, and drawing. While 17th is also drawing, a win would save the club,
so its aim is +1, urgency is full and it pushes players forward. If 17th falls behind, a draw brings the clubs level on points and
goal difference decides. If 17th takes the lead, a win is no longer enough, but the club keeps attacking in case 17th is pegged back.

FR-TP-008 in #26 allows the ladder rule to see only the team's own score, time, preset and manager. **Squad fit, the two stakes values, formation
changes, rivalry and the wider manager style therefore need amendments to #26** (section 8). The full engine also fixes a formation at kick-off
(FR-PA-039 in #12). Which positions matter in a league (title, European places, promotion, relegation) is a small table owned by #30. Today's single
league has no relegation, so the table says which positions matter there. #43 replaces it when competitions exist.

### F-3. Matches that overlap, and repeatability

- **A round is one world day and one command, as today (FR-SN-009 and 012).** Kick-off times (F-6) set the order inside that day. In the final rounds all matches
  kick off together, as in real leagues.
- Matches that overlap are played side by side in five-minute steps.
- Steps run on clock time. Kick-off times are multiples of five minutes, the half-time interval takes three steps, and stoppage time runs into the following
  steps. P0 confirms this.
- At the start of each step #30 takes every score and works out each club's two values (F-2a), before any manager decides. The order in which the
  computer plays the matches therefore cannot matter.
- **The round is committed once,** after its last match: results, records, season totals, minutes and cards together. A cancelled round is discarded and
  the career resumes from the last save (FR-SN-012).
- **Several processor cores need an exception to FR-CS-039,** which bans parallel code in game logic. Proposal: each core works only on its own matches,
  all wait at the end of each five-minute step, and one thread works out the stakes values and commits the round. A test must show equal results on one core
  and on many. If the exception is refused, the sim runs on one core (section 7 gives the time).
- Each match has its own SplitMix64 sequence, started from the existing fixture key. No `System.Random` and no clock.
- #30 section 3.4.1 and T-SN-CAL-003c rest on a match depending only on its own key. They must now read: its key and the values it is given, including
  each club's two stakes values at each step. Those come from the table before the round and the scores at each step. The order of the fixtures must still
  not matter.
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
  started-or-not flag. A substitute then counts as having played, so bans (FR-DC-011) and injury risk (FR-MD-010) change at P4. P4 rescales #41's appearance
  weight so that a season's injury total stays within 10% of today's (about 780) until career world step W2. Bans are measured again.

### F-5. The full engine

It remains for the standalone match and for interactive career matches when they arrive. A match, or the rest of one, that the player hands to a coach (D-11,
and DC-03 and DC-Q4 in the [D-P7-6 draft](d-p7-6-interactive-career-match-amendment-draft.md)) also stays in the full engine: confirmed by the owner under
DC-03 and DC-Q4; the owner can reopen it. S-1 covers matches never opened interactively. When interactive matches arrive, an opponent uses its own
manager's style from People in place of D-11's three-archetype variety (from S-12).

**Interactive and delegated career matches (D-11) need P6's record, stakes and manager-style work first.** The engine must supply every figure that a career
rule reads: score and goal times, cards, minutes, distance, sprints and whether a player played in goal. P6's scoring comparison need not block D-11.

S-7 asks the fast sim to give very
similar results and data. That cannot be tested yet, and it needs four separate pieces of work:

1. **Find why scoring rose.** Balanced matches averaged 2.70 goals at `95ffc31` (August) and 10.28 at `45d32d1`
   (November). Replaying fixed seeds at commits between the two can narrow down when it changed. This is measurement, so
   the tuning freeze (KD-W1) allows it. Two recorded defects are worth checking first, though neither is shown to be the
   cause: keepers rushing at long shots instead of diving, and formation slots moving only about a tenth as far as the ball.
2. **Publish the events of F-1** so it can fill the same record. #37 section 7.2 lists the first of them: shots, completed
   passes, tackles and saves.
3. **Speed.** The latest matched Linux timing is 34.6 s a match. About 24 s of a match went on per-tick saving and hashing when that was last split out
   (December 9, 2026). Skipping it for unwatched matches needs an amendment to #16. Under S-1 this is not urgent until D-11 is built: a delegated match
   runs in the engine, so its speed matters again then.
4. **Compare the two.** Play the same fixtures, with the same squads and tactics, through both sims. Compare averages and spreads of
   every statistic in section 6, and what each style and each reaction is worth. Single matches will differ; the pattern over
   many must not. A difference outside the agreed limit is a fault in one of them.

**When the player can watch a match,** it joins the live scores like any other. The rest of the round is played in step with it.

### F-6. Kick-off times (S-11)

Every fixture has a kick-off time in minutes from midnight, saved with the fixture. The game has no such time today.

- **The day's career steps** (training, injuries and the rest) run before the first kick-off, as they run before a round today (#30 section 3.3.2).
- **No save exists between the first kick-off and the end of the round.** D-11 already rules this for interactive matches.
- **A round does not spread over several days** in the first version, although the prototype's did. That would be a later amendment to #30.
- In #30, FR-SN-012 and 028 change. FR-SN-009, 010, 024 and 034 stay as they are.

The rest of the daily timetable is in the [career world design](career-world-design.md), section 3. Transfer deadline day comes in two steps. With PM-3 the
window closes at a set hour and the day still passes in one step. The hour-by-hour day, with its own command (FR-SN-032), waits until clubs other than the
manager's can bid and buy (#31 T3 and its section 7.2 deferrals) and the other club's money is settled.

### F-7. Analyst reports (S-13)

- **At the end of every season, each player with enough minutes gets a report:** his best and worst figures against players in the same position,
  his best and worst matches, and how much playing time it rests on. The screen adds the change from the season before by comparing two seasons' totals.
- **It is written once and never changed.** It says what an analyst could see at the time, so an old report can turn out to be wrong about a player.
- **It is made from the season totals in the save** (section 7), never from match blocks, so a missing block cannot change it.
- **The save records which reports exist and which were bought.** A charge never depends on reading a block; a report whose block is gone shows as unavailable.
- **It uses only public match statistics.** Hidden attributes never reach it, so it adds to a scout's view and does not replace it.
- It stores numbers and references, and the screen turns them into sentences. #32 already requires this for scout reports (FR-SC-026).
- **The agency** is a service in the scouting screens. A manager asks about a player and receives his past data and reports. Proposal:
  season totals are free for everyone, a report costs a fee, and reports on the club's own players are free. The fee belongs to #40. P5 shows reports without
  the agency or a fee; #32 adds both later.
- When the player retires, his reports are no longer shown (S-10).

### F-8. Managers and the career around the match (S-14, S-15)

The [career world design](career-world-design.md) covers rival managers and staff, the shortlist, training, tiredness, injuries and rivalries. Four parts touch this sim:

- **Every club gets a named manager who owns its style** in P2, the player's own manager included. They are kept in **People**, a new small specification
  and assembly: person id, name, age, nationality, role, employer and playing-style values. It has no staff skills, hiring or effects, so it is not the
  early slice of #34 that D-11 rules out. Later #34 and #54 point to the person id, so the style never has to move. #26 keeps what a style means. #54 is
  not amended until managers can change clubs. Nationality is stored as the integer ordinal of #36's `NationId`. That id and #36's append-only catalogue
  (FR-NT-009) land first, on their own, with P2; the rest of #36's T0 comes later.
- **For the match load the sim supplies** credited minutes, distance, sprints, each player's intensity (both as defined in F-1) and whether he played in goal.
- **A player's freshness at kick-off is 1 minus his starting fatigue,** which comes from his tiredness by a tuned curve. Low #29 condition makes freshness run
  out faster, and never changes where it starts. Both formulas are in section 5 of the career world design. With today's one round every seven days, tiredness
  has little effect until there are midweek rounds.
- **A rivalry reaches the sim as one number,** and affects both teams equally. The match number uses the club pair, or the nation pair in an
  international. For that pair and for the manager pair it takes the average of the two sides' strengths, and it is the larger of the two. It is a whole
  number from 0 to 100, with any fraction dropped, and 0 until rivalries exist.

## 6. Analytics coverage

**Source** says how a figure is made: **E** counted from events and their context, **M** calculated by a model over events, **P** measured
from the simulated movement. The table in F-1 shows what supplies each one. **Main drivers** are the attributes that must show through in the
figure. Without a driver a statistic would be noise, so each one needs at least one.

### 6.1 Players

| Area | Statistics | Source | Main drivers |
| --- | --- | --- | --- |
| Shooting | goals, shots, on target, blocked, distance, body part, big chances and misses, goals from set pieces and penalties, conversion | E; big chances M | Finishing, Long Shots, Heading, Composure |
| Shot quality | xG, non-penalty xG, xG per shot, post-shot xG, goals minus xG | M | Positioning, Anticipation, Finishing |
| Creating | assists, key passes, big chances created, passes into the box, through balls, crosses and accuracy, shot-creating and goal-creating actions | E; big chances M | Vision, Passing, Crossing |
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
| Shape | average positions, pass network, team width and depth, heatmaps, shot maps, pass maps | E; width and depth P |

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

One season of 380 matches in one league, for every club (S-9), with the tighter layout from section 3. The planned Ukrainian league has 16 clubs and 240
matches a season, so it needs roughly two thirds of these sizes:

| Kept, each match compressed separately | Compressed | Method |
| --- | ---: | --- |
| Every event, measured | 5.9 MB | Deflate |
| Positions of all 22 players at every shot, measured (one block for the season) | 0.4 MB | Deflate |
| Player lines: about 60 figures for each player in each match, measured | 0.2 MB | Deflate |
| **Full season** (6.61 MB before the rows are rounded) | **about 6.6 MB** | |
| **Lighter season:** player lines, goals, shots, cards, substitutions, fouls and corners | **about 0.55 MB** | Brotli |

**These sizes are a lower bound.** The measured record is smaller than F-1's. Its lines are mostly event counts, with no minutes played, nothing by pass length
or third and no xA or expected threat, and section 6 needs many more figures; its events have no pressing distance, no body part beyond a header flag and
none of the actions marked new. The new fields in F-1 should add about 1 MB a season for each league (an estimate, about 15%). The new actions, at under
100 a match and about 7 bytes each, should add under 0.3 MB more. The extra line figures are not estimated, and season totals assume one row per player a
season; a move or a second competition adds a row. The names in each season block (below) add about 0.01 MB a league a season (500 players at
about 20 bytes, an estimate), too little to move the totals below. P1 must measure again.

The owner's save is 0.12 MB today. Football Manager saves shared online are around 100 to 165 MB, and long careers are
reported at 500 MB to more than 1 GB. These are players' figures; no official average was found.

### How long data is kept (S-10)

The owner's range is five to ten seasons with 20 to 30 leagues. Sizes assume leagues of 20 clubs, after ten seasons of play, and count the current season as one:

| Choice | 20 leagues | 30 leagues |
| --- | ---: | ---: |
| Season totals and reports for all ten seasons, part of every choice below (estimate, before compression) | 50 MB | 80 MB |
| Five seasons in full | 710 MB | 1.07 GB |
| **Newest five in full, the five before in the lighter form (recommended)** | **765 MB** | **1.15 GB** |
| Ten seasons in full | 1.37 GB | 2.06 GB |

The recommended choice reaches ten seasons for about 8% more than five. In seasons six to ten a player's figures for every match, the goals and the shot
maps can still be opened. Pass maps, heatmaps and new kinds of analysis cannot. A setting can change both numbers.

**After ten seasons** only the season totals and the analyst reports (F-7) remain, and they are kept for ever. They add 5 to 8 MB a season for 20 to 30
leagues, so after 25 seasons the recommended choice reaches about 840 MB and 1.27 GB.

**When a player retires,** he leaves the save's index at the season change. His own pages, searches and comparisons then show only his name, position group
and season totals, and his scouting notes are deleted. **No block is rewritten:** his lines and actions stay inside the matches until those go by age, and his
old reports stay in the season blocks but can no longer be opened. A match he played still shows him, because it belongs to everyone who played in it. This is how
S-10 is met, for two reasons:

- **His data belongs to other players too.** A pass has a receiver and a tackle has an opponent, and team figures count all of them. In a test that removed
  a quarter of the players, none of the 380 matches was left intact.
- **Removing it would save little.** The lines of a whole league are about 0.2 MB a season. With retirement at about 36, roughly a quarter of the data in a
  ten-season window belongs to retired players, and about a tenth in a five-season window. **The window does most of the work.**

### How it is stored

**Nothing the career decides may ever read a block.** Blocks are for display and analysis only. Whatever a rule or a rival manager needs, such as form, minutes,
this season's totals and last season's figures, is in the save. A missing block can therefore never change a career. A screen may read blocks; a rule may not.

| Where | What | Kept |
| --- | --- | --- |
| Two blocks for each matchday | One with the lines, shots and key events (the lighter form), one with everything else | The first for ten seasons, the second for five |
| One block for each finished season | Results, final tables, season totals and reports, and the id, name and position group of every player listed in that season | For ever |
| The save | The list of its blocks; this season's results and totals, with each player's best and worst match and last five ratings and minutes; a career line for each active player; which reports exist and were bought; the index of players whose details may be shown | Replaced as the career moves on |

- **Every block is written once and never changed.** A season becomes lighter by dropping its second blocks. At a season change the save's totals move into a new
  season block, and a retired player's career line goes with them.
- **Old block versions stay readable after D-10.** Under D-10 a format change may still drop old saves and blocks. From the release that replaces D-10, every block
  version ever shipped stays readable and its reader is kept, because blocks are never rewritten.
- **Old matches and tables never show a bare id.** A player is listed in a season if a match header or a season-total row of that season names him. The season
  block is written before retiring players leave, and past seasons take names from it; the current season takes them from the save. If the block is missing,
  its names show as unavailable.
- **A career line includes last season's minutes, goals, assists and average rating,** combined over his clubs and competitions as in F-1, so rules have them in
  the summer window. The rating is the combined sum over the count of rated matches, in tenths, fraction dropped. A figure never recorded is marked so.
- **Best and worst match and the last five ratings and minutes are kept per player,** not per club or competition. Best and worst go by match rating, and a
  tie keeps the earlier match.
- **The save stays small:** this adds an estimated 6 to 9 MB before compression with 20 to 30 leagues, however long the career, of which recent form and last
  season's figures are about 0.1 MB each. An autosave writes only the save and the new blocks. Otherwise, late in a season with 30 leagues, every autosave would
  rewrite almost 200 MB.
- **`season-save` (#30) owns the block files:** it alone writes, reads and deletes them. It cannot see the save slots, so the client's slot store (D-P7-2) tells
  it which blocks are in use.
- **Write order:** new blocks first, then the save and its sidecar are swapped in as today. A block is written to a temporary name, flushed and renamed.
  An existing block is reused only if its content matches its fingerprint; otherwise it is written again. A crash leaves only unused blocks and temporary
  block files, which clean-up deletes. The sidecar repeats the save's block list, so cleaning up never has to decode a save.
- **Saves of the same career share blocks.** A block's name includes a fingerprint of its content, so saves that split get separate blocks. Each career
  has its own folder with its saves and blocks, so clean-up in one career never touches another. That must be built before P1 ([moving time forward design](moving-time-forward-design.md), section 7).
- **Clean-up** runs only just after a save is written. The slot store collects the lists from every sidecar, including those of Incompatible slots and ones set
  aside for a damaged slot, adds the running career's, and `season-save` deletes the other blocks. The list keeps one form in every later sidecar layout, and a
  save from before P1 has no blocks. **Nothing is deleted while any save's list cannot be read, or a save slot has a recovery backup or temporary file.** A load
  already refuses a save that does not match its sidecar, so no loadable slot can need a block outside these lists.
- **A block that is missing, damaged or from a newer version must not stop the career loading.** Its matches or its season say that the details are unavailable.
- **A save and its blocks travel as one unit.** An export to another PC embeds them in one file, and so does an authored career (#47) that is shared.
  Cloud sync (#39) sends the save with all its blocks or sends nothing. Approved rules of both need amending for this (section 8).

### Other limits

- Positions between shots are used to work out statistics and are not saved. Twice a second, they would add roughly 180 to 360 MB a season.
- **Time grows with the number of leagues too.** Thirty leagues are 300 matches on a full matchday: about 7 seconds on one core or 3 on six at the
  prototype's speed, and 15 seconds on one core at the target in section 9. Unity's speed is unmeasured. The game has one league today, and more depend
  on #43.
- Saving time must be measured in the Unity player. A match is compressed only once, which took about 1.3 ms with the old layout.
- The season save format version rises. Existing careers would stop loading, which D-10 allows for now. **The owner's
  current test career would be lost.**

## 8. Order of work

| Phase | Content | Done when |
| --- | --- | --- |
| P0 | Amend the specifications in the table below, write the People and the Fast match sim and match record specifications, define every metric in section 6, and source the real-football reference figures | Text approved |
| P1 | Match record with everything in F-1, definitions of the counted and measured figures, season totals, matchday and season blocks, the ten-season window and the retirement rule, with the existing quick-sim supplying only goals and cards and the rest marked not recorded | Save, resume, season-change and retirement tests pass, including a career longer than the window, missing blocks, and a crash during block writing or between the blocks and the save |
| P2 | Fast sim beside the current one, switched off: movement, located events, styles, reactions, stakes, kick-off times and overlapping matches, and People with one manager for every club (F-8), with #36's nation id and catalogue landed first | Section 9 checks pass for every **E** and **P** statistic, for styles (xG taken from the F-2 shot formula), for reactions and for managers |
| P3 | The models: xG, xA, expected threat, action value, goals prevented, ratings | Section 9 checks pass for every **M** statistic |
| P4 | The owner's saved team and tactics feed the sim, then careers switch to it; past scores and basic player statistics appear in the client | Owner plays five matchdays |
| P5 | Player comparison, team analysis, shot maps, heatmaps, pass networks and analyst reports (F-7) in the client | Owner can compare two players, read an old report and prepare for an opponent |
| P6 | Full engine: find the scoring cause, add events, fill the same record, take the same two stakes values and the wider manager style | Both sims pass the same checks **and the direct comparison in F-5** |

The [career world design](career-world-design.md) has its own order of work. Reports start in P5; a season that ended before that has totals but no report.

**Part of P1 and P4 is built (December 30, 2026, ERR-030-062):** the save keeps the current season's scores on its fixtures, and Fixtures shows them. P1 must read
the score from there or move it into the match record, not keep a second copy.

**Finished seasons are kept too (December 31, 2026, ERR-030-063):** the scores and dates of up to ten seasons, the upper limit of S-10. P1's ten-season
window must take over that list, not add a second one. Fixtures has labelled places for goalscorers, best performers (player, rating, highlights) and match
statistics. P1 fills the goalscorers, P3 the ratings and P4 the statistics. Until then they say "Not available yet".

P1 to P5 do not depend on P6, but **S-7 is not met until P6 is done.** D-11's interactive and delegated matches also need P6's record, stakes and manager-style
work (F-5). Finding the scoring cause can start at any time. PM-3's transfer screens need P1 to P4 and the player comparison from P5.

### Amendments

P0 approves the text for P1 to P5, and P6 approves its own. "First code" marks a specification with no code yet: the change is recorded in P0 and made
when that code is started. #54 is not amended here, and the [career world design](career-world-design.md) lists its own amendments.

F-1 and F-2 belong to no specification today. P0 writes and approves a new one, **Fast match sim and match record**, which owns them: record fields,
movement, decisions, shots and coefficients. #37 keeps the metric definitions, #30 the career use and #26 the manager rules.

| Specification | Requirements | Change | Phase |
| --- | --- | --- | --- |
| New specification: Fast match sim and match record | — | Owns F-1 and F-2: record fields, movement, decisions, shots, coefficients | P0 |
| #30 Season | FR-SN-021, Appendix B | The save carries the block list, this season's totals (keyed by player, club and competition), career lines with last season's figures, the index and (P2) People | P1 |
| #30 Season | FR-SN-029, section 3.5 | The season change writes the season block, with its players' names, drops old blocks and applies the retirement rule | P1 |
| #30 Season | FR-SN-012, section 3.4 | Still one day, one command and one commit; matches run in kick-off order and in five-minute steps | P2 |
| #30 Season | FR-SN-028, Appendix B | A fixture is saved with its kick-off time | P2 |
| #30 Season | New requirement | The stakes calculation: each club's aim and urgency at each five-minute step, from the live table and the positions that matter; the league averages for squad fit (F-2a) | P2 |
| #30 Season | FR-SN-013, 013a, 013b, section 3.4.1, T-SN-CAL-003b and 003c | Every unwatched match, the managed club's included, uses the fast sim; what a result depends on (F-3); cards come from the match | P4 |
| #30 Season | FR-SN-033 | Past results and statistics as read-only copies | P4 |
| #26 Presets | FR-TP-001, FR-TP-004, FR-TP-005 | A preset's formation is ignored; the manager's chosen formation is kept when a preset is applied | P2; engine P6 |
| #26 Presets | FR-TP-006 | The fast sim has no `MatchClock` or AI stride; it decides on the same five-minute marks, by its own steps | P2 |
| #26 Presets | FR-TP-008 | Decisions may also use squad fit, the aim and urgency #30 supplies, and rivalry, and may change the formation | P2; engine P6 |
| #26 Presets | FR-TP-009, section 3.3 | The fit rule in F-2a replaces the kick-off score formula and its affinity rows; a tie goes to the higher preference first | P2; engine P6 |
| #26 Presets | FR-TP-012, FR-TP-020, section 2.2.3 | The wider manager style, held by a person instead of three fixed characters | P2; engine P6 |
| #37 Analytics | FR-AN-002, 003 to 011, 020, 021, section 7.3 | May also read saved records and totals, which `season-save` keeps; today it reads only a live match | P1 |
| #37 Analytics | FR-AN-013, 014, new definitions | One definition for every metric in section 6; their code, xG included, moves to the record's assembly | P1; models P3 |
| #37 Analytics | FR-AN-019, section 7.2, Appendix D | The engine events it waits for now exist, extended to all of F-1 | P6 |
| #20 Code standards | Section 3.5.2 (used by FR-CS-046) | Tier rows for the record and People (Data), the fast sim (Composition) and #36 (set in P0) | P1, P2 |
| #36 National teams | FR-NT-009, section 7.1 (T0) | The nation id and append-only catalogue land first, on their own; the rest of T0 comes later. People stores the ordinal as an integer | P2 |
| Client slot store ([client design](interactive-unity-client-design.md), D-P7-2) | No requirement ids | The sidecar lists the save's blocks, and the store gathers the lists for clean-up (section 7) | P1 |
| #37 Analytics | New requirement, section 7.3 | The analyst report's content and minimum minutes (F-7); today #37 leaves saved reports to #38 and #30 | P5 |
| #30 Season | New requirement | The season block stores the reports, and the save records which exist and were bought | P5 |
| #20 Code standards | FR-CS-039, Appendix D.1 | The exception for several cores in F-3 | P2 |
| League bootstrap design ([document](league-bootstrap-design.md)) | KD-7, KD-8 | KD-8's fit to the engine ends when the fast sim replaces the quick-sim of KD-7 | P4 |
| #44 Discipline | FR-DC-010, FR-DC-011 | Cards come from every match, not only the engine's; the record supplies who took part, substitutes included | P4 |
| #41 Injuries | FR-MD-010, `AppearanceLoadWeight` | What counts as an appearance once there are substitutes; the weight is rescaled so a season's total stays within 10% of today's until W2 | P4 |
| #12 Positioning | FR-PA-039 | A formation may change during a match | P6 |
| #21 Tactics | Section 3.1 (ERR-021-009) | Formation is no longer read only at kick-off | P6 |
| #17 Events | Appendix A | Rows for the new engine events | P6 |
| #47 New game | FR-ED-013 | A save's own blocks count as part of the save; a shared one embeds them | First code |
| #39 Release | FR-PK-033, 034, 036 | Cloud sync treats a save and its blocks as one unit; storage limits to be checked | First code |
| #50 Migration | FR-MG-001, FR-MG-008 | A block's version is not part of a save's class. From the release that replaces D-10, every shipped block version stays readable and its reader is kept; only a damaged or newer-version block counts as missing | First code |
| #32 Scouting, #40 Finances | New requirement in #32; FR-FN-013 | The agency and its fee; #40 names only #31 and #34 as callers | With the transfer and scouting work |

The amendment to #16 for unwatched engine matches (F-5) is needed only if S-1 changes, or when delegated matches are built (D-11). Those matches also need
P6's record, stakes and manager-style work first.

## 9. Checks before it is switched on

P0 sets every band, limit, margin and sample size below that is not exact, before calibration; P6 sets the limit for check 11. All are measured on leagues
not used for tuning.

1. **Realism:** every statistic in section 6 falls inside a sourced band, for the league and for each position group. One that
   cannot be sourced is listed as unverified, not passed.
2. **Strength:** goals for and against by rating gap fall inside bands sourced from real leagues.
3. **Signal:** every player statistic correlates with its main drivers, and repeats from one half of a season to the other, between a lower and an upper limit.
   The upper one stops a public figure giving a hidden attribute away; the prototype's 1.00 for top speed fails it. Home and away are tested separately.
   Goals minus xG need not repeat: half a season has too few shots for a believable skill difference to show through luck, and real finishing figures repeat
   poorly too. It must still correlate with Finishing.
4. **Consistency:** player lines sum to the score, minutes are right after substitutions and red cards, and shots on
   target equal saves plus goals plus shots cleared off the line, own goals aside. Every **E** figure can be rebuilt from the saved events and their
   context while a season is kept in full. Every **P** figure is checked against the live movement during the match, because its positions are not saved.
5. **Repeatability:** any match order, any number of cores, and save then resume, give identical records. A career whose blocks have all been deleted continues
   exactly as one that has them.
6. **Speed:** the target needs changing. The prototype takes 23 to 24 ms a match on .NET 8, over the 10 ms budget in roadmap C1. Proposal:
   50 ms a match in the Unity player on the owner's PC: on one core, half a second for a round of one league and 15 seconds for 30 leagues. A round takes over
   two minutes today, since one full-engine match takes 2:00 to 2:17.
7. **Coverage:** an automatic check fails if any statistic in section 6 is missing or always zero.
8. **Styles:** with the set-up of section 3 (same squad, 4-4-2, reactions off), every preset falls inside a set range for xG, points and possession, and the
   presets come in the expected order: Possession has the most of the ball and Park the Bus the least; Gegenpress has the lowest PPDA and Park the Bus the
   highest. League averages can look right while a style is broken (section 3). Club strength alone must rule no preset out: at flexibility 1,000, clubs at every
   strength from −3 to +3 choose each preset sometimes. Flexibility must bite (preferences drawn as in F-2a): at 0 every manager picks his favourite and at
   1,000 the best-suited preset; the best-suited share rises at each of 0, 300, 500, 800 and 1,000, and at 800 is at least 60%, provisionally.
9. **Reactions:** level matches continued with different aim and urgency must differ in the expected direction, for home and away teams; a team with "none" must face
   fewer shots than with an aim and urgency 0. With stakes switched off, late results must stay close to real figures, because too strong a reaction creates
   too many draws. Live scores are tested like for like: play final-round matches to the 70th minute with values from the table before the round, then continue
   each twice from that moment, once with values from live scores and once from that table. A team needs a goal when its aim is above its goal difference and urgency is
   above 0. Teams that need one by the live scores but not by the table must score more in the live run. Teams that need one by the table but not by the live
   scores must face fewer shots in it. P0 sets the number of matches and both margins.
10. **Managers (S-12):** from the same position, managers with different styles must act and score differently, and one manager must stay
    recognisable with different squads.
11. **Closeness (S-7):** the comparison in F-5, once the full engine scores realistically.

## 10. Risks

- **Two sims can drift apart.** They share one record, one set of manager decisions and one set of checks, but a club could still do better in one
  than the other. This matters once a player can choose to watch or skip a match. Every later change to the engine needs the comparison run again.
- **S-7 depends on the engine's scoring fault,** whose cause is unknown.
- **Players may feel their choices do not matter** if their own tactics do little in the fast sim. P4 waits for those tactics, and each setting must show a measurable effect.
- **Late drama can be overdone.** If every last day has teams throwing players forward, it stops feeling special. The strength of reactions is a tuning value.
- **More numbers to tune.** Calibration must use a fixed set of targets, not taste.
- **S-5 makes this a much larger job than the first draft.** The phases let basic statistics reach careers before every screen is built.
- **Too much on screen.** Hundreds of figures can hide the useful ones. Screens should lead with a few per position and keep the rest one step away.

## Version history

| Version | Date | Change |
| --- | --- | --- |
| 0.16 | December 31, 2026 | Section 8: finished seasons are already saved (ERR-030-063), and Fixtures has places for the figures of P1, P3 and P4. |
| 0.15 | December 30, 2026 | Section 8: the current season's scores are already saved (ERR-030-062). |
| 0.14 | December 27, 2026 | After all PM-3 designs were read together: players out of position lose mental attributes, the owner's team and tactics come before P4, the owner's manager starts neutral, and each career has its own folder. |
| 0.13 | December 25, 2026 | After adversarial review AR-5: old block versions stay readable once D-10 is replaced, intensity counts time on the pitch, steps run on clock time, P2's exit names its xG source and the manager check, and F-5 and F-6 are made exact. |
| 0.12 | December 25, 2026 | After adversarial review AR-4: three stakes states, column combining rules, names in season blocks, a like-for-like live-score check and D-11's need for P6 are stated. Deadline-day staging, preset formations, one amendment row and speed figures are corrected. |
| 0.11 | December 25, 2026 | After adversarial review AR-3: #30 alone turns the live table into two values, squad fit is rescaled, a new specification owns F-1 and F-2, and row keys, the career line, the freshness floor and block writing are settled. |
| 0.10 | December 25, 2026 | After adversarial review AR-2: delegated matches stay in the engine, the nation catalogue comes first, and squad fit, minutes, block clean-up and the P4 injury total are made exact. Run commands and speed figures corrected. |
| 0.9 | December 25, 2026 | After adversarial review AR-1: the match record now supplies every statistic in section 6, rounds stay one day and one commit, and blocks never affect a career. Added season blocks, the People specification and one table of amendments. Evidence, formulas, sizes and checks corrected. |
| 0.8 | December 25, 2026 | S-11 approved. The daily timetable, shortlist and rival managers moved to the new career world design, with pointers left in F-6 and F-8. |
| 0.7 | December 25, 2026 | S-15 decided by the owner: rival managers are people who move between clubs. Added F-9, and a named manager for every club in P2. |
| 0.6 | December 25, 2026 | S-10 decided by the owner: a window of five to ten seasons, then totals and analyst reports, with a player's detail removed at retirement. Section 7 rewritten with a tighter layout and sizes for 20 to 30 leagues; season archives replaced by matchday blocks. Added S-12 to S-14 (manager style, analyst reports, shortlist), F-7 and F-8, a manager test, and S-15 (rival managers) as an open question. |
| 0.5 | December 25, 2026 | Second prototype: players move twice a second, clubs have styles, and managers react to score, stakes and live results. Added S-7 to S-9, and S-10 (season archives) and S-11 (time within a day) as open proposals. F-2a and F-6 are new; sections 3, 7 and 9 rewritten. |
| 0.4 | December 25, 2026 | S-6 decided: every event of the current season is kept, then tabulated. All 22 players now move before each action. Save estimate and limits rewritten. |
| 0.3 | December 25, 2026 | Added S-5 (full real-world analytics) and proposed S-6. New section 6 (coverage), located events, larger save estimate and extra phases. |
| 0.2 | December 25, 2026 | Recorded the owner's approval of S-1 to S-4. |
| 0.1 | December 25, 2026 | First draft, with prototype results. |
