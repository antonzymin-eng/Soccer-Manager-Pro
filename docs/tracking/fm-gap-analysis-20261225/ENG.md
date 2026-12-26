# ENG — Match engine realism (open play)

Scope: open play only. Set pieces, penalties, stoppage time and match statistics are dependencies here. Path shorthands: OI = `docs/tracking/open-issues.md`, WB = `docs/tracking/match-engine-wiring-backlog.md`, CC = `docs/tracking/close-chance-creation-design.md`, ME = `src/match-engine/MatchEngine.cs`. All measurements are recorded evidence with dates. I ran nothing.

## 1. Verdict

The engine has more depth than its results show. Ball flight, perception, utility decisions, tackles, marking and keeper states are all live, but a watched match is not yet believable football. A player would see about 10 goals a match, an empty penalty area, crosses that never work, bodies falling about 30 times a minute, and players circling fixed spots.

Most of this is not calibration. It is a few live defects and three missing pieces: runs that move a player, passes into space, and control of a high ball. **The largest known goal-rate cause is already found.** Keepers rush at long shots instead of diving. An experimental veto cut goals from 9.33 to 3.92 a match (12 seeds, Dec 9, 2026; OI:153). That fix is parked in the depth phase.

In-match fatigue also contradicts its approved spec, and I found no issue recording that.

## 2. Gap table

Football reference: 2.93 goals/match, 2024-25 [S1]; at least 27.6 shots/match, 2023-24 [S2]; about 22 fouls, 3.5 yellows (repo's own target, OI:771).
Kind: **D** = live defect, **W** = unwired consumer, **C** = calibration, **M** = missing model.

| ID | Gap (kind) | FM does | Our approved design | Built / live today | Class | Severity | Size | Recommend |
|---|---|---|---|---|---|---|---|---|
| ENG-01 | Keepers rush at shots from beyond 16.5 m and cannot dive (D) | Keeper reactions still being patched after FM27 release [S3] | `docs/tracking/gk-rush-trigger-design.md` §2.3 relied on a veto that does not cover the range | Live. Rushing on 583 of 848 shots; those convert 0.336 vs 0.068 (OI:153) | DEFECT | Critical | S | Close-now |
| ENG-02 | Goals ~10/match, ~29% of shots scored (D+C) | Believable scorelines [GK] | KD-W1 freezes tuning until wiring is complete | 9.63 goals from 33.4 shots with marking on (Nov 24, `docs/tracking/evidence/w13-flip-remeasurement-20261124/README.md`). Career run: 108 for, 315 against in 38 (roadmap:720-722) | DEFECT | Critical | M | Fix ENG-01, re-measure, then Depth |
| ENG-03 | Nobody enters the box (M) | FM27: smarter off-ball runs, blind spots, less crowding [S4] | #12 slots cannot reach the box at any legal value (CC:389-414) | Box empty of attackers in 95% of sampled final-third strides (Dec 16, `docs/tracking/evidence/collision-grounded-review-20261216/README.md`) | DEFERRED | Critical | M | Depth, first |
| ENG-04 | Off-ball run AI moves nobody (W) | As above | #15 §7.1 `docs/specs/attacking-ai/section-7.md:13-31` | #15 computes runs each stride; `HasAttackIntent` is written (ME:4015) and read by nothing | INERT | Critical | M | Depth, first |
| ENG-05 | No pass into space (W+M) | Through balls and crosses to runners [GK] | #8 §3.1.3 offers one pass per visible teammate (WB C4) | Executor path exists (`src/pass-mechanics/PassExecutor.cs:578`); no producer | UNBUILT | Major | M | Depth, after 03/04 |
| ENG-06 | No ball above 0.5 m can be controlled (M) | Chest, thigh, volley control [GK] | "Higher ball is a Heading event, not Stage 0"; #4 §7 defers body parts | Hard gates at ME:6489, 6950, 7107 | DEFERRED | Critical | L | Depth |
| ENG-07 | Headers almost never happen (D+M) | Regular aerial duels [GK] | #10 approved; #8 HEADER choice blocked (WB W9) | 3 executed headers in 6 matches (Dec 8, `docs/tracking/header-reachability-441-counters.md:1045-1049`). Keeper-vs-header duel built but never reached | INERT | Major | L | Depth |
| ENG-08 | Crosses and lofted passes rarely complete: 1% each in the final-third sample, 4% and 3% over whole matches (result of 03-07) | Working wing play [GK] | — | Final-third sample: ground 54%, through ball 26%, lofted and cross 1% each ([extract](../evidence/collision-grounded-review-20261216/final-third-extract.txt)). Whole matches: crosses 49 of 1,092, lofted 59 of 2,145 ([six-match census](../evidence/collision-grounded-review-20261216/foul-per-seed.tsv)) | DEFECT | Critical | — | Closes with 03-07 |
| ENG-09 | Mass collision knockdowns (D+C) | Falls are rare events [GK] | #3 fall model; carrier-strength rule not built (OI:177) | 2,899.5 per match, about 32 a minute; ~88% are not in a ball contest (Dec 16 review) | DEFECT | Critical | M | Close-now |
| ENG-10 | Players orbit their slot; tiny spread (D, then C) | Role-shaped heatmaps [GK] | `ActionDispatcher.cs:253` sends WalkTo with no arrival rule; slot range ±12 m | 11.5-12.2 km each, keepers included; spread 2-7 m along the pitch (OI:320-322) | DEFECT | Critical | M | Close-now (orbit), Depth (range) |
| ENG-11 | Fatigue has no 90-minute arc and ignores Stamina (D) | FM27: Stamina drives condition decline; substitutions matter more [S4] | FR-6: drain "slowly", scaled by Stamina (`docs/specs/agent-movement/section-1-2.md:195`); 0.000185/s (`section-3-1-part-2.md:372`) | Jog drains 0.002/s, walk *restores* 0.001/s (`AgentMovementConstants.cs:141-150`); no Stamina read (`AgentMovementSystem.cs:636-683`) | DEFECT | Major | S | Close-now |
| ENG-12 | No injury can happen in a match | In-match injuries force changes; ~0.6-0.75 per team per match in one FM18 fan estimate [S5] | #41 only draws daily; deep tier reads `MatchLoad.HardContacts` later (`docs/specs/injuries-medical/section-7.md:26,42`) | `SubstitutionReason.Injury` exists; nothing raises it | NO-OWNER | Major | M | Depth |
| ENG-13 | Dribbling is not take-on play (M) | FM27 adds feints, elasticos, heel chops [S4] | #8 direction scan; tackle duel uses Dribbling and Balance (ME:4489-4495) | Carrier often runs where he faces. A goalward fix stalled play and was refused (`OptionGenerator.cs`, ERR-008-024) | DEFECT | Major | L | Depth, after 03/06 |
| ENG-14 | Press does not steer anyone (W) | Coordinated press [GK] | #12 `PressOverride` (`docs/specs/positioning-ai/section-7.md:37`) | Presser within 3 m of the carrier in 0.5 of ~310 episodes (Aug 12, WB C9). Individual PRESS still works | INERT | Major | M | Depth |
| ENG-15 | Formation and Duty change scoring too much (C) | Tactics as trade-offs [GK] | Player control blocked (OI:263) | Changed side: F4231 ×1.9, all-Attack ×2.25-2.6 goals (Nov 24) | DEFECT | Major | M | Depth, after 03/10 |
| ENG-16 | Too few fouls and cards (C) | Referee variety [GK] | `foul-card-w3-w9-preregistration.md` | 7.0 fouls per match (42 in 6 matches), with 7 yellows and 1 red in total (Dec 16) | DEFECT | Moderate | S | Depth, after 09 |
| ENG-17 | Engine and quick-sim disagree (C) | Fast engine for background games, selectable detail [S6] | D-17 accepts it; KD-7/KD-8 | ~10 vs ~2.7 goals. Refit fails on the 6.0 clamp (`docs/tracking/round-resolution-corpus-pm2-check.md`) | DEFERRED | Critical in career | M | Depth; improves with 01 |
| ENG-18 | Quick-sim, selection and engine value different things (M) | Position-weighted ability [GK] | KD-7 fixes the rating as an XI mean | Rating averages all 31 attributes (`SquadRating.cs`), so goalkeeping counts for a striker | DEFECT | Moderate | S-M | Depth |
| ENG-19 | Marking, Concentration and Teamwork do nothing on the pitch (W) | Every shown attribute matters [GK] | "RESERVED" (`src/player-database/PlayerAttributes.cs:84-91`) | No engine reader | NO-OWNER | Moderate | S | Depth |
| ENG-20 | No real home advantage; possible false one (D+M) | Home advantage [GK] | Quick-sim constant 0.4996 only | Engine slot 0 led by +1.92 goals. After ERR-008-030, 8 pairs gave −0.19; still open (OI:139-143) | NO-OWNER | Moderate | S | Depth |
| ENG-21 | No weather or pitch wear (W+M) | Pitch and weather affect play [S7, fan sources] | #1 §7.1.1/7.2.2, #7 §7.2.1 wait on an unwritten "WeatherSystem" | Hooks exist; engine passes dry grass, no wind (ME:5708, 5761) | NO-OWNER | Moderate | M | Later |
| ENG-22 | Form, morale and personality never reach the pitch (W) | Morale and traits affect play [GK] | #33 deferred, via #27 only (`docs/specs/personalities-morale-dynamics/section-1.md:76`) | `PerformanceContext` always neutral (ME:1570) | DEFERRED | Moderate | S after #33 | Depth |
| ENG-23 | Keeper handling is a lottery; parries go back to attackers (D) | Keeper quality visible [GK] | #11 §3.4.5 | Handling quality is blind to contact geometry; parked until rush data exist (OI:767) | DEFECT | Moderate | M | Depth, after 01 |
| ENG-24 | Too slow for background matches | 5 detail levels per competition [S6] | roadmap C1:282 calls it infeasible | 34.6 s per match on Linux, ~94 s on the Unity host (Dec 9-10, OI:341-343) | EXCLUDED | Minor | XL | Accept |
| ENG-25 | Dismarking, build-up and rotations never seen (built, off) | Runs and rotations by default [GK] | #23, #24, #25 default Off | No preset turns them on (`TacticPresetLibrary.cs`) | INERT | Moderate | S | Depth, after 03/04 |
| ENG-26 | No advantage rule; no outfield handball or referee variety | Present in FM [GK] | No spec mention found | None | NO-OWNER | Minor | S-M | Later |

Not worth chasing: elastico-level tricks, altitude, dynamic mid-match weather, fog and stadium wind. FM's 3D animation quality is not an engine gap.

**Reading the counterfactual with care.** The ENG-01 veto was broad: it also stopped rushes at hard passes. It raised shots from about 34 to 45 a match, against 27.6 in football. So ENG-01 fixes conversion and exposes excess shot volume. The test predates ERR-008-030 (Dec 16).

**Fatigue arithmetic (mine, from constants; not measured in a match).** From full, continuous jogging empties the pool in 500 s, where the spec says 5,400 s. Any player jogging less than about a third of the time never tires (ignoring sprints). Pre-match tiredness from training is erased by at most 1,000 s of walking. The ENG-10 orbit sits at the walk/jog boundary (2.2 m/s), so the two defects interact.

## 3. Enablers

| Enabler | Needed by | Exists? | Owner | Duplicate-effort risk |
|---|---|---|---|---|
| **Movement-target override channel** (runs, marks, press and set-piece spots reach the MOVE decision) | ENG-03, 04, 14, 25; #12, #13, #14, #15, #23, #25; future set pieces | Partly: marking has it (`HasMarkTarget`, tracking command) | #8 for the field, #12 for composition order | **High.** #12 reserves separate `PressOverride` and `RunIntent` layers, #15 wants a field in #8, and set pieces would add a fourth. Generalise the marking path once |
| **Arrival braking on ordinary moves** | ENG-10, 11, 16 | Yes, for tracking commands only (OI:324) | #2 and #8 | Medium. Orbiting, fatigue and distance covered are one fix order |
| **Aerial ball control and contest** | ENG-06, 07, 08; set-piece spec; keeper crosses #11 | Keeper duel built, dormant (WB W3) | #4 for control, #10 for headers | **High.** The set-piece spec needs exactly this. Corners built first would be decorative |
| **Pass-to-a-place candidate** | ENG-05, 08; set-piece delivery; #24 patterns | Executor only | #8 | High. Open-play crosses and corners need one generator |
| **Player height** | ENG-07; set pieces; scouting; generation | No. Hitbox is derived from other attributes | #27 | Medium |
| **Match event stream (shots, passes, saves)** | #37 statistics, xG, commentary, ENG-02 diagnosis | **Yes, contrary to the brief** (§5) | #17 and producers | High if someone builds new producers |
| **In-match injury trigger** | ENG-12; #41, #30, substitutions, #34 | No | #41 decides, engine raises | Medium. #41 and the collision spec §7.3.1 each describe half |
| **Match conditions record** (weather, pitch, venue, crowd) | ENG-20, 21; #1, #7, #48, #51, #53, #40 attendance | No | New small spec, or #30 fixture data | Medium. Two specs assume an unwritten "WeatherSystem" |
| **Form and morale modifier** | ENG-22; #33, #35, #46 | Neutral hook, movement only | #33, through #27 | Medium. `PerformanceContext` (#2) and the #27 projection are two rival routes |
| **Position-weighted player rating** | ENG-18; transfers value #31, selection, scouting #32, AI clubs | No, flat mean | #27 | **High.** Every management system will otherwise write its own |
| **Fast match model with tactics, scorers and load** | ENG-17; #26, statistics, awards, AI clubs | Scoreline only | #30 | High |
| **Mirrored squad-swap measurement harness** | ENG-01, 02, 09, 15, 16, 20 | Yes, several instruments | #19 | Low |

## 4. Ownership conflicts and stale text

1. **Off-ball runs.** #12 §7.4 has #15 writing a slot offset, #15 §7.1 has #8 reading a target. Code implements neither. Pick one.
2. **#15 calls itself "inert specification"** until three conditions clear, yet the engine runs it every stride and discards the result.
3. **#2 spec against code (ENG-11).** Rates, recovery while walking and the Stamina formula all differ. I found no ERR: `AEROBIC_DRAIN`, `AerobicDrain` and "aerobic drain" appear in `docs/` only in the spec line itself.
4. **#37 §1.4 is stale** (§5).
5. **Reserved attributes.** `PlayerAttributes.cs:84-85` says no spec reads Tackling; the tackle duel does (ME:4490).
6. **S0 setup** records `GkHeadingEnabled = false` (`docs/design/ux-s0-pm1-journey.md:1148`), but `MatchSession.cs:136` only ever turns it on, and the engine default is on (ME:1061). The flag has no effect.
7. **Weather.** #1 calls it Stage 1 in one place (§7.1.1, wind) and Stage 2 in another; no spec owns it.
8. **`RoundResolutionModel.cs` header** still says "a Stage-0 match never sets the ball in motion". That has been false since the August fit.
9. **Lane limit.** `FR-PA-027` (at most three per lane, a MUST) has no enforcement (CC:470).

## 5. Corrections to "Established already"

- **"Engine publishes no shot/pass/tackle events" is wrong for shots and passes.** `PassAttemptEvent` and `ShotExecutedEvent` are Tier A structs, and the so-called stubs forward to the real event bus (`src/shot-mechanics/EventBusStub.cs:25-26`, `ShotExecutor.cs:551`, `src/pass-mechanics/PassExecutor.cs:536`). The engine already consumes pass events (ME:1189). Goalkeeper saves, claims and rushes and executed headers publish too. Tackles have no event type that I found, and pass *completion* is not an event. #37 is therefore blocked mainly by its own text, not by the engine. The statistics agent should confirm this against the ledger tap.
- **"~10 goals/match" is accurate but incomplete.** One defect accounts for much of it in the experiment. D-17 defers recalibration but explicitly does not close defect fixes (OI:153).
- **"No height" is right**, but #2 derives a 1.65-1.95 m hitbox height from other attributes (`section-1-2.md`, FR-7). A real height field must replace it.
- **New: career engine matches have no tactics and no AI manager.** `SeasonLoop.BootFixtureEngine` (`src/season-save/SeasonLoop.cs:2095-2121`) only sets squads and entry fatigue. Both teams play neutral 4-4-2, and I found no substitution, tactic or manager call in `src/season-save`. The kickoff-preset fix (WB W7) applies only to `MatchSession`.

## 6. Order and rules that change

**Step 1, defects, allowed under KD-W1:** ENG-01; ENG-10 orbit; ENG-11; ENG-09. Re-measure after each, and prefer them before any formation unlock. ENG-10 before ENG-11, because the orbit sets how much players jog. ENG-09 must also precede using `HardContacts` for injuries, or the contact counts will be meaningless.

**Step 2, chance creation as one package:** defensive block drops deeper first (otherwise attackers in the box are always offside, CC:389-414), then box occupation with the shared override channel, then aerial control and headers, then pass-to-a-place, then dribble direction. Goalward dribbling alone was tried and stalled play.

**Step 3, one calibration:** fouls, shot volume, marking distance, formation effect, then one quick-sim refit. Doing the refit earlier means repeating a 198-match capture.

Set pieces should start after aerial control. Home advantage and weather come after step 3, since both are small effects that would be invisible now.

Rules to amend: #8 §3.1.3 (candidates), §3.2.6 (MOVE) and the `ActionType` size limit (D-06); #15 FR-AT-033; #12 §3.2.1 and `FR-PA-012` ordering; #4 control height; #2 FR-6 or its code; #11 rush precedence; KD-7 `LambdaMax`; #37 KD-1.

## 7. Owner decisions needed

1. **Bring ENG-01 forward from the depth phase?** I recommend yes. It is small, already reproduced by a failing test, and it narrows the PM-2 scoreline mismatch. Cost: digests change and PM-2 host evidence must be rerun.
2. **Which knockdown direction for ENG-09:** treat the base fall rate first (my recommendation, since ~1,900 a match predates marking), or limit marking while a pass is in flight.
3. **D-06**, the action-type encoding that blocks chosen headers. Set pieces will hit it too.
4. **Should the engine have deliberate home advantage?** The quick-sim does, so the two will never agree without an answer.
5. **Who owns match conditions** (weather, pitch, crowd).

## 8. Not checked / uncertain

- No match was run or watched. "Visible" is inferred from recorded counts.
- Fatigue conclusions come from constants. No recorded end-of-match energy distribution was found.
- Most counts use 6-48 seeds on non-certifying Linux. Pressing arrival (ENG-14) dates from August, before marking and possession changes.
- The size of the ENG-01 effect on today's code is unmeasured.
- Individual attribute sensitivity: I found team-strength evidence (±6 rating gives about +11/−8 goals), but no one-attribute-at-a-time test. One is worth adding.
- FM's official pages could not be opened from here; FM claims come from search extracts, and several mechanics are [GK]. FM weather and injury sources are fan guides.

**Sources**
[S1] https://www.premierleague.com/news/4316617 (as reported in search results) ·
[S2] https://www.premierleague.com/news/4031506 ·
[S3] https://games.gg/news/football-manager-27-update-27-1-0/ ·
[S4] https://www.footballmanager.com/fm27/features/fm27-tactical-tweaks-and-match-engine-upgrades and https://khelnow.com/gaming/football-manager-27-reveals-major-engine-upgrades-tactical-tweaks-gameplay-improvements-202610 ·
[S5] https://www.fmscout.com/a-fm18-tips-understanding-injuries.html ·
[S6] https://www.fmscout.com/detail_level.htm (FM19-22 era) ·
[S7] https://www.fmscout.com/a-pitch-perfect-fm-guide-to-pitch-dimensions.html and https://community.sports-interactive.com/forums/topic/566637-want-to-compile-a-list-of-factors-that-determine-the-match-result
