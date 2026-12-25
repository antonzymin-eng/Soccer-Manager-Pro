# DEV - Player model, training, development, youth, staff, medical, facilities

Citations: `S/` = `docs/specs/`, `T/` = `docs/tracking/`, `P/` = `docs/planning/`, `src/` as is. FM claims: [S1]-[S5] listed in section 8; [GK] = general knowledge, not sourced.

## 1. Verdict

The specifications cover most of this area, but almost none of it changes anything a player can see. The root cause is one item: attribute growth is **+1 point on one attribute per year**, so a whole youth career raises ability by about 421 on a 10,000 scale (`src/player-progression/PlayerProgressionConstants.cs:303-309`). Until #28 T3 (the deep growth curve) lands, potential, training focus, coaching, training ground, academy quality and mentoring all feed a value that barely moves, so building any of those first is wasted effort. Training runs live, but nobody can set it, and it cannot change an attribute. Staff (#34) and facilities (#53) target three of the same dials, and the step that joins them has no owner, operator or cap. Most missing player fields do **not** need a schema change: player ids are now stable, so nationality, height, foot and secondary positions can be derived from the world seed.

## 2. Gap table

| ID | Gap | FM does | Our approved design | Built / live today | Class | Severity | Size | Recommend |
|---|---|---|---|---|---|---|---|---|
| DEV-01 | Growth too small to notice; potential only caps it | Age and ability set the size of attribute change, training sets direction [S1]; potential caps growth [GK] | Deep curve deferred to #28 T3 (`S/player-progression-lifecycle/section-7.md:42-50`) | `GrowthProjection.cs:136-143` ignores position, training and PA when setting the pace (PA caps the result, `AbilityModel.cs:539`); `ProgressionEngine.cs:445` passes `curveEnabled:false` | INERT | Critical | M | PM-3 |
| DEV-02 | Player cannot set training | Plans, sessions, individual focus [S1] [S4] | Six focuses and a set-focus command (`S/training-system/section-2.md:119-127`) | `PlayerCareerStates.cs:1473` `TrySetFocus` has no production caller; `src/ui-framework/IntentKind.cs` has no training intent. Everyone stays Balanced | INERT | Major | S | PM-3, with DEV-01 |
| DEV-03 | Training focus never changes attributes | Individual focus decides which attributes gain [S1] | #29 T3 (`S/training-system/section-7.md:23-24`) | `PlayerCareerStates.cs:874` `deepTrainingEnabled:false`; the enabled path also returns Neutral, because `TrainingInput` has no fields | INERT | Major | M | PM-3, same landing as DEV-01 |
| DEV-04 | Match minutes do not affect growth | Game time is a main growth driver [S1] | No FR found (grep of #28 and #29 for minutes, appearances, playing time). Appearance history exists (#30) | None | NO-OWNER | Major | S | PM-3, as one input to DEV-01 |
| DEV-05 | No team schedule, units, intensity or opposition preparation | Schedules, units, session types; FM27 "Tactical Effectiveness" links preparation to performance [S1] [S4] | Vision only: morphocycle and units (`P/master-vol-3-club-operations.md:745-785`); one weekly team choice for V1 (`P/master-development-plan.md:811-826`) | None | NO-OWNER | Moderate | L | Depth: one weekly team choice only. Full calendar: Accept |
| DEV-06 | Playing a match adds no carried fatigue; no reason to rotate except injury risk | Condition, fatigue and match load tracked separately [S5] | Forbidden: match load must not write training fatigue (FR-TR-012, `S/training-system/section-2.md:64-66`) | Entry fatigue reaches engine matches only (`SeasonLoop.cs:2119`; `MatchEngine.cs:2191`); quick-sim ignores it (`SeasonLoop.cs:1896-1899`). At Balanced, net daily fatigue is 0 | NO-OWNER | Major | M | PM-3 |
| DEV-07 | No match sharpness or form | Sharpness comes from minutes; low sharpness raises injury risk [S5] | "A future owner's concern" (`S/training-system/section-1.md:32-34`, `section-7.md:28-29`) | None | NO-OWNER | Moderate | M | Depth, same state as DEV-06 |
| DEV-08 | Only four positions; no secondary positions or familiarity | Position and role familiarity; retraining [GK] | "Not invented here" (`S/squad-player-data/section-1.md:91-94`, `section-7.md:48-51`) | `LineupSelector` picks by coarse group; left and right back identical | NO-OWNER | Major | L | Depth, early; retraining Later |
| DEV-09 | One position-blind "overall": plain mean of 31 attributes, including keeper skills for outfielders and unused ones | Position-weighted ability [GK] | #28 has a position-weighted CA; #27 has none | `LineupSelector.cs:200` drives auto-selection, availability cover and quick-sim strength; the transfer price also uses the plain mean (`src/transfers/PlayerValuation.cs:101-102`) | DEFECT | Major | S-M | Close-now (quick-sim refit needed) |
| DEV-10 | Attributes that do nothing in a match: Marking, Concentration, Teamwork, Crossing, and WeakFootRating | All shown attributes matter [GK] | #27 marks some reserved; weak foot specified in #5/#6 | Only `Tackling` of that group is read (`MatchEngine.cs:4490`). `IsWeakFoot` is hard-coded false (`src/decision-tree/OptionGenerator.cs:226`) and no other production code sets it true | INERT | Moderate | M | Depth; until then keep out of DEV-09 rating and do not display |
| DEV-11 | No preferred foot, so weak foot can never be decided | Left/right foot ratings [GK] | #5 says the Decision Tree sets the flag (`S/pass-mechanics/section-2.md:279`); no spec supplies the foot | None | NO-OWNER | Moderate | M | Depth |
| DEV-12 | No height or build | Height shown and used in the air [GK] | "Future consideration" (`S/agent-movement/section-3-5-part-1.md:601`; `S/collision-system/section-7.md:176-177`); jump reach derived from Strength, Balance, Heading (FR-HE-004) | None | NO-OWNER | Moderate | M | Depth, with DEV-08 and DEV-11 |
| DEV-13 | No player traits (preferred moves) | Traits learned and shown [GK] | Vision only (`P/master-vol-4-tech-implementation.md:394-400`); no spec found | None | NO-OWNER | Moderate | L | Later |
| DEV-14 | Players see no attributes, age, condition, potential or profile screen | Full profile [GK] | #38 hosts; #32 owns fog | `src/client-app/CareerSquadViewModel.cs:16-70` exposes name, position, starting slot, injury, ban only | UNBUILT | Critical | M | PM-3; precondition for noticing any of the above |
| DEV-15 | Injuries have no type, treatment, rehab choice or recurrence | Medical Centre, risk by match load, training load, sharpness, history [S5]; FM27 added a concussion protocol [S4] | Three fixed tiers; deep tier later (`S/injuries-medical/section-7.md`) | Live, 7/21/60 days (`InjuriesMedicalConstants.cs:152-155`); `InjuryCount` read by nothing | DEFERRED | Moderate | M | Depth: named types as text plus recurrence. Treatments: Accept |
| DEV-16 | Signed-off long injuries and aftermath work is unscheduled | Long injuries reduce ability [GK] | R-1 to R-8 (`T/open-issues.md:300-317`) | Severe tier and aftermath absent; ages 16-20 are the safest | UNBUILT | Moderate | M | Schedule with DEV-01 (R-6, R-7, R-8 edit the same code) |
| DEV-17 | No injuries during matches | Players get hurt in matches [GK] | #41 draws on the world tick only (`S/injuries-medical/section-1.md:61-80`) | None | EXCLUDED | Major | L | Depth, once interactive career matches exist |
| DEV-18 | No youth intake or academy | Yearly intake; facilities, junior coaching, recruitment, Head of Youth Development [S2] | #42 approved, managed club only (FR-YA-021) | Slot 7 null seam, no assembly | UNBUILT | Major | L | Depth, **after DEV-01** |
| DEV-19 | #42 prospects have no growth path and cannot be released | Youth squad trains and plays [GK] | "Grows through GrowthProjection" (`S/youth-academy-intake/section-1.md:40-41`) but no FR drives it; "released" appears only at `section-7.md:82` | #28, #29, #41 advance club rosters only | DEFECT (spec) | Major | S-M | Fix spec before #42 code |
| DEV-20 | No reserve or youth squad and no development loans | Reserve and youth teams, loans [GK]; loan manager role [S3] | No reserve container found in any spec (searched reserve squad, U21, U23, B team). Loans deferred (FR-TX-015, `S/transfers-contracts-negotiation/section-7.md:61-69`) | 25-player hard cap; 23 generated | NO-OWNER | Major | L | Depth |
| DEV-21 | No squad outflow: no release or free agents, retirees replaced 1:1, academy adds more | Releases, free agents [GK] | #42 refuses promotion at 25 (FR-YA-025) | Sale and retirement are the only exits found; an expired contract leaves the player at the club (`S/transfers-contracts-negotiation/section-3.md:300`) | NO-OWNER | Major | M | PM-3 (contract expiry needs it too) |
| DEV-22 | New players as good as seniors at 16, regardless of club | Newgen quality follows nation, club facilities, recruitment [S2] | ERR-028-026 open (`T/open-issues.md:289`) | `RegenGenerator.cs:119-126` uses the senior distribution, no youth discount. Club differences ~56% left at season 10 (measured 2026-11-04) | DEFECT | Critical | M | PM-3 (existing D-13); must land with DEV-01 |
| DEV-23 | No staff | Many roles, hiring, contracts [S3] | Three slots, neutral scaffold (FR-ST-003, FR-ST-011); everything visible is T3 (`S/staff-backroom/section-7.md:23-30`) | No assembly | UNBUILT | Major | XL | Depth |
| DEV-24 | No assistant manager and no delegation | Staff Responsibilities screen [S3] | No role and no FR found (searched delegat*, assistant across #26, #29-#35, #38, #46, #54) | None; D-11 already waits on it | NO-OWNER | Major | L | Depth, with staff |
| DEV-25 | No facilities | Upgrades through the board [GK] | #53 approved: 4 types, 5 levels, every club starts at level 1; no price owner (`S/club-infrastructure-facilities/section-4.md:86-89`) | Slot 0 null seam | UNBUILT | Moderate | M | Depth, after DEV-01 and academy |
| DEV-26 | Personality does not affect development | Personality affects development consistency; mentoring shifts personality [S1] | #33 traits neutral at minimal (`S/personalities-morale-dynamics/section-1.md:67-74`); #28 and #29 mention none | No assembly | NO-OWNER | Moderate | S (once #33 exists) | Depth |
| DEV-27 | Only 1,024 possible player names | Nation-based names [GK] | 32 x 32 catalogue (FR-SQ-017) | Live, for about 460 players plus regens | DEFERRED | Minor | S | PM-3 content change, with nationality |

Not worth matching: gait and kinetic profiles, bio-banding and schooling (vision volumes 1 and 3), a full session calendar, treatment menus, squad-registration quotas and work permits, and more than about six staff roles. Few players would notice them against their cost.

## 3. Enablers

| Enabler | Needed by | Exists? | Who should own it | Duplicate-effort risk |
|---|---|---|---|---|
| **Visible growth curve** (PA gap, age, position, minutes, training, coach, facility, injury aftermath) | DEV-01, 03, 04, 16, 18, 22, 25, 26; #29, #33, #34, #41, #42, #53 | No (`GrowthProjection.cs:136-143`) | #28 | **High.** Six specs each plan an input to it. Define the full input list once |
| **Position-aware rating** | DEV-08, 09; #31 price, #32 reports, quick-sim, AI selection, future club AI | Two versions: mean (`LineupSelector.cs:200`) and CA (#28 `AbilityModel`) | #27, one function | **High.** Every AI-club decision will need it |
| **Granular positions with familiarity** | DEV-08; #12, #21, #26, #31, #32, #36, club AI | Match roles exist; player record does not | #27 | High. A mapping could be invented in each consumer |
| **Derived player identity** (nationality, height, foot) | DEV-08, 11, 12, 27; #10, #11, #28, #36, #47, #48 | Pattern approved in #36 KD-1 (`S/national-teams-international/section-1.md:106-120`) | #27 owns the function; #36 consumes | Medium. #36 would otherwise build a private copy |
| **Minutes and match-load record** | DEV-04, 06, 07, 15; #29, #41 R-2/R-3, #33 playing-time morale, #37 | Partial: #30 appearance state, 7-day window | #30 | **High.** Sharpness, workload, morale and growth would each count minutes |
| **Club modifier assembler** (staff + facility, per club, one operator, one cap) | DEV-23, 25; #29, #31, #32, #41, #42 | No. One identity modifier goes to all clubs (`SeasonLoop.cs:1820-1837`) | #30 root | **High**; see section 4 |
| **Reserve squad container** | DEV-19, 20, 21; #42, #31 loans, #44 depleted-squad cover (`T/open-issues.md:575`) | No | #27 container, #30 lifecycle | **High.** #42 plans a private academy roster and #31 will need loan status |
| **Free-agent pool and release** | DEV-20, 21; #28, #31, #42, club AI | No | #31 | High. Contract expiry, academy release and retirement replacement all need it |
| **Delegation policy** ("who decides": manager, staff member, automatic) | DEV-02, 24; #26, #29, #32, #46, D-11 | No | #34, with decision logic shared with club AI | **High.** "Assistant picks the training" and "AI club picks its training" are the same decision |
| **Player profile view** | DEV-14 and all visible depth | No | #38, reading #32's view so fog is not retrofitted | Medium |

### Staff and facility modifiers: every consumer

| Dial | Staff term (#34) | Facility term (#53) | Applied twice? |
|---|---|---|---|
| Injury risk (#41) | Physio lowers | Fixed at neutral | No |
| Recovery speed (#41) | Physio raises (`S/staff-backroom/section-3.md:27-30`) | Medical centre raises, +40 per mille a level | **Yes.** `Combine` undefined (`S/club-infrastructure-facilities/section-4.md:124-143`) |
| Condition, fatigue (#29) | Head coach | None | No |
| Attribute growth (#29 to #28) | Head coach | Training ground | **Yes**, folded in #29; both have no field to write to |
| Academy ceiling (#42) | #53 calls `ProjectAcademyTerm`; **#34 never defines it** and has no youth coach | Youth facilities, +15 per mille a level | **Would be.** Each clamps alone to 300 per mille; a combined value over the bound makes #42 fail loud |
| Transfer influence (#31), scout speed (#32) | Chief scout, both | None | No |
| Mentoring (#33) | Head coach | None | No |
| Matchday income (#40) | None | Stadium capacity | No |

The vision also gives the training ground a recovery bonus (`P/master-vol-3-club-operations.md:515-525`). #53 correctly leaves that to the medical centre; do not restore it.

### New player fields and all consumers

| Field | Consumers | Forced schema/save change? |
|---|---|---|
| Nationality (later second nation) | #36 eligibility; #47 authoring; names (#27); #33 cliques (vision); #31 permits and home-grown (vision) | No: derived. Pins only for authored players |
| Height | #2 mass and hitbox; #3; #10 jump reach; #11 keeper reach; #41 maturity (R-1); #48 | No if derived from seed and position; match results change |
| Preferred foot | #5, #6, #8 (sets the flag), #12 side choice, UI | No if derived |
| Secondary positions, familiarity | #12, #21, #26, #28 weights, #31, #32, #36, selection, retraining | Starting set derivable; **retraining progress must be saved** |
| Birthday | #28 already has `BirthWorldDay` | No; exists in #28 state |
| Injury proneness | #41 KD-4 | Derivable, but robustness is already priced twice (ERR-041-003); avoid a third |
| Injury history (last return, last severity, type) | #41 R-4, R-5; #28 R-6, R-11; #31; UI | **Yes**, medical save |
| Aftermath day | #28 R-6 | **Yes**, progression save |
| Match load, sharpness | #29, #41, #28, match entry, selection | **Yes** |
| Personality (5 traits) | #33 (owner); #34, #31, #35, #45, #46 as readers; #28 if DEV-26 accepted | **Yes**, #33's own block |
| Squad status (senior, reserve, academy, loaned; parent club) | #42, #31, #44, #30, #28, #29, #41 | **Yes** |
| Home-club history | Home-grown rules (vision only) | Yes; do not add until needed |
| Traits (preferred moves) | #8, #21 | Yes; Later |
| Career totals (caps, goals) | #36, #37, player history screens | Yes; owned outside this area |

## 4. Ownership conflicts

1. **`Combine` has no owner.** #53 places it in the root without defining multiply or add, order or cap. #34's section 3 does not define `ProjectAcademyTerm` and names its medical function differently (`S/staff-backroom/section-7.md:94-97` records it).
2. **Training facility input disagrees three ways.** #29 pseudocode takes `FacilityModifier` (`S/training-system/section-3.md:64-66`), a type nobody defines; #53 returns `int` (`section-3.md:128-130`); the code has no parameter.
3. **Academy quality source.** #42 names #34/#40 in places (`section-2.md:29`, `section-4.md:23`, `section-7.md:17`) and #53 in others (`section-1.md:63,144`). #53 is right; #40 only pays.
4. **Two sources of young players.** #28 replaces every retiree 1:1; #42 adds an intake for the managed club. Neither says the other shrinks, so the managed club gets both into a 25-man cap.
5. **Player ids are stable since ERR-031-005** (`S/transfers-contracts-negotiation/section-2.md:43-45`), but #36 KD-1 still builds a transfer hook and pin table because ids change (`section-1.md:127-149`), and #46 FR-NW-028 and #44's migration describe the old rule. Building #36 as written is wasted work.
6. **#42's intake calls the regen generator without the position argument** now required (`S/youth-academy-intake/section-3.md:94`), and FR-YA-002 forbids its own draw. Its separate id allocator also conflicts with the single allocator (`section-7.md:101-109`).
7. **Chief scout feeds two dials** (transfer influence and scouting speed). Deliberate at Stage 3, but one hire then dominates recruitment.

## 5. Newly found gaps or corrections

- **New:** academy quality shifts PA only, at most +60 per mille from facilities. With current growth, no player reaches PA, so #42 and youth facilities would ship with no visible effect (DEV-01, 18).
- **New:** weak foot is dead end to end, although generated, saved and specified (DEV-10).
- **New:** the focus command has no caller, so "training is live" is true only of the arithmetic (DEV-02).
- **New:** academy prospects have no specified daily growth (DEV-19).
- **Correction:** #27 still calls Tackling unconsumed (`section-2.md:90`, `section-3.md:24`); it decides duels.
- **Correction:** the brief says there are no nationalities; true in `src/`, but #36 has an approved derivation that needs no #27 change.
- **Correction:** the brief says new fields force a schema change; since ids became stable, only fields that change over time do.
- **Scheduling hole:** the depth list (`T/path-to-playable-roadmap.md:775-785`) names #42 and #34 but not #28 T3, #29 T3, #33, #53, or the injury remainder. #33, #42, #34 are deferred past PM-3 (`:973-974`). #42 is therefore ordered ahead of what makes it visible.

## 6. Dependencies, order, and rules that must change

**Order**
1. Position-aware rating (DEV-09), before any further quick-sim refit, club AI or price work.
2. Attributes and profile visible (DEV-14).
3. One "development" landing: growth curve, training focus, minutes, youth discount and club-linked regens, injury aftermath and ageing (DEV-01, 02, 03, 04, 16, 22). They share code, saves and one balance measurement. Splitting means re-tuning league drift several times.
4. Match load and sharpness (DEV-06, 07); release and free agents (DEV-21).
5. Granular positions, foot, height as derived identity (DEV-08, 11, 12).
6. Reserve container, then academy (DEV-19, 20, 18).
7. Club modifier assembler, then staff with delegation, then facilities (DEV-23 to 25), then personality input (DEV-26).

**Rules to amend**
- #28 T3 text; FR-PG-010 and FR-PG-019 (1:1 replacement) and a new club-linked quality rule.
- #29 FR-TR-005/005a (`TrainingInput` fields, facility type) and FR-TR-012 (or a new load state that leaves it intact).
- #27 FR-SQ-007 (positions) and FR-SQ-008 only if a field is stored.
- #42 FR-YA-002, 021, 023, 025, 027, plus new growth and release rules.
- #34 FR-ST-003 (roles: at least assistant and youth lead) and its projection list; #53 section 4.5 (`Combine`).
- #36 KD-1 pin rules; #46 FR-NW-028.

**Save changes:** bundle injury history, aftermath, match load and squad status into one release window while old saves may still be broken (D-10).

## 7. Owner decisions needed

1. **How fast should players grow?** For example, how many points a top 17-year-old should gain by 22. No target exists; it drives DEV-01 and every dependent system.
2. **Move #28 T3 and #29 T3 into PM-3?** Recommended: a multi-season game without visible development is the weakest part of this area.
3. **Reserve squad: one simple list, or playable reserve and youth teams?** Recommended: one list per club, no fixtures.
4. **Training depth:** one weekly team choice plus individual focus (recommended), or FM-style schedules.
5. **Staff scope:** accept adding an assistant and a youth lead to the three approved roles (recommended), or keep three.
6. **Do rival clubs get staff, facilities and academies?** #34 and #42 say managed club only. If so, the manager gains an advantage rivals cannot match. Recommended: give rivals a fixed quality from club reputation, not full systems.

## 8. Not checked / uncertain

- No tests or simulations were run. Growth totals come from code comments and constants; the drift figure is recorded evidence.
- "No FR found" claims rest on text searches, not a full read of all specs.
- Whether derived height, foot or positions can be made to correlate well with attributes needs a prototype. Any change to match behaviour needs KD-W1 review.
- FM sources were read as search summaries; `footballmanager.com` was blocked for direct fetch. FM27 training and medical details come from pre-release or feature-page text.

FM sources
- [S1] Training, focus, game time, mentoring: https://www.footballmanager.com/the-dugout/top-tips-youth-development-fm26 ; https://www.footballgpt.co/fm/fm-training ; https://www.inkl.com/news/football-manager-26-how-to-develop-young-players
- [S2] Youth intake: https://www.footballmanager.com/the-dugout/developing-and-maximising-your-youth-intakes-fm26 ; https://www.passion4fm.com/youth-intake-guide-how-clubs-produce-newgens/
- [S3] Staff and delegation: https://www.footballmanager.com/the-dugout/delegating-success-football-manager-26 ; https://www.passion4fm.com/football-manager-staff-responsibilities-backroom-advices-explained/
- [S4] FM27: https://www.footballmanager.com/fm27/features/fm27-training-and-tactical-effectiveness ; https://www.footballmanager.com/node/1120
- [S5] Medical, sharpness: https://fminside.net/guides/basic-guides/25-medical-centre-in-football-manager ; https://www.footballmanager.com/the-dugout/mastering-end-season-run-fm26
