# Game design map

**Created:** December 26, 2026 · **Version:** 1.11\
**Status:** ORDER AGREED. The owner settled the decisions in section 6 on December 26, 2026 (roadmap D-20 and D-21) and answered the last questions on December 27 (D-23). It changes no specification, and each design still needs its own approval before code.\
**Purpose:** Shows what has to be designed to close the gaps with Football Manager (FM), who owns each piece, what depends on what, and what belongs in PM-3.\
**Based on:** the [gap analysis](football-manager-gap-analysis.md) (133 gaps, 21 shared pieces), the [youth and growth design](youth-growth-facilities-design.md),
the morale work in PR #601, the [highlights design](../design/ux-match-highlights.md) in PR #602, and the [fast simulation design](fast-match-sim-design.md) and [career world design](career-world-design.md) in PR #603, which hold decisions D-18 and D-19.
All three were merged by December 28, 2026.

## 1. In short

- **Under half of PM-3 already has a design:** 21 of the 51 gaps it would touch. Four short or medium designs would cover nearly all the rest: player rating and positions, your tactics and team, clubs and transfers, and moving time forward.
- **The existing designs clash in ten places** (section 2). The most serious: once careers switch to the fast simulation, your only say in your own matches would be a playing style picked when the career starts.
- **PM-3 is large.** It would give 51 of the 133 gaps at least a first version. It is split in two, each part ending with you playing it.
- **Of the 26 critical gaps, 12 would wait** until after PM-3. Seven of those are in the full match engine, which careers stop using for a while.
- **The owner wants quality and depth, not an early date.** So nothing in PM-3 is cut to save time, and I propose repairing the full engine alongside it.
- **Ready to design, not yet ready to build.** Section 8 lists what is missing.

## 2. Where the existing designs clash

These problems show up mainly when the designs are read together.

| # | Clash | Proposed answer |
| --- | --- | --- |
| 1 | **You would have almost no say in matches.** The fast simulation leaves your tactics out of its first version. You could pick a style when starting a career; after that, the rules that run AI clubs run yours. Your team is also picked for you. | Your saved tactics and your team choice go in before careers switch (phase P4). |
| 2 | **The flat rating would be built on, then replaced.** The youth design needs a rating for the player's own position. The fast simulation picks teams "as today", with the average that counts goalkeeping for strikers. | Settle the rating first, then tune prices, growth and the new simulation once. The old quick simulation keeps its own rating until it is replaced. |
| 3 | **Youth needs AI clubs to act.** Every club must promote and release players, and any club may sign a released one. Nobody owns AI club decisions, and only your club has contracts. | Promotion and release become the first rules of the shared club decision rules, not a separate piece of youth code. |
| 4 | **Academy quality stands in for transfers.** The youth design halves its effect once AI clubs can buy. | Keep the full effect. In the [model for design 3](evidence/transfer-market-model-20261227/README.md) the gap between clubs holds better with it, even with buying. Measure again in step 11. |
| 5 | **Money in transfers has one side.** D-13 lets that stand through PM-3 because AI clubs do not act on money. If they buy, it no longer holds. | Post both sides before any AI club buys. |
| 6 | **PM-3 must show "a training focus was set".** The youth design puts the focus screen later, with the weekly plan (W3). Until then a focus would not change growth. | A simple focus that steers growth comes into PM-3. The weekly plan stays later. |
| 7 | **More days to click through.** A season would grow from 315 days to a full year, and one click still moves one day. The measured season already took 267 day clicks. A year with 30 match days has about 335. | "Continue to the next event" ships with the new calendar. |
| 8 | **Towns appear twice,** in Y1 and in W1. | One landing. |
| 9 | **Injury totals are set again at least three times:** new calendar, real minutes (P4) and match tiredness (W2). | The calendar goes before P4, so the first two become one. |
| 10 | **Midweek league rounds** (W2) exist to make tiredness matter. A 30-round league needs few or none. | Decide when W2 starts. Cup matches may be the better source. |

### Second reading, December 27, 2026

All six PM-3 designs read together: rating, tactics, clubs and transfers, moving time forward, youth, fast simulation and career world.

| # | Clash | Answer | Where |
| --- | --- | --- | --- |
| 11 | **Exact prices gave away the hidden rating** and a youngster's potential | Every price rests on somebody's judgement and is shown to two digits | Design 3, changed |
| 12 | **The board could not sell in trouble** while the window is closed, which is most of the year | It looks ahead while the window is open, and gives the 14 days then | Design 3, changed |
| 13 | **A bid on the last day** was answered the next day, after the window closed | Everything is answered the same day | Designs 3 and 4, changed |
| 14 | **Rules needed old results that may be missing.** A manager's standing uses five seasons, but the fast simulation design forbids rules to read stored seasons | The save keeps the few figures needed | Design 3, changed |
| 15 | **The season order left out storing the season,** which must happen before retired players leave | Two steps added | Design 4, changed |
| 16 | **Saves for each career came last,** but the match record (step 3) already writes files for each career | They move to step 2 | Section 5, changed |
| 17 | **Two answers on your manager's style** | It starts neutral, and your plans decide | Design 2, changed |
| 18 | **The fast simulation ignores familiarity.** A striker in defence would lose nothing | It uses the same kick-off step as the full engine | Fast simulation design, changed |
| 19 | **Attributes with no weight in a position** would grow for free or never | Open. The youth model was run again on the new rating, but it follows ratings, not single attributes. Settle it in the specification draft for step 8 | Youth design |

**Also changed in the fast simulation and career world designs, on December 27:** familiarity in the match record; your tactics before careers switch (clash 1); towns with the calendar (clash 8); growth leaves W3; no style question when a career starts;
16 clubs and 30 rounds in its examples; and match files in each career's folder.

## 3. One owner for each shared piece

These 21 pieces sit behind 103 of the gaps. "New" marks a specification that does not exist yet. An owner change only takes effect when the specification is amended.

| Piece | Owner | What it must do | Needs first | First needed |
| --- | --- | --- | --- | --- |
| **Players** | | | | |
| S-06 Positions and rating | #27 | One list of positions, and one answer to "how good is he here?", used by selection, both simulations, prices, growth and AI clubs | — | PM-3 part 1 |
| S-10 Growth | #28 | One growth curve. #29 combines training, coaching and facilities into one input | S-06 | PM-3 part 2 |
| S-13 Identity | #36 nationality, #27 height and foot | Nationality is stored when a player arrives. Height and foot are worked out | — | PM-3 part 2 |
| S-21 Places outside the 25 | #28 | One store for every player with a status: senior, youth, free agent, later on loan. Replaces #42's own youth list | — | PM-3 part 2 |
| S-07 Match load | #29 tiredness, #41 injuries | Both read minutes from the match record and keep no count of their own | S-04 | Depth |
| S-08 Effective ability | #27 | One step that adjusts a player for condition, form and morale before any match, in either simulation | S-06 | Depth |
| **Clubs** | | | | |
| S-02 Club decisions | **New** | One set of rules that each club runs for itself, with its own squad, money, board and manager. It decides who to promote, keep, renew, release, sell and buy. #30 and #31 carry the choices out, and #31 settles it when two clubs want the same player | S-06, S-12, S-21 | PM-3 part 2 |
| S-12 Contracts, deals and money | #31 contracts and deals, #40 money, #45 the board's budget decision | The same rules for every club: both sides of each deal posted, wages paid, and a board that sets budgets by what the club can afford | — | PM-3 part 2 |
| S-09 Club standing | #30 | One number for a club's standing, for budgets, board targets, jobs and players' willingness. Academy standing stays separate, in #42 | — | PM-3 part 2 |
| S-11 Staff and facility effects | The system that uses the effect | #34 and #53 only publish their part. #29, #41 or #42 combines and caps it | S-10 | Depth |
| **Matches and tactics** | | | | |
| S-04 Match record | **New** (in the fast simulation design) | One record of each match, filled by both simulations and stored by #30 | — | PM-3 part 1 |
| S-03 Running a side nobody controls | #26 | The same tactics and substitution rules for AI managers, and later for a coach finishing your match | — | PM-3 part 1 |
| S-01 Saved tactics | #21 the tactic, #30 the store | One tactic per club, saved, and one way to set up any match | — | PM-3 part 1 |
| S-05 Reading match events | The match record specification | One reader, with the link from shirt slot to player taken out of #44 | S-04 | Depth |
| S-14 Runs and high balls | #8, with #12 setting the order | One way to send a player off his spot, for runs, marking, pressing and set pieces | — | Depth |
| S-15 Set pieces and match rules | **New** | Dead ball, penalties, walls, corners, offside exceptions, stoppage and extra time | S-14 | Depth |
| **People and news** | | | | |
| S-16 Events, inbox and stopping | #30 events, #46 inbox | One daily list of what happened. The inbox shows it, and one rule decides what stops the calendar | — | PM-3 part 1 (stopping only) |
| S-17 Promises and playing time | #31 agreed level, #46 promises, #33 reaction | One record of each | S-04, S-12 | Depth |
| **World** | | | | |
| S-20 Dates and leagues | #30 dates and membership, #43 rules | Real dates now, several divisions later | — | PM-3 part 1 (dates only) |
| **Screens** | | | | |
| S-18 Shared pages | #38 | "Open this player", one profile and one table used everywhere | — | PM-3 part 2 |
| S-19 Explaining results | #37 | One part turns records into findings, for reports, assistant and media | S-04 | Depth |

**New specifications:** five in all. The fast simulation and career world designs already propose three: the match record and fast simulation, People, and Rivalries. This map adds club decisions, and set pieces with match rules.

## 4. What still has to be designed

Every gap is given one area and one next step. The appendix lists all 133.

- **Has a design:** a design covers at least the main part. Most are agreed by you, but their specification changes are not approved. The highlights design's direction is accepted, but it is not approved for building.
- **Design:** nothing suitable exists yet, or what exists needs a real change.
- **Build:** the approved specification is a good enough start.
- **Fix:** something is wrong and must be diagnosed or repaired.

| Area | Gaps | Has a design | Design | Build | Fix |
| --- | ---: | ---: | ---: | ---: | ---: |
| Players | 17 | 11 | 6 | 0 | 0 |
| Clubs and transfers | 16 | 1 | 15 | 0 | 0 |
| Matches and tactics | 57 | 15 | 27 | 2 | 13 |
| People and news | 15 | 4 | 11 | 0 | 0 |
| World, competitions and career | 13 | 4 | 6 | 3 | 0 |
| Screens and platform | 15 | 2 | 4 | 7 | 2 |
| **Total** | **133** | **37** | **69** | **12** | **15** |

**Clubs and transfers is the least designed area that PM-3 needs.** Matches has more undesigned gaps, but nearly all of them concern the full engine and can wait.

### Designs to write, in order

| # | Design | Covers | Size | Why then |
| --- | --- | --- | --- | --- |
| 1 | **Rating and positions** ([draft](position-rating-design.md), direction set) | S-06; which positions exist, how suited a player is to each, one rating | Short | Selection, simulation, prices, growth and AI clubs all wait for it |
| 2 | **Your tactics and team** ([draft](tactics-and-team-design.md), direction set) | S-01; saving a tactic, picking the eleven and bench, how both reach a match | Short | Must be in place before careers switch |
| 3 | **Clubs and transfers** ([direction set](clubs-and-transfers-design.md)) | S-02, S-09, S-12, S-21; club decisions, contracts, wages and income, a simple board budget rule, board-forced sales, players who ask to leave, foreign clubs, released players, asking prices, consent | Medium | Youth in PM-3 depends on it |
| 4 | **Moving time forward** ([direction set](moving-time-forward-design.md)) | S-16; what happened today, what stops the calendar, room for the inbox later | Short | Ships with the new calendar |
| 5 | Set pieces and match rules | S-14, S-15 | Large | With the full-engine work |
| 6 | Morale in matches, promises and talks | S-08, S-17; also players' relationship with their manager, man management, and playing out of position | Medium | After PM-3 |
| 7 | Board, jobs, staff and facilities | S-11, with W5 and Y6 to Y7 | Medium | After clubs have money |
| 8 | Cups, divisions and nations | S-20 | Medium | Last |

Only designs 1 to 4 are needed before PM-3 can be built. Writing 5 to 8 now would mean guessing at things PM-3 will teach us.

## 5. Proposed order

Sizes follow the roadmap: S is one landing, M two or three, L several. They are judgements, not estimates of time.

### Before PM-3

PM-2 still needs your play-through and the participant round. Nothing here changes it. The four designs above can be written meanwhile.

### PM-3 part 1: a season that is really yours

| Step | Content | Size | Needs |
| --- | --- | --- | --- |
| 1 | Rating and positions | M | Design 1 |
| 2 | Real dates, 16 Ukrainian clubs, towns, names, and "continue to the next event" (Y1, part of W1). Each career gets its own saves | M | Design 4 |
| 3 | Match record and season history (fast simulation P1) | L | Its specification |
| 4 | The fast simulation and its player ratings, tuned once on the new league (P2, P3). Every club gets a named manager with a style | L | Steps 1 to 3 |
| 5 | Your saved tactics and your team | M | Design 2, step 4 |
| 6 | Careers switch over (P4) | M | Steps 4 and 5 |

**You then play a season** with your own tactics, your own team, scorers, ratings and a season history.

### PM-3 part 2: a second season that is different

| Step | Content | Size | Needs |
| --- | --- | --- | --- |
| 7 | Contracts for every club, both sides of the money, wages paid and income on, a board that sets the budget from the club's finances, places for youth and free agents, club standing | L | Design 3 |
| 8 | Growth and youth intake (Y2, Y3), with clubs promoting, renewing and releasing, and a simple training focus | L | Steps 1 and 7 |
| 9 | Prices with youth potential (Y4), asking prices, players who can refuse, and AI clubs buying and bidding | L | Step 8 |
| 10 | Foreign clubs as simple buyers and sellers, before foreign leagues exist. Released together with step 9, because home clubs hardly buy without their money | M | Step 9 |
| 11 | A 30-season check of club strength, squad sizes, ages and money | S | Step 10 |
| 12 | Player profile, player comparison (part of P5), a plain shortlist, Transfers, Finance and training focus screens, built in UI Toolkit (D-16) | L | Steps 7 to 10 |
| 13 | A small inbox with transfer news, board targets that fit the club, your manager's name, a settings screen, and tidier career pages | M | Step 12 |

**You then play into a second season** in which players have grown, youngsters have arrived and the market has moved.

**Nothing here is cut to save time** (M-13). If a step proves too large, it is split, not dropped.

### After PM-3

This order is a suggestion for D-15, which you decide at PM-2.

| Order | Block | Main content |
| --- | --- | --- |
| Alongside everything | Full engine | High scoring, keepers, knockdowns, movement, then runs, high balls and set pieces (P6) |
| 1 | Load and development | Match tiredness, weekly training, playing time, youth league, minutes limit (W2, W3, Y5) |
| 2 | People | Morale and its effect on matches, promises, talks, the full inbox, press |
| 3 | Running a club | Board and sackings, manager jobs, staff, facilities, academies that rise and fall (W5, Y6, Y7) |
| 4 | Playing your matches | Watching and managing career matches, highlights. Needs the full-engine work |
| 5 | A bigger world | Cups, a second division, nations |

**Proposed for D-15: start the full-engine repairs as soon as PM-2 is accepted, alongside PM-3.** Playing your own matches needs them, the two simulations are meant to agree, and faults there take
the longest to find. PM-3 should not wait for them, because its careers use the fast simulation.

## 6. Decisions

### Made

The owner answered these on December 26, 2026.

| # | Question | Decision | What follows |
| --- | --- | --- | --- |
| M-1 | Should you pick your own team, with automatic selection as a helper? | **Yes** | It replaces the earlier choice of automatic teams (DC-07), once design 2 is agreed |
| M-2 | Should one system make decisions for all AI clubs? | **Yes, one set of rules, run separately by each club** | Clubs never decide jointly. Each looks at its own squad, money, board and manager, so two clubs can judge the same player differently |
| M-3 | Should you be able to spend money from sales? | **The club's board decides, depending on the club's finances** | A fixed share is out. A club's money barely matters today: wages are never paid and most income is off (G087). Both move into part 2, with a simple board rule |
| M-4 | Should contracts really run out in PM-3? | **Yes:** renew, or he leaves free | It affects every club, so AI clubs must renew too |
| M-5 | Should PM-3 be split into the two parts in section 5? | **Yes.** The owner left it to what suits the architecture | Part 2 is built on part 1: the rating, the dates, real minutes and a named manager for every club. Part 1 needs nothing from part 2. Saves may still break until release readiness (D-10), so the split adds no save conversions |

**A second set, the same day** (roadmap D-21):

| # | Topic | Decision |
| --- | --- | --- |
| M-6 | Length of a season | About 5 to 8 hours of play, with a way to skip ahead faster. This assumes you do not manage each match live |
| M-7 | What always stops the calendar | Your matches, an injury or ban in your chosen eleven, a bid or contract that needs an answer, youth intake day, and the last days of the transfer window |
| M-8 | A player you picked becomes unavailable | The game stops, suggests a replacement and lets you decide |
| M-9 | The board selling a player against your wishes | It depends on the club and its board, your own standing in the game, and whether the offer is well above the player's value. If the club is in financial trouble, the board may take any financial decision itself |
| M-10 | An unhappy player | He can ask to leave, and refusing costs morale. He cannot walk out of his contract |
| M-11 | Foreign clubs before foreign leagues | Yes, in a simple form |
| M-12 | Being sacked | The career goes on, and you look for another job |
| M-13 | Priority | High quality, few bugs and plenty of depth. When it can be played matters little |

M-9 leaves two things for design 3: how far above his value an offer must be for each kind of board, and which decisions the board can take over in trouble. A manager's standing is planned
in the career world design's register of people, but not for its first version, so design 3 must bring a simple form of it forward.

### Can wait

| Question | When | Leaning |
| --- | --- | --- |
| Can you play career matches before staff exist? (reopens D-11) | With D-15 | Yes. Only handing a match to a named coach needs staff |
| How strongly should morale affect results? | Design 6 | A small effect, for every club |
| One specification for set pieces and match rules? | Design 5 | Yes |
| Should the full engine have deliberate home advantage? | Full-engine work | Yes, as both simulations must agree |
| Keep player Duty as a control, or drop it? | Full-engine work | Drop it unless it can be balanced |
| Midweek league rounds, or cup matches only? | Step W2 | Open |
| A winter transfer window? | After PM-3 | Yes. The real calendar has a natural place for it |
| When does a second league arrive? | After part 2 | Last block |
| Living World's memories and storylines | After morale | Leave unconnected until the inbox and morale work |
| Are the features in section 10 of the gap analysis out for good? | Any time | Yes |

**Already settled** since the gap analysis: how fast players grow, academies at every club, rival managers and staff as real people, and how long match history is kept.

## 7. Is the gap list complete?

**Not certainly.** The big systems are covered, but making this map turned up five FM features that the list does not mention:

| Missing from the list | Fits in |
| --- | --- |
| Pre-season friendlies. The new calendar leaves about eight free weekends each summer | The load block. Friendlies need match tiredness first |
| Choosing instructions for one player in a career. #21 has the data, but no career screen | Design 2 |
| Attendance, ticket prices and season tickets as things you can see or change | Design 7 |
| Shirt numbers | Player profile screen |
| Trial players and touchline bans | Later |

They are not in the 133 or in the counts above. FM's own site could not be opened during the analysis, so the comparison rests on search summaries and general knowledge. The best remaining checks are:

1. **You read the short names in the appendix** and note what you would miss from FM. This is the most useful one.
2. **After part 1, compare one season side by side with FM,** screen by screen.

## 8. Ready to build?

Checked on December 27, 2026. **Design work can go on now. Building PM-3 should wait until the first seven rows say yes.**

| Check | Ready? | What is missing |
| --- | --- | --- |
| The gaps are known | Mostly | 133 listed and five more found. The owner's read of the list is the last check |
| The order and owners are agreed | Yes | — |
| PM-3 has its designs | Yes | All four have the owner's direction. Their numbers are proposals |
| The designs fit together | Mostly | Read as one set on December 27 (section 2). Eight clashes are fixed, and one waits for the youth model. The last changes to the fast simulation and career world designs have had no full review |
| Part 1's specifications are changed and approved | No | The first change is drafted, for rating and positions. None is approved |
| Finished work is on `main` | Yes | #599 to #604 are merged |
| PM-2 is accepted | No | The owner's verdict and the participant round. The owner's play so far gave 14 findings |
| The full engine can be trusted | No | About 10 goals a match, and changing formation or Duty swings scores too much. This blocks live matches, not PM-3 |

The owner's rule from November 10, 2026 still stands: no formation or Duty controls for players until marking is fixed and checked. The owner has now allowed one exception:
formations in careers, once the fast simulation passes the balance test in design 2 (T-1). The full engine stays blocked, and so does Duty.

### Order from here

1. Merge the open pull requests, one at a time, fixing the tracking documents each time.
2. Finish PM-2 and sort its findings.
3. Write designs 2 to 4, then read all the PM-3 designs together once and fix what clashes.
4. Change the specifications for part 1 only, and approve them.
5. Build part 1 one step at a time, with full-engine repairs beside it.

Steps 1 to 3 can overlap.

### Quality bar for every PM-3 step

The owner agreed to this on December 26, 2026.

- All automatic tests pass, and no serious fault from the step is left open.
- An independent review finds only minor points.
- A long automatic career, 30 seasons once growth exists, runs without errors. It gives the same result after saving and loading.
- Football numbers such as goals, ages, prices and club strength stay in ranges written down beforehand.
- The owner plays it before the next part starts.

## 9. Limits

- Nothing was run or measured for this map. It rests on the gap analysis and the designs listed at the top.
- Areas, next steps, sizes and timing are judgements. A gap marked for PM-3 gets a first version, not everything FM does.
- Steps Y1 to Y4 of the youth design follow this order: Y1 in part 1, Y2 to Y4 in part 2.
- The rest of PM-3's scope is still D-13's to decide, and the order after it D-15's.

## Appendix: all 133 gaps

The [gap analysis](football-manager-gap-analysis.md#7-gap-register) has the full description, severity and sources.

| Gap | Short name | Area | Next | When |
| --- | --- | --- | --- | --- |
| G001 | Keepers rush at long shots | Matches | Fix | Depth |
| G002 | About 10 goals a match in the full engine | Matches | Fix | Depth |
| G003 | Nobody attacks the box | Matches | Design | Depth |
| G004 | No pass into space | Matches | Design | Depth |
| G005 | High balls cannot be controlled | Matches | Design | Depth |
| G006 | Mass knockdowns | Matches | Fix | Depth |
| G007 | Players circle their spot | Matches | Fix | Depth |
| G008 | In-match tiredness breaks its own rule | Matches | Fix | Depth |
| G009 | No injury during a match | Matches | Design | Depth |
| G010 | No real take-on play | Matches | Fix | Depth |
| G011 | Pressing players do not work together | Matches | Design | Depth |
| G012 | Formation and Duty swing goals too much | Matches | Fix | Depth |
| G013 | Too few fouls and cards | Matches | Fix | Depth |
| G014 | Two unequal match simulations | Matches | Has a design | PM-3 part 1 |
| G015 | Some attributes do nothing in a match | Matches | Design | Depth |
| G016 | Home advantage only in the quick simulation | Matches | Design | Depth |
| G017 | No weather or pitch wear | Matches | Design | Later |
| G018 | Weak keeper handling | Matches | Fix | Depth |
| G019 | Dismarking, build-up and rotations switched off | Matches | Build | Depth |
| G020 | The manager's tactics do not reach career matches | Matches | Design | PM-3 part 1 |
| G021 | Career opponents have no AI manager | Matches | Has a design | PM-3 part 1 |
| G022 | Career matches cannot be watched or managed | Matches | Design | Depth |
| G023 | The manager cannot pick the team | Matches | Design | PM-3 part 1 |
| G024 | AI sides never substitute | Matches | Has a design | PM-3 part 1 |
| G025 | Nothing can be delegated | Clubs | Design | Depth |
| G026 | Six tactical instructions are never read | Matches | Build | Depth |
| G027 | Three formations, fixed during a match | Matches | Design | Depth |
| G028 | The eleven ignores the formation | Players | Design | PM-3 part 1 |
| G029 | No test of what a tactic does | Matches | Has a design | PM-3 part 1 |
| G030 | No separate shapes with and without the ball | Matches | Design | Later |
| G031 | Few player roles | Matches | Design | Depth |
| G032 | AI managers have no style | Matches | Has a design | PM-3 part 1 |
| G033 | No tactical familiarity | Matches | Design | Later |
| G034 | No opposition report or match preparation | Matches | Has a design | Depth |
| G035 | No team talks or shouts | People | Design | Depth |
| G036 | The manager cannot save tactics | Matches | Design | PM-3 part 1 |
| G037 | No opposition instructions | Matches | Design | Later |
| G038 | No penalties in the full engine | Matches | Design | Depth |
| G039 | No dead-ball phase | Matches | Design | Depth |
| G040 | No set-piece runs or marking | Matches | Design | Depth |
| G041 | Chosen takers are ignored | Matches | Design | Depth |
| G042 | No set-piece routines or coach | Matches | Design | Later |
| G043 | Last touch is not tracked | Matches | Fix | Depth |
| G044 | No extra time or shootouts | Matches | Design | Depth |
| G045 | Offside straight from throw-ins and corners | Matches | Fix | Depth |
| G046 | Offside judged at the wrong moment | Matches | Fix | Depth |
| G047 | No walls or direct free kicks | Matches | Design | Depth |
| G048 | No stoppage time | Matches | Design | Depth |
| G049 | Goal kicks may not be the keeper's | Matches | Design | Depth |
| G050 | Free kicks raise no restart event | Matches | Fix | Depth |
| G051 | No throw-in model, advantage or referee character | Matches | Design | Later |
| G052 | Only a score after a career match | Matches | Has a design | PM-3 part 1 |
| G053 | No record of what each player did | Matches | Has a design | PM-3 part 1 |
| G054 | Engine shots and passes are not counted | Matches | Has a design | Depth |
| G055 | No match ratings | Matches | Has a design | PM-3 part 1 |
| G056 | Scores vanish on load | Matches | Has a design | PM-3 part 1 |
| G057 | No season statistics or history | Matches | Has a design | PM-3 part 1 |
| G058 | No scorers in simulated matches | Matches | Has a design | PM-3 part 1 |
| G059 | No tackle or completed-pass events | Matches | Has a design | Depth |
| G060 | Expected goals never switched on | Matches | Has a design | PM-3 part 1 |
| G061 | No data hub or player comparison | Screens | Has a design | PM-3 part 2 |
| G062 | Nobody visibly improves | Players | Has a design | PM-3 part 2 |
| G063 | No player or club profile | Screens | Design | PM-3 part 2 |
| G064 | Replacements as good as seniors | Players | Has a design | PM-3 part 2 |
| G065 | One flat rating for every position | Players | Design | PM-3 part 1 |
| G066 | Only four positions | Players | Design | PM-3 part 1 |
| G067 | The manager cannot set training | Players | Has a design | PM-3 part 2 |
| G068 | Playing time does not affect growth | Players | Has a design | Depth |
| G069 | Matches leave no tiredness; no sharpness or form | Players | Has a design | Depth |
| G070 | No youth intake | Players | Has a design | PM-3 part 2 |
| G071 | No youth or reserve squad, no loans | Players | Has a design | PM-3 part 2 |
| G072 | No staff | People | Has a design | Depth |
| G073 | No weekly training plan | Players | Has a design | Depth |
| G074 | No height or build | Players | Design | Depth |
| G075 | No player traits | Players | Design | Later |
| G076 | Injuries lack types and lasting effects | Players | Has a design | Depth |
| G077 | No facilities | Clubs | Has a design | Depth |
| G078 | Personality does not affect growth | Players | Has a design | Depth |
| G079 | Too few names | Players | Has a design | PM-3 part 1 |
| G080 | Nobody decides for AI clubs | Clubs | Design | PM-3 part 2 |
| G081 | No bids for the manager's players | Clubs | Design | PM-3 part 2 |
| G082 | Sale income cannot be spent | Clubs | Design | PM-3 part 2 |
| G083 | No Transfers or Finance page in the game | Screens | Build | PM-3 part 2 |
| G084 | AI clubs protect nobody | Clubs | Design | PM-3 part 2 |
| G085 | Only one club has contracts | Clubs | Design | PM-3 part 2 |
| G086 | No renewals, expiry or free agents | Clubs | Design | PM-3 part 2 |
| G087 | Wages never paid, revenue off | Clubs | Design | PM-3 part 2 |
| G088 | Prices follow the wrong things | Clubs | Design | PM-3 part 2 |
| G089 | Players accept any move and wage | Clubs | Design | PM-3 part 2 |
| G090 | No club reputation; equal money | Clubs | Design | PM-3 part 2 |
| G091 | No transfer news | People | Design | PM-3 part 2 |
| G092 | Fees posted to one club only | Clubs | Design | PM-3 part 2 |
| G093 | No fog; scouting too slow | Clubs | Design | Depth |
| G094 | No winter window | Clubs | Design | Depth |
| G095 | No agents, clauses or fair play | Clubs | Design | Later |
| G096 | No morale | People | Has a design | Depth |
| G097 | Morale design would feel inert | People | Has a design | Depth |
| G098 | No inbox or news | People | Design | PM-3 part 2 |
| G099 | No playing-time promises or requests | People | Design | Depth |
| G100 | Morale never reaches a match | Players | Design | Depth |
| G101 | No conversations | People | Design | Depth |
| G102 | No captain or hierarchy | People | Design | Depth |
| G103 | One personality for everyone | People | Has a design | Depth |
| G104 | Living World is fed by nothing | People | Design | Later |
| G105 | No press conferences | People | Design | Depth |
| G106 | Cohesion is read by nothing | People | Design | Later |
| G107 | No supporters | World | Design | Later |
| G108 | One league only | World | Design | Depth |
| G109 | No cups | World | Design | Depth |
| G110 | Same board target for every club | World | Design | PM-3 part 2 |
| G111 | Failing the board has no consequence | World | Build | Depth |
| G112 | No job market or rival managers | World | Has a design | Depth |
| G113 | No real dates; season is not a year | World | Has a design | PM-3 part 1 |
| G114 | New career asks only for a club | World | Design | PM-3 part 2 |
| G115 | No club vision, ultimatums or takeovers | World | Design | Later |
| G116 | No nationality or call-ups | World | Has a design | Depth |
| G117 | No continental or international play | World | Build | Later |
| G118 | Clubs have no town, colours or rivals | World | Has a design | PM-3 part 1 |
| G119 | No database editor | World | Build | Later |
| G120 | No highlights or instant result | Screens | Has a design | Depth |
| G121 | No replays | Screens | Design | Depth |
| G122 | No commentary or timeline | Screens | Build | Depth |
| G123 | One click per day | People | Design | PM-3 part 1 |
| G124 | No rule for what stops the calendar | People | Design | PM-3 part 1 |
| G125 | No page links, search or sorting | Screens | Design | PM-3 part 2 |
| G126 | No settings screen | Screens | Build | PM-3 part 2 |
| G127 | A new career overwrites the autosave | Screens | Fix | PM-3 part 1 |
| G128 | Career screens are long single pages | Screens | Build | PM-3 part 2 |
| G129 | No sound | Screens | Build | Depth |
| G130 | No tutorial or explanations | Screens | Design | Later |
| G131 | Saves can break between builds | Screens | Build | Later |
| G132 | English only, no packaged release | Screens | Build | Later |
| G133 | A slow round looks like a crash | Screens | Fix | PM-3 part 1 |

## Version history

| Version | Date | Change |
| --- | --- | --- |
| 1.11 | December 28, 2026 | The rating and positions changes are approved (D-25). The youth model was run again on the new rating with a wider spread of youngsters. |
| 1.10 | December 28, 2026 | #604 is merged. The first [specification changes](position-rating-amendment-draft.md), for rating and positions, are drafted and wait for approval. |
| 1.9 | December 28, 2026 | PRs #601 to #603 are merged. The changes listed for the fast simulation and career world designs are made. |
| 1.8 | December 27, 2026 | The owner answered the open questions of designs 3 and 4 (D-23). All designs read together: nine more clashes, seven fixed. Saves for each career move to step 2. Pull request status updated. |
| 1.7 | December 27, 2026 | Design 4 has a draft. Friendlies wait for match tiredness. |
| 1.6 | December 27, 2026 | Design 3 has a draft. Its model changes two points: academies keep their full effect, and foreign clubs arrive with buying. Pull request status updated. |
| 1.5 | December 26, 2026 | The owner agreed the direction of design 2. Pull request status updated. |
| 1.4 | December 26, 2026 | Design 2 has a draft. The owner agreed the quality bar. |
| 1.3 | December 26, 2026 | Eight more owner decisions (M-6 to M-13). Foreign clubs join part 2, and nothing is cut for time. New section 8: ready to build, order from here, quality bar. |
| 1.2 | December 26, 2026 | Design 1 has its direction. Design 6 also covers the manager's relationship with players, man management and playing out of position. |
| 1.1 | December 26, 2026 | Records the owner's five answers. Wages and income (G087) move into part 2, because the board now judges by the club's money. |
| 1.0 | December 26, 2026 | First version. |
