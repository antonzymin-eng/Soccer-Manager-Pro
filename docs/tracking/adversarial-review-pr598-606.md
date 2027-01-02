# Adversarial review of PRs #598 to #606

**Created:** December 30, 2026 · **Version:** 1.1\
**Purpose:** Records round 1 of an adversarial review of all work merged in PRs #598 to #606, with the location and proposed fix of each finding.\
**Status:** FINDINGS ONLY. This document fixes nothing, files no `ERR-` entry and adds no open issue. It authorizes no work.\
**Reviewed at:** `9294da9bf` (merge of PR #606). Range base: `2bda4cc01`.\
**Re-checked at:** `d9095190` (merge of PR #607), January 2, 2027. Locations and line numbers are for this commit.

**Result: the range does not pass. 58 findings are open: 2 High, 25 Medium, 31 Low.** Round 1 reported 62. PR #607 resolved three, and one was wrong.
No finding breaks a career or a match today. Both High findings are in PM-3 designs, not in shipped code.

## What the re-check changed

| Change | Findings |
| --- | --- |
| Resolved by PR #607 | M9, L13, L15 |
| Withdrawn: wrong when it was written | L30 |
| Partly fixed by PR #607 | L14, L19, L28 |
| Larger or stronger after PR #607 | M10, M11, M12 |
| Still open, no change in substance | All others, both High findings included |

**This is not a review of PR #607.** It checks the findings below against the code after that merge. PR #607 changed 172 files, and its own changes have not
been reviewed here.

## How it was done

- Eight independent reviewer subagents each read one slice (A to H, listed under *Scope reviewed*) at its current state. None had written the work.
- The orchestrating session merged duplicates and checked the High and Medium findings against the source. It re-ran the key probes for H1, H2 (in part), M1 and two of the 21 removals in M4.
- **"Confirmed"** or **"reproduced"** in a finding refers to that second check. A Low finding without either word is as its reviewer reported it.
- The re-check compared every location with the new commit and gave a second check to most of the Low findings that had none. That is how the error in L30
  was found.
- **[design]** marks a finding in a design document with no code behind it. **PRE-EXISTING** marks a defect that was there before PR #598.
- A finding against approved specification text still needs its `ERR-` entry when it is fixed.

## High

- **H1 · [design] Rating and clubs designs use different scales** — `docs/tracking/position-rating-design.md:73,96; clubs-and-transfers-design.md:53,59,61,166`. The rating design puts an average starter at about 11.6. The clubs design prices everything with 10 = average starter. Re-running the market model on the rating scale raises clubs in trouble from 0.9% to 34.0% of club-seasons (design limit: under 5%). Map clash 19 plans a re-run of the youth model only. (slice H; reproduced by the orchestrator)
  *Fix:* State in #27 the average rating of a created player and of an average starter, express every "10" and "450" relative to it, and re-run the market model before map step 7.
- **H2 · [design] First youth intake is refused at every club** — `docs/tracking/youth-growth-facilities-design.md:73-80,105; docs/specs/youth-academy-intake/appendices.md:48`. Groups start full at 24, six players arrive March 1 to 20, and nobody ages out until June 30. #42 refuses intake into a full group. The model adds the intake after releases, so its "no group passed 24" does not test the design. With the cap enforced, the reviewer measured 14% of arrivals refused over 30 seasons. (slice H; confirmed from text and model order)
  *Fix:* Set ACADEMY_COHORT_CAPACITY to 30 in step Y3, add it to the amendment table, and correct line 105 and the model order.

## Medium

- **M1 · ERR-003-013 draw rule has no test** — `src/collision-system/tests/CollisionSystemTests.cs:404; docs/specs/collision-system/section-5-part-1.md:365`. The spec says a failed fall sets a stumble and keeps one draw per active agent, and ticks the row as covered. Restoring the old extra draw in CollisionResponse.cs leaves the suite at 44 passed, 0 failed. An extra draw shifts every later pair in the pass, which breaks replay. (slice D; reproduced)
  *Fix:* Run one response beside a cloned RNG. Assert the final RNG state, that agent 1 draws first, and that stumble == !fall in the fall band.
- **M2 · PM-2 driver check passes with key parts of the driver broken** — `tools/pm2-acceptance/driver-check/Harness.cs.txt:151-152`. The nested-list case asserts failures >= 0, which is always true. At driver v2.12, five deliberate faults in the driver still print HARNESS OK: a standings check that does nothing, only the innermost list counted for visibility, disabled lists swept, three nested lists accepted, and the page around the list never swept. The standings check is the core of checklist item 2. HARNESS OK is the gate before a host booking of about five to six hours. (slices C and D; reproduced at `d9095190`)
  *Fix:* Give the case a real after-check, add cases for page-only visibility, a disabled inner view and three nested views, and run CheckStandings once in order and once with two rows swapped.
- **M3 · Display and layout rules moved into the assembly CI cannot compile** — `src/match-client-unity/S0ScreensBehaviour.Season.cs:1003-1103,1389-1393; S0PanelGrid.cs:33-46; S0FlowRow.cs:94-120`. PR #606 moved home/away result cells, score visibility, injury and suspension lists, and grid maths into match-client-unity, and deleted the host-free tests for them. OwnDifference also recomputes the sign that CareerScreenText.Outcome already has, now in four places. Swapping home and away would fail no automated test. This breaks section 12 rule 1 of the client design. PR #607 put its new squad filters, table columns and window layout in client-app with tests, but left these where they were. (slices C and E; confirmed)
  *Fix:* Move row writers and pure layout maths to client-app (CareerScreenText, S0ScreenLayout), restore the deleted assertions there, and return the outcome as an enum.
- **M4 · 21 division and promotion checks have no failing test** — `src/competition/RoundRobinDivision.cs:72-200; src/competition/PromotionRelegation.cs:31,41-42,93`. Each of 21 guards can be removed with all 36 competition and 12 season-save division tests still green, including unequal promotion counts and wins not equal to losses. No career uses this code yet. (slice A; two removals reproduced)
  *Fix:* Add one refusal test per guard. Ready-made inputs are in Appendix A.
- **M5 · #33 save layout omits the relationship day cursor** — `docs/specs/personalities-morale-dynamics/section-4.md:111-124; src/human-systems/PairwiseRelationshipStore.cs:31`. Section 4.5 does not list LastAdvancedWorldDay for the club store. A store rebuilt from the listed fields accepts the same day twice and a jump from day 5 to 9; the live store refuses both. Harmless until relationship drift is switched on. (slice B; confirmed)
  *Fix:* Add the per-club u32 cursor to sections 4.5 and 2.2 and to T-HS-DET-001 before T1. File an ERR-033 entry.
- **M6 · Collision #3 integration snippets still describe the old handoff** — `docs/specs/collision-system/section-4-1-to-4-4.md:956-962; section-1.md:79; section-5-part-1.md:971; docs/specs/agent-movement/section-4-1-to-4-4.md:537-588; section-3-1-part-2.md:72`. PR #598 moved knockdown delivery to three output arrays, but the normative callers pass none of them. Code built from section 4.4.4 would have no falls. ERR-003-012 says sections 1 to 8 describe the shipped handoff; they do not. (slice D; confirmed)
  *Fix:* Update the three snippets, two lines and the transition table; reopen ERR-003-012 or file a new ERR-003 entry.
- **M7 · ContactForceData still documents the frame-rate force formula** — `docs/specs/collision-system/section-4-1-to-4-4.md:450`. The field says impulse / (1/60 s), directly above the foul bands. Section 4.2.3 of the same file and the code use 0.15 s, so the documented value is 9 times too large. (slice D; confirmed)
  *Fix:* Use the section 4.2.3 formula under the same ERR.
- **M8 · The retired "severity score / 10x" model is still given as an instruction** — `docs/specs/collision-system/section-8-part-1.md:234; section-8-7.md:50,79,95; section-9-approval-checklist.md:257; appendices.md:767,773`. These lines contradict the rewritten section 8.6.4 and Appendix A.5. Someone calibrating from them would raise the thresholds 10 times and make falls almost impossible. (slice D; confirmed)
  *Fix:* Rewrite or delete the lines as ERR-003-001 back-propagation.
- **M10 · One 4,790-line behaviour class holds every screen** — `src/match-client-unity/S0ScreensBehaviour*.cs`. PR #607 grew the class from 2,696 lines in three files to 4,790 in seven. Adding a page still needs edits in many places. Transfers is now a placeholder tab, and a page without its own case shows Finances instead of failing. (slice E; confirmed)
  *Fix:* Before the Transfers page is built, give each season page its own small class in one table that tabs, refresh, Escape and arrow keys walk. Make the default case throw.
- **M11 · PM-2 save/resume acceptance predates the current save formats** — `docs/tracking/path-to-playable-roadmap.md:226-246,768,792-794; pm2-acceptance-host-runbook.md:10-14; open-issues.md pm2-mockup-layout-acceptance`. The accepted run at f87c1915 used save format 8 and season state format 1. Today they are 9 (PR #600) and 3 (PR #607), so the save and resume path it tested has changed. All records give only the new layout as the reason to repeat. The roadmap also says both "Items 1-3 are done" and "Due again", and it and the open issue name driver v2.9, while the driver is v2.12. (slice G; confirmed)
  *Fix:* Name the format changes as a second reason in the open issue, reopen items 1 to 3 for the new head, and cite the current driver.
- **M12 · PRs #606 and #607 have no host receipt, and the CI gap has no open issue** — `docs/tracking/CHANGELOG.md, the PR #606 and PR #607 entries; path-to-playable-roadmap.md:514-540`. Both PRs report a Unity compile and test pass, but D-01a requires retained evidence at the final head, and both say that no evidence directory was kept. No automated job compiles or tests match-client-unity, and no open issue tracks that. (slice G; confirmed)
  *Fix:* Compile and run the ClientApp, MatchClientUnity and SeasonSave suites at `d9095190` or later on the host, commit the receipt, and open one issue for the missing CI coverage.
- **M13 · #43 T2 code landed while D-13 leaves it undecided, and allows only two divisions** — `src/competition/CompetitionSet.cs:23-38; docs/tracking/path-to-playable-roadmap.md:598`. D-13 says T2 "only if wanted as gameplay". The merged registry and COMP v2 allow exactly one extra division, while the fast sim plans 20 to 30 leagues. A third league needs a v3 layout and a new registry API. The remaining T2 work has no open issue. (slice G; code confirmed)
  *Fix:* Owner: say whether T2 is wanted. Until a career writes COMP v2, make the registry an ordered list of N divisions, and open one issue for the #43 section 7.1 list.
- **M14 · Roadmap defers all of #46 while the agreed PM-3 order builds part of it** — `docs/tracking/path-to-playable-roadmap.md:831,1031-1036; game-design-map.md:158,392; moving-time-forward-design.md:112,126`. Someone planning PM-3 from the roadmap would leave out the #46 amendment for the inbox. The clubs design also says "#46 News: Later". (slice G; confirmed)
  *Fix:* Extend the December 26 amendment to name the first part of #46 and the settings screen.
- **M15 · [design] Injury check is pinned to a total from the wrong league** — `docs/tracking/fast-match-sim-design.md:402,704; career-world-design.md:170,518`. Both designs require about 780 injuries a season within 10%. That is a 20-club, 38-round total. The agreed order moves to 16 clubs and 30 rounds first, where unchanged rates give about 620 to 700. The check would force a change in risk. (slice F; text confirmed, arithmetic by the reviewer)
  *Fix:* State the anchor as a rate per player-day and per appearance, or as within 10% of the total measured after Y1.
- **M16 · [design] The training planner has no rule for the 77-day winter break** — `docs/tracking/career-world-design.md:92-101`. Close-season rest applies only between seasons, so a player gets 73 normal days in a row with no rest day. About 19 extra injuries a league each winter by the design formulas. (slice F; rule confirmed, injuries simulated by the reviewer)
  *Fix:* Define the close-season rows by gap length, for example any gap over 21 days.
- **M17 · [design] Multi-core fast sim needs a #16 amendment that the design does not list** — `docs/tracking/fast-match-sim-design.md:382-384,701,713; docs/specs/deterministic-sim/section-1.md:48`. #16 lets a float be Tier A only if every authoritative write is on the main simulation thread. The design lists only FR-CS-039. (slice F; confirmed)
  *Fix:* Add #16 sections 1.3.1.1 and 1.3.2 and FR-DS-010 to the table, or state one core.
- **M18 · UX plan still specifies the paging PR #606 removed** — `docs/design/ux-detailed-plan.md:827-846`. Section 7.5 describes eight-row pages and their controls, and cites keyboard evidence for them. The controls no longer exist. (slice F; confirmed)
  *Fix:* Mark both paragraphs superseded, restate the requirement for scrolling cards, and mark it unverified by a person.
- **M19 · [design] Standing, income and player level assume one league** — `docs/tracking/clubs-and-transfers-design.md:33-34,87-91,166,216`. A second-division champion would end with the standing and about 16.5M income of a top champion. The seven-foreigner limit is one number for all nations. (slice H; confirmed)
  *Fix:* Store standing band, income figures and foreigner limit as league data from step 7.
- **M20 · [design] Two designs give opposite orders for June 30** — `docs/tracking/moving-time-forward-design.md:97; youth-growth-facilities-design.md:77-79`. One releases 20-year-olds before filling empty places, the other fills first. Followed literally, the best youngsters are skipped. (slice H; confirmed)
  *Fix:* Swap steps 9 and 10 and say "one for each player who left, by position".
- **M21 · [design] Clubs that plan earlier in the week get first pick** — `docs/tracking/clubs-and-transfers-design.md:184,197`. Each club plans on its own day, but the text says nobody gains from going first. The model tests a different rule: all clubs decide together. (slice H; confirmed)
  *Fix:* Use one planning day for all, or rotate by a keyed draw and test that.
- **M22 · [design] Manager standing leaves its range and duplicates #54 reputation** — `docs/tracking/clubs-and-transfers-design.md:38-43; docs/specs/manager-career-reputation/section-3.md:123`. With 16 clubs the formula runs from -850 to 1,850 against a stated 0 to 1,000. #54 section 3.4 already defines ReputationOf, and the design never says it is replaced. (slice H; confirmed)
  *Fix:* Say whether section 3.4 is replaced, add clamps, and reward titles for a club already expected first.
- **M23 · [design] Forced-sale price and forecast can be built two ways** — `docs/tracking/clubs-and-transfers-design.md:75,136-144`. Section 4 discounts the asking price by 15% (68% of value for a spare player). Section 6 says from 85% of value. The model uses 70%. The forecast that triggers a sale is not defined. (slice H; confirmed)
  *Fix:* Give one price rule and write the forecast as a formula.
- **M24 · [design] Clubs design omits approved MUSTs that it breaks** — `docs/tracking/clubs-and-transfers-design.md:243-245`. Not named: FR-TX-006, 009, 020, 026 and 030, FR-FN-001 and 016, FR-BD-017 and 025. For example, free agents sign on any day, but FR-TX-020 fails any action outside the window. (slice H; FR-TX and FR-BD rows confirmed)
  *Fix:* Add the rows before specification work starts.
- **M25 · [design] The claim that FR-YA-001 to 003 stand is wrong** — `docs/tracking/youth-growth-facilities-design.md:271`. FR-YA-002 forbids #42 any draw of its own. The design draws an intake day each season, and the share of exceptional prospects depends on academy standing. (slice H; confirmed)
  *Fix:* Amend FR-YA-002 for the intake day and write the potential rule as a formula.
- **M26 · PRE-EXISTING: board and morale would feed each other at #45 T3** — `docs/specs/board-ownership-dynamics/section-3.md:68-70; section-7.md:31-32`. Section 3 reads morale into board confidence and section 7.2 sends board mood back into morale. FR-HS-025 forbids two-way coupling. ERR-045-003 (PR #601) rewrote one half without addressing it. (slice B; confirmed)
  *Fix:* Drop one direction or amend FR-HS-025 before #45 T3.

## Low

- **L1 · Division decoder accepts impossible standings** — `src/competition/RoundRobinDivision.cs:200-220`. Two clubs that only met each other can have rows that do not mirror, for example 1 won and 1 lost against 2 drawn. The comment says such cases cannot be separated; some can. (slice A; reproduced)
  *Fix:* Store goals per fixture in COMP v2 and recompute, or correct the comment and Appendix B.
- **L2 · A saved division does not record its season** — `src/season-save/SeasonCompetitionRoundRobin.cs:98-135`. A division built for season 3 can be swapped with season 0. (slice A; confirmed)
  *Fix:* Add SeasonNumber to COMP v2, or list it in #43 section 7.1.
- **L3 · Eight more behaviours of #33 have no failing test** — `src/human-systems/tests/`. For example, OnClubChanged must keep the day cursor (FR-HS-033), but resetting it fails no test; nor does returning only the first clique. (slice B; both reproduced)
  *Fix:* Add one case per row in the slice report.
- **L4 · AddPlayer accepts default(MoraleState)** — `src/human-systems/HumanSystemsState.cs:34-43`. Creates a player stuck at morale 0. (slice B; confirmed)
  *Fix:* Remove the morale parameter from the public overload.
- **L5 · A press conference closed by a departure looks like "no comment"** — `docs/specs/media-press-interactions/section-3.md:157-160`. A reader would report a -50 effect that was never applied. (slice B; confirmed from the pseudocode)
  *Fix:* Add a closed marker to the record.
- **L6 · Stale rules in #35, #46 and #33 after PR #601** — `media-press-interactions/section-8.md:30; news-inbox-man-management/section-3.md:181-182, section-5.md:63, section-8.md:26; personalities-morale-dynamics/section-3.md:124`. Text still says a second pass drops the delta and that one clamp remains. (slice B; confirmed)
  *Fix:* Correct the listed lines.
- **L7 · #30 section 3.3.3 omits the retirement clean-up that #35 and #46 cite** — `docs/specs/season-competition-loop/section-3.md:525-545`. #35 says that #30 section 3.3.3 drops a retiring player's waiting effects at the season boundary. That section covers transfers only. The duty is recorded elsewhere, so this is a gap and a wrong citation. (slice B; confirmed)
  *Fix:* Add one line to section 3.3.3 and one to section 3.5.
- **L8 · Notes written for "when #33 exists" are out of date** — `src/living-world/LivingWorldConstants.cs:138-142; WorldLoop.cs:91-92; docs/tracking/file-manifest.md, the row of spec #33`. The clique threshold now exists twice with no test linking the copies. (slice B; confirmed)
  *Fix:* Update the notes and lock the two thresholds with a test.
- **L9 · PRE-EXISTING: #46 does not save "already talked to this week"** — `docs/specs/news-inbox-man-management/section-3.md:118,124`. Saving and reloading would allow a second talk. (slice B; confirmed)
  *Fix:* Add the field to section 2.2 and Appendix B.
- **L10 · PRE-EXISTING: #33 section 1.2 still derives a club from a player id** — `docs/specs/personalities-morale-dynamics/section-1.md`. ERR-031-005 ruled this out. (slice B; confirmed)
  *Fix:* Remove the formula.
- **L11 · Main Menu says "No career save" when saves exist but cannot load** — `src/client-app/CareerScreenText.cs:456-457`. After a format change the player is told under Continue that there is no save, while the notice on the same screen says that there is no loadable one. PR #607 makes this likelier, because careers from earlier builds cannot be loaded. (slice C; confirmed)
  *Fix:* Use "No loadable save" when any slot is not empty.
- **L12 · CareerHomeViewModel publishes unused fields, one of them stale** — `src/client-app/CareerHomeViewModel.cs:57-84`. Seven fields have no reader outside the class and its tests: ManagedRow, InjuredPlayerCount, HasNextFixture, NextOpponentId, NextOpponentName, NextFixtureIsHome and NextFixtureRoundIndex. InjuredPlayerCount is the stale source PR #606 fixed, and two documents still describe it. (slice C; confirmed)
  *Fix:* Delete the unused fields and correct both documents.
- **L14 · Runbook names a test that no longer exists and describes paging** — `docs/tracking/pm2-acceptance-host-runbook.md:35-37; path-to-playable-roadmap.md:798`. A filter on the documented name runs nothing; the test is now RenderedStandings_FollowTheTieBreakOrder_AfterEveryRound. PR #607 removed the page wording from the pass criteria, but not here. (slices C and G; confirmed)
  *Fix:* Rename the test and drop the page wording.
- **L16 · Collision approval checklist claims 35/35 with one row pending** — `docs/specs/collision-system/section-9-approval-checklist.md:81,153,307,319`. PR #598 changed row 153 to "Calibration pending"; the totals and the version table were not updated. (slice D; confirmed)
  *Fix:* Recount, then refresh the totals, the version table and row 184.
- **L17 · PRE-EXISTING: section 3.4.1 seeds the RNG differently from production** — `docs/specs/collision-system/section-3-4.md:109`. Production also XORs frameNumber << 32. (slice D; confirmed)
  *Fix:* One-line fix.
- **L18 · Some club names break mid-word on the Last match card** — `src/match-client-unity/S0ScreensBehaviour.Season.cs:379-394`. Carrowmore and Quarrywood need 118 px in a 104 px column at 1366 px. (slice E; measured, layout unchanged in PR #607, not seen in a player)
  *Fix:* Use the 16 px style or a minimum width.
- **L19 · Two cards lose their outline beside the rows** — `src/match-client-unity/S0ScreensBehaviour.Career.cs:248; .Season.cs:578`. The club list on New Career and the fixture list never move their border above the rows. PR #607 removed the third card. (slice E; confirmed from source, not seen in a player)
  *Fix:* Move that line from CardRegion into CareerScroll.
- **L20 · BAR_HEIGHT is used as a width, and layout numbers sit outside the catalogue** — `src/match-client-unity/S0ScreensBehaviour.Career.cs:172,183,198,247,467; S0UiFactory.cs:261,739`. Changing the bar height would move the stacking width. (slice E; confirmed)
  *Fix:* Add named, tagged constants.
- **L21 · Two documents say the engine publishes no shot events** — `docs/tracking/fast-match-sim-design.md:43-44,421; pm2-owner-play-notes.md:24`. ShotExecutedEvent exists. (slice F; confirmed)
  *Fix:* Say shots are published without origin or outcome.
- **L22 · Two injury constants change without an amendment row** — `docs/tracking/career-world-design.md:163-164,465-466`. BaselineDailyRisk 4000 to 3,000 and FatigueRiskWeight 1 to 3. (slice F; first one confirmed)
  *Fix:* Name both with old and new values.
- **L23 · Flexible managers almost never choose Balanced** — `docs/tracking/fast-match-sim-design.md:333-339`. 4% of the time at full flexibility in the reviewer rebuild. (slice F)
  *Fix:* Disclose it and give check 8 a minimum share.
- **L24 · Career-world transfer sequencing predates D-20** — `docs/tracking/career-world-design.md:56-57,476`. It calls the other club's money an open decision. D-20's agreed order puts both sides of the money in step 7 of PM-3. The open issue transfer-counterparty-ledger has the same old wording. (slice F; confirmed)
  *Fix:* Date the row to PM-3 part 2 and cite D-20.
- **L25 · Two evidence gaps in the sim designs** — `docs/tracking/fast-match-sim-design.md:63; career-world-design.md:396-421`. The design says that the manager run's match count was not recorded; the reviewer reproduced its table with `mgr 1600`. The script of the rivalry simulation is not in the repository. (slice F; the missing script is confirmed)
  *Fix:* Record 1600 and commit the script.
- **L26 · Career mockups: broken links between screens** — `docs/design/ui-mockups/assets/career.js:2,53; New Career.html:33`. The chosen club is ignored, three pages are dead ends, and save labels are wrong. (slice F)
  *Fix:* Store the chosen club, or list the limits in the README.
- **L27 · Client design still carries the reversed counter-offer decision** — `docs/tracking/interactive-unity-client-design.md:1080,1136`. D-P8-3 says no counter figure in PM-3; D-23 reversed it. (slice G; confirmed)
  *Fix:* Mark it superseded by D-23.
- **L28 · The owner 14 play findings have no disposition** — `docs/tracking/pm2-owner-play-notes.md:17,26`. Only findings 6 and 12 are marked. PR #607 also built an Exit game button and an Options screen, which answer findings 13 and 14, but the table still says that neither exists. (slice G; confirmed)
  *Fix:* Add a column: answered, PM-2 blocker or PM-3 step.
- **L29 · Assembly map says #33 is "T0 only"** — `docs/agent-guides/project-reference.md:89`. T0b also landed. (slice G; confirmed)
  *Fix:* Name T0b.
- **L31 · PRE-EXISTING: a hard-coded evidence count makes evidence PRs collide** — `tools/tests/test_evidence_manifests.py:120`. Seven commits in this range had to edit it. (slice G; confirmed)
  *Fix:* Assert the registry length instead.
- **L32 · [design] Squad minimum of 21 cannot hold two players for each place** — `docs/tracking/clubs-and-transfers-design.md:186`. Two for each place is 22. (slice H; confirmed)
  *Fix:* Say 22 to 25.
- **L33 · Gap G102 says "captain" is in no spec** — `docs/tracking/football-manager-gap-analysis.md:293`. #33 section 7 lists captaincy. The gap itself is real. (slice H; confirmed)
  *Fix:* Correct the sentence.
- **L34 · [design] Rating design omits that today's method is worse even with the right shape** — `docs/tracking/position-rating-design.md:25,94-98`. 10.79 against 10.93 for a 4-2-3-1 in its own model output. (slice H; confirmed)
  *Fix:* Landing 2 must bring the new selection method, not only the formation.

## Closed

- **M9 · Load Career slots can be unreachable by keyboard at 200% text** — resolved by PR #607. Load career is now one scrolling window in which every save
  has its own Delete button and Back comes last. The Main Menu line has buttons below it, so the keyboard scrolls past it. Checked in the code; PR #607 reports
  a check in a built player at 200% text.
- **L13 · Driver v2.7 logs itself as v2.6** — resolved by PR #607. The log line and the file header both say v2.12. They are still typed separately, so they
  can drift apart again.
- **L15 · Three text roles have no reader** — resolved by PR #607, which deleted all three.
- **L30 · Roadmap C3 lists finished work as remaining** — **withdrawn.** The same row already ended with a December 21 update that closes the remainder. The
  finding was wrong when it was written.

## Scope reviewed

| Slice | Read |
| --- | --- |
| A | `src/competition`, the season-save blocks and codec, and spec #43. The rest of `season-save` in part |
| B | `src/human-systems`, spec #33, and the changed parts of specs #30, #31, #35, #45 and #46 |
| C | The career files in `src/client-app`, the PM-2 acceptance driver and its runbook |
| D | Spec #3, `src/collision-system`, the changed agent-movement sections, the range's host-run evidence folders and tooling |
| E | The screens in `src/match-client-unity` |
| F | The fast simulation, career world and match highlights designs, and the career mockups |
| G | Roadmap, open issues, error log, changelogs, and the code links between slices |
| H | The Football Manager gap analysis, the design map, the five PM-3 designs and their four models |

## Checks run, and what was not checked

At `d9095190`:

- The solution builds with 0 errors. 38 of the 39 .NET test suites were run locally: 0 failed. This is the non-certifying Linux build.
- The match-engine suite was not run locally. The PR functional gate on GitHub passed on PR #607's last commit `78f82a155`, whose files are identical to `d9095190`.
- `check-driver.sh` prints `HARNESS OK`, and still does with the five faults listed in M2.
- Probes re-run or added: M2, L1, L3, and all the Appendix A inputs. H1, H2, M1 and M4 were not run again, because nothing that they depend on changed.
- Not checked a second time: L23 and L26, the match count in L25, and the pixel widths in L18.

In both rounds:

- **Nothing was run in Unity.** Client drawing findings come from reading the code and from arithmetic.
- This review has fixed nothing. The re-check is not a second full review, and PR #607 was not reviewed.

## Appendix A. Inputs for M4

Refusal cases for the division and promotion checks. All pass at `9294da9bf` and at `d9095190`. `SelfFixture` covers a check that other checks already
make redundant. Rename and format them before use.

```csharp
using System; using System.Linq; using NUnit.Framework;
namespace TacticalDirector.Competition.Tests {
 [TestFixture] public sealed class ZzKill {
  static RoundRobinFixtureRecord F(int r,int h,int a,bool p=false,int c=1)=>new RoundRobinFixtureRecord(c,r,h,a,p);
  static RoundRobinStandingRecord R(int id,int w,int d,int l,int gf,int ga,int? gd=null,int? pts=null)=>new RoundRobinStandingRecord(id,w+d+l,w,d,l,gf,ga,gd??gf-ga,pts??w*3+d);
  static RoundRobinStandingRecord[] Z(params int[] ids)=>ids.Select(i=>R(i,0,0,0,0,0)).ToArray();
  static void No(int[] e,RoundRobinFixtureRecord[] f,RoundRobinStandingRecord[] s){ var x=Assert.Throws<ArgumentException>(()=>new RoundRobinDivision(1,e,f,s)); TestContext.WriteLine(x.Message);}
  static readonly int[] Q={1,2,3,4}; static readonly int[] T={5,9};
  static RoundRobinFixtureRecord[] Four(int[] r,(int,int)[] m)=>Enumerable.Range(0,12).Select(i=>i<6?F(r[i/2],m[i].Item1,m[i].Item2):F(r[(i-6)/2]+3,m[i-6].Item2,m[i-6].Item1)).ToArray();
  static readonly (int,int)[] G={(1,2),(3,4),(1,3),(2,4),(1,4),(2,3)};
  static RoundRobinFixtureRecord[] Two(bool a,bool b)=>new[]{F(0,5,9,a),F(1,9,5,b)};
  [Test] public void Control_ValidFour()=>Assert.DoesNotThrow(()=>new RoundRobinDivision(1,Q,Four(new[]{0,1,2},G),Z(Q)));
  [Test] public void RoundOrder()=>No(Q,Four(new[]{1,0,2},G),Z(Q));
  [Test] public void ClubTwiceInRound()=>No(Q,Four(new[]{0,0,2},G),Z(Q));
  [Test] public void PairRepeated()=>No(Q,Four(new[]{0,1,2},new[]{(1,2),(3,4),(1,2),(3,4),(1,2),(3,4)}),Z(Q));
  [Test] public void RoundRange()=>No(Q,Four(new[]{10,11,12},G),Z(Q));
  [Test] public void NoFixtures()=>No(Q,new RoundRobinFixtureRecord[0],Z(Q));
  [Test] public void SelfFixture()=>No(T,new[]{F(0,5,5),F(1,5,5)},Z(T));
  [Test] public void NegativeId()=>No(new[]{-5,9},new[]{F(0,-5,9),F(1,9,-5)},Z(-5,9));
  [Test] public void OneEntrant()=>No(new[]{5},new RoundRobinFixtureRecord[0],Z(5));
  [Test] public void NegativePoints()=>No(T,Two(true,false),new[]{R(5,1,0,0,1,0,null,-3),R(9,0,0,1,0,1)});
  [Test] public void NegativeWins()=>No(T,Two(true,false),new[]{R(5,-1,2,0,0,0,null,0),R(9,0,2,-1,0,0,null,0)});
  [Test] public void WrongDifference()=>No(T,Two(true,false),new[]{R(5,1,0,0,1,0,9),R(9,0,0,1,0,1)});
  [Test] public void PointsWithoutMatch()=>No(T,Two(false,false),new[]{R(5,0,0,0,0,0,null,30),R(9,0,0,0,0,0)});
  [Test] public void MoreWinsThanLosses()=>No(T,Two(true,true),new[]{R(5,2,0,0,2,0),R(9,1,0,1,1,3)});
  [Test] public void GoalsUnbalanced()=>No(T,Two(true,true),new[]{R(5,2,0,0,2,0),R(9,0,0,2,0,5)});
  [Test] public void RowOrder()=>No(T,Two(false,false),Z(9,5));
  [Test] public void ForeignCompetition()=>No(T,new[]{F(0,5,9,false,7),F(1,9,5,false,7)},Z(T));
  [Test] public void MissingRow()=>No(T,Two(false,false),Z(5));
  static void NoP(int[] u,int[] l,int p,int r){var x=Assert.Throws<ArgumentException>(()=>PromotionRelegation.Apply(u,l,u,l,p,r)); TestContext.WriteLine(x.Message);}
  [Test] public void CountNegative()=>NoP(new[]{1,2},new[]{3,4},-1,-1);
  [Test] public void CountsDiffer()=>NoP(new[]{1,2},new[]{3,4},1,2);
  [Test] public void CountTooLarge()=>NoP(new[]{1,2},new[]{3,4},3,3);
  [Test] public void OneClubLower()=>NoP(new[]{1,2},new[]{3},1,1);
  [Test] public void NegativeClub()=>NoP(new[]{-1,2},new[]{3,4},1,1);
 }}
```

## Version history

| Version | Date | Change |
| --- | --- | --- |
| 1.1 | January 2, 2027 | Re-checked after PR #607. M9, L13 and L15 resolved; L30 withdrawn; M2, M3, M10 to M12 and the Low findings updated; line numbers moved to `d9095190`. |
| 1.0 | December 30, 2026 | Round 1 findings recorded. |
