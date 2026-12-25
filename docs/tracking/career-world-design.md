# Career world: daily time, training load, people and rivalries

**Created:** December 25, 2026 · **Version:** 0.1\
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

- **Time:** the smallest step is one day. A whole round shares a day, and the transfer window has only a first and last day.
- **Training (#29, built):** one ongoing focus for each player, applied once a day, matchdays included. Everyone starts on Balanced, where the daily
  load of 200 equals the daily recovery of 200, so tiredness stays at zero. No screen changes the focus, and training does not improve attributes yet.
- **Injuries (#41, built):** the daily risk adds a base, days with an appearance in the last seven, training tiredness, low condition and age, and
  subtracts toughness. It ignores minutes played, and early returns and hard tackles are planned for later.
- **Missing links:** a match does not leave a player tired for the next one. An injured player keeps training and gaining condition.
- **Staff (#34, not built):** named people with an age, skills and a lasting identity, but only three jobs, and only at the player's club.
- **Managers (#54, not built):** only the player's manager exists. Rival managers are ruled out (FR-MC-020 and 021).
- **Rivalries:** none. **No specification covers club, nation or manager rivalries**; the media specification (#35) mentions them only as a later
  extension. Clubs have no town or region that could make two of them neighbours.

## 3. Time within a day (C-1)

- **The day stays the basic step.** Training, recovery, contracts and the rest keep running once a day.
- **A day can hold a timetable:** a list of moments, each with a time in minutes from midnight and a fixed order for ties. Kick-offs, full times and the
  closing of a window are moments. The time is game time, saved with the career, never the PC's clock.
- **Ordinary days still pass in one step.** The clock appears only when there is something to follow.
- **Matchday:** results arrive in kick-off order. On the last day all matches move together with the live table.
- **Deadline day:** the window closes at a set hour, for example 23:00. The day moves an hour at a time, or to the next bid, reply or medical that needs
  an answer. Clubs become more willing to deal as time runs out, and a deal not finished by the hour fails.
- The player can always skip to the end of the day. The outcome uses the same rules.

This belongs to #30, which owns the calendar. #31's `IsWindowOpen` would take a time as well as a day. Deadline day needs its own design for how clubs behave.

## 4. The training week (C-2)

- **A week is a grid** of seven days with a morning and an afternoon. Each place holds one session, a match or rest.
- **A session has** a type (the six in #29: Balanced, Rest, Fitness, Technical, Physical, Tactical, plus recovery and set pieces), a length, an intensity from 0 to 1,
  and the players taking part: everyone, a position group, those who played, or those who did not.
- **A player's own focus stays** and sets what he gains most from. The week sets how much work he does.
- **The day is still calculated once.** The game adds up the day's sessions and applies them in one step, so #29's guard against running a day twice still works.
- **The kick-off time decides which place the match takes.** A player signed on deadline day trains from the next day.
- **Staff fill in the week automatically,** and the player changes it only if he wants to. Rival clubs use the same planner, coloured by their manager's style.

| Day | Morning | Afternoon |
| --- | --- | --- |
| Normal day | Fitness | Tactical |
| Day before a match | Light work and set pieces | Rest |
| Matchday, evening kick-off | Short warm-up session | Match |
| Matchday, early kick-off | Match | Rest |
| Day after a match | Recovery for those who played, normal training for the rest | Rest |

**Open problem:** Tactical and set-piece sessions have nothing to improve yet. No approved specification lets a team learn a formation or a routine. They can
be planned from the start, but they need that before they are worth choosing.

## 5. Tiredness, condition and injuries (C-3)

**One tiredness level for each player,** from 0 to 10,000. It is #29's existing training tiredness, widened so that matches add to it. #29 stays the only
part that changes it; #30 hands it the match figures, in the same way #36 already plans for international minutes.

- **Match load** `= 30 × minutes × intensity`. Intensity is 0.8 to 1.2, from distance and sprints compared with the usual figure for the position.
  *Example:* 90 minutes at 1.0 is 2,700. A 20-minute substitute at 1.1 is 660.
- **Session load** `= 10 × minutes × intensity`, with intensity from 0 to 1. *Example:* 90 minutes at 0.7 is 630.
- **Each day** `tiredness = (tiredness + load) × (1 − recovery)`, kept between 0 and 10,000. Recovery is about 0.30 a day: higher with Stamina, good physios and
  a recovery session, lower with age. *Example:* 0 before a match gives `2,700 × 0.7 = 1,890` the next morning and 926 two days after that.
- **The next match starts from** `tiredness / 10,000`, on the project's scale where 0 is rested and 1 is exhausted.

The same two-match week, Saturday and Wednesday, after several weeks of the same routine:

| Training between the matches | Starting tiredness on Saturday | On Wednesday |
| --- | ---: | ---: |
| Light sessions only | 0.12 | 0.15 |
| One full session on most days | 0.19 | 0.23 |

**What it changes:**

| Cause | Effect |
| --- | --- |
| Tired player | Starts the next match tired, gains less from training, and is more likely to be injured |
| Injured player | No normal sessions. Tiredness falls, and so does condition, so he returns short of his best |
| Early return | A higher risk of another injury for the first weeks (#41's later phase) |
| Hard tackles and fouls suffered | More injury risk the next day (#41's later phase) |
| Heavy training week | More growth and condition, more tiredness and risk |
| Busy fixtures | Managers rest players. The staff suggest who, and rival managers decide by their style and by how much the match matters |

**Two things to protect:**

- **A match must not be counted twice.** #41 already adds 5,600 to a base of 4,000, in millionths a day, for each recent day with an appearance. Once a match raises
  tiredness, and tiredness raises risk, that addition must shrink or go.
- **The total number of injuries must stay in the range already measured** for a season. This change should move injuries towards tired players, not add more.
  Both the injury and the tiredness numbers need setting again together.

The fast sim supplies minutes, distance and sprints for every player, so this works for every club and not only the player's own.

## 6. People (C-4)

**One register of people** covers managers, assistants, coaches, scouts, physios and analysts, at clubs or out of work. Each has a lasting identity, a name, age,
nationality, skills, personality, contract and career history. A manager also has a playing style, a reputation worked out from the record, and a shortlist.

- **People change jobs and roles.** An assistant can become a manager. A sacked manager can return as a coach.
- **Retired players can join the register.** Whether one does, and in which role, depends on his attributes and personality. The new person keeps a link to his playing
  record, whose season totals are kept for ever.
- **Managers bring people.** A manager may ask for trusted staff from the last club, if they are willing and the new club can pay.
- **Knowledge moves too.** A scout who joins a new club knows the players he has watched.
- **Every club is judged by the same rules.** A board loses patience with a rival manager for the same reasons as with the player. Rivals also resign, are hired
  away or retire, and new people replace those who retire.
- **A vacancy exists because someone left.** The club chooses among those who are free or can be tempted, by reputation and by how well their style suits the
  squad. The player competes for the same jobs.
- **Style moves with the manager.** *Example:* a Gegenpress manager joins a slow squad. With low flexibility he presses anyway and struggles; with high
  flexibility he waits until he has the players.
- **A rival's shortlist** guides which players his club tries to buy. AI clubs know every player's real ability today (FR-SC-025), so it needs no scouting.

**Who owns what (proposal):** #34 owns the register, because its staff already have a lasting identity and a club that can change. #54 owns a manager's jobs, record and
reputation and points to the person. #26 keeps the meaning of a playing style. #22 records what happened and decides nothing.

**Size:** 30 leagues of 20 clubs with eight people each, and a thousand out of work, are about 5,800 people. At an estimated 200 bytes each that is a little over 1 MB.

**Two steps:** every club first gets a named manager with a style, and nobody moves. Staff, hiring, sackings, moves and retirement follow with #34 and #54.

## 7. The manager's shortlist (C-5)

- **The list belongs to the manager, not the club.** It holds the players, the manager's notes and order, and the last scout report on each with its date.
- **After a change of club,** the manager keeps the reports as they were. The old club's scouts stop working for him.
- **One request sends the whole list to the new club's scouts.** They work through it in his order, at the speed their quality allows, and each finished
  player gets a new date. Anyone already at the new club is known fully and leaves the list. Without a club the list stays but cannot be updated.
- Retired players leave the list, unless they join the register as staff, where they can be found again.

**Three things stand in the way,** all in #32, which has no code yet:

1. It stores no shortlist (FR-SC-026).
2. Its knowledge never goes out of date, because a range always follows the player's current ability (FR-SC-010). **There would be nothing to update.** Dated reports
   that stay as written are listed there as a later extension, and this needs them.
3. It allows one scouting job at a time, so a list needs a queue. Its rule for changing club also has to run (#32 section 7.2).

A plain list with public statistics can come with PM-3's transfer screens.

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
- **They have a floor.** A traditional rivalry can cool, but never below its floor.
- **Managers start with some too,** each with a cause in the two careers.
- **The game's clubs are invented** (Ashford Town, Belmont Rovers and so on), so their rivalries must be invented as well, modelled on the kinds found in real football.
  Real clubs' and managers' names would need rights that this project does not have. The database editor (#47) could let players write their own.
- **Clubs need a town and a region** for local rivalries. That is new data in the club catalogue.

### New rivalries

Events add strength on the day they happen, up to 30 in a season for each side:

| Between | Event | Points |
| --- | --- | ---: |
| Clubs or managers | Title, promotion or relegation decided between them | 10 to 15 |
| Clubs or nations | Knockout defeat, more for a final | 5 to 10 |
| Any | Match with red cards, a late winner or a heavy defeat | 3 |
| Clubs | A player moves directly from one to the other | 5 to 10 |
| Managers | One replaces the other at a club | 10 |
| Managers | A former assistant becomes an opponent | 5 |
| Managers | One signs a player on the other's shortlist, once it is public | 5 |
| Managers | Public criticism in the media (#35) | 8 |

**At the end of a season** `strength = floor + (strength − floor) × 0.8`. Nations meet less often, so they fade at 0.9.

*Example, traditional:* a club rivalry has a floor of 60 and stands at 85. After a quiet season it is `60 + 25 × 0.8 = 80`.

*Example, new:* two managers fight for a title (10) and over a player (5), so strength is 15, and 12 after the season. Next season brings another title race
(10) and a public row (8): `12 + 18 = 30`, and they are rivals. That season ends at 24, and two quiet seasons later it has faded to about 15.

**A manager's rivalries follow him** to the next club, and never become the club's. Two rival managers at rival clubs give the match both.

### What rivalries do

- **Selection:** managers are less willing to rest players for these matches.
- **During the match:** both teams press a little harder and foul a little more. **Neither side gets an advantage from the rivalry itself.**
- **Afterwards:** the result counts for more with players (#33), the board (#45) and supporters.
- **Transfers (#31):** a club asks more from a rival or refuses, and some players will not make the move.
- **News and media (#46, #35):** previews, questions and headlines use the recorded causes.
- **Managers:** rivals watch each other's targets and comment on each other.

### Who owns it

No existing specification fits. #22 keeps memories only for the player's own circle, and #33 covers players inside one club. The proposal is **a small new
specification** that stores strengths and causes. Others receive the strength as a number, so nothing has to depend on it. It draws no random numbers. Only pairs with
some history are saved, and one below 5 with no floor is removed at the end of a season.

## 9. What has to change

| Specification | Change |
| --- | --- |
| #22 Living world | Records moves and rivalries as news; no longer expected to produce rival managers |
| #26 Tactical presets | Manager style, as in the companion design |
| #27, #30 Player data and season | Club town and region; timetable; hands match figures to #29 |
| #29 Training | Weekly plan, sessions, match load, the recovery formula, and no training while injured |
| #31 Transfers | Window with a closing hour; rivalry in willingness and price |
| #32 Scouting | Shortlist, dated reports, a queue, knowledge that moves with a scout |
| #33, #35, #45, #46 | Rivalry strength as an input; #45 also has to judge every club |
| #34 Staff | The register of people, more roles, every club, movement between jobs |
| #41 Injuries | Minutes and tiredness in place of appearance days; condition while injured |
| #54 Manager career | Rival managers (section 7.6 of that specification lists the details) |
| New | Rivalries |

## 10. Order of work

This is a proposal, and it fits around the fast sim's phases (P0 to P6).

| Step | Content | Comes with |
| --- | --- | --- |
| W1 | Kick-off times; a named manager with a style for every club; towns, regions and existing rivalries as data | P2 |
| W2 | Match load, recovery, condition while injured, and injuries set again | After P4, which gives every club real minutes |
| W3 | Training week, automatic planning, and the Training screen | After W2 |
| W4 | Deadline day and the plain shortlist | PM-3 transfers |
| W5 | The register of people: staff, hiring, sackings, moves, retired players, shortlist updates | #34, #54 and #32 |
| W6 | New rivalries and their effects | Transfers and matches first; media and news when #35 and #46 exist |

W2 before W3 matters: until matches cost something, there is nothing for a training plan to balance.

## 11. Checks

1. **Repeatability:** the same career gives the same result, whatever the order of clubs and after any save and resume.
2. **Injuries:** the season total stays in its measured range, tired players are hurt more often than fresh ones, and no match is counted twice.
3. **Tiredness:** a club with two matches a week that never rests anyone does worse than the same club that does.
4. **Training:** no single plan is best for every squad, and automatic planning is close enough to a good manual plan that ignoring the screen is fair.
5. **Jobs:** sackings a season fall inside a sourced real-football range over at least ten seasons, no club is without a manager for long, and the number of people stays steady.
6. **Rivalries:** over ten seasons some appear and some fade, and most pairs have none. With equal squads, a rivalry leaves home, draw and away results
   unchanged, and fouls and cards rise by no more than a set limit.
7. **Fairness:** the player and the rivals follow the same rules for load, injuries, jobs and rivalries.

## 12. Risks

- **Scope.** This is much more than PM-3 needs. The steps let a career improve without waiting for all of it.
- **Too much to manage.** Every part needs a good automatic choice, so that a player can ignore it.
- **Setting injuries again** affects squad availability everywhere, and today's numbers were fitted carefully.
- **Too many rivalries** would make none of them special. The number of pairs above 30 needs a limit in testing.
- **Saves break** when these blocks arrive, which D-10 allows for now.

## Version history

| Version | Date | Change |
| --- | --- | --- |
| 0.1 | December 25, 2026 | First version, from the owner's decisions C-1 to C-6. Sections 3, 6 and 7 build on F-6, F-9 and F-8 of the companion design. |
