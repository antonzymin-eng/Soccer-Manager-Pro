# WLD — football world, competitions, manager career, board, national teams, database

Citation key: `S30 §3:87` = `docs/specs/<folder of spec 30>/section-3.md` line 87.
Folders: S22 living-world, S27 player-database, S28 player-progression-lifecycle, S30 season-competition-loop, S35 media-press-interactions, S36 national-teams-international, S40 club-finances-economy, S42 youth-academy-intake, S43 competition-structure, S45 board-ownership-dynamics, S47 new-game-setup-db-editor, S50 save-migration-versioning, S53 club-infrastructure-facilities, S54 manager-career-reputation.
`MDP` = docs/planning/master-development-plan.md. `roadmap` = docs/tracking/path-to-playable-roadmap.md. Code paths are under `src/`.
FM tags: [S1]–[S8] = sourced (URLs in section 8); [GK] = general knowledge, not sourced.

## 1. Verdict

A live career is one 20-club league, forever: no second division, cup, sacking, job move, rival manager, honours list or national team. Most of this has an approved design, but three things have **no owner**: who decides for AI clubs and AI managers, club reputation, and season history/records/awards. #22, #54, #45 and #53 each send the AI-decision question elsewhere, so waiting for "the Stage-5 global sim" would never resolve it. The 85,000-entity sim is not needed: two or three full divisions on the existing quick-sim plus one club-AI owner unlocks most waiting consumers. #43's second division is built but cannot reach a career, because `SeasonState` and every per-club system assume one fixed club set. Two cheap live faults were not in the brief: a season cycle is 315 days while players age on a 365-day year, and every club gets the same board target regardless of strength.

## 2. Gap table

| ID | Gap | FM does | Our approved design (path:line) | Built / live today (path:line) | Class | Severity | Size | Recommend |
|---|---|---|---|---|---|---|---|---|
| WLD-01 | Nobody decides for AI clubs and AI managers (sack, appoint, buy, build, set targets) | AI managers sacked, hired, under pressure [S6]; clubs recruit [S4] | Circular: S54 §1:108, §7:36 names #22 `BackgroundTierSim` as source; S22 §3:123-125 "does not decide it"; S45 §7:33-35; S53 §7:55-56 | Null seam, `living-world/WorldLoop.cs:113` | NO-OWNER | Critical | L | PM-3: assign the owner; Depth: build |
| WLD-02 | One division; no promotion or relegation in careers | 129 playable leagues in 58 nations [S1] | S43 §7 T2; (a') hook S30 FR-SN-031 | Swap and second round-robin exist in `competition/PromotionRelegation.cs`, `season-save/SeasonCompetitionRoundRobin.cs`, called only from tests; live default is an empty registry `season-save/SeasonLoop.cs:381`; hook is a comment `:1392` | INERT | Major | L | PM-3 if D-13 selects it |
| WLD-03 | Every membership-aware system assumes one fixed 20-club set | Clubs move between divisions [GK] | S43 §4 (membership via #30 command API) | Managed club must be in instance 0, `season-save/SeasonState.cs:144`; roll keeps club ids `:378`; cap 32 clubs `season-save/LeagueBootstrapConstants.cs:85` | UNBUILT (blocks WLD-02) | Major | L | With WLD-02 |
| WLD-04 | No domestic cup | Cups; interactive draws in FM27 [S4] | S43 §2:36, :43-44 (T3) | No bracket, draw or merged-calendar code | UNBUILT | Major | L | Depth, first after second division |
| WLD-05 | A level cup tie is settled by a coin flip that ignores team quality; no extra time or shootout | Extra time, penalties [GK] | S43 §2:43 (FR-CP-026); §7.2 defers a model | None; engine has no penalties or extra time (brief) | DEFERRED | Moderate once cups exist | S for a strength-weighted draw; L in engine | Change rule before T3 |
| WLD-06 | Cup entrants must be a power of two; no byes, pots, two legs or replays | Real formats [GK] | S43 §2:44; §7.2 | None | DEFERRED | Minor (byes: Moderate, since 20 clubs do not fit) | M | Byes with cup; rest Accept |
| WLD-07 | No continental competition or qualification | Included [GK] | S43 §7.2 | None | DEFERRED | Moderate | XL | Later |
| WLD-08 | No postponement or rescheduling | Yes [GK] | S43 §7.2 "Stage-5 calendar extension" | One round every 7 days; six free days a week | DEFERRED | Minor | M | Accept |
| WLD-09 | Season cycle is 315 days, but a player year is 365 days | Real calendar [GK] | No record found (searches in section 8) | 37×7 = 259 days + 56 break: `LeagueBootstrapConstants.cs:97,101`, `SeasonLoopConstants.cs:153`; `player-progression/PlayerProgressionConstants.cs:36` | DEFECT | Moderate | S | Close-now |
| WLD-10 | No dates, months or years, so no stable windows or tournament years | Dated calendar [GK] | None found | World-day numbers and weeks, `client-app/CareerCalendarWeek.cs` | NO-OWNER | Moderate | S–M | PM-3 with WLD-09 |
| WLD-11 | Quick-sim fixtures carry no scorers or appearances detail, so no league scoring table | Background matches yield stats [GK] | S30 `MatchResult` is clubs, goals, round, day only | Same; quick-sim cards exist (S30 §3.4 T3) and show the pattern | NO-OWNER | Major | M | PM-3 or early Depth |
| WLD-12 | Past tables, champions, records and hall of fame are discarded | Awards, worldwide hall of fame exist as milestones [S7]; club records [GK] | Only the manager's own finishes and trophies, S54 §2:105 | Table reset at roll, `SeasonState.cs:435`; no archive | NO-OWNER | Major | S archive; M awards | Archive Close-now; awards Depth |
| WLD-13 | Every club has the same objective: top half | Objectives and vision vary and are negotiable [S5] | S45 forbids writing it (S45 §2:40, §7.3); vision says budget-based (MDP:826-842) | `season-save/League.cs:315`; carried unchanged at roll | DEFECT / NO-OWNER | Major | S | PM-3 |
| WLD-14 | Failing the board has no consequence | Sacking, ultimatums [S5] | S45 T2 then S54 T2; S45 §2:39 "#54 decides" | Job security clamps to 0 and nothing reads it, `season-save/SeasonRollOutcome.cs:45-46` | UNBUILT | Major | L (both) | PM-3 or first Depth tranche |
| WLD-15 | Season-end board verdict is not shown | Board meeting/review [S5] | None found | Recorded in evidence `docs/tracking/evidence/host-pm2-239fdead-20261210/README.md:59` | UNBUILT | Moderate | S | PM-3 |
| WLD-16 | No job market, vacancies, offers or resigning | Job Centre and Job Security screens [S6] | S54 T3 (§7.1) | None | UNBUILT | Major | L | Depth, after 14 and 01 |
| WLD-17 | Rival managers cannot exist as entities | Named AI managers [S6] | Forbidden: S54 §2:55-56 | None | EXCLUDED | Moderate | M | Reopen with WLD-01 |
| WLD-18 | Manager has no name, nationality, style or attributes | Manager creation [GK] | Attributes excluded, S54 §7:63; name unowned | Constant manager id; setup picks a club only, `client-app/NewCareerSetup.cs` | NO-OWNER | Moderate | S (name, nation) | PM-3; attributes Accept |
| WLD-19 | No club vision, requests, ultimatums or negotiation | Yes [S5] | S45 §7.2-7.3 omits them | None | NO-OWNER | Moderate | M | Later |
| WLD-20 | No takeovers or ownership types | Yes [S5] | S45 T3 | None | DEFERRED | Minor | M | Later |
| WLD-21 | No club reputation | Central to FM transfers and jobs [GK] | Declined by S35 §1:234-252, S42 §7:44; S53 §7:42 points to #54/#31, which do not own it | Clubs hold id, name, strength offset | NO-OWNER | Major | M | PM-3 decide owner; Depth build |
| WLD-22 | No supporters | Supporter confidence [S5] | #22 reads "Supporter Trust" that no spec owns, S22 §1:48; attendance formula S40 §3:373-380 | Attendance code gated off, `club-finances/ClubFinancesConstants.cs:51` | NO-OWNER | Minor | M | Later; do not build a fan model first |
| WLD-23 | No nationality | Core data [GK] | Derived from id, S36; pins need no `PlayerRecord` field | None | UNBUILT | Moderate | S–M | Depth, before new name lists |
| WLD-24 | No international breaks (call-ups remove players) | Yes [GK] | S36 T2, authorable now (§7.2) | None | UNBUILT | Moderate | M | Depth |
| WLD-25 | No international matches, tournaments or national job | Added to FM26 in 2026 with 47 World Cup nations [S8]; FM26 first shipped without it [S3] | S36 T3 "gated on the global sim" | None | DEFERRED | Minor | XL | Later |
| WLD-26 | No homegrown, work-permit or squad-registration rules | Yes [GK] | No owner found | None | NO-OWNER | Minor in one country | M | Accept |
| WLD-27 | Per-division prize money missing: a second-tier winner would be paid as champion | Differs by level [GK] | S40 §3:182 expects a division-sized count | Position-only, `club-finances/FinanceStep.cs:207` | UNBUILT | Major once WLD-02 lands | S | With WLD-02 |
| WLD-28 | No per-division strength baseline; regens erase it anyway | Tiers differ [GK] | None; ERR-028-026 records the regen half | One ±3 ramp over the whole set, `LeagueBootstrapConstants.cs:93` | NO-OWNER | Major | M | With regen fix, before WLD-02 |
| WLD-29 | New game offers only a seed and a club | League selection, options [S1] | S47 T1 | `CareerSession.StartNew`, fixed 20 clubs | UNBUILT | Moderate | M | PM-3 minimal |
| WLD-30 | No database editor; file import has no production caller | Pre-game and in-game editors [S1] [S4] | S47 T2-T3 | `player-database/SquadFileLoader.cs`: only its tests call it | UNBUILT / INERT | Moderate | L | Import Depth; screen Later |
| WLD-31 | Few names: 32×32 = 1,024 pairs for 460 starting players | Real or regional names [GK] | S36 has no rule linking nation to name | `player-database/NameCatalogue.cs:17,26` | DEFECT (quality) | Moderate | S | PM-3 |
| WLD-32 | Clubs have no colours, city, ground, nickname or rivals | Yes [GK] | No owner found | Id, name, strength offset | NO-OWNER | Moderate | S–M | PM-3 colours and rival; rest Later |
| WLD-33 | No real clubs, players or licences | Premier League and FIFA deals [S1] [S2] | Vision names real leagues (MDP:972); no licence decision found | Fictional catalogue of 40 clubs | EXCLUDED (undecided in writing) | Moderate | n/a | Accept; record it |
| WLD-34 | Limits stop growth: 32 clubs, 64 random streams, one regen stream per club | Far larger databases [GK] | S28 §2:108, S42 §2:48 require per-club streams | `deterministic-sim/DeterministicSimConstants.cs:383`; `player-progression/ProgressionEngine.cs:622` | DEFECT (latent) | None today; blocks 02 | S–M | With WLD-02 |

## 3. Enablers

| Enabler | Needed by | Exists? | Who should own it | Duplicate-effort risk |
|---|---|---|---|---|
| **AI-club decision owner** | WLD-01, 13, 16, 17; #21 #22 #26 #31 #32 #34 #42 #45 #53 #54 | No | New Club AI spec (#55) | Highest: each of those specs would otherwise add its own AI chooser |
| **Club universe** (all divisions' clubs, squads, finances; membership per season) | WLD-02, 03, 04, 07, 16, 27; #28 #31 #36 #40 #41 #42 #44 | No, `SeasonState` is one set | #30 for state; #43 for membership rules | High: finance, roster, injuries, discipline and resume each re-key separately |
| **Club strength / reputation baseline** | WLD-13, 21, 28, 16; #28 regens, #31 player choice, #40 revenue, #42 intake | Only the genesis offset | One small owned value; #55 or its own section in #30 | High: regen fix, objectives and reputation could become three rival numbers |
| **Season history archive** | WLD-12, 16, 18; #54 career record, #39 achievements, #46 news, #22 memory | No | #30, written at the roll | High: #54 stores the manager's half only |
| **Quick-sim contributors** (scorers, assists) | WLD-11, 12; #37, #46, #28 form | Cards only | #30 round resolution | Medium |
| **Dated 365-day calendar** | WLD-09, 10, 24, 25; #31 windows and contracts, #36, #40, #42 | No | #30 | Medium: each window owner picks its own day arithmetic |
| **Optional managed club** | WLD-14, 16 | No; 58 non-test uses in 21 files (counted this session) | #30, ERR-030-021 | Medium: land in the same save bump as #45's |
| **All-clubs contracts** | WLD-01, 16; #31 #34 | Managed club only (brief) | #31 | Medium |
| **Nationality** | WLD-23–26, 31; #27 #32 #47 | No | #36 | Medium: #47 must reuse #36's pin table (S47 §2:65) |
| **Keyed draws instead of per-club streams** | WLD-34; #28 #42 | #30 quick-sim already keys draws | #16/#28 | Low |
| **Level-tie resolution** (extra time, shootout) | WLD-05; engine penalties | No | Match engine; #43 consumes | Medium |
| **News/inbox surface** | WLD-12, 15, 16, 01 | No code (#46) | #46 | Medium |

### Who is waiting on `BackgroundTierSim` or the global sim, and what they really need

| Consumer | Stated wait | What actually unlocks it |
|---|---|---|
| #22 phase 5 (`WorldLoop.cs:113`; S22 §2:51) | AI outcomes to summarise | Club AI outputs; cheap logging, not a simulator |
| #54 vacancies (S54 §2:58) | `BackgroundTierSim` | Club AI, plus more than one division for believable moves |
| #45 AI-manager security (S45 §7:33) | An AI-manager model | Club AI; #45's store already accepts any club |
| #42 worldwide academies (S42 §2:51) | Global sim and stream cap | Keyed draws; feasible for all 20 clubs now |
| #36 T3 (S36 §7.1-7.2) | Opponent nations have no players | A small generated pool per nation, not a world |
| #43 pots and rescheduling | Stage-5 extension | Not a real dependency; content and calendar work |
| #31 bidding, #53 building, #34 staff, #32 fog, #21/#26 AI tactics | Club AI, not global sim | Club AI |

**Smaller version.** The vision's dual engine asks for 500+ concurrent background matches and a match day under 30 s (master-vol-1-physics-core.md:52-80) and 85,000 entities (MDP:967-983). The keyed quick-sim already is the background engine; the roadmap records a 380-fixture season in milliseconds, before career layers (roadmap:835). Two or three divisions of 20 full clubs is therefore a data-ownership problem, not a compute one. Save size: 116,870 bytes for 20 clubs at season 2 (`host-pm2-239fdead-20261210/save-hashes.txt:4`); a **linear estimate** gives about 0.35 MB at 60 clubs. Matching FM's 129 leagues is not worth it.

## 4. Ownership conflicts and stale text

1. **Circular deferral (WLD-01).** #54 names #22 as producer; #22 says it is "not the authority" and only records (S22 §3:123-125); #45 and #53 decline. Fix by naming one decider; #22 stays recorder.
2. **Sacking owner.** `SeasonRollOutcome.cs:45-46` says #30 reads and #45 owns the consequence. S45 §2:39 (ERR-045-002) says **#54 decides**. S45 §1:36 and its KD-3 heading (§1:115) still say #30. `SeasonLoopConstants.cs` also glosses zero as "(sacked)".
3. **Sacked = game over** (MDP:826-842) contradicts #54, where the career continues unemployed. #54 wins as the approved spec; the vision is stale.
4. **Objective author.** #45 must not write it and calls it a #30 read; #30 only supplies a default. Nobody authors it.
5. **Club reputation.** #35 suggests "its own spec or #45's"; #53 points to #54/#31; #54 owns only manager reputation and may not store it (S54 §2:38).
6. **Nationality re-key.** S36 FR-NT-010/011 and F4, and S47 FR-ED-026, rest on player ids changing at transfer. Ids have been stable since ERR-031-005, so the "land the hook first" warning in S36 §7.1 is obsolete.
7. **#36's gate is overstated.** It says T3 needs the global sim; its own reason (no opponent players) needs only a generated national pool.
8. **Finance vs competition.** S40 expects a per-division club count; code passes the whole club set (`season-save/SeasonFinanceRuntime.cs:139`).

## 5. New gaps and corrections to the "Established already" list

- **New:** 315-day cycle vs 365-day year (WLD-09). Players age about 0.86 years per season, so careers and the regen-drift figures run on a stretched clock. Fixing it shifts per-season progression and the ~11/~23-season drift timings; re-measure once, with the regen fix.
- **New:** identical objectives (WLD-13). With the current numbers, one 18th-place finish against a target of 10 costs 960 of 1,000 security. Harmless now; **with #54 wired it would sack managers of weak clubs for finishing where their strength predicts.** Fix objectives before sacking.
- **New:** no history archive, no manager name, no club colours, no quick-sim scorers, unowned supporters.
- **Refinement:** #43 is "part built", but none of its multi-division code is live, and the 32-club cap refuses even 2×20.
- **Refinement:** the 64-stream cap is a hidden ceiling near 64 clubs, set by #28 and #42 rules rather than hardware.
- **Consistent with the brief:** no owner for AI-club decisions; regens erase strength. The latter also defeats promotion/relegation, since divisions would converge.
- **Living World** fills none of these by itself. It supplies memory and storylines once other systems produce events.

## 6. Order inside the area, and rules to change

1. **Now, cheap:** season archive (12), calendar length (09), stale sacking comments. Save formats may still break (D-10), so early is cheapest.
2. **One strength baseline:** regen fix, then objectives (13), then reputation (21) reading the same value.
3. **Club universe** (03, 34, 27, 28), then live promotion/relegation (02).
4. **#45 T2 with #54 T2 in one save bump** (14, 15), as S54 §7.1 recommends.
5. **Club AI** (01), then job market and rivals (16, 17).
6. **Cup** (04–06). Independent of 4–5, but needs the merged calendar and a fairer level-tie rule.
7. **Nationality, then international breaks** (23, 24). Continental and international play last.

Approved rules needing amendment: FR-CP-026 (coin flip), FR-CP-027 (byes), FR-MC-020/021 (rival managers) and FR-MC-023 (source becomes Club AI), FR-LW-024 (state it records only), FR-PG-020 and FR-YA-018 (per-club streams), FR-YA-021 (managed-club academies), FR-BD-013 (keep, but name the objective author), FR-NT-010/011 and FR-ED-026 (stale re-key), FR-SN-013b (already amended; implement). FR-ED-010 (no partial authoring) blocks "edit a few clubs" imports; leave unless import is prioritised.

## 7. Owner decisions needed

1. **PM-3 competitions (D-13):** one league only, or a second division? Recommend a second division only if the club-universe work is funded; otherwise archive, objectives and calendar give more per unit of effort. Cup in Depth.
2. **AI decisions:** approve #55 as the one owner, including AI managers? Recommend yes.
3. **Club reputation:** one value shared by regens, objectives, transfers and jobs? Recommend yes, single owner.
4. **Data policy:** record "fictional by default, user import later, no licences". Recommend yes.
5. **World ceiling:** replace the 85,000-entity target with a stated number of divisions? Recommend two or three in one country.

## 8. Not checked / uncertain, and sources

- No tests or builds run. Multi-division cost, one-day advance time and 60-club save size are **not measured**.
- Owner-less claims rest on greps of `docs/specs`, `docs/tracking`, `docs/design` and `src`: honours, hall of fame, season history, trophy, award, golden boot, player of the month; reputation; homegrown, work permit; crest, badge, club/kit colour, manager name; 315, calendar year, 52 weeks, in-game date (this last set only in #30/#28, open issues and roadmap). A differently worded entry could have been missed.
- Whether FM27 keeps FM26's international mode was not confirmed. FM pages were read as search summaries only; direct fetches of footballmanager.com were blocked by network settings.
- Sizes are judgement, not estimates from data.

Sources:
[S1] https://support.sega.com/hc/en-gb/articles/31629731464593-Which-leagues-are-playable-and-how-can-I-add-them-to-my-Football-Manager-26-save-game ; https://www.goal.com/en/news/playable-leagues-football-manager-26/blt68154c19ca218243
[S2] https://www.footballmanager.com/news/football-manager-26-licences
[S3] https://sortitoutsi.net/content/74081/whats-being-removed-in-football-manager-26
[S4] https://www.footballmanager.com/fm27/features/deeper-more-immersive-world ; https://footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades
[S5] https://sortitoutsi.net/content/76097/fm26-club-philosophy-guide ; https://www.footballmanager.com/features/supporter-confidence ; https://community.sports-interactive.com/manual/football-manager-2022/club-details-and-board-performance-r986
[S6] https://www.fmscout.com/job_centre.htm ; https://www.fmscout.com/q-21778-How-to-check-on-manager-vacancies-when-employed.html (AI sackings themselves rest on a forum reply)
[S7] https://www.exophase.com/steam/game/id/1904540 (achievement list only)
[S8] https://www.footballmanager.com/news/fm26-international-management-update-now-live ; https://www.footballmanager.com/fm26/features/chase-fifa-world-cup-2026tm-glory-international-management-arrives-fm26
