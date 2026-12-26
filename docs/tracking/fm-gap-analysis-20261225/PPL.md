# PPL — People, morale, living world, media, inbox

Checked 25 December 2026 at `a0275ee`. Paths: `S/` = `docs/specs/`, `PMD` = `S/personalities-morale-dynamics` (#33), `LW` = `S/living-world` (#22), `MED` = `S/media-press-interactions` (#35), `NEWS` = `S/news-inbox-man-management` (#46), `BRD` = `S/board-ownership-dynamics` (#45). FM claims: [S] sourced, [GK] general knowledge.

## 1. Verdict

**Nothing in this area exists for a player today.** #33, #35, #46, #45 and #34 have no assembly. #22 is built (about 4,300 lines excluding tests), but a career uses only its clock, seed and save block.

**#22 "Living World" does not fill these gaps as the specs stand.** It records and narrates. No spec writes to its memory, its four storylines have no permitted effect, and #35, #46 and #48 each bar themselves from using its text generator.

**The approved human-systems design would also feel inert if built exactly as written.** Morale moves at most 20‰ per day and returns to 500‰ by the next quiet day; post-match press conferences can have no consequence at the minimal tier; no spec phase makes morale affect a match or quick-sim. So the first need is a small design correction to #33, not more content.

**The largest unowned gameplay gap is the player-initiated loop:** expected playing time → complaint → promise → kept or broken → transfer request.

## 2. Gap table

| ID | Gap | FM does | Our approved design (path:line) | Built / live today (path:line) | Class | Severity | Size | Recommend |
|---|---|---|---|---|---|---|---|---|
| PPL-01 | Morale model absent | Morale feeds training, form and match performance [S1] | #33 per-player scalar, five traits, pair store: PMD/section-2.md:46-73 | None. Day slot is an empty seam: `src/season-save/SeasonLoop.cs:1831` | UNBUILT | Critical | L | Depth, first people item |
| PPL-02 | Morale has no lasting memory by design. Daily drift cap 20‰, and nothing ever writes the resting point after creation, so one win gives +20 then −20 | Morale builds and lingers over weeks [GK] | PMD/section-3.md:25-47; step PMD/appendices.md:24; `EquilibriumPermille` has no writer in §3 | None | DEFECT (spec) | Critical | S | Fix text before #33 T0 |
| PPL-03 | Morale never reaches a match or a quick-sim | Low morale means underperformance [S1] [S2] | "Its own reviewed change", in no T-phase: PMD/section-1.md:76-80, section-7.md:66-67. #27 never mentions morale. Quick-sim not mentioned at all | Quick-sim rates raw attributes: `SeasonLoop.cs:1916-1917` | NO-OWNER | Critical | M | Depth, with PPL-01 |
| PPL-04 | Agreed playing time, squad status, minutes complaints | Agreed vs actual playing time drives happiness; players may ask to be sold [S3] [S4] | Only a same-day "benching nudges it down" (PMD/section-3.md:42-44). No expectation, no squad role on #31's contract | Unused text line "asks why the minutes have dried up": `src/living-world/InteractionTextCorpus.cs:48` | NO-OWNER | Critical | M | Depth, with PPL-01 |
| PPL-05 | Promises (make, track, keep, break) | Broken promises are a main morale drag [S2] [S5] | None: "promise" in this sense appears in no spec | None | NO-OWNER | Major | M | Depth |
| PPL-06 | Transfer requests and unrest as an event | Yes [S3] | None. "Transfer request" appears only in a comment on an enum value | `src/living-world/EventKind.cs:32-33` (no writer) | NO-OWNER | Major | M | Depth, after contracts/AI clubs |
| PPL-07 | Private conversations | Praise, criticise, minutes, future; reaction depends on personality and standing [GK] | #46 T3 only. Manager-initiated. Outcome depends on the option alone, never on the player: NEWS/section-2.md:52, section-3.md:106-134 | None | DEFERRED | Major | M | Depth |
| PPL-08 | Team talks (pre-match, half-time, full-time) | Yes; FM27 also ties shouts to focus and personality [S6] | None. #21 defers "touchline-shout/morale interactions" to nobody: S/tactical-instructions/section-7.md:35 | None | NO-OWNER | Moderate | M | Depth, after interactive matches (D-11) |
| PPL-09 | Team meetings | Yes [GK] | None | None | NO-OWNER | Minor | S | Later |
| PPL-10 | Hierarchy, influence, captain | Hierarchy shows groups, top influencers and support for the manager [S7] | Not in #33. "Captain" has zero matches in specs, planning and `src/`; no Leadership attribute | Mockup only: `docs/design/ui-mockups/assets/squad-views.js:15-32` | NO-OWNER | Major | M | Depth (captain is cheap) |
| PPL-11 | Cohesion and social groups have no effect | Cohesion, atmosphere and managerial support are three visible measures [S7] | Cliques and chemistry derived (PMD/section-3.md:49-72) with no reader in any spec. Groups form from strength only; vol-2's nationality, age and tenure grouping is absent | None | DEFERRED | Moderate | M | Depth |
| PPL-12 | Personality variety | Personalities shape reactions [S6] | All traits 10 at minimal; variety is T3: PMD/section-2.md:20. Four of five traits have no named reader in §3 | None | DEFERRED | Major | S | Bring forward into the first #33 delivery |
| PPL-13 | Mentoring | Mentoring groups shift personality [GK] | Empty seam both sides: PMD/section-1.md:88-92; S/staff-backroom/section-3.md:40-41 derives it from the head coach, no manager choice of pairs | None | DEFERRED | Minor | M | Later |
| PPL-14 | Manager discipline (fines, warnings, dropping) | Code of conduct and fines [S8] | None. #44 covers cards and bans only | None | NO-OWNER | Minor | S | Later; one conversation type |
| PPL-15 | Manager–player relationship | Managerial support, per-player opinion [S7] | #22 holds Affinity/Trust edges (LW/appendices.md:58-59) but no spec writes or reads them | Store works, no production caller: `src/living-world/MemoryStore.cs:187` | INERT | Major | S wiring | Depth, reuse #22 |
| PPL-16 | Episodic memory never recorded | Players and staff recall past dealings [GK] | FR-LW-008..010; writer unspecified | Only tests call `WorldStore.RecordInteraction` | INERT | Moderate | S per producer | Depth, with PPL-07 |
| PPL-17 | Storylines never spawn, never progress, change nothing | Dressing-room unrest, media stories [S2] [S6] | LW/section-3.md:93-116 | Career store built with no signal source, so evaluation is skipped: `src/client-app/CareerSession.cs:129`, `src/living-world/WorldLoop.cs:106`. `AdvanceState`/`ResolveArc` have no gameplay caller | INERT | Moderate | M | Depth, last |
| PPL-18 | Press conferences | Yes, though press previews called FM26's a "long-standing bank of questions" [S9] | #35: three result questions, a few answers, 3-day expiry: MED/section-3.md:14-52 | None | UNBUILT | Moderate | M | Depth, small |
| PPL-19 | Media consequences are zero at the minimal tier. Every queued conference has no subject, and a subject-less conference has no consequence | Answers move morale [GK] | MED/section-3.md:48 with section-2.md:66 | None | DEFECT (spec) | Major | S | Fix text at #35 T0 |
| PPL-20 | News and inbox | FM26 Portal merges messages, news and tasks [S10]; FM27 widens story range [S6] | #46 T2 = match results only; press, bans, board, transfers at T3: NEWS/section-7.md:182-187 | None. Career Home shows the last round only | UNBUILT | Critical | M | **PM-3** candidate (the roadmap defers #46 past PM-3), no morale needed |
| PPL-21 | Inbox sources missing: injuries, retirements, contract expiry, scouting, youth, finance, sacking/job offers, player complaints, storylines | All present in FM [GK] | Five sources only: NEWS/section-2.md:83. #32 expects one (S/scouting-player-knowledge/section-7.md:50) that #46 does not list | Injuries, retirements, bans and transfers already happen live | DEFECT (spec) | Major | S | PM-3, with PPL-20 |
| PPL-22 | Results vanish on load | Full results history [GK] | #30 keeps only the table; outcomes are session-scoped | `SeasonLoop.cs:655-680`; Career Home returns an empty list after resume: `src/client-app/CareerHomeSource.cs:164-168` | DEFECT | Moderate | S | PM-3 |
| PPL-23 | Supporters' mood | Supporter Confidence sits beside board confidence [S11] | Only an "aggregate view" in #22 over an unimplemented vol-2 model: LW/section-2.md:42. #40 attendance is not mood | None | NO-OWNER | Minor | S | Later, as an input to #45 |
| PPL-24 | Player form / match sharpness | Form and sharpness shown and used [GK] | #29 excludes it "for a future owner": S/training-system/section-7.md:28 | None | NO-OWNER | Moderate | M | Depth (display first) |
| PPL-25 | Rumours, social media, agents' leaks, documentary, wealth effects, hazing, translators, language latency | Partly; FM26 removed the Social Media screen [S10] | Vision only: `docs/planning/master-vol-2-human-systems.md` §3, §6, §7.3-7.5 | None | EXCLUDED (no commitment) | Minor | L | Accept; not worth parity |

Women's football not analysed.

## 3. Producer / consumer table

"Producer" and "consumer" mean what the approved specs name. **Bold** marks a missing end.

| State | Owner | Who writes it | Who reads it | Verdict |
|---|---|---|---|---|
| Morale scalar | #33 | #33 day step only, from result, minutes, board delta, external delta | #31 T3 multiplier, #35 T3 phrasing, #45 T3 (weight 0), #34 deep. **No match, no quick-sim, no phase** | Player-visible effect unowned |
| Morale resting point | #33 | **None after creation** | #33 target | Dead field; causes PPL-02 |
| Match result input | #30 | `EmitMatchOutcome` | #33, #35, #46, #22 phase 1 | Exists; not saved, wrong day (§4) |
| Minutes input | #33 | **None.** `MinutesPlayed` has zero matches in `src/`; careers record the fielded eleven only | #33 | Needs a producer |
| Board-to-morale delta | #33 | **None** until #45 T3 | #33 | Deferred both ends |
| External morale delta | root sums | #35, #46 T3 | #33 | Sound shared seam |
| Personality traits | #33 | Neutral seed; T3 draw | #33 (one trait); #31 (read surface **not granted**, S/transfers…/section-1.md:40-42) | Mostly unread |
| Player–player strength | #33 | #33 projection; **co-appearance input has no field** | cliques; #22 mirror | Neutral at minimal |
| Cliques, chemistry | #33 derived | #33 | **None** | No consumer |
| #22 PlayerEdge mirror | #22 | #33 T2, empty view | **None.** #22 code only stores, range-checks and serializes it | Copy with no reader |
| Affinity / Trust (manager–person) | #22 | **None** (`ApplyEvent` has test callers only) | **None** | Dead both ends |
| Memory episode | #22 | **None named**; `RecordInteraction` | #22 text citation, #22 storyline pins; **barred to #35** | Dead both ends |
| Cold summaries, active set | #22 | driven by episodes | #22 | Dead |
| Storyline signals | #22 | **None** (`SetArcCanon` tests only) | evaluator | No producer |
| Storyline (arc) | #22 | evaluator | **None permitted** (§4) | No consumer |
| #22 generated text | #22 | command, tests only | **None** | No consumer |
| Conference record | #35 | #30 post-round seam | #46 projector, UI | Complete |
| Media delta | #35 | answer or expiry | root → #33 | **Always empty at minimal** |
| Talk delta | #46 | talk command (T3) | root → #33 | Complete, deferred |
| "Already talked this week" | #46 | `MarkTalked` | same command | **No field and not in the save layout** |
| Inbox item | #46 | root projectors | UI | Complete; sources too few |
| Mentoring plan | #33 | #34 deep | #33 T3 | Empty both ends |
| Board confidence | #45 | #45 | #30 band, #40, #54 | Complete |
| Promise; expected minutes; transfer request; captain; supporter mood; form | **none** | **none** | **none** | No state exists |

### Actions or content defined twice

| Action | Defined in | Resolution |
|---|---|---|
| Player asks about minutes | #22 `PlayerQuestionsMinutes`; #46 prompts; #33 benching | #33 detects, #46 owns the conversation, #22's enum stays unused |
| Press question | #22 `MediaProvokeTitlePressure`; #35 `MediaIntent` | #35 |
| Board message | #22 `BoardSignalsConfidence`; #35 `QBoardObjective` (no trigger); #46 `ConfidenceBand` | #45 state, #46 item |
| Text choice and rendering | #22 generator; #35, #46, #48 each with a private mixer, roster, coverage test and adapter | #49 renderer (built) plus **one** shared selection helper |
| Relationships | #33 pair store; #22 mirror; #22 Affinity/Trust | #33 = player–player; #22 = manager–person; drop the mirror until something reads it |
| Pending morale delta | Identical records in #35 and #46 | Accept, or share before a third appears |
| Board collapse | #22 `BoardPatienceCollapse`; #45/#54 | #45/#54 decide; #22 may only narrate |

### Would #22's built code be used?

**As the specs stand: no, apart from the day clock, world seed and save block**, which the career does use (`SeasonLoop.cs:1792`). Future specs add only two touches: #33 T2 writes a mirror nobody reads, and #54 hopes #22's unbuilt background tier will supply rival managers.

Recommendation: keep it, freeze it, and do not extend it. When #46 T3 and #33 exist, connect it cheaply at the season-save root:
- a talk or press answer records an episode;
- a storyline contributes to the external morale delta and creates an inbox item.

That gives memory and storylines a purpose with no new store. The localization plan's next slice (L3B, `docs/tracking/localization-implementation-plan.md:5`) would retrofit the unused #22 generator; defer it until a consumer exists.

## 4. Enablers

| Enabler | Needed by | Exists? | Who should own it | Duplicate-effort risk |
|---|---|---|---|---|
| Durable fixture results | PPL-01, 18, 20, 22; #43, #38 | No, session only (`SeasonLoop.cs:680`) | #30 | High: #46 stores results its own way; #33 and UI need them too |
| Player minutes and appearance history | PPL-01, 04, 24; #28, #31, #37 | Fielded eleven only | #30 | High |
| Morale-to-performance adjustment (engine **and** quick-sim) | PPL-03, 08, 10, 11; #29 condition, #41 | No | #27 projection plus #30 rating, one adjusted-attributes step | High: condition, form and morale would each add one |
| Management event stream (what happened today) | PPL-20, 21, 16, 17; #35, #31, #41, #44, #45, #54, #32, #42 | No; #46 plans a projector per source | Season-save root | High: inbox, memory and media triggers all need the same events |
| Agreed playing time on the contract | PPL-04, 05, 06; #31, Club AI | No | #31 stores, #33 evaluates | High |
| Player promise record | PPL-05, 07; #31 | No | #46 | Medium: #31 and #46 could each add one |
| Conversation command and option table | PPL-07, 08, 09, 14, 05 | Spec only | #46 | High if team talks become a new system |
| External morale delta | PPL-07, 08, 17, 18 | Spec only | Root / #33 | Low; keep every producer on it |
| All-clubs human state | PPL-03, 06; Club AI, #31 | #33 is per club; contracts and staff are managed-club only | #33 | Medium: a managed-only effect would be a one-sided advantage |
| Personality generation | PPL-12, 07, 13; #28, #31, #34, #42 | No | #33, at squad creation and regeneration | Medium |
| Nationality, languages, tenure | PPL-11; #36, #31, #32, #47 | No | #27 | High |
| Reputation (player and club) | PPL-10, 06; #31, #42, #36 | Manager only, in #54 | Unowned; #35 disclaims it | High |
| AI-club decision owner | PPL-06; #54, #22 background tier | No | Proposed Club AI spec | High |

## 5. Ownership conflicts

1. **Storylines route into owners that refuse them.** LW/section-3.md:110-112 routes splits into squad happiness and board collapse into a sacking. FR-LW-027 (LW/section-2.md:54) forbids #22 writing back, FR-HS-016 (PMD/section-2.md:30) forbids #33 reading #22, and #54's sacking rule takes only confidence and objective.
2. **Match ingest is a circular deferral.** #30 says the #22 ingest is activated and "co-defined at #33's landing" (S/season-competition-loop/section-1.md:91-98). #33's phases (PMD/section-7.md:14-40) contain no such item: only the pair-strength mirror. #22 waits for both.
3. **Day-order defect.** Day slots now run before the fixture (`SeasonLoop.cs:1160`), and #33's second call that day does nothing (PMD/section-2.md:26). A same-day result can therefore never reach morale, though PMD/section-2.md:84 defines it as the club's result "that day". #33 needs a "yesterday's result" contract. Because results are not saved, a save made between match and next day would also lose it. #33 §7.4-7.5 do not record this.
4. **#35 contradicts itself.** MED/section-7.md:19-24 says T2 is not neutral because answers can move morale; section-3.md:48 plus FR-ME-031 make every minimal consequence empty. `QSubjectForm` and `QBoardObjective` have no trigger.
5. **#46's talk cooldown is not saved.** §3.4 uses `TalkedThisWindow`/`MarkTalked`; no field in §2.2 or Appendix B (NEWS/appendices.md:65-77). Save and reload would reset it.
6. **#46's match projector is unfiltered.** NEWS/section-4.md:91-94 appends every fixture. At 10 per round and a 200-item cap, the log holds about 20 rounds and evicts bans or board news, despite a 365-day retention setting.
7. **Stale or wrong text.** BRD/section-1.md:36 and KD-3 still give #30 the sacking decision (moved to #54, ERR-045-002). PMD/section-7.md:68-69 still calls #46 a morale writer, against ERR-033-004. PMD/appendices.md:55-58 shows 560 → 552 where a 20‰ step gives 540. MED and NEWS transfer "re-key" reasoning is obsolete; both record it.
8. **#34 vs #33 mentoring.** #33 describes player pairings; #34 derives a plan from one head coach. Neither gives the manager a choice.
9. **Rival managers.** #54 expects them from #22's background tier; #22 says it only summarises outcomes (LW/section-3.md:120-125).

## 6. Newly found gaps and corrections

- **#33 is missing from the ratified depth-phase list.** The management tranche names #45, #42, #46 and #35 (`docs/tracking/path-to-playable-roadmap.md` §5.1a) but not #33; I also found no #32 or #54 there. #35 and #46's talks have no effect without #33.
- PPL-02, 03, 19 and 21, and conflicts 3, 5 and 6, are design faults not recorded in the documents I read.
- "#22 memory and arcs are fed by nothing outside tests" is **confirmed**. Stronger: storylines have no permitted consumer either.
- "#35 rules out citing memories" is **confirmed** (MED/section-2.md:35).
- Results are lost from the client after a load (PPL-22).

## 7. Dependencies and order

1. **PM-3 candidate, independent of morale:** durable results → management event stream → inbox T2 with wider sources (PPL-20, 21, 22).
2. **#33 text corrections** (PPL-02, day contract, trait variety).
3. **#33 build**, with minutes and agreed playing time (PPL-01, 04, 12).
4. **Morale effect in engine and quick-sim together** (PPL-03). D-17 and KD-W1 mean its strength should be set in the governed calibration, not before.
5. **#46 T3 conversations, promises, transfer requests** (PPL-05, 06, 07), after contracts and the AI-club owner.
6. **Captain and hierarchy**, then #35, then storylines through #22. Team talks wait for interactive matches (D-11).

Approved rules to change:

| Rule | Change |
|---|---|
| FR-HS-007/010, PMD §3.1 | Give the resting point a writer, or use decaying events |
| FR-HS-012 and `HumanSystemsDayInput` | Previous-day result |
| FR-HS-006 | Trait variety earlier |
| FR-HS-016 / FR-LW-027 | Can stand; add #22 as an external-delta producer at the root |
| FR-HS-023 | Name an owner and phase; add quick-sim |
| FR-ME-031 or MED §3.1 | Give some conferences a player subject |
| FR-NW-006/022 | Can stand; the root passes mood and personality in as values |
| NEWS §2.2, Appendices B and C | Talk cooldown, more sources, managed-club filter |
| FR-TX-015 | Append agreed playing time to the contract |
| FR-SN-017 / FR-LW-032 | Assign or drop the match ingest |

## 8. Owner decisions needed

1. **Put a small inbox in PM-3?** I recommend yes: it is cheap, needs no morale, and makes events that already happen visible.
2. **Add #33 to the depth phase, ahead of #35 and #46's talks?** I recommend yes.
3. **How strongly should morale affect results, and for all clubs?** I recommend a small effect, in both engine and quick-sim, for every club.
4. **#22: freeze now and connect later, or retire memory and storylines?** I recommend freeze.
5. **Who owns promises and agreed playing time?** I recommend #46 for promises, #31 for the agreed level, #33 for judging it.

## 9. Not checked / uncertain

- FM sites could not be opened directly; [S] rests on search summaries, several from older editions or fan sites. Details of FM27 "Player Buy-In" (willingness to accept instructions [S12]) were not verified.
- Whether FM26 or FM27 changed promises, meetings or mentoring was not established.
- I read sections 1, 2, 3 and 7 of #33, #35 and #46, and #22; #45 sections 1 and 7; parts of #34, #49 and #54. Test and performance sections were not read, nor the full error log.
- "No match" claims rest on case-insensitive searches for: team talk, team meeting, captain, promise, transfer request, playing time, supporter, mentor, morale, `MinutesPlayed`, `RecordInteraction`, `SetArcCanon`, `ApplyEvent`.
- The ±20‰ result is worked from the spec's formula and illustrative constant. A larger step changes the size, not the one-day reversal.
- No tests were run.

**Sources (search results):** [S1] footballmanager.com/node/722 and fmscout.com/a-morale-and-relationships-in-football-manager.html · [S2] footballgpt.co/fm/fm-morale (fan site) · [S3] videogamer.com/guides/football-manager-2024-fm24-how-to-change-playing-time · [S4] fminside.net/guides/basic-guides/19-playing-time-pathway-in-football-manager · [S5] sortitoutsi.net/content/70873 · [S6] footballmanager.com/fm27/features/deeper-more-immersive-world and passion4fm.com/football-manager-27-features · [S7] footballmanager.com/node/722 and redbull.com/ca-en/football-manager-2020-dynamic-tips-guide · [S8] community.sports-interactive.com FM2023 manual, r4725 · [S9] fmscout.com/a-football-manager-2026-press-previews.html · [S10] footballmanager.com/fm26/features/fm26s-reimagined-user-interface and sortitoutsi.net/content/74081 · [S11] footballmanager.com/features/supporter-confidence · [S12] footballmanager.com/the-dugout/tactical-effectiveness-understanding-fm27s-key-new-feature
