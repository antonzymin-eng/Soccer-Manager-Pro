# TAC — Tactics and matchday control

Path shorthand: `ME` = src/match-engine/MatchEngine.cs · `SL` = src/season-save/SeasonLoop.cs · `RM` = docs/tracking/path-to-playable-roadmap.md · `DP76` = docs/tracking/d-p7-6-interactive-career-match-amendment-draft.md · `OI` = docs/tracking/open-issues.md. Spec sections are docs/specs/<folder>/section-N.md. FM tags: [S] sourced (URLs in section 9), [GK] general knowledge. FM facts come from search summaries; FM pages could not be opened directly.

## 1. Verdict

**In a career today the manager has no tactical input at all.** The career composition boots the managed fixture with only `ConfigureSquads` and entry fatigue (`SL:2117-2120`). It never calls `SetTeamTactic`, `SetPlayerTactic` or `ConfigureManager`. Every career engine match is therefore Balanced 4-4-2 v Balanced 4-4-2 with no adaptation and no substitutions by either side; every other fixture is a mean-rating draw (`SL:1912-1918`). The approved #30 text requires the managed fixture to run "under the human's tactical influence" (season-competition-loop/section-2.md:87).

The engine underneath is much richer: 21 team dials, AI presets, live subs. It reaches a player only in the one-off PM-1 demo, which exposes Mentality, marking scheme and substitutions (`src/client-app/S0DemoFixture.cs:104-117`).

**The highest-value work is small and needs no staff:** persist a managed-club tactic, apply it before the existing Home-screen resolution, and turn on the built AI manager for opponents. Watching and controlling career matches is larger, but its dependency on staff #34 comes from the *delegation* product choice, not from the technology.

## 2. Gap table

| ID | Gap | FM does | Our approved design | Built / live today | Class | Severity | Size | Recommend |
|---|---|---|---|---|---|---|---|---|
| TAC-01 | Managed club's tactic is never applied in a career | Tactics screen drives every match [GK] | #30 FR-SN-013b MUST, section-2.md:87; #38 tactics screen listed as "buildable after this framework", ui-client-framework/section-7.md:24 | `SetTeamTactic` built (`ME:1632`); career never calls it (`SL:2117-2120`); no `TeamTactic` use in src/season-save (grep) | INERT + spec breach | Critical | M | **Close-now** (just after PM-2, or in PM-3) |
| TAC-02 | Career opponents have no AI manager | AI managers chase leads and react to form [S1]; adapt between matches [S2] | #26 kickoff choice + ladder, tactical-presets/section-2.md:17-24 | `ConfigureManager` / `ApplyKickoff` called only by `MatchSession` (src/match-client-core/MatchSession.cs:130-147). Career opponents inert | INERT | Critical | S (+ re-anchoring) | **Close-now with TAC-01** |
| TAC-03 | Cannot watch or control own career matches | Core loop [GK] | Parked draft; D-11 (`RM:568`) | Home resolves the round; PM-1 match client separate | DEFERRED | Critical | L–XL | PM-3 without delegation; needs D-11 reopened |
| TAC-04 | AI never substitutes. No policy exists for any unattended side | AI and assistant make subs [GK] | None. #26 covers presets only; draft assigns a new policy to #26 (`DP76` §7.7) | `RequestSubstitution` built with 5 subs / 3 windows (`ME:1686`; MatchEngineConstants.cs:384-388); only the client command path calls it | NO-OWNER | Major | M | PM-3 |
| TAC-05 | Player cannot pick the XI or bench | Full selection [GK] | Deliberately automatic (`DP76` DC-07); #38 squad screen "gated on a selection seam" that no spec defines (ui-client-framework/section-7.md:27) | Greedy pick by mean of 31 attributes (src/match-engine/LineupSelector.cs:105-196); Squad screen previews it (`SL:2171`) | EXCLUDED (owner) / NO-OWNER seam | **Critical** | M–L | Reopen: PM-3 |
| TAC-06 | Automatic XI is weak: a mean over all 31 attributes, keeper skills included for outfielders; no bench-keeper guarantee | Role-based star ratings [S3] | lineup-selection-design.md KD-L2/L3 defers role weighting | Live | DEFECT-class simplification | Major | S–M | PM-3; do before or with TAC-05 |
| TAC-07 | Three formations only | Many plus free placement [GK] | #21 §7.3 "append later"; vision lists 10 (docs/planning/master-development-plan.md:452) | F442 / F433 / F4231 (src/tactical-instructions/TacticFormation.cs) | DEFERRED | Major | M each batch | Depth, after TAC-08 |
| TAC-08 | Formation and Duty blocked for the player by scoring distortion | — | Blocker `OI:263`; W13 cured F433 only | Nov 24, six seeds, marking on: F433 0.74× / 0.79× home/away, F4231 1.87× / 1.92×, all-Attack 2.61× / 2.25× changed-team goals (`OI:261`, evidence w13-flip-remeasurement-20261124) | DEFECT | Major | M–L, cause unknown | Diagnose now; split formation from Duty |
| TAC-09 | A non-4-4-2 formation still fields a 4-4-2 eleven | Suitability shown per slot [GK] | Accepted limitation: LM→DM, RM→LW/CAM, ST→RAM (docs/tracking/w-434-formation-duty-preflight.md:54-72) | `STAGE0_FORMATION` fixed at `ME:1424, 2083-2084` and SquadRating.cs:76 | DEFECT (accepted) | Major once formations unlock | S for line counts; L for true positions | With TAC-08 |
| TAC-10 | No granular positions or suitability | Yes [GK] | #27 KD-4: four coarse values, mapping "not invented here" (squad-player-data/section-7.md:48-50) | `PlayerPosition` 4 values; engine `RoleId` 13 | NO-OWNER | Major | L | PM-3 data decision; shared enabler |
| TAC-11 | Approved instructions do nothing in a match | Instructions act [GK] | FR-TI-018, -020, -023 are MUST (tactical-instructions/section-2.md:33-38) | See section 5, item 1. Six fields never read; two more partly inert; Mentality loses its style output | INERT / DEFECT | Major | M | **Close-now before exposing dials** |
| TAC-12 | No separate in- and out-of-possession shapes | Headline FM26 change [S3] | #24 overlays build-up only; out-of-possession excluded (build-up-structures/section-7.md:21-24). Vision: "formation morphing" (master-development-plan.md:579) | One slot table; `BuildUpStructure` consumed by the engine but no player control | NO-OWNER (#12/#14 boundary) | Moderate | L | Depth, after TAC-08 |
| TAC-13 | Five named roles, three duties | 72 roles; **duties removed in FM26** [S3, S4] | #21 §7.3 append | Roles are 7-value utility rows only (TacticalInstructionsConstants.cs:204-213); no player control | DEFERRED | Moderate | M | Depth: a few distinct roles; do not chase the count |
| TAC-14 | No change of formation or player positions during a match | Yes [GK] | FR-PA-039 fixes formation per match (positioning-ai/section-2.md:57) | Locked at frame 0 (`ME:1585-1602`); requested ≠ effective | DEFERRED | Major once TAC-03 lands | M–L | Depth |
| TAC-15 | No tactical identity for AI clubs: profile, preferred preset, continuity | Managers have identities [GK] | #26 has 3 archetypes; draft proposes `clubId % 3` (`DP76:598-600`) | None in careers | NO-OWNER | Moderate | S placeholder; M real | Placeholder with TAC-02; real one in Club AI spec |
| TAC-16 | AI ignores the opponent, its squad and events | Reactive [S1, S2] | Deferred #26 §7.1, 7.2, 7.5; FR-TP-008 forbids reading the opponent | Score + clock ladder only (ManagerAdaptation.cs:141-168) | DEFERRED | Moderate | M | Depth; event triggers first |
| TAC-17 | Quick-sim ignores tactics | Unconfirmed: sources only say quick results use reputation and ability [S5] | #30 §3.4.1 rating only | `SL:1912-1918` | EXCLUDED | Minor | M | **Accept** for non-managed fixtures |
| TAC-18 | No tactical familiarity | Yes, up to three tactics [S6] | Vision only (master-vol-3-club-operations.md:795); inactive hook in #2 (agent-movement/section-3-2.md:120) | None | NO-OWNER | Moderate | M | Later; not before tactics are balanced |
| TAC-19 | No opposition report or match preparation | "Next Match Preparation" [S6] | None. #32 mentions neither; #26 §7.4 leaves preset visibility open | Next fixture only | NO-OWNER | Moderate | S basic; L full | PM-3 basic version; full in Depth |
| TAC-20 | No opposition instructions | Yes [S6] | #21 §7.3 deferred | Man-mark field exists but unread | DEFERRED | Minor | M | Later |
| TAC-21 | No team talks | Yes, before/during/after with tones [S6] | None. #46 talks are one-player, world-tick only (FR-NW-021); #33's morale→match path is deferred (FR-HS-023) | None | NO-OWNER | Moderate | M | Depth, after morale affects matches |
| TAC-22 | No touchline shouts | Removed at FM26 launch, restored in 26.1.0 after backlash [S7] | Named once, deferred: #21 §7.3 | None | NO-OWNER in practice | Minor | S–M | Later; fold into TAC-21 |
| TAC-23 | No assistant advice | Dugout insights, more in FM27 [S8] | #34 has HeadCoach, HeadPhysio, ChiefScout; no assistant, no advice output (staff-backroom/section-2.md:16) | None | NO-OWNER | Moderate | M | Depth; rule-based tips need no staff entity |
| TAC-24 | No delegation / "finish this for me" | Assistant takes charge via holiday; in-match "Instant Result" reported pre-launch [S9] | Draft DC-02..DC-04 | Today's Home resolution already is an unattended match | DEFERRED | Moderate | S neutral version; L staffed | Ship neutral version with TAC-03 |
| TAC-25 | No saved user tactics | Several slots [S6] | #26 disk-preset loader is developer-facing | `TacticPresetFileLoader` unused by the client | DEFERRED | Moderate | S | PM-3, with TAC-01's stored tactic |
| TAC-26 | Set-piece takers are data without effect | Full set-piece tools [GK] | Flags in #21; execution out of scope | `SetPieceRoles` never read | NO-OWNER | Major | — | Counted by the set-piece area; do not double-count |
| TAC-27 | Tactical impact at match level is unmeasured except formation/Duty | "Tactical Effectiveness" in FM27 [S8] | Vision: 20%+ stat variance (master-development-plan.md:1274) | `MatchEngineTacticTests` prove routing, not football effect; the only outcome evidence found covers formation/Duty | NO-OWNER | Major | S–M | **Before** exposing dials |
| TAC-28 | Tactics cannot be explained to the player | Visualiser, four views [S3] | #37/#48 partial | Report totals only | DEFERRED | Moderate | M | Depth, with match event stream |

## 3. Enablers

| Enabler | Needed by | Exists? | Who should own it | Duplicate-effort risk |
|---|---|---|---|---|
| **Stored club tactic** (one per club, saved, changed by command) | TAC-01, 02, 15, 25; #34/#54 identity; Club AI | No. `MatchSetup` holds one in memory only | #30 container; #21 value type; Club AI spec supplies AI rows | **High.** #30, #38 screen, #54, #26 and D-P7-6 could each add a store. One block, managed row first, shaped for all clubs |
| **Fixture tactic boot step** (one place that sets tactics and manager mode for watched and headless matches) | TAC-01, 02, 03 | Yes for PM-1 (MatchSession.cs:120-155), no for career | #30 `BootFixtureEngine` | High. Two boot paths already differ: PM-1 omits entry fatigue, career omits tactics (`DP76` P-06) |
| **Unattended-side match policy** (tactics + subs) | TAC-04, 16, 23, 24; injured-player replacement #41; delegation #34 | Half: ladder built, no subs | **#26**, with staff supplying only a profile | **Very high.** AI opponent, delegated coach, "finish for me", injury replacement and keeper injury (match-flow §6.7) are the same policy |
| **AI-club decision owner / manager identity** | TAC-02, 15, 16; #31, #42, #45, #54 | No | Club AI (#55) for who; #26 for how he behaves in a match | High. #26 §7.6 points to "Living-World/human-systems"; #34 leaves AI clubs unstaffed (FR-ST-011) |
| **Granular positions + suitability** | TAC-05..07, 09, 10, 14; #28, #31, #32, #42, #47 | `RoleId` in #12 only | **#27** data; one shared "fit for role" rating | **Very high.** Selection, transfer price, scouting, regens and AI recruitment each need the same rating |
| **Lineup selection input** (chosen XI + bench, validated) | TAC-05, 09, 25; #36 call-ups, #41, #44, squad rotation, promises | No; one automatic walk | #30 command, `LineupSelector` as fallback | High. Season records already derive from the boot site (`SL:2077-2082`), so one seam suffices |
| **Prepared-round split** (Begin / Complete) | TAC-03, 05, 21; cups #43 | No; designed in `DP76` §7–8 | #30 | Medium. #43 also changes round driving; combine (`DP76` P-09) |
| **Morale → match effect** | TAC-21, 22; #33, #35, #46 | Deferred | #33 via #27 projection | High: talks, press and man-management all assume it |
| **Match event stream** (shots, passes, tackles) | TAC-16, 19, 23, 27, 28; #37, #48 | Goals, cards and subs only | #17 with the engine | High; owned by the statistics area |
| **Rule-based insight generator** | TAC-19, 23, 28; #32, #46, #48 | No | One host-free assembly reading #37/#30; #34 later adjusts quality | Medium: #46, #48, #34 could each author tips |
| **Match-level tactic test bench** | TAC-08, 11, 12, 13, 27 | Partly: C0–C9 matrix | #19 with #21 | Low; reuse the C0–C9 method |

## 4. Ownership conflicts, contradictions, stale text

1. **#30 v code.** FR-SN-013b (MUST, human tactical influence) is unmet; I found no open-issues entry recording it. The parked draft does record the opponent half ("Current headless career opponents are inert", `DP76` "Adaptive-opponent implementation consequence").
2. **Wiring backlog W7 reads "WIRED"** (docs/tracking/match-engine-wiring-backlog.md:602-610) but is true only for `MatchSession`. The draft's own P-13 asks for this correction.
3. **D-11's unlock condition is wrong for its purpose.** It waits for "#34 ships". Approved #34 has no assistant or coach list, neutral staff until T3, and projections with no matchday policy (staff-backroom/section-7.md §7.1). `DP76` §7.7 itself says FR-ST-003 must first be amended and #26 must gain a substitution policy. Landing #34 exactly as approved unlocks nothing.
4. **Circular manager personality.** #26 §7.6 → Living World/human systems; #22, per the established list, records only; #34 → AI clubs unstaffed; the draft → `clubId % 3`. Nobody owns it.
5. **Medical v selection.** The draft gives #41 `CanStart`/`CanEnter`; approved FR-MD-023 says #41 owns no selection logic (`DP76` P-02).
6. **Shouts and talks fall between specs.** #21 defers "touchline-shout/morale interactions"; #46 is world-tick only; #33 publishes nothing to matches; #35 is press.
7. **Stale: #26's "no producers exist"** for goal/card/substitution triggers (tactical-presets/section-1.md:18, section-7.md §7.2). The engine now emits all three (`ME:1967, 6285, 6699`).
8. **Stale: #21 §7.3** still defers "AI-manager tactic selection"; #26 owns and implements it. #21 §7.1 likewise describes consumers as stubs.
9. **#38 table row "Tactics screen: buildable, no gate"** is true only for a live match. In a career there is no stored tactic to write to.

## 5. New findings and corrections

1. **Dead tactical dials (not in the established list).** Searching production code outside loaders, serializers and client copying:
   - **Never read by the match:** `TransitionLost`, `TriggerPressMask`, `TimeWasting`, `CrossTendency`, `MarkTargetEntityId`, `SetPieceRoles`. Time-wasting and set-piece duties are deliberate T4 deferrals; the trigger mask, transition override and man-marking are approved MUSTs.
   - **Partly dead:** `TransitionWon` acts only on build-up suppression (`ME:6872`), so does nothing at the default `BuildUpStructure.None`. `FocusPlay.ThroughMiddle` equals `Mixed` (src/attacking-ai/TacticTranslation.cs:29-35).
   - **Mentality** should also select the attacking style (#21 §3.2), but the engine hard-codes `StyleProfile.Possession` (`ME:1110`). It changes only risk and line height.
   - **AI presets are hollowed out.** Gegenpress loses its counter-press, Counter-Attack its counter trigger, Park the Bus its time-wasting (TacticPresetLibrary.cs preset rows). Turning on TAC-02 yields milder variety than the names promise.
2. **"Built" overstates tactics.** #21 and #26 are live for the demo, not for a career.
3. **AI substitutions are absent in every mode**, not just careers.
4. **Score never influences team shape:** `scoreDiff: 0` is hard-coded (`ME:3922`).
5. **FM26 dropped duties.** The hardest blocked control (all-Attack 2.25–2.61×) is one the genre leader removed. Retiring player-facing Duty may be cheaper than balancing it.
6. **FM26 shouts evidence cuts both ways:** simple commands, yet their removal caused enough backlash to reverse it.
7. The brief's "formation/Duty blocked" is right, but the block covers *only* those two. Mentality, tempo, width, passing, pressing, engagement line and defensive line are not blocked.

## 6. Order, and rules that would change

**Is staff #34 truly necessary for playing career matches? No.** The draft needs staff for the picker, the named delegate and the finish-by-coach exit. Kickoff, ticking, player commands, observation and commit do not. Staff entered because normal exit was defined as delegation (DC-04/DC-Q3). A neutral "finish the match with your current tactics" matches what Home resolution already does and invents no person, so it respects the no-fictional-staff rule.

**The owner explicitly said not to bring forward a small #34 slice and deferred both parts together. These slices avoid #34 altogether, but slice D still contradicts D-11 and needs the owner to reopen it. Slices A–C do not make matches interactive; B does change career opponents, a point settled inside a parked draft, so confirm it.**

| Slice | Content | Needs | Size |
|---|---|---|---|
| **A. Tactics before Home resolution** | Stored managed tactic, command, simple screen with unblocked dials, one boot step | TAC-11 audit so dead dials are hidden; season-save format change (allowed, D-10) | M |
| **B. AI opponents on** | `ConfigureManager` + `ApplyKickoff` in `BootFixtureEngine`; fixed club→profile map | Re-anchored digests; quick-sim check (known mismatch, D-17) | S |
| **C. Substitution policy** | Fatigue, score and later injury driven, both unattended sides | #26 amendment; eligibility for suspended/injured bench players (`DP76` P-01, P-02) | M |
| **D. Interactive career match, no staff** | Begin/Complete round, away-side fixes, final commit, neutral finish-and-exit | `DP76` §7–8 minus delegation; full re-review | L |
| **E. Staff delegation** | Named coach supplies C's profile | #34 T3 + amendments | L |

Ship A and B together: with A alone the player attacks passive opponents; with B alone he cannot answer. C before D. A manual XI (TAC-05) fits between B and D and works with Home resolution too. TAC-27 belongs inside A.

**Then:** TAC-08 → TAC-09 → TAC-07 → TAC-14 → TAC-12. More formations multiply an unexplained distortion, so do not add any first.

**Rules to amend:** #30 FR-SN-013b (state the pre-kickoff form; add a selection input) and KD-9/FR-SN-012 for D; #26 KD-3 and FR-TP-006 (event triggers), FR-TP-017, plus new substitution requirements; FR-TP-008 only for TAC-16; #12 FR-PA-039 for TAC-14; #27 KD-4 for TAC-10; #41 FR-MD-023 or a #30 rule. FR-ST-003 only for E.

**Not worth FM parity:** 72 roles, opposition instructions, tactics inside quick-sim, multi-slot familiarity, and a full touchline-gesture system.

## 7. Owner decisions needed

1. **Reopen D-11?** Keep waiting for staff, or approve slice D with a neutral finish-and-exit and add named coaches later. *Recommend: reopen.*
2. **Approve slices A + B** as the first work after PM-2 acceptance (they alter career results, so not mid-acceptance).
3. **Reopen DC-07 (automatic XI)?** Choosing the team is the most basic management act. *Recommend: manual XI in PM-3, auto-pick as fallback.*
4. **Duty:** balance it, or drop it as a player control as FM26 did? *Recommend: drop from the player surface, unblock formation separately.*
5. **Who owns AI manager identity:** the proposed Club AI spec, with #26 limited to in-match behaviour. *Recommend: yes.*

## 8. Not checked / uncertain

- No tests or matches run. Goal ratios are recorded evidence (Nov 9–24, 2026, six seeds, non-certifying Linux). The cause of the formation/Duty effect is undiagnosed.
- Match-level effect of the other dials and of the five presets: no outcome evidence found (searched docs/tracking/evidence for "preset"; listed the match-engine tests). They could distort scoring too.
- "Never read" rests on text searches for the property names in src/, excluding tests, loaders, serializers and client copying. Reflection or indirect use was not excluded.
- Sent-off reorganisation, fatigue realism and in-match injuries belong to other areas and were not examined.
- FM: whether tactics affect quick results, and FM27's "Tactical Effectiveness", were not resolved. FM27 claims are partly pre-release. Role count (72) varies by source.
- Sizes are relative judgements.

## 9. FM sources

- S1 https://www.footballmanager.com/features/match-ai-and-animation (FM23 AI managers)
- S2 https://www.fmscout.com/a-can-the-football-manager-ai-figure-out-your-tactic.html (fan, 2018)
- S3 https://www.footballmanager.com/fm26/features/possession-out-possession-fm26s-new-tactical-evolution ; https://www.passion4fm.com/fm26-tactics-creation-beginners-guide/
- S4 https://allthings.how/fm26-tactics-explained-dual-formations-roles-and-the-new-meta/ ; "Football Manager 26: all player positions and roles explained" on the frvr.com blog, a page that was gone by December 28, 2026 (search summary did not say which guide carries the 72 count)
- S5 https://www.fmscout.com/a-how-to-increase-realism-in-fm22.html ; https://fmprojects.substack.com/p/attention-to-detail
- S6 https://www.footballmanager.com/node/1067 ; https://www.footballmanagerblog.org/2024/10/opposition-instruction-tips-football-manager.html ; https://community.sports-interactive.com/manual/football-manager-2020/playing-a-match-r570
- S7 https://www.operationsports.com/shouts-are-coming-back-to-fm26-after-player-backlash ; https://www.operationsports.com/understanding-shouts-in-fm26-and-how-they-affect-your-team
- S8 https://www.footballmanager.com/fm27/features/fm27-tactical-tweaks-and-match-engine-upgrades ; https://realsport101.com/article/football-manager-27-deep-dive-reveals-major-match-engine-and-tactical-overhaul
- S9 https://ingenuityfantasy.com/?p=11116 ; https://www.inkl.com/news/football-manager-26-adds-instant-result-option-for-matches
