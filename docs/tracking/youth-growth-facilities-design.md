# Youth, growth and facilities

**Created:** December 26, 2026 · **Version:** 0.10\
**Status:** DIRECTION APPROVED by the owner on December 26, 2026, with steps Y1 to Y4 in PM-3. The [game design map](game-design-map.md) sets the timing: Y1 in PM-3 part 1, Y2 to Y4 in part 2 (roadmap D-20). No specification has been amended and nothing here is implemented. Every number is provisional.\
**Purpose:** Sets out where new players come from, how they improve, and how academies and facilities are built and kept up.\
**Fits with:** the [career world design](career-world-design.md) (steps W1 to W6) and the [fast simulation design](fast-match-sim-design.md) (phases P0 to P6).\
**Code and specifications read at:** `a0275ee`. PR #603 read at `96349d5e`.

## 1. Owner decisions

Given on December 26, 2026.

| ID | Decision | Section |
| --- | --- | --- |
| Y-1 | The league is in Ukraine. | 3 |
| Y-2 | Young players arrive on set dates that depend on the nation. | 3, 4 |
| Y-3 | The youth setup decides how good players are when they arrive. An 18-year-old starting for a top club is very rare. | 4 |
| Y-4 | Potential is fixed when a player arrives. | 5 |
| Y-5 | Facilities, coaching, training focus, personality and mentoring affect development. | 6 |
| Y-6 | Playing time at a level that suits the player's ability matters. Playing at the wrong level can stall him. | 6 |
| Y-7 | Too many matches at a young age lead to injuries. | 7 |
| Y-8 | Every club can have an academy. Top ones, such as Ajax's or Barcelona's, are very few and take heavy investment over many years. | 8 |
| Y-9 | Youth teams follow the real setup of the country, such as under-18, under-19 or under-21. | 4 |
| Y-10 | All facilities wear out and need investment. The manager asks the board, which decides from the club's money. Other clubs follow the same rules. | 8 |
| Y-11 | A nation's youth strength comes from about 50 to 60 years of national-team Elo ratings. Details come later. | 9 |
| Y-12 | PM-3 takes growth, lower starting ability, club-based youth quality and calendar dates. The rest comes later. | 10 |
| Y-13 | Every club has a youth group in PM-3. This adds to Y-12. | 4 |
| Y-14 | The game is set in peacetime Ukraine. Clubs play in their own towns on a normal calendar, and the war is not shown or mentioned. | 3 |
| Y-15 | The league has 16 invented clubs in real Ukrainian towns. | 3 |
| Y-16 | Mental attributes go on improving while physical ones decline. Every player reaches a point after which his physical attributes fall much faster. Given December 28, 2026. | 5 |
| Y-17 | A better academy brings more top talents, not a better group overall, so even the best have youngsters who do not make it. Given December 28, 2026. | 4 |

The growth pace is option B: a typical 17-year-old gains about 2 rating points by 24. It was proposed on December 25, and the owner has not objected. **Rating** here
means the plain average of a player's 31 attributes, each from 1 to 20.

## 2. What exists today

- **New players:** each retiring player is replaced one for one at the end of the season (#28, FR-PG-015). The newcomer is 16 to 20 years old, as good as an average
  senior, and unrelated to the club's strength. Differences between clubs vanish in about 23 seasons ([measured](evidence/career-drift-20261104/README.md)).
- **Growth:** one attribute point a year, always into the same attribute until it reaches 20. Training and potential do not affect the speed.
- **Academy (#42, approved, not built):** the player's club only, an intake every 365 days, and potential as the only thing quality can change. Prospects have no
  daily growth and no way to leave.
- **Facilities (#53, approved, not built):** four facilities with levels 1 to 5. Every club starts at level 1, and nothing wears out.
- **Dates:** the career counts days and has no calendar. The owner raised this in PM-2 play notes, finding 8.
- **League:** 20 invented clubs, 38 weekly rounds, a 56-day break, and mostly American names. A season lasts 315 days, but players age 365 days a year.

## 3. The Ukrainian season (Y-1, Y-2)

**A real calendar.** The career starts on July 1, 2026 as day 0, and each day number converts to a date by whole-number arithmetic. No PC clock is used.
A season is one full year, which also ends the mismatch between a 315-day season and a 365-day birthday. Ages come from the date of birth, so a player's
birthday is the same date every year.

**League shape,** taken from the real 2026/27 league as reported:

| Item | Real league | Proposal |
| --- | --- | --- |
| Clubs and rounds | [16 clubs, everyone twice](https://football24.ua/news/v-upl-ofitsiyno-vyznachyly-vsikh-uchasnykiv-sezonu-202627-948608), so 30 rounds | Same |
| Season (2025/26) | [First round around August 2, round 16 around December 13](https://unn.ua/en/news/upl-approved-the-calendar-for-the-202526-season-dates-and-first-matches-announced), [restart on February 20](https://uaf.ua/en/news/tag/1040), end in late May | August 1 to early June, with a break from mid-December to late February |
| Going down | [15th and 16th go down; 13th and 14th play off](https://tsn.ua/prosport/vyznachylysia-vsi-kluby-uchasnyky-upl-sezonu-202627-3102452.html) | Waits for a second division |
| Foreign players | [Up to seven on the pitch, eight if one has an EU passport](https://suspilne.media/sport/1360582-v-upl-zminili-limit-na-legioneriv-so-vin-oznacae/) | Later, once players have nationalities |
| Youth team | [Every club must have an under-21 team from 2026/27](https://www.rbc.ua/rus/entertainment/upl-stane-bilshe-komand-shcho-zminitsya-nastupnogo-1766393353.html) | Section 4 |

A trial calendar for 2026/27 fits: 16 rounds from August 1 to December 12, 14 from February 27 to June 5, five free weekends and eight clear weeks in summer.
It matches [the published dates found so far](evidence/ukraine-season-calendar-20261226/README.md) to within a day.

**These facts come from search summaries.** The Ukrainian sites cannot be opened from this environment, so the regulations themselves must be read before the numbers
are used.

**Clubs** are invented (Y-15), as the [art plan](../planning/art-pipeline-foundation.md) requires until rights are secured, and sit in real Ukrainian towns and regions. The setting is peacetime (Y-14). Player names come from a Ukrainian list.

## 4. Where new players come from (Y-2, Y-3, Y-9)

**Every new player arrives through a club's youth intake.** One-for-one replacement of retiring players ends.

1. **Intake day.** Each nation has a window in the year, and one day in it is drawn each season. For Ukraine the window is March 1 to 20. Football Manager 2018
   [listed Ukraine between March 6 and 14](https://www.footballmanagerblog.org/2017/11/football-manager-2018-regens.html); no real-life date was found. All clubs in a nation share the day.
2. **Who arrives.** Six players a club, aged 16 or 17, in roughly the same mix of positions as a senior squad.
3. **Youth group.** They join a group of up to 24, separate from the 25-man squad. They train and improve every day.
4. **Promotion.** At the end of June, a club fills each place left by a retiring player with its best youngster in that position. It may also promote one who is already
   better than its weakest player there, up to 25. The manager chooses for his own club, and the same rule fills any place he leaves open.
5. **Leaving.** A player who is 20 on June 30 and not promoted leaves and can be signed by any club until he is 23.
6. **New careers** start with full youth groups, and squad players under 26 start below the level they are expected to reach.

**How good they are on arrival** depends on the club's academy standing (section 8), a number from 0 to 1,000:

```text
shift     = (standing − 450) / 100                             from −4.5 to +5.5
spread    = 1.4 + 0.2 × shift, but at least 0.4                one standard deviation, in rating points
talent    = random number from a normal curve × spread
potential = average club's middle + 0.65 × shift + talent
room      = 2.9 + 0.55 × talent, with a random part of 0.6, but at least 0.6
arrival   = potential − room
```

| Academy | Potential: nine in ten fall between | One in 100 has more than | Arrive with ability between | Below an average club's middle youngster |
| --- | ---: | ---: | ---: | ---: |
| Weak (standing 200) | 7.1 and 10.1 | 10.8 | 4.4 and 6.8 | 96% |
| Average (450) | 7.9 and 12.6 | 13.7 | 5.8 and 8.7 | 49% |
| Strong (700) | 8.7 and 15.1 | 16.5 | 7.1 and 10.7 | 19% |

*Example:* standing 700 gives a shift of +2.5, so its middle youngster has 1.6 points more potential than an average club's, and its spread is 1.9 instead of 1.4. Before this change (Y-17) everyone there got the full +2.5, and almost nobody was below the average club's middle.

Only standings from 150 to 750 have been modelled. The formulas become whole-number arithmetic when the specification is written.

**A typical newcomer at an average club** arrives rated about 7, with potential of about 10. First-team players at 24 to 29 average about 11. So he needs years, not weeks.
**Exceptional prospects** are about 2% of arrivals at an average academy, and get 1.5 to 3.5 points added to their talent. The share runs from 0.5% at standing 150 to 3.5% at 750.

### Does it work?

**The newest run** uses the new rating, the new ageing (Y-16) and three ways to spread arrivals, from a [rough model](evidence/youth-spread-model-20261228/README.md) of 30 seasons, eight times each:

| Check | Everyone shifted equally | **Chosen** | Third of the shift, widest spread |
| --- | ---: | ---: | ---: |
| Gap between the top and bottom four clubs, start to season 30 | 4.8 to 4.9 | **4.8 to 4.4** | 4.8 to 3.6 |
| League average, start to season 30 | 11.24 to 11.13 | **11.24 to 11.20** | 11.24 to 11.22 |
| Under-21s among first-choice players | 4.1% | **4.7%** | 4.3% |
| Under-19 first-choice players at the four strongest clubs, a season | 0.20 | **0.25** | 0.24 |
| Strong academy's youngsters below an average club's middle | 0% | **19%** | 31% |

- **The chosen spread keeps 92% of the gap** between clubs. Going further loses a quarter of it, which fails check 3.
- **Weak academies rarely find a gem.** About four in 100 of their youngsters beat an average club's middle one, and few by much. That is the price of keeping clubs apart without transfers. It should be looked at again when clubs buy.
- **Older players lasting longer did not lift the league or block the young.** Squad players over 33 stay at 19%.
- The [transfer model](evidence/transfer-market-model-20261227/README.md) has not been run with this spread yet.

**The first run,** on the old rating and before Y-16 and Y-17, compared the main choices. A [rough model](evidence/youth-growth-model-20261226/README.md) ran 30 seasons eight times. It has no transfers, injuries, matches or playing time.

| Check | Proposal | Same youth quality everywhere | No youth group |
| --- | --- | --- | --- |
| Gap between the top and bottom four clubs, start to season 30 | 4.8 to 5.0 | 4.8 to 0.1 | 4.8 to 4.9 |
| Under-21s among first-choice players | 4.3% | 3.9% | 8.4% |
| Under-19 first-choice players at the four strongest clubs (total, as each season starts) | 0.2 | 0.1 | 1.0 |
| Arrivals ever promoted | 23% | 23% | All |

- **An 18-year-old starter at a top club is rare,** about one in five seasons across the four strongest clubs. Letting clubs promote from 16 gives 0.3, so an age limit is not what makes it rare.
- **For comparison,** players under 21 who could play for that country's youth team got
  [1.9% of league minutes in Italy to 7.8% in France in 2025](https://football-observatory.com/IMG/sites/b5wp/2025/wp522/en/). The measures differ, so this is only a rough check.
- **No club ran out of players,** and no group passed 24.
- **The youth group is part of PM-3 (Y-13).** Without it, each retiring player is replaced by someone aged 16 or 17, and teenage starters at top clubs become five times as common.

**Academies stand in for transfers at first.** Other clubs cannot buy players yet, so only youth quality can keep strong clubs strong. This design first planned to halve the shift
once they can. The [draft on clubs and transfers](clubs-and-transfers-design.md) found that the full shift holds the gap better even then, so it stays, and is measured again when clubs buy.
Halved with no transfers, the gap falls from 4.8 to 2.7.

**Youth matches (later).** The youth team follows the nation's rules, stored as data: age limit, older players allowed, number of teams. For Ukraine that is the under-21 league, open to
[players born in 2005 or later in 2026/27](https://football.ua/ukraine/584810-uaf-zatverdila-novijj-reglament-upl-na-sezon-202627.html), with up to six older players named and five on the pitch. The separate
[under-19 league](https://uaf.ua/en/news/semi-professional-status-increased-competitiveness-sporting-principle-the-ukrainian-football-association-updates-the-format-of-national-and-regional-league-competitions-for-u-19-teams)
of 14 teams can follow. The fast simulation plays these matches. The group then keeps players until the under-21 age limit, so its limit of 24 (#42) must rise.

## 5. How players improve (Y-4)

**Potential never changes.** It is hidden. Screens show ability, and later a coach's or scout's estimate as a range.

Each day a player banks growth, measured in the game's ability units (0 to 10,000):

`growth a day = room × 20% × age factor × conditions × freshness / 365`

- **Room** is potential minus current ability. More room means faster growth, and growth slows as a player nears his potential.
- **Age factor** is today's curve: 1 until 22, falling to 0 at 26.
- **Conditions** (section 6) run from 0.2 to 1.4, and are 1 until those parts are built.
- **Freshness** is the career world's 0.5 to 1.0 for tiredness, and is 1 until step W2.

*Example:* a 17-year-old outfield player with room of 2,250 banks 1.23 units on the first day and about 408 in the first year. A point in an ordinary attribute costs 13.2 units and one in a key attribute 52.6,
or 25 on average, so he gains about 16 points spread over his attributes.

**Points spread out.** Each attribute has a share, set by position and by training focus. A point goes to the attribute that has received the fewest points since he arrived, compared with its share, so no random draw is needed. His level in it does not count: otherwise a weakness he arrived with would soon vanish. An attribute at 20 passes its share to the others.

| Room on arrival, in rating points | Gain by 21 | Gain by 24 | Gain by 26 |
| --- | ---: | ---: | ---: |
| Small (1.8) | 1.0 | 1.3 | 1.4 |
| Typical (2.9) | 1.7 | **2.2** | 2.2 |
| Large (4.6) | 2.6 | 3.4 | 3.5 |

In normal conditions a player closes about 77% of the gap, so most never reach their potential. Key attributes gain about 7 points by 24 for a typical player and about 11 for one with large room.

### Ageing (Y-16)

**After growth ends at 26, each kind of attribute follows its own path.** This replaces today's single decline from 29.

| Attributes | Change a year, each |
| --- | --- |
| **Speed and stamina** (Pace, Acceleration, Agility, Stamina) | None until 26, then a loss that reaches 3.5% of its present value by 28. After the turning point, a further 10%, reached over two years |
| **Strength and Balance** | Half of that |
| **Mental** (all nine) | +0.15 from 26 for the rest of his career |
| **Technical and keeping** | None until 33, then falling to −0.2 by 35 |

**The turning point** is the age when a player's body starts to go. It is 32 on average, from 30 to 34, and three years later for keepers. It is drawn when he arrives, never changes in PM-3, and is hidden. Later, serious injuries and
too many matches when young can bring it forward (section 7).

**Mental gains come from experience, not talent.** They continue even for a player who has reached his potential, so his rating can pass it, by 0.05 to 0.1 points on average and by up to about half a point. Better reading of the game also delays retirement a little under today's rule (#28 §3.4).

**A new career's older players have already aged.** Creation ignores age today, so a 34-year-old winger would start with a 20-year-old's legs. Y2 draws each one's turning point and applies this table from 26 to his present age.

| Average player's rating, turning point 32 (keepers 35) | 24 | 28 | 30 | 32 | 34 | 36 | Best at |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Winger | 11.0 | 11.0 | 10.8 | 10.6 | 10.1 | 9.4 | 24 to 28 |
| Striker | 11.0 | 11.0 | 10.8 | 10.7 | 10.3 | 9.7 | 27 |
| Centre back | 11.0 | 11.1 | 11.0 | 11.0 | 10.8 | 10.5 | 28 |
| Central midfielder | 10.9 | 11.0 | 11.0 | 11.0 | 10.8 | 10.5 | 32 |
| Goalkeeper | 11.0 | 11.0 | 11.1 | 11.1 | 11.1 | 10.9 | 33 |

Figures are on the new rating, from a [small model](evidence/position-rating-amendment-20261228/README.md) that follows one average player with no growth, injuries or matches. Outfield positions age differently only because they need
different attributes; keepers also turn later. This replaces the fixes proposed at R-7 and R-8 in the [injury and aging supplement](injury-aging-research-alignment-design.md), which found that today's decline takes the wrong attributes first. Its research puts
the average peak at 25 to 27, with wingers at about 26, centre backs holding until 31 or 32, and keepers last. Wingers, centre backs and keepers fit that. Central and defensive midfielders do not: they stay level until 32 or 33, because their positions ask most for mental attributes. The 30-season model showed no harm from it, so it stays until matches can show more.

**Losses are a share of what a player has,** so nobody's legs vanish. At 35 an outfield player keeps about 62% of the speed he had at 24, at strong and weak clubs alike. **The rating shows only part of it:** a centre back who has lost a third of his speed rates just 0.3
points lower, so computer clubs may keep him too long. Matches must show whether that costs them enough.

**Older players will last longer than now.** The 30-season model was run again with this rule: the league's average and the share of older players stayed level (section 4).

## 6. What changes the speed (Y-5, Y-6)

**One rule combines everything.** Each part adds or subtracts a share, and the total stays between 0.2 and 1.4:

`conditions = 1 + playing time + coaching + training ground + personality + mentoring`

| Part | Range | From |
| --- | --- | --- |
| Playing time | −0.80 to +0.30 | Minutes and match level |
| Coaching | −0.10 to +0.10 | #34, the coach of his group |
| Training ground | 0 to +0.10 | #53, by level |
| Personality | −0.10 to +0.10 | #33, professionalism, determination and ambition |
| Mentoring | 0 to +0.05 | #33, a respected senior player in his position group |

Training focus is not in the list, because it decides *where* points go, not how many. The academy is not either: it acts only on arrival. **Nothing may multiply growth outside this rule except freshness.**

**Playing time** is worth most when the match is at the player's level or up to 1 point above it. Match level is the average rating of the 22 starters.

| Match level minus his ability | −3 | −2 | −1 | 0 to +1 | +2 | +3 | +4 or more |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Worth of each minute | 10% | 40% | 70% | 100% | 40% | −20% | −80% |

Values between columns are in proportion. Below −3 the worth stays at 10%. A minute far above his level does harm, so a youngster thrown in too early does worse than
one who never plays.

`playing time = −0.30 + 0.60 × useful minutes in the last 365 days / 2,000`

| A typical player whose every year is like this | Conditions | Gain by 24 |
| --- | ---: | ---: |
| Never plays | 0.70 | 1.8 |
| 900 minutes at his level | 0.97 | 2.1 |
| 2,000 minutes at his level | 1.30 | 2.4 |
| 2,000 minutes, 2 points too easy | 0.94 | 2.1 |
| 2,000 minutes, 2 points too hard | 0.94 | 2.1 |
| 2,000 minutes, 3 points too hard | 0.58 | 1.6 |
| 2,700 minutes, 4 points too hard | 0.20 | 0.7 |

*Example:* 2,000 minutes at 40% are 800 useful minutes, and `−0.30 + 0.60 × 800 / 2,000 = −0.06`, which gives 0.94.

The damage is a stall, not a loss: potential stays the same, and growth recovers when he plays at the right level. A typical 17-year-old, rated about 7, does better in the under-21 team than in senior football, where
the level is about 10.5. A rare one rated 10 gains most from senior matches.

The rating used here must judge a player in his own position. Today's plain average counts goalkeeping for everyone.

## 7. Too many matches too young (Y-7)

- **Short rest** is already covered: match tiredness in the career world design raises injury risk after matches close together, at any age.
- **The new part is the yearly total.** Each age has a comfortable number of minutes in the last 365 days, counting senior, youth and national-team matches:

| Age | 16 | 17 | 18 | 19 | 20 | 21 and over |
| --- | ---: | ---: | ---: | ---: | ---: | --- |
| Minutes | 900 | 1,500 | 2,100 | 2,700 | 3,300 | No limit |

`extra injury risk = 4% for every 100 minutes over, up to 60%`

The limit rises day by day between birthdays, and the extra risk fades to nothing between the 20th and 21st birthdays. *Example:* a player who has just turned 18 with 3,300 minutes is 1,200 over, so the risk is 48% higher.

- **Repeat injuries** (R-4) and **lasting damage after serious injuries only** (R-5 and R-6) are already signed off in the injury and aging supplement. They land with this, not as a second system.
- **The game warns first:** a player's screen shows his minutes against the limit, and the assistant speaks up at 80%.

The cases behind this are real but disputed. ESPN reports [five hamstring injuries for Pedri by the age of 20](https://global.espn.com/football/story/_/id/38997046/are-youngsters-gavi-pedri-saka-playing-too-much), while
[Squawka questions](https://www.squawka.com/en/?p=1233909) whether workload caused his injury. The minutes in the table are a judgement, not a medical finding.

## 8. Academies and facilities (Y-8, Y-10)

**Academy standing** is a number from 0 to 1,000 that moves slowly. Once a year it moves towards a target, by at most 40 up or 60 down. The target is the **lowest** of three limits, so money alone is not enough:

- **Youth facilities:** level 1 allows 300, level 2 450, level 3 600, level 4 800 and level 5 1,000.
- **Yearly academy budget,** compared with what the target needs.
- **Youth coaching and recruitment staff.**

*Example:* a club at 400 that does everything right reaches 700 in 8 years and 900 in 13. If it then cuts its budget to the level for 300, it falls below 700 in 4 years.

**How rare the best are:** 900 and over is the Ajax and Barcelona level, meant for about ten clubs in the world. The Ukrainian league starts between 150 and 750, in order of club strength, with none above. In PM-3 the number is fixed for each club. It starts to move when budgets, staff and facilities exist.

**Facilities wear out.** Each of the four (training ground, youth, medical, stadium) has a condition from 0 to 1,000 beside its level.

`condition lost a year = 200 × (1 − share of upkeep paid)`

At 0 the facility drops one level and its condition returns to 1,000. *Example:* with no upkeep a level is lost after 5 years; with half, after 10. Higher levels cost more to keep.

**Who decides:** the manager asks for an upgrade, more upkeep or a bigger academy budget. The board weighs the cost against the club's money, its plans and its confidence in the manager, and answers yes, no or later. Other clubs' boards use the same rule. Costs are left open, because the economy has no steady income besides prize money yet.

## 9. Nations (Y-11)

Later, each nation gets a youth rating that sets the level of its newcomers and the share of exceptional ones. **The share should do most of the work,** because Elo measures senior results, which trail youth quality by years, and a big nation differs more in its best players than in its average ones. That is the same idea as Y-17, so a nation's rating should widen the spread rather than move everyone.

To settle then:

- **Short histories.** Ukraine's own team has played only since 1992. What happens to the Soviet years, and to other new or merged countries, needs a rule.
- **Source and rights.** Ratings from eloratings.net may not be free to use. Working them out from public match results is safer.
- **Weighting** of recent decades against old ones, and whether a nation's rating changes during a career.

Until then every newcomer in the league is Ukrainian and the nation's effect is neutral. Nationality is stored when a player arrives. #36 plans to work it out from the player's ID, which would give a club's own youngsters random nationalities.

## 10. Order of work

| Step | Content | When |
| --- | --- | --- |
| Y1 | Calendar dates, the 16-club Ukrainian season with its winter break, towns and Ukrainian names | PM-3 part 1 |
| Y2 | Growth, spread points, ageing, and at the start of a career lower ability for young players and aged attributes for older ones | PM-3 part 2, in the same release as Y3 |
| Y3 | Intake day, a youth group at every club, promotion, leaving, and a fixed academy standing | PM-3 part 2, in the same release as Y2 |
| Y4 | Prices that take a young player's room into account | PM-3 part 2, before the transfer screen opens |
| Y5 | Under-21 league, playing time, and the yearly minutes limit | After the fast sim records real minutes (P4) and W2 |
| Y6 | Training focus on screen, coaching, personality and mentoring | With W3; coaching needs #34, the last two #33's later phases |
| Y7 | Academy budgets, board requests, wear and upkeep | With #53, #45 and club income (#40) |
| Y8 | Nation ratings, other nations' intake dates, foreign-player rules, loans with a second division | Last |

- **Y2 and Y3 must ship together.** Faster growth alone would lift the whole league. In an earlier, similar model the average rose from 10.7 to 12.1.
- **Y4 matters because** today's price drops 20% under 23 and ignores potential, so buying teenagers would be free profit.
- **Growth has moved out of W3** in the career world design. W3 keeps the training screen.
- **Save files break** at Y1 to Y3, which D-10 allows.
- **The new rating comes first** ([position rating design](position-rating-design.md)). The arrival and ageing figures here use it. The growth table in section 5 does not depend on it. The spread of points must still cover attributes that have no weight in a player's position.

### What has to change

A specification that has code is amended before its step starts. One without code is amended in its own first landing (roadmap C6).

| Specification | Requirements | Change | Step |
| --- | --- | --- | --- |
| #30 Season | `SeasonCalendar`, `SeasonBreakDays`, Appendix B | Dates, uneven round gaps, a winter break and a full-year season | Y1 |
| League bootstrap design | `DefaultClubCount`, club and player names, squad ages | 16 clubs, towns, Ukrainian names, squad ages from 18, lower ability for the young | Y1, Y2 |
| #28 Progression | FR-PG-004, FR-PG-005, FR-PG-007, sections 3.1.2 and 3.1.3 | Growth by room, points spread by share, ageing by kind of attribute with a stored turning point, true birthdays | Y2 |
| #28 Progression | FR-PG-010, 015, 019, 020, 024 | Retiring players leave at the season change; promotions replace the one-for-one newcomer | Y3 |
| #42 Academy | FR-YA-004, 005, 008 | Standing changes arrival ability as well as potential, and how widely both spread, and ages are 16 or 17. FR-YA-001 to 003 stand: #28 generates the player and #42 adjusts him afterwards | Y3 |
| #42 Academy | FR-YA-014, 018, 021 | A date for each nation in place of 365 days; every club; one random source for each intake day, as #28 does at the season change, so the limit of 64 is not reached | Y3 |
| #42 Academy | FR-YA-023 to 027, section 7.3 | Daily growth for the youth group through #28, a way to leave, automatic promotion. FR-YA-012 stands: the academy never changes growth speed | Y3 |
| #41 Injuries, #29 Training | FR-MD-027; career world design, check 2 | 30 rounds and a full-year season change the injury totals, so they are measured again | Y1 |
| #31 Transfers | FR-TX-001 | Price takes an estimate of room, passed in by the root | Y4 |
| #36 National teams | FR-NT-010, FR-NT-014 | Nationality is stored at arrival, not worked out from the ID | Y3 |
| #50 Migration | FR-MG-011 | Town, name list and standing join the data the stamp covers | Y1, Y3 |
| #43 Competitions | A round-robin competition | The under-21 league | Y5 |
| #29 Training, #28 Progression | FR-TR-006, FR-TR-007, FR-PG-008, FR-PG-009 | `TrainingInput` carries focus and conditions; the combining rule has one owner, #29 | Y5, Y6 |
| #41 Injuries | FR-MD-010 | The yearly minutes limit; replaces the young-age part of R-1 | Y5 |
| #34 Staff, #33 Morale | Coaching; FR-HS-006, FR-HS-022 | A youth coach role; varied personalities; mentoring switched on | Y6 |
| #53 Facilities | FR-IN-005, 009, 010, 021, section 7.2 | Clubs start at different levels, condition and wear, upkeep paid through #40. #53 still holds no money, and its effect on a new arrival goes through standing | Y7 |
| #45 Board, #40 Finances | New requests; budgets | Answers to investment requests; upkeep and academy costs | Y7 |

## 11. Checks

1. **Growth:** in normal conditions the middle 17-year-old gains 1.8 to 2.5 points by 24, and the best tenth at least 3.
2. **Teenagers:** first-choice under-19s at the four strongest clubs stay below 0.5 a season, and under-21s take 2% to 8% of minutes.
3. **Balance:** over 30 seasons the league's average stays within 0.3 of its start. With no transfers, the gap between top and bottom clubs keeps at least 80% of its size for 20 seasons. Between 10% and 30% of arrivals at the strongest third of academies have less potential than the middle arrival at an average one.
4. **Squads:** every club can field a team in every round for 30 seasons, with injuries and bans on, and never needs a player from outside the intake.
5. **Ageing:** in every position, average speed falls at least twice as fast in the third year after the turning point as in the two years before it (three times in the model), over at least 1,000 players per position followed whether or not they retire. At 35, outfield players keep 50% to 75% of their speed at 24. The mental average rises every year from 26 to 34, also for players at their potential. Wingers peak before centre backs, and centre backs before keepers. In a new career, wingers over 32 are slower on average than wingers under 27.
6. **Spread:** no attribute takes more than 20% of a player's points unless the others are full.
7. **Playing level (Y5):** the seven cases in section 6 come out in the same order in the game. Always starting a teenager far below the level is never the best plan.
8. **Too many matches (Y5):** youngsters over the limit are hurt more often than those under it, and no match is counted twice with match tiredness.
9. **Academies (Y7):** over 50 seasons, standing above 900 is rare and is lost by clubs that stop paying. No club reaches it from 400 in under 10 years.
10. **Repeatability and fairness:** the same career gives the same players after any save and load. Swapping which club is the manager's changes nothing for the others.

## 12. Risks

- **The model is rough.** Its inputs were chosen to meet the target, and no yearly growth figure for real football was found.
- **PM-3 grows.** The calendar, 16 clubs and a youth group at every club are real work before any transfer screen.
- **Best players may bunch up.** The model ignores the limit of 20 on each attribute, so check 6 and the top prospects need the real code.
- **Small league, small market.** With only Ukrainian clubs, the best youngsters have nowhere to go until other leagues exist.
- **Too much to manage.** Promotion, youth training and upkeep all need a good automatic choice.
- **Recalibration.** Fewer matches and a longer season touch injuries, money and the quick simulation at once.

## Version history

| Version | Date | Change |
| --- | --- | --- |
| 0.10 | December 28, 2026 | Wider spread of youngsters at better academies (Y-17), and the 30-season model run again on the new rating and ageing. |
| 0.1 | December 26, 2026 | First draft, from the owner's answers on youth, growth and facilities. |
| 0.2 | December 26, 2026 | Records the owner's answers to the three open questions as Y-13 to Y-15 and removes the questions section. |
| 0.4 | December 26, 2026 | Timing settled: Y1 in PM-3 part 1, Y2 to Y4 in part 2. Notes what a new rating would change. |
| 0.9 | December 28, 2026 | After a second review: physical losses are a share of the present value, slightly slower mental gains, and the points rule counts points received, not level. |
| 0.8 | December 28, 2026 | After review: speed falls and mental attributes rise from 26, experience is not limited by potential, and a new career's older players have aged. |
| 0.7 | December 28, 2026 | Ageing by kind of attribute with a personal turning point (Y-16), replacing one decline for all. |
| 0.6 | December 28, 2026 | The career world and fast simulation designs are on `main`, and growth has moved there as proposed. |
| 0.5 | December 27, 2026 | The effect of academies is no longer halved once clubs can buy, following the model for clubs and transfers. |
| 0.3 | December 26, 2026 | Direction approved by the owner; the PM-3 timing is on hold until the game design map is reviewed. The trial calendar follows the published 2026/27 dates. |
