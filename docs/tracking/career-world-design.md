# Career world: daily time, training load, people and rivalries

**Created:** December 25, 2026 · **Version:** 0.8\
**Status:** DIRECTION APPROVED by the owner on December 25, 2026. Every number is provisional, no specification has been amended, and
nothing here is implemented.\
**Purpose:** Sets out how a career day, tiredness and injuries, managers and staff, and rivalries should work together.\
**Companion:** [Fast match simulation](fast-match-sim-design.md), which supplies the match data this design uses. The daily timetable, the
shortlist and rival managers moved here from its sections F-6, F-8 and F-9.\
**Code read at:** `3f7f9407`.

## 1. Owner decisions

| ID | Decision | Section |
| --- | --- | --- |
| C-1 | Time passes within a day on days that need it: kick-off times first, then an hourly transfer deadline day. Other days pass in one step. | 3 |
| C-2 | Training is planned by the week, with up to two sessions a day. | 4 |
| C-3 | Matches, training, tiredness and injuries affect each other. | 5 |
| C-4 | Managers and all staff are people in one shared system. They change clubs and take their style and knowledge with them. | 6 |
| C-5 | A manager keeps a personal shortlist across jobs, and can ask the new club's scouts to update it. | 7 |
| C-6 | Clubs, nations and managers have rivalries. Some exist from the start, as in the real world. Others appear and fade during a career. | 8 |

C-1 settles S-11 in the companion design. C-4 widens S-15, and C-5 is S-14.

## 2. What exists today

- **Time:** the smallest step is one day. A whole round shares a day, and the transfer window has only a first and last day. Rounds are always seven days apart
  and there are no cups, so nobody plays twice in a week.
- **Training (#29, built):** one ongoing focus for each player, applied once a day, matchdays included. Everyone starts on Balanced, where the daily
  load of 200 equals the daily recovery of 200, so tiredness stays at zero. Condition can only rise. No screen changes the focus, and training does not
  improve attributes yet.
- **Injuries (#41, built):** the daily risk adds a base, days with an appearance in the last seven, training tiredness, low condition and age, and
  subtracts toughness. It ignores minutes played, and early returns and hard tackles are planned for later.
- **Missing links:** a match does not leave a player tired for the next one. An injured player keeps training and gaining condition.
- **Staff (#34, not built):** named people with an age, skills and a lasting identity, but only three jobs, and only at the player's club.
- **Managers (#54, not built):** only the player's manager exists. Rival managers are ruled out (FR-MC-020 and 021).
- **Rivalries:** none. **No specification covers club, nation or manager rivalries**; the media specification (#35) mentions them only as a later
  extension. Clubs have no town or region that could make two of them neighbours.

## 3. Time within a day (C-1)

- **The day stays the basic step.** Training, recovery, contracts and the rest keep running once a day, before the first moment of that day.
- **A day can hold a timetable:** a list of moments, each with a time in minutes from midnight (0 to 1,439) and a fixed order for ties. Kick-offs, full times
  and the closing of a window are moments. A kick-off time is saved with its fixture. No PC clock is used.
- **Ordinary days still pass in one step.** The clock appears only when there is something to follow.
- **Matchday:** a round stays one day and one command, as today (FR-SN-009 and 012). Kick-off times decide the order in which matches are played and shown
  inside that day, and the round is committed once, after its last match. In the final rounds all matches move together with the live table.
- **Nothing can be saved during a matchday,** the rule D-11 already sets for interactive matches. The game is saved before or after the round.
- **A round does not spread over several days** in the first version, although the prototype's did. That would be a later amendment to #30.
- **Deadline day arrives in two steps.**
  - **W4a, with PM-3:** the window gets a set closing hour, 23:00 to start with. The day still passes in one step, so every bid made on the last day is
    answered the same day, before closing.
  - **W4b, later:** the day moves an hour at a time, or to the next bid or reply that needs an answer. Clubs become more willing to deal as time runs out, and
    a deal not finished by the hour fails.
- **W4b waits for two things.** Clubs other than the manager's must be able to bid and buy, and the money on the other side of a deal must be settled. Today
  only the manager bids and is answered at once (#31 FR-TX-003, 024 and 025), and the other club's money never moves (FR-TX-005). #31 section 7.1 (T3) lists
  rival bidding and talks over several days, and section 7.2 defers bidding by AI clubs. The money is an open owner decision (`transfer-counterparty-ledger` in
  [open issues](open-issues.md#transfer-counterparty-ledger)).
- **The W4b day is a command of its own,** run after that day's normal steps and outside the fixed daily order. For now it cannot be saved between hours. How
  clubs behave, and whether that rule can be relaxed, belong to its own design. The player can always skip to the end of the day, under the same rules.

This belongs to #30, which owns the calendar. Its rules on the round's day, advancing days, saving and the daily order stay as they are (FR-SN-009, 010, 024
and 034). Only W4b adds a command (FR-SN-032), and with it #31's `IsWindowOpen` takes a time as well as a day.

## 4. The training week (C-2)

- **A week is a grid** of seven days with a morning and an afternoon. Each place holds one session, a match or rest.
- **A session has** a type (the six in #29: Balanced, Rest, Fitness, Technical, Physical, Tactical, plus recovery and set pieces), a length of up to 90 minutes,
  an intensity from 0 to 1,000 per mille, and the players taking part: everyone, a position group, those who played, or those who did not. A man gets
  `n / 45` of the sessions for those who played and the rest of those for the ones who did not, with `n` as under the table below.
- **A player's own focus stays** and sets what he gains most from. The week sets how much work he does.
- **The day is still calculated once.** The game adds up the day's sessions and applies them in one step, so #29's guard against running a day twice still works,
  and nothing is settled by the week (FR-TR-014).
- **The kick-off time decides which place the match takes.** The day's step runs before kick-off, so a morning session counts before the match.
- A player signed on deadline day trains from the next day.
- **The week is filled in automatically,** and from W3 the player changes it only if he wants to. A manager's style then colours it.

**The planner comes first (W2).** It is a fixed table of days, the same for every club. #29 owns it and picks each player's row. The root passes it the
club's match days and kick-off times from #30's calendar, the player's credited minutes of the day before, and the unavailable flag (section 5). In W2
nothing in the week can be edited, and the player's focus is still saved but changes no load, condition or tiredness. The planner's days, with the load each
adds (section 5):

| Day | Morning | Afternoon | Load |
| --- | --- | --- | ---: |
| Normal day | Fitness, 75 minutes at 800 | Tactical, 60 minutes at 500 | 270 |
| Day before a match | Light work and set pieces, 45 minutes at 300 | Rest | 40 |
| Matchday, kick-off from 13:00 | Short warm-up session, 20 minutes at 300 | Match | 18 |
| Matchday, kick-off before 13:00 | Match | Rest | 0 |
| Day after a match, after 90 minutes | Recovery, 40 minutes at 150 | Rest | 18 |
| Second day after a match, if the next is at least five days after that day | Rest | Rest | 0 |
| Summer rest day | Rest | Rest | 0 |

A player gets the first of these that applies:

1. Unavailable: no session and no recovery bonus, on any day.
2. Matchday: the matchday row, whether or not he is picked.
3. The first 21 days of the close season, the days between a season's last match and the next season's first: a summer rest day.
4. The day after a match, if he had more than 45 credited minutes in it: the recovery row, in part or in full (below). Anyone else goes on down this list.
5. The day before a match.
6. The second day after a match, under the condition in the table.
7. The rest of the close season (pre-season): from its 22nd day, five days go on to row 8 and two are summer rest days, repeating.
8. A normal day.

**Row 4 comes in gradually.** Let `n` be credited minutes − 45, kept between 0 and 45, and `other` the load he would get from the rows below. His load is
`other + (18 − other) × n / 45`, and his recovery bonus (section 5) is `30 × n / 45` per mille. Every division drops the fraction. *Example:* 65 minutes, then a
normal day: the load is `270 − 252 × 20 / 45 = 158` and the bonus 13. A sharp switch at any one number of minutes would make the man just over it much less fit
than the man just under it.

**What must exist first:** the editable week waits for #29's and #28's third phases, because training improves nothing until they are built. The planner's
table does not wait.

**Open problem:** Tactical and set-piece sessions have nothing to improve yet. No approved specification lets a team learn a formation or a routine. They can
be planned from the start, but they need that before they are worth choosing.

## 5. Tiredness, condition and injuries (C-3)

**Three words, three things:**

| Word | Meaning | Changes | Owner |
| --- | --- | --- | --- |
| Freshness | How much a player has left during a match | Every moment of the match | The match sim |
| Tiredness | What matches and training leave behind, 0 (rested) to 10,000 | Once a day, falls in days | #29 |
| Condition | Long-term fitness, 0 to 10,000 (best). A career starts at 7,000 | Once a day, moves over weeks | #29 |

**Tiredness has two parts, each 0 to 10,000:** match tiredness (new) and training tiredness (#29's existing counter). Their sum, at most 10,000, is the player's
tiredness. They stay apart so that a match and a session can carry different injury risk and neither is counted twice.

**Today's calendar has one round every seven days, so tiredness does almost nothing.** It starts to matter only when some league rounds fall in midweek (#30).
Those midweek rounds are the first part of step W2 and ship in the same landing as the new injury formula. Cups (#43) can add more later.

### The daily step

All values are whole numbers. Products use 64 bits, every division drops the fraction, and results are kept inside the ranges shown. All numbers are provisional.

- **Session load** `= 3 × minutes × intensity / 1,000`, 0 to 270 for one session. *Example:* 75 minutes at 800 is 180.
- **Match load** `= 30 × minutes × intensity × position / 1,000,000`, 0 to 4,320. `minutes` is **credited minutes** and `intensity` is 800 to 1,200 per mille,
  both as defined in F-1 of the [companion design](fast-match-sim-design.md). Position is 1,000, or 350 for a goalkeeper.
  *Examples:* 90 minutes at 1,000 is 2,700, a 20-minute substitute at 1,100 is 660, and a goalkeeper's 90 minutes is 945.
- **Recovery,** per mille a day, `= 300 + 4 × (Stamina − 10) − 3 × (age − 26)`, plus `30 × n / 45` on the day after a match if that day has a recovery session
  of at least 30 minutes (`n` as in section 4, so 30 after 90 minutes and nothing after 45 or less), kept between 200 and 400. From W5 a head physio can add up
  to 20. *Example:* Stamina 12 at age 26 gives 308, and 338 the day after a full match.
- **Match tiredness** `= (yesterday's value + yesterday's match load) × (1,000 − recovery) / 1,000`.
- **Training tiredness** `= yesterday's value × (1,000 − recovery) / 1,000 + today's session loads`.
- **Condition** `= yesterday's value − yesterday's value × 15 / 1,000 + gain`, where
  `gain = work × (900 + 10 × average of Work Rate and Stamina) × (10,000 − condition) / 4,000,000` and
  `work = today's session loads + 5 × credited minutes played yesterday`. The fitter a player is, the less he gains.

*Example:* a player with Stamina, Work Rate and toughness 12, aged 26, starts a match with match tiredness 210, training tiredness 352 and condition 7,557. He plays 90
minutes at 1,000 and has a recovery session the next morning, so recovery is 338. Match tiredness is `2,910 × 662 / 1,000 = 1,926`, and training tiredness is
`352 × 662 / 1,000 + 18 = 233 + 18 = 251`. Work is 468, the gain is 291 and the loss 113, so condition is 7,735.

### What tiredness and condition do

- **The next match starts from** `(tiredness − 200)² / 280`, in ten-thousandths, 0 to 5,000, and 0 when tiredness is 200 or less. The fast sim takes up to 18% from every
  attribute and 14% from top speed as freshness runs out, so the cost at kick-off is that share of this number.
  *Example:* tiredness 1,252 gives 3,952, which is 7.1% off every attribute and 5.5% off top speed. This curve replaces #29's straight line.
  The full engine takes the same number, but its effect there has not been measured.
- **Condition sets how fast freshness runs out:** `1,000 + (7,000 − condition) / 3` per mille of normal, 1,000 to 1,800. It never changes the starting level.
  *Example:* at 5,717, after three weeks out, it is 1,427. A match that costs 26% of freshness then costs 37%.
  Above 7,000, condition has no effect in a match or on injury; it is a reserve against time out.
- **Growth** (from W2) is multiplied by `1,000 − tiredness / 10` per mille, 500 to 1,000. Growth runs before training in the daily order, so it uses the
  tiredness of the day before, which the root passes in. *Example:* 1,252 gives 875.
- **Injury risk** for the day, in millionths, 0 to 16,000 (today's limit):
  `3,000 + 7 × match tiredness + #29's score + age − toughness`, plus the term for too little match play (below), where #29's score is
  `3 × training tiredness + (7,000 − condition, never below 0) − 40 × toughness`, never below 0. Age and the last toughness term stay as in #41 today.
  *Example:* the player above, the morning after his match: `3,000 + 13,482 + 273 + 0 − 343 = 16,412`, limited to 16,000. Six days later it is 4,703.

The match term replaces #41's 5,600 for each recent day with an appearance, so **no match is counted twice.** The root passes match tiredness to #41 as its match load.

**Substitutes come first.** From the fast sim's phase P4, before W2, a substitute counts as having played, and today's formula then gives him a starter's full 5,600 a day.
P4 therefore also rescales #41's appearance weight, so that the season's injury total stays within 10% of today's. Injuries and bans are measured again there. W2 counts
credited minutes instead: 20 minutes at 1,000 is a load of 600, against 2,700 for a full match.

**The injury and aging design.** The [injury and aging supplement](injury-aging-research-alignment-design.md), signed off by the owner on August 17, 2026, changes
the same risk score. Nothing in it is overturned here. W2 fits with it like this:

- **Short turnarounds (its R-3):** match tiredness already counts them, so W2 replaces the separate counter, and ERR-041-015 is not filed as written.
- **Too much and too little match play (R-2):** both raise risk. Match tiredness replaces the "too much" side. The "too little" side stays: W2 adds a small term
  for a player short of recent match minutes, and sets its size and what it reads when the rates are fitted again. The figures in this section leave the term out.
- **Recurrence, season-ending injuries and lasting effects (R-4, R-5, R-6)** stand unchanged. If any of them lands after W2, W2's injury total is measured again.
- **Age (R-1):** the formula keeps #41's age term as it is today. The part of R-1 not yet built would reshape that term, not add a second one, and the total is
  measured again if it lands after W2.

### When each value moves

1. The day's step runs before the round. The round then writes each player's match load, his credited minutes and the day, once, in the same commit as the result.
   #30 keeps and saves them beside the appearance record.
2. The next day's training step uses them, only if their day is the day before. Running a day twice changes nothing, as today.
3. A save made after the round and resumed must give the same next day as playing on. This needs its own test.
4. **Injured players:** the root passes an "unavailable" flag, taken from the injuries saved the day before. #29 then gives no sessions, and tiredness and condition fall.
   Training runs before injuries, so there is a delay of one day: a player hurt today has already trained, and a player passed fit today trains from tomorrow.
5. International minutes can arrive the same way (FR-NT-028), at an intensity of 1,000 unless movement totals come with them.

### Simulated results

Each row is the steady state after 40 weeks for an outfield player aged 26 with Stamina, Work Rate and toughness 12. Loads run from Sunday to Saturday, matches
are on Saturday, or Wednesday and Saturday. The planner's weeks are what section 4's table and rules give for those days, and "no match" is a player who does
not play. An 18 on the day after a match is a recovery session, and an 18 on a matchday is a warm-up. Costs are at the last kick-off of the week. Risk is the
week's total after the daily limit.

| Week | Session loads | Tiredness | Attributes | Top speed | Condition | Risk a week |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| One match, planner's week | 18, 0, 270, 270, 270, 40, 18 | 562 | −0.8% | −0.7% | 7,557 | 63,707 |
| One match, light week | 18, 0, 40, 40, 40, 40, 18 | 304 | −0.1% | −0.1% | 6,005 | 62,643 |
| One match, heavy week | 18, 486, 486, 486, 486, 40, 18 | 888 | −3.0% | −2.4% | 8,459 | 74,018 |
| One match, no training | 0 every day | 220 | 0.0% | 0.0% | 5,122 | 67,369 |
| Two matches, light sessions | 18, 40, 40, 18, 18, 40, 18 | 1,200 | −6.4% | −5.0% | 7,235 | 91,030 |
| Two matches, planner's week | 18, 270, 40, 18, 18, 40, 18 | 1,239 | −6.9% | −5.4% | 7,548 | 92,032 |
| Two matches, full training | 270, 270, 270, 18, 270, 270, 18 | 1,700 | −9.0% | −7.0% | 8,415 | 99,507 |
| No match, planner's week | 270, 0, 270, 270, 270, 40, 18 | 384 | −0.2% | −0.2% | 7,295 | 26,294 |

**Substitutes.** The same player on the planner's days, with the same minutes in every match, again after 40 weeks. His condition never falls below the unused
player's, and one minute more never moves it by more than 26. Risk and tiredness rise with the minutes.

| Minutes in every match | 0 | 1 | 20 | 45 | 60 | 90 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| One a week: condition | 7,295 | 7,300 | 7,436 | 7,593 | 7,580 | 7,557 |
| One a week: risk a week | 26,294 | 26,693 | 35,625 | 47,469 | 53,212 | 63,707 |
| Two a week: condition | 6,838 | 6,860 | 7,245 | 7,624 | 7,600 | 7,548 |
| Two a week: risk a week | 24,628 | 25,373 | 43,030 | 66,592 | 77,947 | 92,032 |

**Three matches in seven days** (Saturday, Tuesday, Friday), after 20 planner's weeks, with loads 18, 40, 18, 18, 40, 18 from Sunday to Friday.
Each row changes only what it names:

| Player | First match | Second | Third |
| --- | ---: | ---: | ---: |
| Average outfield player | −0.8% | −5.0% | −7.1% |
| Aged 18 | −0.5% | −3.7% | −5.1% |
| Aged 34 | −1.4% | −6.9% | −9.0% |
| Stamina 5 | −1.5% | −7.3% | −9.0% |
| Stamina 18 | −0.5% | −3.7% | −5.1% |
| Goalkeeper | −0.3% | −0.5% | −0.6% |

- **Resting a starter** before a third match is worth it when his replacement is less than about 7% weaker. For a starter at 15, that is a replacement at 14 or better.
- **A recovery session the day after a full match is always worth it,** so the planner puts it in, except in the summer break. Any other extra session is a trade: it
  raises condition, but also the cost at the next kick-off and the injury risk. Above 7,000 the added condition is only a reserve, so there the trade depends on
  growth (W3). With 40-minute sessions at 150 in every free half-day, the two-match week's cost goes from 6.9% to 7.3%.
- **9.0% is the most a player can lose at kick-off.** Older players and those with low Stamina reach it in a third match, so more work no longer shows for them.
- **With one match a week, a light week does as well as the planner's in the match:** the player starts fresher, but his freshness runs out 1.33 times as fast. The planner's
  week should win on growth. That could not be simulated, because training improves nothing yet.
- **An all-rest week** takes condition from 7,557 to 7,057. A heavy week lifts it to 8,047, costs 2.8% at the next kick-off and adds 14% to that week's risk.
- **Six weeks injured** takes condition to 4,172, and 60 days to 3,187. Freshness then runs out 1.8 times as fast. Returning to 7,000 takes 33 and 39 days of
  the unused player's week.
- **A summer break** of 21 days off takes condition to 5,717. Pre-season brings it back to 7,415 by the first match, 56 days after the last one.

**How the risk limit behaves.** With one match a week it removes 0.6% of an average player's risk, and it acts only on the morning after a match. With two matches it removes 7%,
and 13% for a player aged 34, who is at the limit four days in seven. So part of the extra risk of a crowded week is lost, most of all for older players. Raising the
limit to 20,000 would cut these to 0.4% and 4%. The first version keeps 16,000, #29's limit, because the present rates were measured with it.

**The season total stays close to today's.** Over 38 one-match weeks this gives 2.42 expected injuries for a starter (today's formula gives 2.46) and 1.00 for an unused
player (0.97), before time lost to injury. For 20 squads of 23 average players, with 0 to 5 substitutes coming on at 65 minutes, the same formulas give 753 to 765
injuries, 1 to 3% below today's 775 worked the same way (783 measured). A two-match week carries about 44% more risk than a one-match week, so W2's exit check
measures the total again with the midweek rounds.

### Effects at a glance

| Cause | Effect |
| --- | --- |
| Tired player | Starts the next match tired, gains less from training, and is more likely to be injured |
| Injured player | No sessions. Tiredness falls, and so does condition, so he returns short of his best |
| Early return | A higher risk of another injury for the first weeks (#41's later phase) |
| Hard tackles and fouls suffered | More injury risk the next day (#41's later phase) |
| Heavy training week | More growth and condition, more tiredness and risk |
| Busy fixtures | Managers rest players. The staff suggest who, and rival managers decide by their style and by how much the match matters |

The match record supplies minutes, distance and sprints for every player of every club. Interactive and delegated career matches (D-11) run in the full engine,
so they need the fast sim's P6 work on the record, stakes and manager style first: the engine must supply every figure that a career rule reads (score and goal
times, cards, minutes, distance, sprints, who played in goal).

## 6. People (C-4)

**One register of people** covers managers, assistants, coaches, scouts, physios and analysts, at clubs or out of work. Each has a lasting identity, a name, age,
nationality, skills, personality, contract and career history. A manager also has a playing style, a reputation worked out from the record, and a shortlist.

- **People change jobs and roles.** An assistant can become a manager. A sacked manager can return as a coach.
- **Retired players can join the register.** Whether one does, and in which role, depends on his attributes and personality. The new person keeps a link to his playing
  record, whose season totals stay in the season blocks for ever.
- **Managers bring people.** A manager may ask for trusted staff from the last club, if they are willing and the new club can pay.
- **Knowledge moves too.** A scout who joins a new club knows the players he has watched.
- **Every club is judged by the same rules.** A board loses patience with a rival manager for the same reasons as with the player. Rivals also resign, are hired
  away or retire, and new people replace those who retire.
- **A vacancy exists because someone left.** The club chooses among those who are free or can be tempted, by reputation and by how well their style suits the
  squad. The player competes for the same jobs.
- **Style moves with the manager.** *Example:* a Gegenpress manager joins a slow squad. With low flexibility he presses anyway and struggles; with high
  flexibility he waits until he has the players.
- **A rival's shortlist** guides which players his club tries to buy, once clubs other than the manager's can bid (section 3). AI clubs know every player's real
  ability today (FR-SC-025), so it needs no scouting.
- **No rule and no manager's list ever reads a match block.** They read only the save, so a missing block cannot change a career. In the summer window,
  when this season has few matches or none, they use each active player's career line, which holds last season's minutes, goals, assists and average rating.
  A screen may also read blocks.

**Who owns what (proposal):** a small new specification and assembly, **People**, owns the register. It holds a person id, name, age, nationality, role, employer and
playing-style values. The style values are whole numbers from 0 to 1,000. Nationality is stored as the ordinal of #36's nation catalogue. People has no skills, hiring or
effects, so it is not the early slice of #34 that D-11 rules out. Everything else points to the person id:

- **#34** adds skills, wages and hiring, and its `StaffId` becomes the person id.
- **#54** adds a manager's jobs, record and reputation.
- **#26** keeps the meaning of a playing style, and **#32** keeps the shortlist.
- **#22** records what happened and decides nothing.

**People's employer is the only stored employer of a person,** and #34 keeps none of its own. #34 and #54 decide a change. The root writes it to People in the same
commit as #54's tenure and #30's `ManagedClubId`, which also name a club, and a load that finds them disagreeing fails.

**Size:** 30 leagues of 20 clubs with eight people each, and a thousand out of work, are about 5,800 people. At an estimated 200 bytes each that is a little over 1 MB.

**Two steps:** People first holds one named manager with a style for every club, the player's own manager included, and nobody moves. It arrives with the fast sim's
phase P2. Staff, hiring, sackings, moves and retirement follow with #34 and #54.

## 7. The manager's shortlist (C-5)

- **The list belongs to the manager, not the club.** #32 owns it, under the manager's person id. It holds the players, the manager's
  notes and order, and the last scout report on each with its date.
- **After a change of club,** the manager keeps the reports as they were. The old club's scouts stop working for him.
- **One request sends the whole list to the new club's scouts.** They work through it in his order, at the speed their quality allows, and each finished
  player gets a new date. Anyone already at the new club is known fully and leaves the list. Without a club the list stays but cannot be updated.
- **When a player retires** he leaves the list, and the scouting notes on him are deleted. His season totals stay in the season blocks. If he joins the register as
  staff, he can be found there.

**Four things stand in the way,** all in #32, which has no code yet:

1. It stores no shortlist (FR-SC-026).
2. Its knowledge never goes out of date, because a range always follows the player's current ability and only the level and date are saved (FR-SC-006, 010 and 018).
   **There would be nothing to update.** Dated reports that stay as written are listed there as a later extension, and this needs them.
3. It allows one scouting job at a time (FR-SC-020), so a list needs a queue. Its rule for changing club also has to run (#32 section 7.2).
4. It drops what is known about a player when he is transferred or retires (FR-SC-019). A transfer to a third club must keep the dated report. Retirement stays as it is.

**A plain list comes first,** with PM-3's transfer screens: players in the manager's order, his notes and public statistics. It is a small block in the
career save, under the same person id, and #32 takes it over when it is built. The screen shows this season's figures from the save and earlier seasons from
their season blocks, marked unavailable if a block is missing. A screen may read blocks; a rule may not.

## 8. Rivalries (C-6)

**One system for three kinds:** club and club, nation and nation, manager and manager. Each has a strength from 0 to 100, and a dated list of what caused it, so the
game can always say why two sides are rivals. Each side has its own strength, because a rivalry can matter more to one of them.

| Strength | Meaning |
| --- | --- |
| Below 30 | History worth a mention |
| 30 to 69 | Rivals |
| 70 and above | Fierce rivals |

### Existing rivalries

- **They are part of the starting data,** written by hand with a kind, a reason and a strength for each side: neighbours, old title rivals, a disputed transfer, a
  border, a famous final.
- **They have a floor,** 0 to 80. A traditional rivalry can cool, but never below its floor.
- **Managers start with some too,** each with a cause in the two careers.
- **The game's clubs have names of their own.** From PM-3 the 16 Ukrainian clubs mirror real clubs in town and history ([club profile design](club-profile-design.md#4-part-a-club-identity)), so their
  starting rivalries follow the real ones, told with the game's names. Managers are invented, and so are their rivalries.
  Real clubs' and managers' names would need rights that this project does not have. The database editor (#47) could let players write their own.
- **Clubs need a town and a region** for local rivalries. That is new data in the club catalogue.

**What is saved and what is rebuilt.** Rivalries, their causes and managers are written into the save when a career starts and are never made again, so editing
the starting data changes only new careers. A cause is saved as an identity with its names and numbers, never as a sentence (#49). A club's town and region are
not saved: they sit in the club catalogue beside its name, are assigned by club id and are rebuilt on load, as the name is today (`Club` is not serialized, and
`CareerSession.Rebuild` calls `LeagueBootstrap.Generate`). So changing them also changes careers already saved, and nothing detects it until #50's generation
stamp is built (FR-MG-009 and 011).

### New rivalries

Events add points on the day they happen. Strength is a whole number from 0 to 100, and a side gains at most 40 in a season. An event counts for managers only
where the table names them; an event between two clubs then counts for their two managers.

| Between | Event | Points | Who gains |
| --- | --- | ---: | --- |
| Clubs, managers | A title, promotion or relegation decided between them (below) | 20 or 30 | Both: 30 for the one that lost out |
| Clubs, nations, managers | Knockout defeat; more in a final | 10 or 25 | The loser |
| Clubs, nations, managers | A match with a red card | 3 | Both |
| Clubs, nations, managers | Without a red card: a winner in the 88th minute or later, or defeat by four goals or more | 3 | The loser |
| Clubs | A contentious transfer: one of the seller's five best players, or any move between rivals | 5; 10 for rivals | The seller |
| Managers | One replaces the other at a club | 10 | The one replaced |
| Managers | A former assistant first becomes an opponent | 5 | Both |
| Managers | Public criticism in the media (#35) | 8 | The one criticised |

**Decided between them** means one pair for each of the three lines: the last club to finish on the right side of the line and the first on the wrong side, if they
are within 3 points. For the title that is the champion and the runner-up. The manager pair is the two in charge of those clubs when the season ends. Today's single
league has only the title line.

"Rivals" in the transfer row means the seller's side is at 30 or more. An ordinary transfer adds nothing.

**At the end of a season** `strength = floor + (strength − floor) × 8 / 10`, dropping the fraction. The floor is 0 for a new rivalry. Nations meet less often, so
theirs fades this way once every four seasons, one tournament cycle, and not each season.

**Removal.** A pair with no floor is removed at the end of a season once both sides are below 5 and nothing has happened for three seasons (eight for nations).

*Example, traditional:* a club rivalry has a floor of 60 and stands at 85. After a quiet season it is `60 + 25 × 8 / 10 = 80`.

*Example, new:* managers A and B fight for a title. A loses out (30) and B wins (20), then B criticises A (8): A stands at 38 and B at 20, a match number of 29.
After the season they are at 30 and 16. Next season another title race goes the other way, so A gains 20 and B 30: 50 and 46, a match number of 48, and they are
rivals. That season ends at 40 and 36, and two quiet seasons later they are at 25 and 22.

**Small events count when they repeat.** Three 3-point matches a season take a side to 30 in the sixth season. Two a season level off below 30.

**Nations build over several tournaments.** If the same nation keeps losing to the same opponent, knockout defeats reach 30 at the fourth meeting when they meet
every two years and the fifth when they meet every four. Final defeats reach it at the second.

### Simulated over ten seasons

A league of 20 clubs with one manager each, five traditional pairs (floors 35 to 60) and 185 other pairs, run 1,000 times. **Every rate here is an assumption, not a
measurement:**

- Each pair plays twice a season. A match has a red card 18 times in 100; if not, a late winner (8 in 100) or a defeat by four goals or more (5 in 100) counts.
- Each season, with an even chance each, a title is decided between two of the four strongest clubs and a relegation between two of the five weakest: one pair for
  each line, and their two managers. Promotion is not simulated.
- A cup of 16 clubs (needs #43). 30 moves inside the league, 15 in 100 of them taking one of the seller's five best players.
- Six managers are sacked, six criticise another, and two former assistants meet their old manager.

| Measure | Target | Result: mean (5% to 95% of leagues) |
| --- | --- | --- |
| New club pairs ending with both sides below 10 | At least 70% | 78% (74 to 81) |
| New club pairs where a side reaches 30 | 5 to 20 | 12 (8 to 16). 5 reach a match number of 30; 1.5 are still at 30 after ten seasons |
| Leagues where a new club pair reaches 70 | Some, at most 1 in 5 | 11% |
| Traditional pairs below their floor | None | None in any run |
| Manager pairs where a side reaches 30 | None set | 12 (8 to 16), counting every manager of the ten seasons |

The rates matter. Without the cup, which today's game lacks (as it lacks relegation, still counted here), 95% of pairs end below 10, 8 reach 30 and 6% of
leagues see a fierce new pair. With twice the match events only 41% end below 10, which misses the target, 17 reach 30 and 20% of leagues see a fierce pair.
With half, the figures are 88%, 10 and 8%. Doubling the moves changes little (76%, 12 and 16%). Among 32 nations with a 16-nation knockout every two seasons,
where stronger nations are more likely to qualify (drawn with weights 32 down to 1), one run in three has a new pair at 30 after ten seasons.

**A manager's rivalries follow him** to the next club, and never become the club's.

### What rivalries do

- **Selection:** managers are less willing to rest players for these matches.
- **During the match:** both teams press a little harder and foul a little more. **Neither side gets an advantage from the rivalry itself.**
  A rivalry reaches the sim as one number, and affects both teams equally. The match number uses the club pair, or the nation pair in an
  international. For that pair and for the manager pair it takes the average of the two sides' strengths, and it is the larger of the two. It is a whole
  number from 0 to 100, with any fraction dropped, and 0 until rivalries exist. A title race adds to both pairs, and counts once in a match because only the
  larger value is used.
- **Afterwards:** the result counts for more with players (#33), the board (#45) and supporters.
- **Transfers (#31):** a club asks more from a rival or refuses, and some players will not make the move.
- **News and media (#46, #35):** previews, questions and headlines use the recorded causes.
- **Managers:** rivals watch each other's targets and comment on each other.

### Who owns it

No existing specification fits. #22 keeps memories only for the player's own circle, and #33 covers players inside one club. The proposal is **a small new
specification** that stores strengths and causes. Others receive the strength as a number, so nothing has to depend on it. It draws no random numbers. Only pairs with
some history are saved.

## 9. What has to change

These are proposals. A specification that already has code is amended before its step starts. One without code is amended in its own first landing
(roadmap C6), as in the companion. Changes that the [companion design](fast-match-sim-design.md) needs for itself are in its own table.

| Specification | Requirements | Change | Step |
| --- | --- | --- | --- |
| People | New specification | The register in section 6, first with one manager for each club | W1 |
| #20 Code standards | Section 3.5.2 (used by FR-CS-046) | Tier rows for People and rivalries | W1 |
| #30 Season | FR-SN-012, FR-SN-028 | Kick-off times order the round and are saved with the fixtures (companion table) | W1 |
| #30 Season | FR-SN-013b | `ManagedClubId` and People's employer for the player are written together, and a load checks that they agree | W1 |
| #26 Presets | FR-TP-008, FR-TP-012, FR-TP-020 | A person holds the style, and decisions may use the rivalry number (companion table) | W1; rivalry W6 |
| League bootstrap design | KD-3 | Town and region for each club, assigned by id and not saved | With PM-3's calendar, before W1 |
| #30 Season | FR-SN-021, Appendix B | Rivalries and their causes are saved from the start of a career | W1 |
| #36 National teams | FR-NT-009, section 7.1 (T0) | The nation id and append-only catalogue land first, on their own; the rest of T0 comes later. People stores the ordinal as an integer | W1 |
| #49 Localisation | FR-LC-002, FR-LC-006 | No rule changes. Rivalry causes are saved as identities and values, not sentences | W1 |
| #50 Migration | FR-MG-001, FR-MG-008, FR-MG-011 | The new blocks are versioned; town and region join the regenerated data the stamp covers | W1, W2 |
| #47 New game | Section 2.2 (`AuthoredClub`), FR-ED-011, FR-ED-015 | An authored database carries towns, regions, managers and rivalries | #47's first code |
| Rivalries | New specification | Existing rivalries as data in W1, new ones and effects in W6 | W1, W6 |
| League bootstrap design (calendar constants); #30 `SeasonCalendar` | `DaysBetweenRounds`, `SeasonCalendar.Linear` | Some league rounds in midweek, in the same landing as the new injury formula. FR-SN-009 stands, because its round-to-day list already allows uneven gaps. W2 states whether the season keeps its length in days; if it shortens, #28's per-season ageing (FR-PG-005) is measured again | W2, first part |
| #30 Season | FR-SN-021, Appendix B | Match load, credited minutes and their day are saved. FR-SN-024 stands and gets the test in section 11 | W2 |
| #29 Training | FR-TR-002, FR-TR-018, FR-TR-019 | Match tiredness is a new saved field, so the save version rises | W2 |
| #29 Training | FR-TR-011, FR-TR-012, section 3.3 | A match may add to match tiredness, never to the training counter; the starting level uses both parts and the new curve | W2 |
| #29 Training | FR-TR-010, section 3.1, Appendix A | The planner's day table sets the load, and the focus sets no load or condition. Condition also comes from matches, falls every day, and gains nothing while unavailable; the new recovery rule | W2 |
| #29 Training | FR-TR-017, section 3.4 | The risk score reads training tiredness and condition below 7,000 | W2 |
| #41 Injuries | FR-MD-010, section 3.4 | The match load is match tiredness, not days with an appearance (which P4 has by then widened to substitutes), and a small term stays for a player short of recent match minutes (section 5). FR-MD-009 stands: #41 still reads no training state | W2 |
| #41 Injuries | FR-MD-011, KD-3 | The match load comes from the record's movement totals, which are not events in the ledger these allow | W2 |
| #41 Injuries | FR-MD-027 | The rates are measured again, after the same check at P4, and again on the midweek calendar. W2's fit sets the term for too little match play, and the total is measured again if R-1's remaining part or R-4 to R-6 of the injury and aging supplement lands later | W2 |
| #29 Training | FR-TR-003, FR-TR-013 to 015, FR-TR-023 | The week can be edited and is saved; the focus sets what is gained. The daily rules stand | W3 |
| #29 Training | FR-TR-006, FR-TR-007 | Growth takes the previous day's tiredness as an input (W2), and deep training is switched on (W3) | W2, W3 |
| #28 Progression | FR-PG-008 | No change to the rule. Its growth curve is built earlier, with PM-3's youth work ([youth design](youth-growth-facilities-design.md), step Y2), and takes the training input here | W3 |
| #30 Season | FR-SN-032 | A public command for the hourly deadline day | W4b |
| #30 Season | FR-SN-021, Appendix B | The plain shortlist block | W4a |
| #31 Transfers | FR-TX-019 | The window has a closing hour | W4a |
| #31 Transfers | FR-TX-020, section 3.5 | A bid is checked against the hour | W4b |
| #31 Transfers | FR-TX-003, FR-TX-005, FR-TX-024, FR-TX-025, sections 7.1 (T3) and 7.2 | Clubs other than the manager's bid and buy, and replies take time; the money on the other side of a deal is settled first | Before W4b and before rivals buy (W5) |
| #34 Staff | FR-ST-003, FR-ST-007, FR-ST-008, FR-ST-011, FR-ST-013, FR-ST-017 to 019, FR-ST-024 | More roles, `StaffId` becomes the person id, the employer moves to People, every club, movement between jobs, ageing, candidates from the register. Other clubs hire without a manager command, and willingness, reputation and style count beside the wage | W5 |
| #34 Staff, #29 Training | FR-ST-002, FR-ST-003, FR-TR-016 | The head physio also gives #29 a recovery bonus, 0 to 20 per mille and 0 for the neutral physio: a new staff input, of a type #29 defines | W5 |
| #54 Manager career | FR-MC-020, FR-MC-021, FR-MC-023, KD-3 | Rival managers (its section 7.6 lists what to settle) | W5 |
| #30 Season | FR-SN-029, FR-SN-031 | The season change gains a step that passes retiring players to People | W5 |
| #40 Finances | FR-FN-013, FR-FN-016 | Staff wages at every club, and compensation when a club takes another's person | W5 |
| #28 Progression | FR-PG-013, FR-PG-014 | At the season change a retiring player is passed to People, which may take him | W5 |
| #45 Board | FR-BD-002 | It holds a state for each club, and must now judge every club | W5 |
| #32 Scouting | FR-SC-006, 010, 018, 019, 020, 022, 026 | Shortlist, dated reports, a queue, and knowledge that moves with a scout. Notes on a retired player are still deleted | W5 |
| #22 Living world | Section 3.5, FR-LW-024 | Its background tier records rival managers' moves. It already decides nothing | W5 |
| #41 Injuries | FR-MD-010, FR-MD-013 | Hard tackles and early returns, already planned there as its later phase | After W2 |
| #30 Season | FR-SN-029, FR-SN-031 | The season change gains a step that fades and removes rivalries | W6 |
| #43 Competitions | FR-CP-019, FR-CP-020 | No rule changes. Cups add midweek days, and knockout results feed rivalries | W6 |
| #31 Transfers | FR-TX-001, FR-TX-003 | Rivalry in price and willingness | W6 |
| #33 Morale, #45 Board | FR-HS-010, FR-BD-007 | Rivalry strength as an input to their targets | W6 |
| #35 Media, #46 News | New questions; FR-NW-008 | Rivalry as a topic and as a kind of news item | W6 |

## 10. Order of work

This is a proposal, and it fits around the fast sim's phases (P0 to P6).

| Step | Content | Comes with |
| --- | --- | --- |
| W1 | Kick-off times; #36's nation id and catalogue; People, with a named manager and style for every club; existing rivalries as data, with no effect until W6. Towns and regions come earlier, with PM-3's Ukrainian calendar ([youth design](youth-growth-facilities-design.md), step Y1) | P2 |
| W2 | First some midweek league rounds; in the same landing, the planner's day table, match load, recovery, condition, injured players, and injuries set again | After P4 (real minutes for every club, injuries and bans measured again) |
| W3 | The editable week and the Training screen. Growth itself comes earlier, in PM-3 ([youth design](youth-growth-facilities-design.md), step Y2) | After W2, with #29's third phase |
| W4a | A set closing hour for the window, with last-day bids answered the same day, and the plain shortlist | PM-3 transfers, after W1 |
| W4b | The hour-by-hour deadline day | After the #31 work and the money decision in section 9; not scheduled |
| W5 | The rest of the register: staff, hiring, sackings, moves, retired players, shortlist updates | #45, #34, #54 and #32; rivals' buying also needs the #31 work in section 9 |
| W6 | New rivalries and their effects | Transfers and matches first; #33, #45, #35 and #46 for their effects, as each is built |

**What W1 needs from the fast sim:** from P0, the People specification and the kick-off time and manager style amendments; from P2, #36's nation id and catalogue,
then People with one manager for each club, and kick-off times. The rivalries specification and its data are W1's own work: section 9 lists
them, P0 does not approve them, and they ship with P2.

W2 before W3 matters: until matches cost something, there is nothing for a training plan to balance.

## 11. Checks

1. **Repeatability:** the same career gives the same result, whatever the order of clubs and after any save and resume. One test saves just after a round, resumes and
   advances, and compares every value with an uninterrupted run.
2. **Injuries:** on the planner's days with rounds seven days apart, as today, the season total, with the term for too little match play, stays within 10% of
   today's (about 780), whatever P4 measured. W2's exit check measures it again with the midweek rounds, against a range that W2 sets before calibration. It is
   measured once more if R-1's remaining part or R-4, R-5 or R-6 of the injury and aging supplement lands after W2. Players with above-average tiredness are hurt
   more often than the rest, by a margin W2 sets, and no match is counted twice.
3. **Tiredness:** the tables in section 5 are reproduced exactly from the session loads given there, and section 4's table and rules give the planner's weeks from a
   list of match days. Their risk figures are those without the term for too little match play. On the planner's days, with any number of minutes from 0 to 90 in every
   match, one or two matches a week, condition after 40 weeks is never more than 100 below the unused player's, and one minute more never moves it by more than
   100. There, one match a week also costs an average starter at most 2%, a third match in seven days 5 to 8%, and a goalkeeper at most 1%. A club with two
   matches a week that never rests anyone does worse than the same club that does, by a margin set in W2.
4. **Training:** no one fixed plan is best on both the one-match and the two-match calendar, and automatic planning is close enough to a good manual plan that
   ignoring the screen is fair. W3 sets both limits, in points a season.
5. **Jobs:** over at least ten seasons, sackings a season fall inside a sourced real-football range, no club is without a manager for longer than a set number of
   days, and the number of people stays within a set share of the start. W5 sources the range and sets all three.
6. **Rivalries:** at the event rates measured in W6, the targets in section 8 hold over ten seasons; W6 changes the points if they do not. With equal squads,
   a rivalry may move the home, draw and away shares, and may raise fouls and cards, only within limits that W6 sets before the test.
7. **Fairness:** the player and the rivals use the same code for load, injuries, jobs and rivalries. A test swaps which club is the player's and gets the same
   values.

## 12. Risks

- **Scope.** This is much more than PM-3 needs. The steps let a career improve without waiting for all of it.
- **Too much to manage.** Every part needs a good automatic choice, so that a player can ignore it.
- **Setting injuries again** affects squad availability everywhere, and today's numbers were fitted carefully.
- **Too many rivalries** would make none of them special. The simulation rests on assumed rates, and twice the match events already misses a target.
- **Saves break** when these blocks arrive, which D-10 allows for now.

## Version history

| Version | Date | Change |
| --- | --- | --- |
| 0.1 | December 25, 2026 | First version, from the owner's decisions C-1 to C-6. Sections 3, 6 and 7 build on F-6, F-9 and F-8 of the companion design. |
| 0.2 | December 25, 2026 | After adversarial review AR-1: tiredness, condition, injury risk and rivalry points rebuilt and simulated, rounds stay one day and one commit, a new People specification owns the register, and section 9 lists every amendment. |
| 0.3 | December 25, 2026 | After adversarial review AR-2: midweek rounds joined to W2, one stored employer, the nation catalogue brought forward, and the injury anchor, credited minutes, recovery bonus and title-pair rule made exact. |
| 0.4 | December 25, 2026 | After adversarial review AR-3: the planner's day table ships in W2 with its rules stated, rules use the career line in the summer window, and the physio bonus, hiring requirements and manager events are made exact. |
| 0.5 | December 25, 2026 | After adversarial review AR-4: recovery after a match comes in from 45 to 90 minutes so substitutes keep their fitness, W4 splits into W4a and W4b, and D-11's matches and W5 name their prerequisites. |
| 0.8 | December 30, 2026 | Section 8: the owner decided that the 16 Ukrainian clubs mirror real clubs under changed names, so starting club rivalries follow real ones. |
| 0.7 | December 27, 2026 | After all PM-3 designs were read together: growth and towns come earlier with PM-3, tiredness slows growth from W2, and bids on the last day are answered that day. |
| 0.6 | December 25, 2026 | After adversarial review AR-5: section 5 says how W2 fits the signed injury and aging supplement, and the season length, amendment timing, condition above 7,000 and four-goal defeat wording are made exact. |
