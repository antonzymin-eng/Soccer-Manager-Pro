# Club profile: identity, history and starting position

**Created:** December 29, 2026 · **Version:** 0.1\
**Status:** PROPOSAL. The owner asked for this design on December 29, 2026. Sections marked *decided* repeat earlier owner decisions; everything else awaits approval. Nothing here is built, except that
New Career shows placeholders.\
**Purpose:** Lists what must be built before New Career can show a club's identity, history, facilities, money and prospects, who owns each part, and in which order.\
**Builds on:** [youth, growth and facilities](youth-growth-facilities-design.md), [clubs and transfers](clubs-and-transfers-design.md), [career world](career-world-design.md),
[fast match simulation](fast-match-sim-design.md) and the [game design map](game-design-map.md). It closes most of gap G118 in the [gap analysis](football-manager-gap-analysis.md#7-gap-register).\
**Code read at:** `59fcc648`.

## 1. The request

On December 29, 2026 the owner reviewed New Career and asked for the club panel to show, as "a brief historical and current highlights": facilities, division, founding date, stadium name and size,
trophies, uniform colours, rivalries, media prediction, last season's performance and financial status. The starting eleven stays. The owner then chose placeholders on the screen until
these are built.

## 2. What the screen shows now

| Item | Now | Becomes real with |
| --- | --- | --- |
| Board target, squad strength, average age, starting eleven | Real | — |
| Balance, transfer budget, wage budget | Real, but the same for every club | Part D |
| Division, founding date | Placeholder | Part A |
| Uniforms: home, away, alternate | Placeholder | Part A |
| Rivals | Placeholder | Part A, then the Rivalries specification |
| Stadium name | Placeholder | Part A |
| Trophies: league titles | Placeholder | Part B |
| Last season: finish, record, goals | Placeholder | Part B |
| Media prediction | Placeholder | Part C |
| Seats, training ground, youth facilities, medical centre | Placeholder | Part D |
| Financial status | Placeholder | Part D |

A placeholder says "Not available yet", or "-" under a heading that says so. It never shows a sample value, so nobody can take an invented fact for a real one.

## 3. Decisions already made

These limit the design and are not reopened here.

| Decision | Source |
| --- | --- |
| The league becomes Ukrainian, with 16 invented clubs in real Ukrainian towns, set in peacetime | Youth design, Y-1, Y-14, Y-15 |
| The career starts on July 1, 2026 and uses real dates | Youth design, section 3 |
| Club standing runs from 0 to 1,000. The league starts between 150 and 750, in order of strength | Clubs and transfers, section 3 |
| Clubs start with half a season's income in the bank, so stronger clubs start richer | Clubs and transfers, section 5 |
| Clubs start with facilities at different levels, and facilities wear out | Youth design, sections 8 and 10 |
| Some club rivalries exist from the start, with a reason and a strength for each side | Career world, C-6 and section 8 |
| Each club has three uniforms, and match circles take the uniform's primary colour | Owner, December 29, 2026 ([open issue](open-issues.md#team-uniform-colours)) |
| Final tables of finished seasons are kept for ever | Fast match simulation, section 7 |

**Consequence:** today's 20 clubs, Ashford Town to Thorncliff United, go away in PM-3 part 1. Histories written for them would be thrown away, so Part A is written once, for the 16 Ukrainian clubs.

## 4. Part A: club identity

**What it is.** One hand-written entry for each club, in the catalogue that holds the names today (`ClubNameCatalogue` in `season-save`).

| Field | Rule |
| --- | --- |
| Name, short name | Short name up to 12 characters, for tables and narrow windows |
| Town and region | A real Ukrainian town. Already planned for the calendar step |
| Founded | A year, 1880 to 2026 |
| Stadium name | Invented. The number of seats is not here: it follows from the stadium's level (Part D) |
| Three uniforms | For each: primary, secondary and number colour, and a pattern (plain, stripes, hoops or halves) |
| Starting rivals | Up to three clubs, each with a reason and a strength from 0 to 100 for this side |

**Rules**

- **Assigned by club id and never saved,** like the names. The seed decides who is good, not who exists (league bootstrap KD-3). Starting rivals are the exception: a career copies them into its save when it
  starts, as the career world design requires.
- **Entries may be added but never moved,** because saved careers find their club by number.
- **Reasons are identities, not sentences:** neighbours, old title races, a disputed transfer, a famous final. The text comes from the client's catalogue (#49).
- **History must agree with itself.** No title before the founding year, and a rivalry by "neighbours" needs the same or a neighbouring region.
- **Nothing real is copied:** no real club name, crest, uniform design or stadium name ([art plan](../planning/art-pipeline-foundation.md)). Each invented name is searched for before it is used.

**The division** is not a club field. It belongs to the competition the club plays in (#43). Today there is one league without a name, so the first step is a display name for competition 0. A club can then change
division without its entry changing.

**Uniforms: what this settles for the open issue**

| Question in the issue | Proposal |
| --- | --- |
| Who owns the uniforms? | The club catalogue. A save does not keep them |
| Who picks the uniform? | The home side wears home. The away side takes the first of away, home and alternate whose primary colour differs enough from it |
| What is different enough? | A fixed distance between two colours in CIELAB, measured once on the 16 clubs and then pinned. A test checks all 240 ordered pairs |
| What if none differs enough? | The one with the greatest distance. The data test fails first, so this cannot happen with shipped clubs |
| How do numbers stay readable? | The number colour has a contrast of at least 4.5 to 1 against the primary colour. A thin dark or light outline separates the circle from the pitch |
| How do colour-blind players tell the sides apart? | Colour is not enough. The away side's circles get a second cue, such as a double outline. It needs its own picture for approval |
| Goalkeepers | A separate goalkeeper colour, chosen from a short list so that it differs from both sides |

The choice of uniform is presentation. It never enters the match engine, the replay or the save.

## 5. Part B: what happened before the career

### Last season

The career starts with its first season, so a season before it must be made. **Proposal: play it with the quick simulation** when the league is generated.

- One full league season between the same clubs, with their starting squads' ratings and the round-resolution model the career uses at that time: the quick simulation today, the fast match simulation later.
- The table is sorted by the league's own rules, so places, points and goals agree across all clubs. Writing a table by hand could not follow the seed, which decides who is strong.
- **It costs little.** 16 clubs play 240 matches, and the quick simulation needs a few random numbers and one formula for each. The time is measured before the step lands, because New Career waits for it.
- **It needs its own seed,** made from the world seed with a new fixed constant, as the season seed is. It must not take a draw from any existing stream, so today's leagues and golden vector stay as they are.
- **The clubs are the same as last year,** because there is no second division to come up from. The panel does not mention promotion.
- **It is a guide, not a fact about the players.** Last season's players have no saved statistics, so no top scorer is shown.

*Worked example:* 21 wins, 5 draws and 4 defeats in 30 matches give `3 × 21 + 5 = 68` points.

### Trophies

- **Starting titles are written by hand** in the club's entry: the years in which it won the league. The game's league history starts in 1992, the first season of the real Ukrainian league, so there are 34 titles to share out,
  1992 to 2025. Each year has exactly one champion. A test checks this.
- **Last season's champion adds the 35th.** The hand-written list ends the year before, so the two can never disagree.
- **Titles won in the career** come from the final tables that the match record keeps.
- **The panel shows** the number of titles and the latest year, such as "4, last in 2014", or "None yet".
- **Cups** join when cups exist.

A strong seed can make a club with no titles the favourite, and a former champion weak. That is acceptable: real clubs rise and fall.

### After the first season

Career screens should show the same panel for any club. Then "last season" is the last final table in the save and trophies add up as above. This needs the season history of the match record (fast simulation step P1), and no
second copy of it.

## 6. Part C: media prediction

**A place in the table for each club,** from the club's strength before the first match.

`score = 0.7 × strength place + 0.3 × last season's place`, lowest first, ties broken by strength place and then by club id. The two weights are proposals.

*Worked example:* the strongest squad finished 6th last season: `0.7 × 1 + 0.3 × 6 = 2.5`. The second strongest won the league: `0.7 × 2 + 0.3 × 1 = 1.7`. The champion is the favourite.

- **It has no randomness** and is calculated again when needed, not saved.
- **Every club gets a different place.** Squad strength, by contrast, can be shared by several clubs.
- **Owner:** the client's reading side, from values it receives. The media specification (#35) owns questions and answers and keeps no reputation, so it does not own this either.
- **It is not the board target.** The target comes from club standing (clubs and transfers, section 3). The two may differ, and that is interesting to the player.

## 7. Part D: starting position

### Stadium and facilities

#53 is approved but not built. It gives four facilities: training ground, youth facilities, medical centre and stadium, each at level 1 to 5.

- **Different starting levels are already decided;** the rule for them is not. Proposal, from club standing at the start:

| Standing | Levels to share among the four facilities |
| --- | --- |
| 150 to 299 | 4 to 5 |
| 300 to 449 | 6 to 8 |
| 450 to 599 | 9 to 11 |
| 600 to 750 | 12 to 14 |

- The club's entry in Part A gives an order of preference, so a club can be known for its academy or its stadium. No facility starts at level 5.
- **Seats** follow the specification: `20,000 + 8,000 × (level − 1)`. *Worked example:* a level 3 stadium has `20,000 + 8,000 × 2 = 36,000` seats.
- **That base looks too large.** 20,000 seats is the smallest stadium, which is more than most clubs of this league would have. Lowering it changes gate income in #40, so it is settled together with money.
- **The panel shows words** beside the level: poor, basic, good, very good, excellent.
- **#53 says that every club starts the same** (FR-IN-009, KD-2) and has a test for it. Changing this puts starting levels among the data that the generation version covers (#50). The youth design already lists the amendment,
  but at a late step (Y7). The panel could show the levels earlier only if #53's first landing moves earlier.

### Money

The starting balance and the budgets come from [clubs and transfers](clubs-and-transfers-design.md#5-money), sections 5 and 6. The panel needs nothing new, because it already reads the values that a career starts with.

**Financial status** is one word, worked out from the balance and never saved:

| Status | Bank balance, in months of wages |
| --- | --- |
| Rich | 18 or more |
| Secure | 6 to under 18 |
| Stable | 3 to under 6 |
| Tight | 0 to under 3 |
| In debt | Below 0 |

*Worked example:* 3,000,000 in the bank and 2,300,000 a year in wages is `3,000,000 ÷ (2,300,000 ÷ 12) = 15.7` months, so Secure. The line at three months is the reserve that the board already keeps. Before wages are
paid (PM-3 part 2) the word would mean nothing, so the placeholder stays until then.

**At the start of a career the word would be Secure for every club.** All start with half a season's income, and wages take 55% to 80% of income, which is 7.5 to 11 months for rich and poor alike. The word becomes
useful once clubs have earned and spent. New Career should therefore also show **expected income** for the season, which does differ: about 16.5 million for a champion at standing 750 and 1.1 million for the bottom club.

Amounts also need thousands separators, and the game has no currency yet. Both belong to the text formatter (#49), for all money screens at once.

## 8. Where each part belongs

| Part | Owner | Saved? | Change needed |
| --- | --- | --- | --- |
| Club identity, starting titles | League bootstrap (`season-save`) | No | KD-3 and KD-9: the name catalogue becomes a club catalogue |
| Starting rivals | The Rivalries specification, not written yet | Yes, copied when a career starts | None beyond the career world design |
| Uniforms on the pitch | Match client | No | Closes the open issue |
| League name | #43 | No | A display name for each competition |
| Last season's table | League bootstrap | No, made again from the seed | A new seed constant; #50 must cover it (FR-MG-011) |
| Titles and tables from the career | The match record specification, not written yet | Yes | None beyond the fast simulation design |
| Media prediction | Client view model | No | None |
| Starting facility levels | #53 | Yes | FR-IN-009, KD-2 and the test that enforces them |
| Seats | #53, read by #40 | No | Possibly `STADIUM_BASE_CAPACITY` |
| Starting money, status word | #40; client view model | Balance yes, word no | None beyond clubs and transfers |
| Hand-made leagues | #47 | Yes | `AuthoredClub` carries the Part A fields |

**A risk worth naming:** identity and last season are made again on every load. Changing an entry or the simulation later changes what an existing career shows as its past. Until #50's generation stamp exists nothing detects this.
D-10 accepts it for now, because saves may break before release. The alternative is to save last season's table, about 16 rows, when a career starts. I recommend that once the season history block exists.

## 9. Order of work

| Step | Content | When | Needs |
| --- | --- | --- | --- |
| CP0 | Placeholders on New Career | **Built,** December 29, 2026 | — |
| CP1 | Part A for the 16 Ukrainian clubs: name, town, founding year, stadium name, uniforms, starting titles, rivals as data. League name | PM-3 part 1, step 2, together with dates and towns | Owner approval of the 16 entries |
| CP2 | Uniform colours on Match View circles, and the second cue for the away side | With CP1 or straight after | CP1; a picture for approval |
| CP3 | Last season's table and the media prediction | PM-3 part 1, after CP1 | CP1 |
| CP4 | Money by club, and the financial status word | PM-3 part 2, step 7 | Club standing |
| CP5 | Facilities and seats | After PM-3 ("Running a club") | #53's first landing |
| CP6 | The same panel for any club during a career | After the season history | Match record |

Each step replaces its placeholders and adds no new layout. CP1 is the smallest step with the most visible effect: division, founding date, uniforms, rivals, stadium name and
trophies become real.

**Work for people:** 16 club entries need writing and approval. A first draft can come from me; the owner approves names, colours and rivalries.

## 10. How we will know it works

| Check | Pass |
| --- | --- |
| Complete | Every club has every Part A field; the four colour patterns are the only ones used |
| Consistent | One champion a year from 1992 to 2025; no title before founding; each rivalry names two different clubs of the league |
| Uniforms | All 240 ordered pairs reach the colour distance; every number has 4.5 to 1 contrast |
| Last season | Points, goals for and goals against add up across the league; the same seed gives the same table after a load |
| Nothing else moves | Squads, strengths, fixtures and results of a career are byte-identical before and after CP1's identity fields and CP3 (CP1's change to 16 clubs is measured on its own) |
| Prediction | Places 1 to 16, each once |
| The screen | No "Not available yet" remains for a finished step; the panel is readable at 1366×768 and at 200% text |

## 11. Owner decisions needed

None of these blocks the placeholders.

| ID | Question | My recommendation |
| --- | --- | --- |
| Q-1 | Write histories only for the 16 Ukrainian clubs, not for today's 20? | Yes. The 20 are being replaced |
| Q-2 | Make last season by simulating it? | Yes. It fits the squads and adds up |
| Q-3 | Titles from 1992, with one champion a year? | Yes |
| Q-4 | Do facilities stay a placeholder until "Running a club", or does a first part of #53 move into PM-3? | Leave them. They have no effect on the game before then |
| Q-5 | Is a second cue besides colour acceptable for the away side? | Yes, after seeing a picture |

## 12. Limits of this design

- **The numbers are proposals.** The prediction weights, facility bands and status limits have not been simulated.
- **Quick-simulation goals are not the full engine's.** Last season's goals would be typical of the quick simulation, about 2.7 a match (D-17), while a match played by the full engine scores far more until D-18's fast simulation
  replaces both.
- **Seat numbers of real Ukrainian stadiums were not researched,** so the remark in section 7 is a judgement.
- **No specification has been changed.** Each amendment is made in the landing that needs it (roadmap C6).

## Version history

| Version | Date | Change |
| --- | --- | --- |
| 0.1 | December 29, 2026 | First version, after the owner's review of New Career. |
