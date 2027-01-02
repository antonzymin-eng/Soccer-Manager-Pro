# System XI and Football Manager: gap analysis

> **Created:** December 25, 2026
> **Status:** ANALYSIS. Describes gaps only. It authorizes no work, changes no spec and sets no order.
> **Purpose:** One consolidated picture of where System XI falls short of the Football Manager (FM) series, in both its approved design and its code, so that shared causes are visible before anyone plans how to close them.
> **Checked against:** the branch of open PR #600 at `a0275ee` (`main` was at `f87c1915`), plus open PRs #599, #601, #602 and #603 as read on December 25, 2026 (PR #603 at `96349d5e`). Women's football is out of scope by owner request.
> **Detail:** the eight area reports behind this document, with file and line citations, are in [`fm-gap-analysis-20261225/`](fm-gap-analysis-20261225/README.md). They were written before PR #603 was read. Where they differ from this document, this document is the later view.

## 1. Summary

**The design covers much of what FM does. The playable game covers very little of it.** In a career today, a player can choose a club, advance the days, resolve each round, see scores, the table, injuries, bans and a list of names and positions, and save. They cannot pick a team, set tactics, watch a match, see an attribute, set training, make a transfer on screen, or be sacked. Several of these work underneath but are not connected to the career or have no screen.

The eight area reports found 243 items. After merging overlaps, grouping related items and adding the owner's 14 play-test findings, that is **133 gaps**, plus 9 groups of FM features that look not worth matching (section 10).

| Severity | Gaps | Meaning |
|---|---|---|
| Critical | 26 | A player would notice in the first few matches, or a whole feature fails without it |
| Major | 59 | A player would notice within a season or two |
| Moderate | 41 | Noticed by regular FM players |
| Minor | 7 | Little effect for now |

**The main findings**

1. **Recent work covers part of this.** "Recent work" here means decisions D-18 (fast match simulation) and D-19 (career world), PRs #601 to #603, and the PM-3 scope. In direction, it fully covers 18 gaps and partly covers 39. "Covered" means designed, not built (section 3). The other 76 are outside that recent work, which does not mean nobody has considered them: only 23 of them have no owner. The rest have an approved spec, existing code, a known defect or a recorded decision (the State column).
2. **9 of the 26 critical gaps are outside the recent work,** for different reasons:
   - **No owner:** playing-time promises (G099).
   - **Approved but not built:** the inbox (G098), which the roadmap puts after PM-3.
   - **Held back by an owner decision:** picking the team (G023), and watching or managing a career match (G022, waiting on D-11 and on part of P6, the full-engine phase in PR #603).
   - **Ruled out by approved specs for now:** spendable sale income (G082).
   - **Known defects or unfinished engine work:** nobody attacks the box (G003), high balls cannot be controlled (G005), mass knockdowns (G006), and replacement players (G064, an open choice under D-13).
3. **Most gaps share a cause.** 103 of the 133 gaps depend on one or more of 21 missing shared pieces (section 4). Closed one at a time, the same thing gets built several times. This is where the duplicate effort is.
4. **Player growth is the biggest hidden blocker.** Training, staff, academy and facilities all act mainly through it, and D-19's training week assumes it. Today a player gains one attribute point a year. PR #603 now places the fix in its step W3, but that step is not scheduled and sets no target for how fast players should improve.
5. **AI clubs are still only half designed.** D-19 decides that managers and staff move between clubs, and names rival bidding as later work for #31. Nobody has yet designed how a club decides which players to keep, sell or buy, and today only the managed club has contracts.
6. **Some approved designs would ship without visible effect** (section 6), and 16 gaps are already built but not connected.

**Does Living World fill the gaps?** Only partly. It can store memories, relationships and storylines, but nothing feeds it in a career, and approved rules give its storylines no effect on anything else. D-19 would have it record rival managers' moves. It does not decide anything for AI clubs.

## 2. How to read this

**State** says why the gap exists, judged against approved specs and today's code. New decisions that are not yet in a spec appear under **Recent work** instead.

| State | Meaning | Gaps |
|---|---|---|
| No owner | No approved spec takes responsibility | 44 |
| Postponed | An approved spec or owner decision puts it off, with no committed date | 26 |
| Not built | Approved design with little or no code | 21 |
| Not connected | Code exists, but a career or the client does not use it | 16 |
| Defect | Built or specified in a way that gives a wrong result | 22 |
| Excluded | A rule or owner decision rules it out for now | 4 |

- **Recent work** names a decision (D-18, D-19) or open PR (#601 to #603) that covers the gap. "(part)" means some of the gap stays open. A dash means only that this recent work does not cover it. The State column says whether an older spec or decision does. `PM-3` means the owner has placed it in that milestone.
- `G001` to `G133` number the gaps, `S-01` to `S-21` the shared pieces. Codes such as `ENG-01` point to rows in the area reports, and `PM2-3` to finding 3 in the owner's PM-2 play notes (PR #603).
- `#31` means spec number 31.
- State and severity are judgements. Where reports disagreed, this document uses one value; section 8 lists the disagreements that mattered.

| Area | Critical | Major | Moderate | Minor | Total |
|---|---|---|---|---|---|
| Match engine: open play | 7 | 6 | 6 | 0 | 19 |
| Tactics and matchday control | 4 | 6 | 7 | 1 | 18 |
| Set pieces and match rules | 1 | 6 | 5 | 2 | 14 |
| Match records and statistics | 2 | 5 | 3 | 0 | 10 |
| Players, training, youth and staff | 3 | 8 | 7 | 0 | 18 |
| Clubs, transfers, contracts and money | 4 | 8 | 3 | 1 | 16 |
| People, morale, media and inbox | 4 | 6 | 1 | 1 | 12 |
| World, competitions and career | 0 | 5 | 7 | 0 | 12 |
| Presentation, client and platform | 1 | 9 | 2 | 2 | 14 |
| **Total** | **26** | **59** | **41** | **7** | **133** |

## 3. What the December 23 to 25 decisions change

| Decision or PR | What it settles | What it leaves open |
|---|---|---|
| **D-18, fast match simulation** (PR #603) | Every unwatched match uses one new simulation that reacts to score and league position, with substitutions, manager styles, full statistics, ratings and stored history | The manager's own tactics and team choice; injuries during a match; extra time; and most engine faults in section 7.1 |
| **D-19, career world** (PR #603) | Kick-off times, midweek rounds and deadline day; a weekly training plan that drives growth; tiredness carried between matches; managers and staff as people who move; rivalries | How fast players grow; AI squad planning; contracts for every club; reserves and academy; club reputation. Tiredness, training, growth, staff moves, new rivalries and the hourly deadline day are not scheduled |
| **PR #601, morale** | Morale that remembers its causes. Fixes the design fault in G097 | Any effect of morale on matches. Playing time, contracts and blocked moves are listed there as waiting on other systems |
| **PR #602, highlights** | A design for five viewing levels, for the depth phase | Career matches gain it only when they can be watched. Showing the goal itself is unsolved |

**Points to check in the new designs.** These come from comparing them with the area reports.

1. **Engine faults will matter less to careers for a while.** Once careers switch to the fast simulation (D-18, phase P4), no career match uses the full engine until interactive matches arrive (D-11). In between, engine gaps in sections 7.1 and 7.3 affect only the standalone match. They return to careers when matches can be watched. Part of P6 must come before that: its match record, stakes and manager-style work is a prerequisite for interactive and coach-delegated career matches. Its scoring comparison is not. So the lower urgency applies to engine realism faults, not to that work.
2. **The engine already publishes shots.** The fast-simulation design and the PM-2 play notes say it does not. It publishes shots, passes, headers and saves, and PR #602 counted shots from those events. The full-engine phase (P6) is still large. D-18's shared record also needs tackles, completed passes, shot outcomes, the context of each pass, typed runs, where each shot was aimed, and the positions of all 22 players at each shot.
3. **There is a gap between switching and matching.** Careers switch to the fast simulation in phase P4. The design says the owner's requirement that both simulations give very close results (S-7) is not met until P6.
4. **P6 names the scoring fault, not the other engine faults.** Its list covers the cause of high scoring, events, speed and the comparison. Its checks would also expose missing penalties, few completed crosses, almost no headers and few fouls, but no step lists fixing them.
5. **Growth has a place, but no date or target.** Step W3 switches growth on together with the editable training week, using the third phases of #28 and #29. W3 is not scheduled. The pace is open, and nothing yet makes playing time affect growth. The design also notes that tactical and set-piece sessions have nothing to improve (G033).
6. **Rival bids are named as future work, not designed.** The design makes the hourly deadline day wait until other clubs can bid and the money on their side is settled. Contracts for every club and squad planning are not on its list.
7. **The save plan assumes 20 to 30 leagues,** which is the owner's range. Today's settings refuse more than 32 clubs. There are only 64 random-number streams, and two approved specs need one per club. The design says more leagues depend on #43. A second division cannot yet reach a career.
8. **The fast simulation picks each eleven "as today"**, with the average that counts goalkeeping for strikers (G065). Better statistics would then sit on weak team selection.

## 4. Shared causes and duplicate effort

Listed roughly by how much duplicate work each could cause, highest first. The order is a judgement.

| # | Missing piece | How it gets built twice | Today | New direction covers it? | Gaps that need it |
|---|---|---|---|---|---|
| **S-02** | A decision-maker for AI clubs | Six specs hold a fragment (#31 bidding, #32 AI scouting offers, #34 AI staff, #42 AI academies, #45 AI-manager security, #54 vacancies) and each hands the decision to another. Each could end up with its own chooser. | Nobody owns it. #22 Living World is named as the source but says it only records. | **Partly (D-19).** Managers and staff move between clubs, and rival bidding is named as work for #31. Which players an AI club keeps, sells or needs is not designed. | G025, G032, G080, G081, G084, G112 |
| **S-04** | A saved match and season record | #30, #37, #46, #54 and any history screen would each keep their own results. #33 needs minutes that nothing produces. The quick simulation would need the same record, or scorers would exist for one match in ten. | Scoreline only, forgotten on load. #30 and #37 each say storage belongs to someone else. | **Decided (D-18).** One record filled by both simulations. | G014, G052, G053, G055, G056, G057, G058, G068 |
| **S-06** | Real positions and one position-aware rating | Team selection, prices, scouting reports, replacement players and AI recruitment would each write their own "how good is this player here". | Two versions already exist: a flat average (selection, quick results, prices) and a weighted one in #28. Nobody owns detailed positions. | **No.** D-18 still picks teams "as today", with the flat average. | G023, G027, G028, G031, G065, G066, G088, G093 |
| **S-03** | A policy for a side nobody is controlling | AI opponents, a delegated coach, "finish this for me" and replacing an injured player are the same logic. AI clubs and the manager's assistant also share the training and transfer decisions. | Half built: tactics change with the score, but nobody is ever substituted. | **Mostly decided (D-18).** Shared manager decisions for tactics and substitutions. No delegated match for the manager. | G009, G021, G024, G025 |
| **S-10** | A visible player growth curve | Six specs (#29, #33, #34, #41, #42, #53) each plan an input to growth. Defined one at a time, the curve gets re-tuned each time. | Potential caps growth, but its speed ignores potential, position and training. #28 owns the fix, in an unscheduled phase. | **Partly (D-19).** Its step W3 switches growth on, using the third phases of #28 and #29. No growth target, no schedule, and no shared rule for the other inputs. | G062, G064, G067, G068, G070, G073, G078 |
| **S-15** | Set-piece and match-rules owner | At least ten specs defer to a "Set Pieces System" and six to a "Referee System". Neither exists. #12 and #14 both claim walls; #12 and #15 both claim attacking runs; nobody accepts penalties. | No spec. The match-flow design note does the job unofficially. | **Partly (D-18).** Rules inside the fast simulation only. | G038, G039, G040, G041, G042, G044, G045, G046, G047, G048, G049, G051 |
| **S-14** | Runs, passes into space and high balls | #12 reserves two separate layers for moving a player off their slot, #15 wants a third route in #8, and set pieces would add a fourth. Crosses and corners need the same delivery and the same aerial control. | One route works, for marking only. | No | G003, G004, G005, G011, G019, G040 |
| **S-16** | A stream of career events, an inbox and a stop rule | Inbox, media, Living World, board and "what stops the calendar" all need to know what happened today. #46 plans a separate adapter per source. Seven notification mechanisms already exist or are specified. | None built. | No | G091, G098, G104, G105, G123, G124 |
| **S-12** | Contracts, deals and money for every club | AI clubs, wages, renewals and the database editor would each widen the same save block. An AI club could also invent its own budget or its own way of moving players. | Managed club only. About nine approved #31 rules assume that. | No | G082, G085, G086, G087, G092 |
| **S-09** | One measure of club strength and standing | The replacement-player fix, board targets, transfers, jobs, revenue and youth intake could produce several rival numbers. | Only a starting strength offset. #35 lists five users of reputation and declines to own it. | No | G064, G088, G089, G090, G108, G110, G112 |
| **S-01** | A stored club tactic and one way to set up a match | #30, the tactics screen, #26 and the parked interactive-match draft could each store a tactic. Two set-up routes already differ: the demo skips pre-match fatigue, the career skips tactics. | In memory for the demo; nothing in a career. | No | G020, G021, G022, G036 |
| **S-05** | One reader for match events | Statistics, discipline, injuries and commentary each plan their own reader. Each needs the same slot-to-player mapping, which exists only inside #44. #37 waits for a new shot event although one is already published. | Mostly exists. Missing: last touch, tackles, pass completion. | **Partly (D-18).** The engine would fill the shared match record in the last phase. | G043, G050, G052, G054, G059, G060, G120, G121, G122 |
| **S-21** | Places for players outside the 25-man squad | Academy, reserves, loans and free agents all need one. #42 plans a private one. | None. The 25-player cap covers the whole club. | No | G070, G071, G086 |
| **S-08** | One step that adjusts performance | Condition, form, morale and tactical familiarity would each add their own modifier, separately for the engine and the quick simulation. | A neutral hook that affects movement only. | **No.** Condition is covered inside the fast simulation; morale is not. | G033, G035, G069, G096, G100, G106 |
| **S-17** | Promises, agreed playing time and conversations | #31, #33 and #46 could each add a promise or squad-status record. Team talks could become a second conversation system. | No state exists anywhere. | No. PR #601 lists playing time as blocked. | G035, G099, G101, G104, G105 |
| **S-18** | Shared client pages: links, profiles, tables, settings | Each new screen would invent its own "selected player". Every table built in the current UI framework is rebuilt when the client moves to UI Toolkit. | A page can be opened, but not "this page for player 412". | **Partly (#603).** Mockups for some screens. No shared page links. | G063, G083, G125, G126, G128 |
| **S-07** | Match load, sharpness and injury state | #29, #33 and #41 would each count minutes and load differently. | A 7-day appearance record. #29 is not allowed to count match load. | **Partly (D-19).** One tiredness level, match minutes, and an injury term for too little match play. No sharpness in matches. | G008, G009, G069, G076 |
| **S-11** | A combined staff and facility modifier | #34 and #53 both raise recovery, growth and academy quality. Nobody defines whether they add or multiply, or the cap. For the academy, a combined value can exceed the limit #42 accepts and make it fail. | Undefined. | No. D-19 defines a head physio's recovery bonus, but not how staff and facility effects combine. | G072, G077 |
| **S-20** | A club universe with real dates | Finance, squads, injuries, discipline and saves would each be reworked separately for a second division. Each date-based feature would do its own arithmetic. | One fixed set of 20 clubs and numbered days. | **Partly (D-19).** Kick-off times and some midweek rounds. No calendar dates and no second division. | G108, G109, G113, G116, G117 |
| **S-13** | Player identity: nationality, height, foot | #36 plans a private nationality table; the engine derives height another way. | Can be derived from existing data without changing saves. | **Partly (D-18, D-19).** #36's nation list lands early and staff use it. Players get nothing yet. | G015, G074, G079, G116, G119 |
| **S-19** | A rule-based explainer | Opposition report, assistant tips, data hub and "why did that happen" text overlap across #32, #34, #46 and #48. | None. | **Partly (D-18).** Analyst reports and team comparison. | G034, G061, G130 |

**Smaller overlaps**

- **Text selection.** #22, #35, #46 and #48 each specify their own way to pick and vary lines of text. The renderer they would share already exists in #49.
- **Match replay.** Three formats are planned or built: a position recording, a commentary transcript and a command log.
- **Relationships.** #33 stores how players get on, and #22 keeps a copy that nothing reads.
- **Screens.** #38 leaves each management screen to "a separate spec". None is registered, and no spec has a number for one.
- **New young players.** #28 replaces every retired player and #42 adds an intake. For the managed club both would run at once, into a squad capped at 25.

## 5. Gaps that specs pass to each other

| Question | Who points where |
|---|---|
| Who decides for AI clubs and managers? | #54 names #22 as the source. #22 says it only summarises. #45 and #53 decline. #31 and #32 each claim a piece. D-19 proposes a new People spec for who works where, #54 for managers' jobs and #34 for staff. Squad planning still has no owner. |
| Who stores match reports and history? | #37 says #30 or #38. #38 may not hold game state. #30 declined because nothing used it. **D-18 settles this** once its spec changes are approved. |
| Who takes penalties? | #11 says #6 and #8. #6 and #8 say the Set Pieces System, which does not exist. |
| Who builds a wall? | #12 and #14 both claim it. #14 waits for a request from #11, which says walls are not its concern. |
| Who owns club reputation? | #35 suggests #45 or a new spec. #53 points to #54 and #31. Neither owns it. |
| Who sets the board's target? | #45 may not. #30 supplies only a default. |
| Who connects matches to Living World? | #30 says it happens when #33 lands. #33's phases do not mention it. |
| Who owns team talks and shouts? | #21 defers them, #46 covers one player at a time between matches, #33 sends nothing to matches, and #35 is press only. |
| What unlocks playing career matches? | Decision D-11 waits for staff (#34). Approved #34 has no assistant or matchday role, so landing it as written unlocks nothing. Staff are needed only to delegate a match to a named coach. PR #603 adds a second condition for both interactive and delegated matches: P6's match record, stakes and manager-style work in the full engine. P6's scoring comparison can follow separately. |

## 6. Approved designs that would not work as written

These are faults in the specs, not missing code.

| Spec | Fault | Effect | Gap |
|---|---|---|---|
| #33 Morale | The level morale returns to is never updated, and the daily step runs before the match | A result lifts morale by at most 2%, then it fades. **Fixed in open PR #601** | G097 |
| #35 Media | A conference without a named player has no consequence, and the first phase names none | Every answer is meaningless | G105 |
| #46 Inbox | The "already talked this week" limit is not saved | Reloading resets it | G101 |
| #46 Inbox | Adds every match in the league to a 200-item log | About 20 rounds push out board and ban news | G098 |
| #42 Academy | Prospects have no daily growth and no release | Prospects never develop and cannot leave | G070 |
| #34 and #53 | The rule for combining staff and facility effects is undefined | Results depend on who builds it first; academy quality could go over its limit and fail | G072, G077 |
| #32 Scouting | One assignment at a time. On the example numbers an average scout needs 14 days for a first update and 56 for exact values | About three first updates in the 45-day opening window. D-19 plans a queue, which orders the work but does not speed it up | G093 |
| #43 Cups | Draws are settled by an even coin flip | A weak club has the same chance as a strong one | G044 |
| #45 and #54 | Sackings would use one target for every club | A manager of a weak club is sacked for finishing where expected. D-19 would extend this to rival managers | G110 |
| #36 National teams, and parts of #32, #44, #46 and #47 | Written for player numbers that change on transfer. They no longer do | Some planned work is unnecessary | G116 |

## 7. Gap register

### 7.1 Match engine: open play

| # | Gap | State | Severity | Recent work | Shared piece | Source |
|---|---|---|---|---|---|---|
| G001 | Keepers can rush at shots from beyond 16.5 m instead of diving. In 24 test matches a keeper was rushing around the moment of 69% of all shots; 34% of those were scored, against 7% of the others. | Defect | Critical | D-18 (part) | — | ENG-01 |
| G002 | Goals run at about 10 a match, against about 2.9 in real football. The cause is not established. Stopping keepers rushing at any fast ball towards goal cut goals from 9.3 to 3.9, but that test also covered passes and through-balls. | Defect | Critical | D-18 (part) | — | ENG-02, PM2-10 |
| G003 | Nobody attacks the box: it held no attacker in 95% of sampled final-third moments. An off-ball run system works out runs every cycle, but nothing reads its output. | Not connected | Critical | — | S-14 | ENG-03, ENG-04 |
| G004 | No pass can be aimed at a space, only at a visible team-mate. | Not built | Major | — | S-14 | ENG-05 |
| G005 | No player can control a ball above 0.5 m, and headers almost never happen (3 in 6 matches). About 4% of crosses and 3% of lofted passes are completed (1% each in the final-third sample). | Postponed | Critical | — | S-14 | ENG-06, ENG-07, ENG-08 |
| G006 | Collisions knock players down about 2,900 times a match, about 32 a minute. | Defect | Critical | — | — | ENG-09 |
| G007 | Players circle their assigned spot instead of stopping on it, and cover too little of the pitch. | Defect | Critical | D-18 (part) | — | ENG-10 |
| G008 | In-match tiredness contradicts the approved rule: jogging drains about ten times too fast, walking restores energy, and Stamina is ignored. | Defect | Major | — | S-07 | ENG-11 |
| G009 | No injury can happen during a match. | Postponed | Major | — | S-03, S-07 | ENG-12, DEV-17, SET-30 |
| G010 | Ball carriers mostly run the way they face; there is no real take-on play. | Defect | Major | — | — | ENG-13 |
| G011 | Pressing players do not steer the opponent or arrive together. | Not connected | Major | — | S-14 | ENG-14 |
| G012 | Changing formation or Duty swings goals far too much (4-2-3-1 by about 1.9 times, all-Attack by 2.3 to 2.6 times). Both controls stay blocked for the player. | Defect | Major | — | — | ENG-15, TAC-08 |
| G013 | Too few fouls and cards: 7 fouls a match, against about 22 in real football, and 7 yellow cards in 6 matches. | Defect | Moderate | — | — | ENG-16 |
| G014 | Career matches use two unequal methods. The full engine gives about 10 goals and is slow; the quick simulation gives about 2.7, ignores tactics and produces only a score and cards. | Postponed | Critical | D-18 | S-04 | ENG-17, ENG-24, TAC-17 |
| G015 | Marking, Concentration, Teamwork, Crossing and weak foot do nothing in a match. No player has a preferred foot. | Not connected | Moderate | D-18 (part) | S-13 | ENG-19, DEV-10, DEV-11 |
| G016 | Home advantage exists only in the quick simulation. The engine may favour one side by accident; that issue is still open. | No owner | Moderate | — | — | ENG-20 |
| G017 | Weather and pitch wear have hooks but no owner. Every match is dry and still. | No owner | Moderate | — | — | ENG-21 |
| G018 | Keeper handling ignores how the ball arrives, and parries can go straight back to attackers. | Defect | Moderate | — | — | ENG-23 |
| G019 | Dismarking, build-up shapes and rotations are built but switched off everywhere. | Not connected | Moderate | — | S-14 | ENG-25 |

### 7.2 Tactics and matchday control

| # | Gap | State | Severity | Recent work | Shared piece | Source |
|---|---|---|---|---|---|---|
| G020 | A career manager has no tactical input. Every career match uses a neutral 4-4-2, although an approved rule requires the manager's tactics to apply. | Not connected | Critical | D-18 (part) | S-01 | TAC-01 |
| G021 | Career opponents have no AI manager. The one that exists runs only in the demo match. | Not connected | Critical | D-18 | S-01, S-03 | TAC-02 |
| G022 | A career match cannot be watched or managed. It resolves behind a fixed waiting message. | Postponed | Critical | — | S-01 | TAC-03, UXP-01, SET-32 |
| G023 | The manager cannot pick the team or the bench. This is a recorded owner decision, not an oversight. | Excluded | Critical | — | S-06 | TAC-05 |
| G024 | No AI side ever makes a substitution, in any mode. | No owner | Major | D-18 | S-03 | TAC-04 |
| G025 | Nobody can take a job off the manager's hands: no assistant, no "finish this match for me", no delegated training or transfers. | No owner | Major | D-19 (part) | S-02, S-03 | TAC-24, UXP-23, DEV-24, MKT-33 |
| G026 | Six tactical instructions are never read by a match: transition on loss, press triggers, time-wasting, crossing, man-marking and set-piece duties. Mentality loses part of its effect too. | Not connected | Major | — | — | TAC-11 |
| G027 | Only three formations, and none can change during a match. | Postponed | Major | D-18 (part) | S-06 | TAC-07, TAC-14 |
| G028 | A 4-3-3 or 4-2-3-1 still fields eleven players chosen for a 4-4-2. | Defect | Major | — | S-06 | TAC-09 |
| G029 | Apart from formation and Duty, no test shows what a tactic does to results. | No owner | Major | D-18 (part) | — | TAC-27 |
| G030 | No separate shapes with and without the ball, FM26's headline tactical change. | No owner | Moderate | — | — | TAC-12 |
| G031 | Few player roles. They exist only as internal weights, with no control for the manager. | Postponed | Moderate | — | S-06 | TAC-13 |
| G032 | AI managers have no identity or preferred style, and never react to the opponent. | No owner | Moderate | D-18 (part) | S-02 | TAC-15, TAC-16 |
| G033 | No tactical familiarity. | No owner | Moderate | — | S-08 | TAC-18 |
| G034 | No opposition report, match preparation or assistant advice. | No owner | Moderate | D-18 (part) | S-19 | TAC-19, TAC-23 |
| G035 | No team talks or touchline shouts. Four specs each leave them to another. | No owner | Moderate | — | S-08, S-17 | TAC-21, TAC-22, PPL-08 |
| G036 | The manager cannot save their own tactics. | Postponed | Moderate | — | S-01 | TAC-25 |
| G037 | No opposition instructions. | Postponed | Minor | — | — | TAC-20 |

### 7.3 Set pieces and match rules

| # | Gap | State | Severity | Recent work | Shared piece | Source |
|---|---|---|---|---|---|---|
| G038 | No penalties. A foul in the box gives an ordinary free kick. | No owner | Critical | D-18 (part) | S-15 | SET-11 |
| G039 | No dead-ball phase: the nearest player has the ball and play carries on. Nobody retreats or sets up. | No owner | Major | — | S-15 | SET-17 |
| G040 | Corners and wide free kicks have no attacking runs or defensive marking. Teams keep their open-play shape. | Postponed | Major | D-18 (part) | S-14, S-15 | SET-18 |
| G041 | Chosen set-piece takers are saved but ignored. | Not connected | Major | — | S-15 | SET-20, TAC-26 |
| G042 | No set-piece routines, set-piece coach or set-piece training. | No owner | Major | — | S-15 | SET-21, SET-22 |
| G043 | The game tracks who last held the ball, not who last touched it. Headed and own goals credit the wrong player, and throw-ins and corners can go to the wrong team. Assists are never recorded. | Defect | Major | D-18 (part) | S-05 | SET-03, SET-29 |
| G044 | No extra time or shootouts. Approved cup rules settle a draw with a coin flip that ignores team quality. | Excluded | Major | — | S-15 | SET-13, WLD-05 |
| G045 | Offside can be given straight from a throw-in, corner or goal kick, which the laws forbid. | Defect | Moderate | — | S-15 | SET-14 |
| G046 | Offside is judged when the ball arrives, not when it is played, and ignores the ball's position. | Postponed | Moderate | — | S-15 | SET-15 |
| G047 | No walls and no direct free-kick shooting. | Postponed | Moderate | D-18 (part) | S-15 | SET-19 |
| G048 | No stoppage time. | No owner | Moderate | D-18 (part) | S-15 | SET-12 |
| G049 | The keeper may not take goal kicks, and there is no short or long choice. | Defect | Moderate | — | S-15 | SET-24 |
| G050 | Free kicks for fouls and offside raise no restart event, and offside kicks are not treated as indirect. | Defect | Minor | — | S-05 | SET-16 |
| G051 | No throw-in model, advantage, outfield handball, referee personality or change of ends. | No owner | Minor | — | S-15 | SET-23, SET-25, SET-26, SET-28, SET-33, ENG-26 |

### 7.4 Match records and statistics

| # | Gap | State | Severity | Recent work | Shared piece | Source |
|---|---|---|---|---|---|---|
| G052 | After a career match the manager sees only the score: no scorers, cards, statistics or report. The engine produces most of this and the career discards it. | Not connected | Critical | D-18 | S-04, S-05 | UXP-02, SET-08 |
| G053 | No record of what each player did in a match (minutes, goals, assists, cards). About ten systems need it. | No owner | Critical | D-18 | S-04 | SET-04 |
| G054 | Shots, passes, headers and saves are published, but the statistics system does not count them. | Not connected | Major | D-18 | S-05 | SET-01 |
| G055 | No player match ratings. | No owner | Major | D-18 | S-04 | SET-05 |
| G056 | Match scores disappear when a save is loaded. | Defect | Major | D-18 | S-04 | UXP-03, PPL-22, PM2-6 |
| G057 | No season statistics, top scorers, past tables, champions, awards or records. | No owner | Major | D-18 (part) | S-04 | SET-06, WLD-12 |
| G058 | Quick-simulated matches have no scorers or minutes, so a league scoring table is impossible. | No owner | Major | D-18 | S-04 | SET-07, WLD-11, PM2-11 |
| G059 | No events for tackles, interceptions, completed passes or shot outcomes. | Postponed | Moderate | D-18 | S-05 | SET-02 |
| G060 | Expected goals are built but never switched on. | Not connected | Moderate | D-18 | S-05 | SET-09 |
| G061 | No data hub, shot or pass maps, league comparison or data scouting. | No owner | Moderate | D-18 | S-19 | SET-10, MKT-31 |

### 7.5 Players, training, youth and staff

| # | Gap | State | Severity | Recent work | Shared piece | Source |
|---|---|---|---|---|---|---|
| G062 | Growth is one point on one attribute a year, so nobody visibly improves. Potential caps growth but does not affect its speed, and neither does training. | Not connected | Critical | D-19 (part) | S-10 | DEV-01, MKT-30 |
| G063 | A player's attributes, age, condition and potential appear on no profile screen. Clubs have no profile either. | Not built | Critical | D-18 (part) | S-18 | DEV-14, UXP-13 |
| G064 | Replacement players arrive as good as seniors and unrelated to their club. Differences between clubs fade almost completely over about 23 seasons. | Defect | Critical | — | S-09, S-10 | DEV-22, WLD-28 |
| G065 | One rating averages all 31 attributes, goalkeeping included, for every position. It picks teams, decides quick results and sets prices. | Defect | Major | — | S-06 | DEV-09, TAC-06, ENG-18 |
| G066 | Only four positions: a left back and a right back are the same thing. No secondary positions or suitability. | No owner | Major | — | S-06 | DEV-08, TAC-10 |
| G067 | The manager cannot set training, and training could not change an attribute if they did. | Not connected | Major | D-19 | S-10 | DEV-02, DEV-03 |
| G068 | Playing time does not affect growth. | No owner | Major | — | S-04, S-10 | DEV-04 |
| G069 | Playing a match leaves no tiredness behind. There is no match sharpness or form, so little reason to rotate. | No owner | Major | D-19 (part) | S-07, S-08 | DEV-06, DEV-07, PPL-24 |
| G070 | No youth intake or academy. As approved, academy players also have no way to grow or be released. | Not built | Major | — | S-10, S-21 | DEV-18, DEV-19 |
| G071 | No reserve or youth squad, and no loans. Each club is capped at 25 players in total. | No owner | Major | — | S-21 | DEV-20, MKT-32, MKT-18 |
| G072 | No staff. The approved spec has three roles, managed club only, with nothing visible in its first phases. | Not built | Major | D-19 | S-11 | DEV-23 |
| G073 | No training plan beyond one focus setting: no schedules, units or intensity. | No owner | Moderate | D-19 | S-10 | DEV-05 |
| G074 | No height or build. | No owner | Moderate | — | S-13 | DEV-12 |
| G075 | No player traits (preferred moves). | No owner | Moderate | — | — | DEV-13 |
| G076 | Injuries have three fixed lengths, with no type, recurrence or lasting effect. Approved work on long injuries is unscheduled. | Postponed | Moderate | D-19 (part) | S-07 | DEV-15, DEV-16 |
| G077 | No facilities. Every club would start at level one, and nobody owns upgrade prices. | Not built | Moderate | — | S-11 | DEV-25 |
| G078 | Personality does not affect development, and mentoring is an empty slot. | No owner | Moderate | — | S-10 | DEV-26, PPL-13 |
| G079 | Only 1,024 possible names, for 460 starting players plus every replacement. | Postponed | Moderate | — | S-13 | DEV-27, WLD-31 |

### 7.6 Clubs, transfers, contracts and money

| # | Gap | State | Severity | Recent work | Shared piece | Source |
|---|---|---|---|---|---|---|
| G080 | Nobody decides for the 19 other clubs or their managers. They never plan, buy, replace a sold player, hire or sack. | No owner | Critical | D-19 (part) | S-02 | WLD-01, MKT-01, MKT-04 |
| G081 | No club ever bids for the manager's players, and clubs never compete for a signing. | Postponed | Critical | D-19 (part) | S-02 | MKT-02, MKT-21 |
| G082 | Selling a player adds nothing to the transfer budget. | Excluded | Critical | — | S-12 | MKT-08 |
| G083 | The Transfers and Club Finances screens are written but have no page in the Unity game, so a player cannot reach them. | Not connected | Critical | PM-3 | S-18 | MKT-27 |
| G084 | AI clubs never call a player "not for sale". They refuse a fair price only if the sale would leave them unable to fill a matchday squad of 18. | No owner | Major | D-19 (part) | S-02 | MKT-03 |
| G085 | Only the managed club has contracts. | Postponed | Major | — | S-12 | MKT-05 |
| G086 | Contracts cannot be renewed and running out has no effect. No free agents, no releases. Every opening contract lapses at the third season change. | Postponed | Major | — | S-12, S-21 | MKT-06, MKT-07, DEV-21 |
| G087 | Wages are never paid, revenue is switched off, and the balance affects nothing. | Postponed | Major | — | S-12 | MKT-09, MKT-11 |
| G088 | Price follows the wrong things: a steep age discount for little loss of ability, and no value for potential, contract length or importance. The league has no real stars. | Defect | Major | — | S-06, S-09 | MKT-13, MKT-14 |
| G089 | Players accept any move and any wage, even zero. Bids can be repeated endlessly. | No owner | Major | D-19 (part) | S-09 | MKT-15, MKT-20 |
| G090 | No club reputation, and every club starts with the same money whatever its strength. | No owner | Major | — | S-09 | MKT-16, WLD-21, MKT-34 |
| G091 | No transfer news, history or rumours. | Not built | Major | — | S-16 | MKT-23 |
| G092 | Transfer fees are posted to the managed club only. | Postponed | Moderate | D-19 (part) | S-12 | MKT-10 |
| G093 | Every player's true ability is visible. Scouting is approved but unbuilt, and allows one assignment at a time. On its example numbers an average scout gives a first update after 14 days and exact values after 56, so about three first updates fit in the 45-day opening window. | Not built | Moderate | D-18, D-19 (part) | S-06 | MKT-28, MKT-29 |
| G094 | No winter transfer window. | Excluded | Moderate | — | — | MKT-22 |
| G095 | No agents, clauses or financial fair play. | Postponed | Minor | — | — | MKT-12, MKT-17, MKT-19 |

### 7.7 People, morale, media and inbox

| # | Gap | State | Severity | Recent work | Shared piece | Source |
|---|---|---|---|---|---|---|
| G096 | No morale. | Not built | Critical | #601 (part) | S-08 | PPL-01 |
| G097 | The approved morale design would feel inert. It moves at most 2% a day and drifts back to neutral on the next quiet day. | Defect | Critical | #601 | — | PPL-02 |
| G098 | No inbox or news. The approved inbox has five sources, and leaves out injuries, retirements, contracts, training, scouting, youth and storylines. | Not built | Critical | — | S-16 | PPL-20, PPL-21, UXP-11, UXP-12 |
| G099 | No agreed playing time, complaints, promises or transfer requests. | No owner | Critical | — | S-17 | PPL-04, PPL-05, PPL-06, MKT-35 |
| G100 | No planned phase makes morale or personality affect a match or a quick simulation. | No owner | Major | — | S-08 | PPL-03, ENG-22 |
| G101 | No conversations with players, team meetings or fines. In the approved version, the outcome depends only on the option chosen, never on the player. | Postponed | Major | — | S-17 | PPL-07, PPL-09, PPL-14 |
| G102 | No captain, hierarchy or influence. The word "captain" appears in no spec, plan or source file. | No owner | Major | — | — | PPL-10 |
| G103 | Everyone has the same personality in the first approved phase, and four of the five traits are read by nothing. | Postponed | Major | — | — | PPL-12 |
| G104 | Living World is built but fed by nothing. Its memory, relationships and storylines have no writer in a career, and no permitted effect. | Not connected | Major | D-19 (part) | S-16, S-17 | PPL-15, PPL-16, PPL-17, UXP-35 |
| G105 | No press conferences. In the approved first phase, every answer has no consequence. | Not built | Major | — | S-16, S-17 | PPL-18, PPL-19 |
| G106 | Squad cohesion and social groups are designed, but no system reads them. | Postponed | Moderate | — | S-08 | PPL-11 |
| G107 | No supporters. One spec reads a "Supporter Trust" value that nobody owns. | No owner | Minor | — | — | PPL-23, WLD-22 |

### 7.8 World, competitions and career

| # | Gap | State | Severity | Recent work | Shared piece | Source |
|---|---|---|---|---|---|---|
| G108 | One league only. Second-division code exists but cannot reach a career, because every system assumes one fixed set of 20 clubs. Prize money would also pay a second-tier winner as champion. | Not connected | Major | — | S-09, S-20 | WLD-02, WLD-03, WLD-27, WLD-34 |
| G109 | No cups. The approved format needs an entry count that is a power of two, which 20 clubs is not. | Not built | Major | — | S-20 | WLD-04, WLD-06 |
| G110 | Every club has the same board target, a top-half finish, whatever its strength. | No owner | Major | — | S-09 | WLD-13 |
| G111 | Failing the board has no consequence, and there is no end-of-season review. Job security is tracked but never shown. | Not built | Major | D-19 (part) | — | WLD-14, WLD-15, UXP-34 |
| G112 | No job market, job offers, resignation or rival managers. One approved rule forbids rival managers outright. | Not built | Major | D-19 | S-02, S-09 | WLD-16, WLD-17 |
| G113 | A season lasts 315 days but players age on a 365-day year. The game shows no dates. | Defect | Moderate | D-19 (part) | S-20 | WLD-09, WLD-10, PM2-8 |
| G114 | A new career offers only a club: no manager name, nationality or league options. | Not built | Moderate | #603 (part) | — | WLD-18, WLD-29, UXP-24 |
| G115 | No club vision, board requests, ultimatums or takeovers. | No owner | Moderate | — | — | WLD-19, WLD-20 |
| G116 | No nationality and no international call-ups. | Not built | Moderate | D-18, D-19 (part) | S-13, S-20 | WLD-23, WLD-24 |
| G117 | No continental competition, international matches or national-team job. | Postponed | Moderate | — | S-20 | WLD-07, WLD-25 |
| G118 | Clubs have no colours, city, ground, nickname or rivals. | No owner | Moderate | D-19 (part) | — | WLD-32 |
| G119 | No database editor, and no way for a player to import one. | Not built | Moderate | — | S-13 | WLD-30, UXP-28 |

### 7.9 Presentation, client and platform

| # | Gap | State | Severity | Recent work | Shared piece | Source |
|---|---|---|---|---|---|---|
| G120 | No highlights, skip to the next event, or instant result. | No owner | Critical | #602 (part) | S-05 | UXP-04 |
| G121 | No replay in the game client: no goal replays, rewind or saved matches. | No owner | Major | — | S-05 | UXP-05 |
| G122 | No commentary, event feed or match timeline. | Not built | Major | — | S-05 | UXP-06, SET-31 |
| G123 | Time passes one click per day: 267 clicks in the measured season. | Defect | Major | — | S-16 | UXP-09 |
| G124 | No rule for what should stop the calendar, such as an injury, a bid or a deadline. | No owner | Major | D-19 (part) | S-16 | UXP-10 |
| G125 | No links between pages, search, shortlist, or sorting and comparing players. | No owner | Major | D-18, D-19 (part) | S-18 | UXP-14, UXP-16, MKT-26 |
| G126 | No settings screen. Text size works but only a developer can change it. No key remapping, and most accessibility options have no owner. | Not built | Major | #603 (part) | S-18 | UXP-15, UXP-17, UXP-18, PM2-14 |
| G127 | All careers share one autosave. Starting a new career overwrites it, and no warning was found. Transfers and daily steps are not autosaved. | Defect | Major | — | — | UXP-25, UXP-26 |
| G128 | Career screens are single long scrolling pages, unlike the mockups. The calendar shows little, the next match is easy to miss, and no menu exits the game. | Not built | Major | #603 (part) | S-18 | PM2-3, PM2-1, PM2-2, PM2-5, PM2-7, PM2-9, PM2-12, PM2-13 |
| G129 | No sound. | Not built | Moderate | — | — | UXP-08 |
| G130 | No tutorial, glossary or explanation of why something happened. | No owner | Moderate | — | S-19 | UXP-20, UXP-21, TAC-28 |
| G131 | Saves can break between builds. The owner has accepted this until the release checkpoint. | Postponed | Minor | — | — | UXP-27 |
| G132 | English only, with no packaged release, cloud saves or achievements. Deferred to the release checkpoint. | Postponed | Minor | — | — | UXP-19, UXP-31 |
| G133 | While a round is played the game shows one fixed line of text. The owner could not tell a wait of about two minutes from a crash. | Not built | Major | D-18 (part) | — | PM2-4 |

## 8. Corrections and settled disagreements

**Corrections to earlier statements in this analysis**

- **"The engine publishes no shot or pass events" was wrong.** It publishes passes, shots, headers and saves. The statistics system (#37) does not count them, and its spec text still says they do not exist. PR #602 found the same. Tackles, completed passes and shot outcomes really are missing.
- **"An AI club refuses a sale only if it could not field eleven" was wrong.** It must keep enough for a matchday squad: eleven starters and seven substitutes.
- **"No nationality" needs a qualifier.** None exists in code, but #36 has an approved way to derive it.

**Corrected in version 1.1, after a Codex review and a later version of PR #603**

- Version 1.0 said gaps outside the recent work had "no decision, design or open PR". Many have an approved spec or a recorded decision.
- It said PR #603 left growth out. PR #603 now includes it (step W3).
- It said potential means nothing. Potential already caps growth, but does not affect its speed.
- It said existing shot events make the full-engine phase smaller. Most of the shared record is still missing.
- It presented the keeper figures as a comparison of long shots, and said the rush explains much of the high scoring. The figures group shots by whether a keeper was rushing, and the experiment was too broad to show that.
- It said a scouting report takes 56 days. That is the time to exact values.
- It gave 7 fouls in 6 matches. The figure is 7 a match, 42 in total.
- It said 1% of crosses and lofted passes are completed. That holds only for the final-third sample.
- It left out the owner's finding that a slow round looks like a crash (G133).

**Where the area reports disagreed**

| Point | Settled as | How |
|---|---|---|
| Transfers and Finance screens: live or not? | Not reachable in the Unity game | `src/match-client-unity/ClientShellBehaviour.cs` says these screens "have no root on this shell yet" |
| Does Crossing affect matches? | No | No code reads it for a match decision |
| Is the 315-day season a new finding? | No. ERR-028-018 already records it as an open owner decision | `docs/tracking/spec-error-log.md` |
| How serious is morale not reaching matches? | Major: decisive for morale, but not a separate critical gap | Judgement |

**Faults that no project log appears to record.** Each was confirmed by reading the code or spec, not by running a match. Searches of the open issues and the error log found no entry.

- In-match tiredness contradicts #2 (G008).
- Offside can be given straight from throw-ins, corners and goal kicks (G045).
- Headed and own goals credit the last player in possession (G043). A code comment accepts the approximation, but not this effect.
- Starting a new career overwrites the only autosave, and no warning was found (G127).
- Career matches ignore the approved rule that the manager's tactics apply (G020).
- Press triggers, the transition override and man-marking are required by approved #21 rules and never read by a match (G026).
- The inbox, media and academy faults in section 6.

## 9. What depends on what

These are dependencies between gaps, not a proposed order.

- **Transfers and AI clubs:** AI clubs cannot trade until every club has contracts and two-sided money. Prices mean little until the rating and growth curve do.
- **Academy, staff, facilities and training:** all four mostly act through player growth. Until growth is visible, a player would notice little from any of them.
- **Corners and crosses:** corner routines cannot pay off until players can win and control a high ball.
- **More formations:** they multiply a scoring distortion whose cause is unknown.
- **Sackings:** they need targets that differ by club first, then a job market, then AI managers.
- **A second division:** it needs the club universe, and a fix for replacement players, or the two divisions drift to the same strength.
- **Playing or delegating a career match:** both need P6's match record, stakes and manager-style work first, because the engine must supply every figure a career rule reads (score and goal times, cards, minutes, distance, sprints, who played in goal). Neither needs P6's scoring comparison. D-11's wait for staff is a separate condition.
- **Highlights:** they cannot run faster than the engine. PR #602 records that speeds above 10 times are unmeasured.
- **Playable-season test:** the planned participant test asks people to find settings and accessibility. No settings screen exists (G126).
- **Scheduling:** the roadmap's depth phase lists #42 (academy), #35 (media) and #46 (inbox). Parts of them rely on #28's growth phase, which now sits in an unscheduled step (W3), and on #33 (morale), which the list leaves out.

## 10. FM features proposed as not worth matching

These are suggestions for the owner to confirm, not decisions.

| Not proposed for matching | Why | Source |
|---|---|---|
| 3D match view, consoles, controller, mobile | 2D is the planned first target. | UXP-07, UXP-32 |
| Online careers | Planned for a much later stage. | UXP-33 |
| In-game editor, modding and scripting | No spec or plan beyond a vision mention. Sharing data files is the cheap part. | UXP-29, UXP-30 |
| Difficulty setting | FM has none either; the choice of club does that job. | UXP-22 |
| Real clubs, players and licences | The project has no rights to real names. The owner decided on December 30, 2026 that clubs mirror real ones under changed names ([club profile design](club-profile-design.md#4-part-a-club-identity)). | WLD-33 |
| Work permits, home-grown and squad registration rules | Little effect in a one-country game. | MKT-24, MKT-25, WLD-26 |
| Rescheduled fixtures | One match a week never clashes. | WLD-08 |
| VAR | High cost, low value. | SET-27 |
| Rumours, social media, agents' leaks | Vision documents only. FM26 removed its own social media screen. | PPL-25 |

## 11. Questions these gaps raise for the owner

Not needed to understand the gaps, but closing plans will depend on the answers. D-18 and D-19 already answer two that the area reports asked: how long to keep history, and whether rival managers are people.

1. How fast should players improve? No target exists, PR #603 leaves it open, and training, academy, staff and facilities all depend on it.
2. Who owns AI clubs' squad planning, buying and selling?
3. Should one new spec own set pieces and match rules for the full engine? PR #603 proposes one for the fast simulation only.
4. Can playing career matches be separated from staff, which would reopen D-11? P6's record, stakes and manager-style work would still have to come first.
5. Should the manager pick the team, which would reopen the automatic-selection decision?
6. Should sale income be spendable?
7. When should a career grow from one league towards the 20 to 30 the saves are sized for?
8. Should morale affect results, and how strongly?

## 12. Confidence and limits

- **No match, test or build was run.** Findings come from reading code and specs. Engine figures are the project's own recorded measurements, mostly from 6 to 48 seeded matches on non-certifying Linux.
- **What was re-checked.** The code claims behind about half of the critical gaps, and most faults in section 8, were checked a second time in the source. Many moderate and minor rows rest on one report.
- **"No owner" and "never read" rest on text searches.** A differently worded rule could have been missed.
- **PRs #599 to #603 were open when this was written.** All were merged by December 28, 2026. Their designs were read, not tested, and some changed before merging. The [game design map](game-design-map.md) is the later view.
- **FM claims are weaker than the code claims.** FM's own site could not be opened, so sourced claims come from search summaries, and others are general knowledge. Each area report marks which is which and lists its links. Some FM27 details come from pre-release articles.
- **The keeper figures in G001 and G002 predate later engine changes.** A fix aimed only at keepers rushing at shots has not been measured.
- **The two cross and lofted-pass figures in G005 are separate measurements.** The whole-match counts are from the [six-match foul census](evidence/collision-grounded-review-20261216/foul-per-seed.tsv): 49 of 1,092 crosses and 59 of 2,145 lofted passes. The 1% is from the [final-third sample](evidence/collision-grounded-review-20261216/final-third-extract.txt). They use mostly different matches. Both count a pass as completed when its intended receiver is the first to control it.
- **The transfer report's takeover result is not in this document's findings.** It came from a rough model outside the game.

## 13. Version history

| Version | Date | Notes |
|---|---|---|
| 1.0 | 2026-12-25 | Initial consolidated analysis from eight area reports: 243 items plus owner play notes merged into 132 gaps, 21 shared pieces and 9 proposed exclusions. |
| 1.1 | 2026-12-25 | Corrected after a Codex review and re-checked against PR #603 at `96349d5e` (section 8). Adds G133, for 133 gaps, traces all 14 owner play findings, and renames "Under way" to "Recent work". |
| 1.2 | 2026-12-25 | After a second Codex review: states which part of P6 must come before interactive and delegated career matches (sections 3, 5, 9 and 11), and links the source of the whole-match cross and lofted-pass counts. |
