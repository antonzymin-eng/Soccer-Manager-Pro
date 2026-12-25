# MKT — Club AI, transfers, contracts, scouting, finance

Read-only audit of the repository root at `a0275ee`. Short paths: `T/` = `docs/specs/transfers-contracts-negotiation/`, `F/` = `docs/specs/club-finances-economy/`, `S/` = `docs/specs/scouting-player-knowledge/`. FM claims: [S] = sourced from search-result text (the FM site was unreachable, so pages were **not** opened); [GK] = general knowledge.

## 1. Verdict

There is a sound, atomic one-player transaction engine, but no market around it: 19 clubs never plan, buy, renew, refuse or replace. It is also **not live for a player today**: the Unity shell has no Transfers or Finances page. Two findings matter as much as Club AI. **Money has no consequences** (sale income cannot be spent, balance is read by nothing but the screen, debt cannot be reached), and **price tracks the wrong things** (age is priced heavily though it barely changes ability; stars, potential and contract length are not priced). A Club AI built on that price curve and one-club contract store would trade noise. Build the shared base first (all-club contracts, two-sided money, asking price), then a small deterministic Club AI. Registration rules, work permits, agents and FFP are not worth FM parity now.

## 2. Gap table

| ID | Gap | FM does | Our approved design | Built / live today | Class | Severity | Size | Recommend |
|---|---|---|---|---|---|---|---|---|
| MKT-01 | AI squad planning, buying and AI-to-AI trading | AI squad building and transfer decisions are a repeated investment (FM24, FM26, FM27) [S1] [S2] [S3] | "Autonomous AI-club bidding" deferred `T/section-7.md:66`; forbidden at minimal by FR-TX-024/025 `T/section-2.md:46-47` | Command needs the managed club on one side `src/transfers/TransferCommands.cs:188` | DEFERRED (bidding); NO-OWNER (planning) | Critical | L | PM-3, minimal slice |
| MKT-02 | No club ever bids for the user's players | AI and agent-led offers arrive through the window [S3] | "Stochastic rival bidding", #31 T3 `T/section-7.md:60` | No incoming-offer state | DEFERRED | Critical | M | PM-3 |
| MKT-03 | AI seller never says "not for sale": best and worst player use one price rule | Refusal, asking price, squad status [GK] | Only the matchday-squad floor, FR-TX-029 `T/section-2.md:51` | `src/season-save/SeasonTransferRoster.cs:121` | NO-OWNER | Major | S | PM-3, with MKT-01 |
| MKT-04 | Sold AI players are not replaced; a 23-man club can be stripped to 18 | AI recruits to fill needs [GK] | None | Floor = eleven + seven bench, `src/match-engine/LineupSelector.cs:105` | NO-OWNER | Major | S | PM-3, first Club AI job |
| MKT-05 | Only the managed club has contracts | Every player has one [GK] | FR-TX-023/028 `T/section-2.md:45,50`; save cap of one club `T/appendices.md:27` | `src/transfers/TransfersState.cs:160` | DEFERRED (implied) | Major | M | PM-3 enabler |
| MKT-06 | No renewal or release; expiry does nothing. All 23 opening contracts vanish at the third roll and contracted wages fall towards 0 | Renewal, expiry, Bosman moves [GK] | Deferred `T/section-7.md:68` | 3 seasons, removed at ≤1 `TransfersState.cs:238` | DEFERRED | Major (visible in a 4-season PM-3) | M | PM-3 |
| MKT-07 | No free agents: an uncontracted player stays at his club and remains sellable | Free-agent pool [GK] | Deferred `T/section-7.md:68`; #28 fills vacancies 1:1 `docs/specs/player-progression-lifecycle/section-2.md:104` | Every player sits in a club block | DEFERRED | Moderate | M | PM-3 if MKT-06 can end a contract |
| MKT-08 | Selling gives nothing to spend: income goes to balance, never to transfer budget | Board retains or returns a share of sales [GK] | FR-FN-004 `F/section-2.md:37`; FR-TX-006/007 `T/section-2.md:28-29` | `src/club-finances/FinanceLedger.cs:58`; `TransferCommands.cs:198` | EXCLUDED at minimal | Critical | S | PM-3 |
| MKT-09 | Balance has no effect, wages are never paid | Wages, debt, transfer debt matter [S1] | Wage bill must be 0, FR-FN-015 `F/section-2.md:84`; payment deferred `F/section-7.md:110` | Only `src/client-app/CareerScreenText.cs:475` reads it | DEFERRED | Major | M | PM-3 or first depth slice |
| MKT-10 | Fees posted to one club only | Two-sided [GK] | Open owner decision `T/section-7.md:74` | `docs/tracking/open-issues.md:293` | DEFERRED | Moderate now; **blocking** for MKT-01 | S | With MKT-01 |
| MKT-11 | Revenue built, off | Gate, TV, sponsors [GK] | `F/section-7.md:107` | `src/club-finances/ClubFinancesConstants.cs:51` false | INERT | Moderate | S | Only together with MKT-09 |
| MKT-12 | FFP | FM24 restrictions, fines [S1] | Soft penalty deferred `F/section-7.md:118` | None | DEFERRED | Minor | M | Later |
| MKT-13 | No stars: price is linear and generated players inside a club are near-identical (§5) | Steep value curve, few elite players [GK] | FR-TX-001 `T/section-2.md:23` | `src/transfers/PlayerValuation.cs:116`; `src/player-database/PlayerDatabaseConstants.cs:81` | DEFECT (design) | Major | S curve, M generation | Decide before Club AI tuning |
| MKT-14 | Price ignores contract length, potential, injury, importance to seller; 25% jump on the 23rd birthday | All feed value [GK] | Potential deferred `T/section-7.md:60`; no owner for the others | `PlayerValuation.cs:52-54` | DEFERRED / NO-OWNER | Major | S-M | PM-3: smooth age, add contract and importance |
| MKT-15 | Player has no say: wage 0 for any length is accepted | Player and agent negotiate terms [GK] | Fee only; wage limit open (ERR-031-016) `docs/tracking/open-issues.md:296` | `TransferCommands.cs:186-187` | NO-OWNER | Major | M | PM-3: simple yes/no with reason |
| MKT-16 | No club reputation, so no reason a star would refuse a weak club | Reputation drives interest [GK] | Disowned by #35 `docs/specs/media-press-interactions/section-1.md:236-245` | None | NO-OWNER | Major | S-M | PM-3 |
| MKT-17 | Agents, fees | Agent offers, intermediaries [S1] [S3] | `T/section-7.md:69` | None | DEFERRED | Minor | M | Later |
| MKT-18 | Loans | Core development route [GK] | `T/section-7.md:69` | None | DEFERRED | Moderate | L | Depth, after MKT-32 |
| MKT-19 | Clauses (sell-on, release, bonus) | Yes; new award clauses in FM26 [S2] | `T/section-7.md:69` | None | DEFERRED | Minor | M | Later |
| MKT-20 | No negotiation: a rejected bid can be repeated at once with no memory or counter figure | Multi-round talks [GK] | `T/section-7.md:72` | `src/transfers/NegotiationEngine.cs:25` | DEFERRED | Moderate | M | PM-3: counter figure and cooldown only |
| MKT-21 | Competing bids, deadline day | Deadline day reworked again in FM27 [S3] | Rival bids T3; deadline vision only `docs/planning/master-vol-3-club-operations.md:302` | None | DEFERRED / NO-OWNER | Moderate | M | Later |
| MKT-22 | Winter window | Yes [GK] | One window, FR-TX-019 `T/section-2.md:41`; excluded in V1 `docs/planning/master-development-plan.md:790` | `src/transfers/TransferWindow.cs` | EXCLUDED | Moderate | S | Depth, after Club AI |
| MKT-23 | Transfer news, history, rumours | Feed, history [S2] [S3] | #46 has a Transfers source tag `docs/specs/news-inbox-man-management/section-2.md:83`; rumours only a vision reference `docs/specs/living-world/section-1.md:46` | None; no deal log is saved | UNBUILT (news) / NO-OWNER (log, rumours) | Major once clubs trade | S log | PM-3 log; rumours Later |
| MKT-24 | Squad registration, home-grown | Varies by league [S4] | Vision `master-vol-3:465`; no spec hits | None | NO-OWNER | Minor | M | Accept |
| MKT-25 | Work permits | Yes [GK] | Vision `master-vol-3:487`; needs nationality | None | NO-OWNER | Minor | M | Accept |
| MKT-26 | Search, attribute filters, shortlist, compare | Hub, planner [S2] | Position/club filter and sort in a draft `docs/design/ux-s2-transfers-finances.md` §4; #32 forbids a stored shortlist `S/section-2.md:39` | Rows carry ability, not attributes `src/client-app/TransferMarketViewModel.cs:20` | NO-OWNER (shortlist) | Moderate | S | PM-3 |
| MKT-27 | Transfers and Finances pages do not exist in Unity | n/a | PM-3 scope (D-13) | `src/match-client-unity/ClientShellBehaviour.cs:221` | INERT | Critical | S-M | PM-3; do not ship before MKT-02/03/08 |
| MKT-28 | Everyone's true ability is visible | Unknown attributes masked or shown as ranges [S5] | #32 approved, fog off by default `S/section-2.md:20` | No assembly | UNBUILT | Moderate | M | Depth |
| MKT-29 | One scout, one player, no areas or assignments by need | Recruitment focuses with advice [S3] | `S/section-7.md:43-45` | None | DEFERRED | Moderate | M | Depth, redesign first (§5) |
| MKT-30 | Potential invisible and unpriced | Star estimates [GK] | `S/section-7.md:41` | Potential exists in #28; barely matters (§5) | DEFERRED | Moderate | S | Depth, after growth is fixed |
| MKT-31 | Data scouting | Data hub [GK] | Vision `master-vol-3:275` | Blocked by missing match events | NO-OWNER | Minor | M | Later |
| MKT-32 | 25-player ceiling for the whole club, no reserve or youth squad | Senior, reserve, youth squads [GK] | FR-SQ-009 `docs/specs/squad-player-data/section-2.md:35` | `PlayerDatabaseConstants.cs:36` | EXCLUDED (blocks others) | Major | L | Depth; one shared container design |
| MKT-33 | No delegation of transfers | Director of football [GK] | Vision veto `master-vol-3:619` | None | NO-OWNER | Minor | S after Club AI | Depth |
| MKT-34 | Every club starts with the same 500,000 and 100,000 budget, whatever its strength | Rich and poor clubs [GK] | FR-FN-003 seed `F/section-2.md:24` | `src/club-finances/ClubFinanceEntry.cs:69` | EXCLUDED at minimal | Major | S | PM-3, with MKT-16 |
| MKT-35 | Transfer requests, squad status, promised minutes | Yes [GK] | None in #31, #33 or #46 | None | NO-OWNER | Moderate | M | Depth, one promise record |

## 3. Enablers

| Enabler | Needed by | Exists? | Owner | Duplicate-effort risk |
|---|---|---|---|---|
| All-clubs contracts | MKT-01..07, 09, 14, 15, 18; #47 authored data; #34 | Managed only `TransfersState.cs:160` | **#31** | High: Club AI, wages, renewals and #47 would each widen the save. One bump |
| Any-club transfer commit | MKT-01, 02, 04, 07, 18 | No `TransferCommands.cs:188`; roster move itself is club-neutral | **#31** command, #30 adapter | High: Club AI must not write its own mover |
| Two-sided ledger and spendable budget | MKT-01, 08, 10, 33 | One-sided | **#40** rule, #31 posting | High: Club AI could invent a private budget |
| AI-club decision owner | MKT-01..04, 06; #42 AI academies, #34 AI staff, #54 vacancies, #26 squad-aware tactics | No | **New Club AI** | Very high (§4) |
| Squad-need read (depth by position, age, strength) | MKT-01, 03, 04, 26, 33; #42 promotion, squad-planner UI | Position count only `PlayerValuation.cs:70` | Club AI, pure function; UI reuses it | Medium |
| Club standing | MKT-15, 16, 34; #34, #35, #36, #42, #45, #54 | No | Small club-identity record, seeded beside strength; #47 may author it. Not #35 or #54 | Very high: #35 lists five consumers and no owner |
| Asking price and willingness | MKT-03, 13, 14, 20 | No | Club AI returns it; #31 evaluates against it | Medium |
| Transfer log / event | MKT-23; #46, #35, #22 background tier, #45, #37 history | No | **#31** emits and stores; #46 shows; #22 remembers | High: three specs plan to observe transfers |
| Player outside the 25 (free, reserve, youth, loan) | MKT-07, 18, 32; #42, #36 | No | #27 shape, #28 store; #42/#31 consume | Very high: four features need one container |
| Player promise / status | MKT-35; #33, #34, #46 | No | #33 state, #46 conversation | High |
| Pending multi-day offers | MKT-02, 20, 21; #34 hiring | Slot 5 empty `docs/specs/season-competition-loop/section-3.md:359` | #31 | Medium |
| Age-to-ability curve and star distribution | MKT-13, 14, 30; #28, #42, #47, regen strength | Flat | #27/#28 | High: do not fix it in price |
| Fog-aware player view | MKT-26, 28, 30 | No | #32 | Medium: replace screen reads once |
| Shared random-stream capacity (64) | Club AI, #42 AI academies, #54 | `src/deterministic-sim/DeterministicSimConstants.cs:383` | #16 | Use keyed draws, never one stream per club |

## 4. Ownership conflicts

1. **Six specs hold a fragment of "Club AI"; none owns the decision.** #31 claims autonomous bidding (`T/section-7.md:60,66`); #32 claims an "autonomous-AI tier" with #32-side offers (`S/section-7.md:47`), against its own "issues no offers" rule (`S/section-2.md:39`); #34 defers AI staff to "autonomous AI" (`docs/specs/staff-backroom/section-7.md:50`); #45 says an AI manager "is not #45's to invent" (`docs/specs/board-ownership-dynamics/section-7.md:33`); #42 limits academies to the managed club (`docs/specs/youth-academy-intake/section-2.md:51`); #54 forbids rival managers "at any tier" (`docs/specs/manager-career-reputation/section-2.md:55`).
2. **Circular deferral.** #22 will only summarise outcomes from "abstracted club-AI" and names master volume 3, which is vision, as the authority (`docs/specs/living-world/section-3.md:122-125`). #54 waits for #22's background tier. That tier waits for outcomes nobody produces.
3. **#54 is compatible only if Club AI is a club policy, not a person.** Call it recruitment policy; no names or tenure.
4. **FR-TX-002 versus an asking price.** Positional scarcity sits in #31, but real need and importance are planning. Keep scarcity as the fallback; do not count need twice.
5. **Text left behind by stable player ids.** #32 still tests own-squad by dividing the id (`S/section-2.md:22`; listed as pending in `S/section-7.md` §7.5). #36 and #47 still cite the deleted re-key hook (`docs/specs/national-teams-international/section-2.md:31`, `docs/specs/new-game-setup-db-editor/section-2.md:66`; their §7 notes say so).
6. **Roadmap contradiction.** Row D5 still says a new career cannot buy until its first settlement (`docs/tracking/path-to-playable-roadmap.md:936`); that was fixed November 4 (ERR-040-004, `docs/tracking/open-issues-resolved.md:139`).
7. **"Per period" has no length.** No period is defined in #31 §§1-4 or its appendices, yet it must be compared with #40's per-*season* wage budget. Define it before wages go live: 23 × 1,000 = 23,000 against 50,000 passes or fails purely by unit.

## 5. Corrections and exploits

**Corrections to the brief**
- *"No spec owns AI-club decisions"* is right for planning, but #31 T3 already claims autonomous and rival **bidding**. A new spec must take that text over, not sit beside it.
- *"Transfers live"*: reachable through the client-app command layer and tests, **not on screen** (MKT-27). The exploits below need that page.
- *"Refuses only if it could not field eleven"*: it must keep eleven **plus seven substitutes**, so 18 players; at most five leave a full 23-man club.
- *"AI buyer budget not checked"* is not a money exploit, because sale income cannot be spent. It is a free disposal service.
- *"Perfect 200k"* is theoretical. Within a club, a player's 31-attribute average varies by about 0.46 (nine-value uniform spread, SD 2.58, ÷√31), worth about 4,600. The strongest clubs average about 13.3 (133,000) and the league 10.3 (103,000). There are clubs worth buying from, not stars.
- *Growth is tiny.* A growing player gains one point on **one** of 31 attributes a year (`src/player-progression/AbilityModel.cs:522`): +0.032 average, about +320 value. "Wonderkids" therefore do not work, and the age multiplier prices something the simulation barely models.

**Exploits, from the shipped constants**

| Exploit | Arithmetic |
|---|---|
| Veteran discount | Average 13.3 defender, seller keeps seven others (×0.98): age 26 = 130,244; age 35 = 132,903 × 0.70 × 0.98 = **91,171**. Same strength on the day, and inside the 100,000 opening budget |
| Under-23 discount | Same player at 22 = 104,195, i.e. 20% off with no ability penalty; value jumps 25% at 23 |
| Three-window takeover | Budgets are 100,000, then 100,000 + 40% of prize: 900,000 (1st), 558,947 (10th), 180,000 (20th). My random model (30 runs, quick-sim rating, greedy buying, next budget set by squad-rating rank rather than played results, unwanted players given away, no injuries) put a tenth-ranked club's eleven best in the league by season 3 in 90% of runs, and the weakest club's by season 5 in 83%. Without buying: 0% through season 8. **Not game evidence**; confirm with a real career run |
| Exact-price probing | Bids are free and unlimited; the 5% counter band makes it a quick search. Estimate × known scarcity gives the exact figure without probing |
| Zero wage, endless contract | Wage 0 and any length ≥ 1 pass; no player consent |
| Dump anyone | A sale at any fee at or below value is accepted; injury is not considered. 19 AI clubs × 2 free places each at the start (23 of 25) |
| Six rounds of hindsight | The first window is days 0-44, fixtures every 7 days from day 7: six rounds played while buying |
| Debt immunity | Each season adds prize *P*, and next season's spending is at most 100,000 + 0.4*P*. Net ≥ 0.6*P* − 100,000 ≥ **+20,000** even for last place |

FM also ships transfer-AI exploits [S6], so "no exploits" is not the bar; "not trivially winnable by season 3" is.

**Other new gaps:** MKT-08, 16, 34 and the four-season contract cliff (MKT-06). Also, with #32's illustrative values (4 bands × 14 days), one average scout gives a first update after 14 days and exact values after **56 days for one player**, longer than the 45-day first window, so one scout, on one assignment at a time, can deliver about three first updates in that window. Partial reports are usable; the concern is how few there are. Finally, #42 will **add** players to a fixed league population (460 players, 500 places) with no release route; its "refuse when full" rule (`docs/specs/youth-academy-intake/section-2.md:60`) would soon trigger constantly.

## 6. Boundaries, order and rule changes

**Who owns what**

| Club AI (new) | #31 | #40 | #32 | #30 |
|---|---|---|---|---|
| Squad need; keep / sell / renew / release lists; target choice; who is not for sale; asking price; whether to answer a bid; share of budget to use. **Policy only: writes no roster, money or contract** | Base value; offers and pending offers; all contracts; player consent rule; window; atomic commit for any two clubs; deal log | Money, budgets, wage payment, sale-income share, FFP | What the **human** knows; scouting work; shortlist (its ban on storing one needs changing) | When Club AI runs, fixed club order, roster adapter, save composition |

AI clubs should read true ability plus a small keyed error, not maintain 19 scouting overlays. That leaves FR-SC-025 unchanged and closes #32's AI-tier deferral.

**Order**
1. Decide MKT-08, 10, 13 and the regen fix shape together. Prize-based budgets plus AI buying may themselves preserve a hierarchy, so do not tune regens for strength twice.
2. #31/#40 base: all-club contracts, any-club commit, two-sided posting, deal log. One save bump, no behaviour change.
3. Minimal Club AI, draw-free: replace lost players, protect key players, renew or release, buy one need per window within budget. Extend the existing `career-drift` instrument with squad size, positions, transfers per club and money conservation.
4. Inbound bids, player consent, club standing. Then the Unity pages.
5. Depth: wages paid with revenue on; winter window; #32 redesign; reserve container, then loans.

**Approved rules a Club AI spec forces to change**
- **#31 (must):** FR-TX-024 (no-action season identical; repeal or scope to a disabled switch); FR-TX-025 (manager is sole initiator); FR-TX-005 (one-sided posting); FR-TX-007 (spend per managed club to every club); FR-TX-009 (gate list and contract checks assume the managed side); FR-TX-023 and FR-TX-028 (managed-only contracts, seeding, expiry); FR-TX-027 (round trip widens); FR-TX-030 (diagnosis refuses other pairings). Also `TRANSFERS_SAVE_MAX_CLUBS` = 1 `[FIXED]`, format version 1, Appendix B, §7.1 T3 and §7.2.
- **#30 (must):** FR-SN-034 (slot 5 stops being empty, plus a Club AI step), FR-SN-021 only if Club AI saves state, and §3.5 roll order. FR-SN-026 needs an off-switch reading.
- **Only if the matching feature is included:** FR-TX-006/008 and FR-FN-004/006 (spendable sales); FR-FN-015/028 (wages); FR-TX-019 (winter); FR-PG-019 (free agents); FR-SQ-009 and FR-YA-025 (squad ceiling); FR-SC-026 (stored shortlist).
- **Need not change:** FR-TX-001, 002, 003, 010, 016, 018, 021, 022, 026, 029; FR-FN-013; FR-SC-025; FR-MC-020/021; FR-LW-024/027.

## 7. Owner decisions

1. Approve Club AI as a separate policy-only spec that takes over #31's autonomous-bidding deferral?
2. Should sale income be spendable, and what share? (Changes how the whole mode plays.)
3. Two-sided ledger: once AI clubs trade, option (a) is the only coherent choice. Confirm.
4. May the Transfers page ship before clubs can bid, refuse and replace? I recommend no.
5. Should contract expiry have real consequences in PM-3? If not, hide contract length.
6. Give the world stars and a real age curve, or keep it flat until #47's authored data? This decides whether price tuning is worthwhile.

## 8. Not checked / uncertain

- No tests or game runs. The takeover result uses a rough Python copy of the formulas with different random numbers and simplified ageing; managed matches run in the full engine, whose response to rating may differ.
- FM pages were blocked. [S] claims come from search summaries, FM27 ones largely from pre-release text. S1's debt claim did not name its page.
- "NO-OWNER" for registration, work permits, shortlist and data scouting rests on searches of `docs/specs` for home-grown, work permit/GBE, registration, shortlist, rumour, free agent, nationality, recruitment focus and data scout. "Agent" and "promise" have many unrelated hits and were checked less fully.
- #33, #36, #42, #45-#47 and #54 were searched, not read in full. FM's exact sale-share, AI-planning and loan rules are unsourced.

**Sources:** [S1] footballmanager.com/features/smarter-transfers-squad-building-and-finance; fmscout.com/a-fm24-new-transfer-and-finance-systems.html · [S2] footballmanager.com/node/980; fmscout.com/a-fm26-recruitment-revamp.html · [S3] footballmanager.com/node/1101 and /node/1120 · [S4] sortitoutsi.net/content/76077/fm26-home-grown-status-guides; operationsports.com/heres-how-football-manager-26-actually-calculates-home-grown-status · [S5] sortitoutsi.net/content/67538/fm24-guide-players-attributes-explained · [S6] pcgamer.com/football-manager-players-are-exploiting-a-bug-in-its-naive-ai-to-buy-the-best-players-in-history-for-less-than-1-of-their-value
