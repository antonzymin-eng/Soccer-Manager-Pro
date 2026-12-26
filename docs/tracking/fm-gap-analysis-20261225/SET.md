# SET: Set pieces, match rules, match events and statistics

Evidence is static reading and grep only. No build or test was run. `ME` = `src/match-engine/MatchEngine.cs`. FM claims: [S] = sourced, [GK] = general knowledge.

## 1. Verdict

1. **Set pieces and match rules are the largest area with no owner.** Restarts exist, but every one is "ball at the spot, nearest team-mate has it, play on". There are no penalties, routines, walls, stoppage time, extra time or shootouts. At least ten specs defer to a "Set Pieces System" or "Referee System" that is not in the registry, and some of them disagree about who does what.
2. **The brief's claim that the engine publishes no shot or pass events is wrong for the current code.** Pass, shot, header, save, claim and keeper-distribution events all have live publish paths into the same per-tick ledger #37 reads; #37 ignores them. Only tackles, interceptions, shot outcomes, assists and injuries are really missing. Much of the match-stats gap is therefore cheap.
3. **The biggest duplicate-effort risk is the per-player match record.** Nobody owns one, yet about ten systems need it, and at least four are set to read the ledger separately.
4. Two defects should be fixed before anything is built on top: goals are credited to the last settled holder (wrong for headers and own goals), and offside can be given direct from throw-ins, corners and goal kicks.
5. Do not put FM-style routine creation first. Taker choice, penalties and a basic corner shape give most of the visible benefit, and corners cannot pay off until aerial receiving works.

## 2. Gap table

| ID | Gap | FM does | Our approved design | Built / live today | Class | Severity | Size | Recommend |
|---|---|---|---|---|---|---|---|---|
| SET-01 | Shots, passes, headers and saves are published but not counted | Full team and player match stats, xG, pass maps [S1] | #37 says no producer exists: match-analytics-statistics/section-1.md:52-55, section-7.md:31 | Publish path: PassExecutor.cs:536, ShotEventEmitter.cs:29, GoalkeeperMechanics.cs:768; captured at ME:7329. #37 ignores them (F5) | INERT | Major | S-M | Close-now |
| SET-02 | No event for tackle, interception, pass completed, or shot outcome (on target, blocked, saved, woodwork) | Shows all [GK] | #37 waits for `TackleEvent`, defined by no spec (appendices.md:61-69) | Tackle results are only internal counters, ME:4506-4530 | DEFERRED | Moderate | M | PM-3 |
| SET-03 | Wrong scorer for headed goals and own goals; assister always none | Scorer, assist, own goal [GK] | none found | `scorer: _lastHolderAgentId, assister: -1`, ME:6285-6287; no production reader of either field | DEFECT | Major | S-M | Close-now |
| SET-04 | No per-player match record (minutes, goals, assists, cards) | Every player, every match [GK] | none; #33 expects `MinutesPlayed` with no producer (personalities-morale-dynamics/section-2.md:85-107) | `MatchResult` has clubs, score, round, day only (src/season-save/MatchResult.cs:26) | NO-OWNER | Critical | M | PM-3 |
| SET-05 | Player match ratings | Core feedback signal; feeds morale, form, awards [GK]; unofficially 30+ factors [S7] | none | none | NO-OWNER | Major | M | PM-3, after SET-04 |
| SET-06 | Season stats, top scorers, records, club history | Yes [GK] | #37 calls competition totals a "#30/#37-consumer concern" (section-7.md:54) | none; only `AppearanceState` day bits. Mockups show it (Club History.html:63-448) | NO-OWNER | Major | M | PM-3 |
| SET-07 | Quick-simmed matches have no scorers or minutes | All matches have them [GK] | none | Scores plus synthesised cards, RoundResolutionModel.cs:199-229 | NO-OWNER | Major | S-M | PM-3 |
| SET-08 | The managed career match runs the full engine, then discards its stats | Kept [GK] | FR-AN-020/021: live only, no storage | Only #44's card fold is attached, SeasonLoop.cs:1987-2016 | INERT | Major | S | Close-now |
| SET-09 | xG never live | Yes [S1] | FR-AN-013; model exists | Model built, `liveXgAvailable:false` (MatchAnalyticsAggregator.cs:445) | INERT | Moderate | S | PM-3, after SET-01 |
| SET-10 | Data hub: xA, PPDA, shot and pass maps, league comparison, pre-match key findings | Yes [S1] [S2]; FM27 upgrades it [S3] | Vision only: master-vol-4-tech-implementation.md:526 | none | NO-OWNER | Moderate | L | Depth |
| SET-11 | No penalties; a foul in the box gives an ordinary free kick | Penalties and a taker tab [S4] | #6 defers to Set Pieces System (shot-mechanics/section-7-1-to-7-3.md:462-507) | Always `RestartCue.FreeKick`, ME:6708; no Penalty cue | NO-OWNER | Critical | M | Depth, first item |
| SET-12 | No stoppage time | Yes [GK] | none | Halves end on a fixed tick, ME:3603-3655 | NO-OWNER | Moderate | S-M | Depth |
| SET-13 | No extra time or shootouts | Yes [S5] | #43 decides level ties by a keyed 50/50 draw: FR-CP-026, competition-structure/section-2.md:43 | none; cups unbuilt | EXCLUDED | Major once cups exist | M-L | With #43 cups |
| SET-14 | Offside can be called direct from a throw-in, corner or goal kick (Law 11 exempts these) | Correct [GK] | none; not recorded anywhere | Taker becomes last holder (ME:6204), so next team-mate is tested (ME:7034-7038) | DEFECT | Moderate | S | Close-now |
| SET-15 | Offside judged at reception, not at the pass, and ignores the ball line, so a cutback can be flagged | Judged at the pass [GK] | Dropped nuance recorded: match-flow-completion-design.md:241 | ME:7024-7038; OffsideEvaluator.cs takes no ball position | DEFERRED | Moderate | M | Depth |
| SET-16 | Foul and offside free kicks publish no restart event; offside kicks are not enforced as indirect | Yes [GK] | none | `RestartAwardedEvent` covers throw, corner, goal kick, keeper offences only | DEFECT | Minor | S | With SET-01 |
| SET-17 | No dead-ball phase: no walk to the ball, no 9.15 m retreat, no two-touch rule | Full set-up [GK] | Deferred "Stage 1+", ME:6348-6352 | `ApplyRestart` ME:6366; phase always OPEN_PLAY, ME:6914 | NO-OWNER | Major | L | Depth |
| SET-18 | Corners and wide free kicks have no attacking runs or defensive marking | Zonal/man set-ups, routines [S4] [S6] | Runs: #15 (attacking-ai/section-7.md:90-103); shape: #12 (positioning-ai/section-7.md:23-28) | Teams keep open-play shape | DEFERRED | Major | L | Depth |
| SET-19 | No walls; no direct free-kick shooting | Yes [GK] | Claimed by #12 and #14 (defensive-ai/section-7.md:112-128) | none | DEFERRED | Moderate | M | Depth |
| SET-20 | Chosen takers are ignored | Taker lists [S6] | #21 duties (tactical-instructions/section-2.md:96) | Saved and parsed (SetPieceDutyFlags.cs), read by nothing; nearest agent takes it, ME:6545 | INERT | Major | S | Close-now |
| SET-21 | Routine creator | Creator with multiple and alternating routines, FM24 on [S4] | Excluded from #21 (section-7.md:34) | none; mockup Tactics.html:231-446 | NO-OWNER | Major | M presets / XL editor | Depth (presets), Later (editor) |
| SET-22 | Set-piece coach, training and familiarity | Coach role and attribute, FM24 on [S4] | Vision only: master-vol-3-club-operations.md:817. #34 roles are Coach/Scout/Physio; #29 has no set-piece focus | none | NO-OWNER | Moderate | S | Later, after SET-21 |
| SET-23 | Throw-ins: no hand-throw model or long throw | Long-throw routines [S6] | Positioning only (#12 §7.2) | Taker plays it like any kick | NO-OWNER | Minor | M | Later |
| SET-24 | Goal kicks: keeper may not take them, no short/long policy | Yes [GK] | #5 and #6 disagree on owner | Recorded, not fixed: open-issues.md:362 | DEFECT | Moderate | S-M | Depth |
| SET-25 | No advantage | Yes [GK] | Vision: master-vol-1-physics-core.md §5.3 | One draw: whistle or play on | NO-OWNER | Minor | M | Later |
| SET-26 | No outfield handball | Yes [GK] | none | Keeper handling only | NO-OWNER | Minor | S-M | Later |
| SET-27 | No VAR | Since FM19, in competitions that use it [S8] | Vision §5.2 | none | NO-OWNER | Minor | L | Accept |
| SET-28 | No referee identity or strictness | Yes [GK] | Vision §5.1 | One global foul rate | NO-OWNER | Minor | S-M | Later |
| SET-29 | Throw, corner and goal kick awarded by last *holder*, not last *touch* | Correct [GK] | none found | ME:6237-6300 | DEFECT | Moderate | S-M | Close-now, with SET-03 |
| SET-30 | No in-match injuries | Yes [GK] | #41 `HardContacts` waits on the ledger (injuries-medical/section-7.md:63) | Enum value `SubstitutionReason.Injury` only | DEFERRED | Major | M | Depth (medical area owns) |
| SET-31 | No commentary or key-event highlights | Yes [GK] | #48 approved | No assembly | UNBUILT | Moderate | L | Depth |
| SET-32 | Player cannot make subs in a career match (engine rules are sound: 5 subs, 3 windows) | Yes [GK] | Waits on #34 (D-11) | ME:1686-1762; no season-save caller | DEFERRED | Critical | - | Per D-11 |
| SET-33 | No change of ends; no concussion or extra-time sub | Yes [GK] | none | none | NO-OWNER | Minor | S | Accept (extra-time sub with SET-13) |

FM sources: S1 footballmanager.com/node/644; S2 .../node/668; S3 footballmanager.com/fm27/features/fm27-2d-match-engine-game-editor-and-deeper-world-upgrades; S4 www.footballmanager.com/features/set-pieces-refresh-and-coaches-debut (attribute and familiarity: secondary FM24 coverage in search results); S5 footballmanager.fandom.com/wiki/Penalty_shootout; S6 fmscout.com/c-fm26-set-pieces.html; S7 third-party tool claim, sortitoutsi comments; S8 pcgamer.com/football-manager-2019-secures-bundesliga-license-adds-var. **All were read as search summaries; the FM site could not be opened from this session.**

## 3. Enablers

| Enabler | Needed by | Exists? | Who should own it | Duplicate-effort risk |
|---|---|---|---|---|
| **Match event stream** | SET-01,02,03,09,16,30,31; #37 #41 #44 #48 | Mostly. Per-tick ledger, ME:2560-2574 | Match engine publishes; #17 registers | High: #37 waits for `ShotAttemptedEvent`, which would duplicate #6's `ShotExecutedEvent` |
| **Last-toucher tracking** | SET-03, 14, 29, own goals, assists | No. Only last settled holder | Match engine | Medium: three separate patches otherwise |
| **Slot-to-player mapping across substitutions** | SET-04; #37 #41 #44 #48 | Only in #44 (src/discipline/CardLedgerFold.cs) | One shared component, extracted from #44 | High: events carry slot 0-21, so each reader needs it |
| **Player match record** | SET-04..09; #22 #28 #29 #33 #35 #36 #41 #46 #54 #38 | No | #30 commits and saves; #37 derives | **Highest in this area** |
| **Quick-sim event synthesis** | SET-05,06,07 | Cards only | #30, same record shape | High if built per consumer |
| **Season statistics store** | SET-06,10; awards, scouting, contract bonuses | No | #30 (new save block) | High |
| **Dead-ball phase and restart controller** | SET-11,17-21,23,24; #8 #12 #14 #15 | No. `MatchPhase` values never produced | New set-piece and rules spec | High: #12, #14, #15 each wait for it |
| **Rules / referee owner** | SET-11-16,25-28; #3 #4 #6 #7 #10 #14 | No. De facto match-flow-completion-design.md, not a numbered spec | Same new spec | High |
| **Taker selection** | SET-11,20,24 | Stored, unread | New spec; #21 keeps the data | Low |
| **Aerial receiving** | SET-18,21,23 | Weak: about 1% of final-third crosses/lofted balls completed (match-engine-wiring-backlog.md ~847, Aug 2026) | Engine lane W9/W10, #441 | Low, but blocks payoff |
| **Player height and foot** | SET-18,21,22 | Weak-foot rating only | #27 | Medium: shared with player-data and tactics areas |
| **Engine scoring calibration** | SET-05,06,09,10 | About 10.3 goals per match (Nov 24, 2026) vs quick-sim 2.7; D-17 defers | Engine lane | Managed players would dominate every league table |

**Player match record, in one line:** per fixture, the score, ordered key events by player ID, and one line per player (started, minutes, goals, assists, shots, xG, cards, rating). It is written once when #30 commits the fixture, from the engine tap or the quick-sim, and every other system reads it.

### Are the consumers' shapes compatible?

They do not contradict, but they are fragmented. As specified, each would build its own.

| Consumer | What it takes | State | Reader |
|---|---|---|---|
| #37 analytics | Ledger records + positions; team totals only | Built; live only in the interactive client | Own tap |
| #44 discipline | Cards, subs, by player | Live in career | Own tap + the only slot mapping |
| #48 commentary (and #51 cues) | Ledger records to `{tick, intent, slots}` | Unbuilt | Third accessor |
| #41 medical | `HardContacts`, always 0 | Inert | Fourth, planned |
| #30 season | `MatchResult` scoreline | Live | Source for the next three |
| #46 inbox | 5 integers (score, round); arity frozen | Unbuilt (type not in src) | Own projection; cannot call #37 later (news-inbox-man-management/section-1.md:93-97) |
| #35 media | `MediaTriggerInput`, 6 integers; no scorer | Unbuilt (type not in src) | Own projection |
| #33 morale | Result, minutes [0,120], deltas; no rating | Input type not in src; minutes have no producer | Own projection |
| #22 living world | No match `EventKind`; no score or opponent field (src/living-world/EventKind.cs) | Unfed; FR-SN-017 bars #30 wiring | None |
| #28, #29 | #28: no match input found; #29 sharpness left to a "future spec" (training-system/section-7.md:28) | Missing | None |
| #54, #45 | Confidence and objective integers only | No match need | None |
| Ratings, UI | No owner; UI shows only #37 totals, no scorers | Missing | None |

## 4. Ownership conflicts

**"Set Pieces System" deferrals and what each expects**

| Spec | Cite | Expects |
|---|---|---|
| #5 Pass | pass-mechanics/section-1.md:158, :334 | It targets curling free kicks (Stage 2); goal kicks use a "separate execution path" |
| #6 Shot | shot-mechanics/section-1.md:189, :200; section-7-1-to-7-3.md:40, 253-297, 462-507; section-7-4-to-7-9.md:145,151,210 | It fills a `ShotRequest` and calls `ShotExecutor`; owns penalties, free kicks **and corners** (Stage 1+) |
| #7 Perception | section-2-1-to-2-3.md:300 | Whistle and set-piece start come from elsewhere |
| #8 Decision Tree | section-3-6-to-3-8.md:410; section-3-1.md:240, 536; section-1.md:422 | It executes set pieces (Stage 2); players only HOLD or MOVE meanwhile |
| #10 Heading | section-1.md:64-68, 291-307; section-7.md:69-78 | Kick delivery is #5's until a dedicated spec takes over |
| #11 Goalkeeper | section-1.md:88-90, 387-398; section-2.md:37 | Saves need nothing special; wall is #14's; penalty taker is #6 + #8 |
| #12 Positioning | section-1.md:59; section-7.md:23-28 | A sub-system attached to #12 covers corners, free kicks, throws, boxes **and walls** |
| #14 Defensive | section-1.md:88,120,207,231; section-7.md:112-128; section-3.md:1795 | #14 owns walls; needs set-piece detection |
| #15 Attacking | section-1.md:93-94, 249; section-7.md:90-103 | #15 owns corner and free-kick runs |
| #21 Tactics | section-1.md:18; section-2.md:22,96,116; section-7.md:27,34 | Stores duties only; routines elsewhere |
| #23 Dismarking, #24 Build-up | dismarking-ai/section-1.md:18; build-up-structures/section-1.md:18 | Out of scope |

**These expectations conflict:**
- **Walls:** #12 §7.2 and #14 §7.5 both claim them.
- **Wall request:** #14 waits for a #11 "wall-request surface"; #11 says walls are not its concern and defines none.
- **Attacking runs:** #15 owns them, but #12 puts all set-piece positioning in its own sub-system.
- **Penalty taker:** #11 says #6 + #8; #6 and #8 say the Set Pieces System. Circular.
- **Goal kicks:** #6 (section-1.md:192) says #11; #5 says a separate path; the keeper work excluded them (open-issues.md:362).
- **Corners:** #6 lists them as shots; #10 treats them as #5 kicks.
- **Naming:** `SetPieceContext` is an enum in #10 code and a different struct in #6's plan.
- **Stage:** 1+, 2 and 2+ are all used.
- **Trap:** `OptionGenerator.cs:139,354,622,773,844` produces no options outside OPEN_PLAY. Turning on set-piece phases without changing #8 would freeze play.

**"Referee System", the second ownerless spec:** collision-system/section-1.md:42,83,140,179; section-2.md:200-216; section-3-3.md:526-560; section-7.md:554; first-touch/section-1.md:149 (calls it "#11", which is now Goalkeeper); shot-mechanics/section-4-4-to-4-10.md:256-258; heading-mechanics/section-1.md:60; perception-system/section-7-1-to-7-5.md:442; defensive-ai/section-2.md:39, section-7.md:253.

**Event conflicts**
- #37 §1.4, §7.2 and Appendix D contradict the code. The audit counted only publish calls inside `MatchEngine.cs` and missed those in the pass, shot, heading and goalkeeper assemblies. Repeated in roadmap:909-913 and ux-s0-pm1-journey.md:508.
- `PassCompletedEvent` / `PassInterceptedEvent`: #5 assigns them to #4 (pass-mechanics/section-1.md:115, 292), while #5 (section-7-1-to-7-8.md:245) says they are already published. Grep of the first-touch and event-system specs finds neither.
- #48 disagrees with itself: FR-MP-007/008 (section-2.md:28-29) require one shared #37-owned tap; section-1.md:107-117 says no shared tap type can exist and #48 declares its own. It also says #37 is unbuilt (section-1.md:102); it is built.

## 5. Corrections and newly found gaps

- **Correction:** "Engine publishes no shot/pass/tackle events, so most of #37's stats are blocked" holds only for tackles. An existing test already reads shots from this ledger (src/match-engine/tests/MarkingProtocolTests.cs:296-304). Shots, xG, pass attempts, approximate completion (pass followed by same-team possession), headers, saves and key passes can be derived now. `ShotExecutedEvent` has no origin, but the ball position in the same tick should supply it (inference).
- **New defects:** SET-03, SET-14, SET-16, SET-29.
- **New inert feature:** SET-20. Set-piece duties can be set and saved but do nothing.
- **New waste:** SET-08. The career match already computes everything a match report needs.
- **New ownerless items:** player ratings, player minutes, season stats and match sharpness.
- `PossessionChangedEvent.Reason` is always UNSPECIFIED (MatchEngineConstants.cs:132), so it cannot stand in for a tackle or interception event.

## 6. Dependencies and order

**Track A: record and statistics (mostly independent of set pieces)**
1. Correct #37's false premise; count existing events (SET-01, 16).
2. Add last-toucher tracking; fix scorer, own goal, assist and restart award (SET-03, 29), and the offside exemption (SET-14).
3. Extract the slot-to-player mapping; define the player match record; fill it from career matches (SET-04, 08).
4. Fill the same record from the quick-sim (SET-07); add the season store (SET-06).
5. Ratings and xG (SET-05, 09), then connect #33, #22, #35, #46. Calibrate scoring before showing league-wide comparisons.

Save-format changes in steps 3-4 are cheapest before the release checkpoint (D-10).

**Track B: set pieces and rules**
1. Honour chosen takers (SET-20): small and separate.
2. Write one owning spec that resolves section 4.
3. Dead-ball phase, then penalties, then stoppage time, goal kicks.
4. Corner and free-kick shape and walls, after aerial receiving improves.
5. Preset routines, then coach and training. Extra time and shootouts land with cups.

**Approved rules that would change:** #37 FR-AN-001, 013, 019, 020, 021 (or #30 takes storage and 020/021 stay), plus §1.4, §7.2, App. D; #30 FR-SN-017 (feeding #22); #43 FR-CP-026; #48 FR-MP-007/008; #8 phase gate; #11 KD-19, #12 §7.2, #14 §7.5, #15 §7.5 (ownership); #14 FR-DA-020; #46 needs a new item kind, since existing arity is frozen.

## 7. Owner decisions needed

1. **One spec or two for set pieces and match rules?** Recommend one: penalties, free kicks and restarts need both halves, and every deferral waits on the same dead-ball phase.
2. **Is the player match record in PM-3?** Recommend yes. Multi-season play without scorers, appearances or history will feel empty, and later systems would otherwise invent their own.
3. **How deep do routines go?** Recommend presets plus takers first; no full editor yet.
4. **Do cups ship with the coin-flip tie-break?** Recommend real extra time and shootouts for the managed club, a quick-sim result elsewhere.
5. **Rule VAR out explicitly?** Recommend yes.

## 8. Not checked / uncertain

- That shot and pass events appear in a *career* match ledger was not run. It follows from the code path and existing tests.
- How often SET-14 or SET-29 happens in a match was not measured.
- FM behaviour for stoppage time, advantage and ratings is general knowledge. The FM site was not reachable, so FM27 wording is unverified.
- "No owner" rests on greps of docs/specs and src for: `player rating|match rating|MatchRating`, `top scorer|appearances|assist|PlayerSeason`, `stoppage`, `extra time`, `shootout`, `advantage`, `handball`, `VAR`. Other wording could have been missed.
- Whether a match set up with keeper/heading disabled actually turns them off: `MatchSession.cs:136` only ever enables them, and the engine defaults to on.
- Line numbers marked `~` are approximate. Sizes are judgement, not estimates of time.
