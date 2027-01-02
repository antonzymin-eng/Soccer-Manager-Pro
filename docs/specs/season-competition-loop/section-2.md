# Season & Competition Loop Specification #30 — Section 2: Functional Requirements, Data Structures, Failure Modes

**Created:** July 22, 2026
**Last Updated:** December 31, 2026 (v2.11 — ERR-030-064: what a finished season must contain (FR-SN-036))
**Last Updated (prior):** December 31, 2026 (v2.10 — ERR-030-063: finished seasons stay in the career (FR-SN-036))
**Last Updated (prior):** December 30, 2026 (v2.9 — ERR-030-062: the season keeps the score of each played fixture (FR-SN-035))
**Last Updated (prior):** December 22, 2026 (v2.8 — Update the normative save and load signatures for transfers and the required competition registry (ERR-030-060).)
**Last Updated (prior):** December 22, 2026 (v2.7 — Align FR-SN-023 with the supported v8 and v9 read layouts.)
**Last Updated (prior):** November 19, 2026 (v2.6 — Owner approval of the v2.5 FR-SN-012 shutdown cancellation wording; no text change.)
**Last Updated (prior):** November 18, 2026 (v2.5 — Define the opt-in shutdown cancellation contract for FR-SN-012.)
**Last Updated (prior):** October 9, 2026 (v2.4 — ERR-030-053: require final fixture day completion before the atomic boundary roll)
**Last Updated (prior):** October 8, 2026 (v2.3 — FR-SN-034 includes finance completion slot 11a without renumbering existing slots)
**Last Updated (prior):** September 10, 2026 (v2.2 — **`ERR-030-050`** review correction: #40 finance is loop-held T1b state, restored through `financesOrNull`; empty is legal pre-T2 and a non-empty set exactly matches `SeasonState.ClubIds`. Prior update follows)
**Last Updated (prior):** September 10, 2026 (v2.1 — **`ERR-030-049`**, #40 T1b: FR-SN-021's `Save` signature —
the row that names itself the single normative copy — gains the eleventh, REQUIRED, null-rejecting
`finances` argument and `Load`'s return gains the reconstructed `Finances`, with the deliberate
ABSENCE of a `financesWired` companion stated and reasoned (FR-FN-025 vs FR-DC-017). §2.2's
data-structure list is deliberately NOT extended: `SeasonLoop` holds no #40 type at T1b — the block
travels through `SeasonSaveManager`/`SeasonSaveContents` only — and the loop-held state arrives with
the resume seam at #40 T2, which is when the ERR-030-035 M21 class would apply)
**Last Updated (prior):** August 15, 2026, later (v2.0 — **`ERR-030-042`**, the §2 half of a reviewed High:
F9's parenthetical described the depleted-squad back-fill as "least-injured first, selector-probed",
the same single-ordering-key description §3.4 carried, while `AvailabilityComposition.Reinstate` has run
a TWO-TIER rule since the #44 C1/C2 landing — injured first, a suspended player only once no injured one
remains. F9 now names both tiers and points at §3.4 for the rule and for the zero-default trap that makes
a single-key implementation invert it silently. `section-3.md` v2.6 in the same commit; no code change)
**Last Updated (prior):** August 15, 2026 (v1.9 — M26, the spec half of #44's adversarial-review round 4
(`open-issues.md`): FR-SN-021's `Save` signature was nine arguments against the code's real ten after
ERR-030-039 promoted `disciplineWired` onto the public form — refreshed to the true ten-argument
signature and to name this row as the single normative copy, since §4.4 already points here rather than
restating it and Appendix B/B.1 covers only the byte layout)
**Last Updated (prior):** August 13, 2026, later still (v1.8 — M21, a fifth adversarial-review pass over the
#44 C1/C2 landing: §2.2 declared no #44 type at all, three landings after `SeasonLoop` started holding
one — the identical ERR-030-028/ERR-030-032 gap this section's own v1.4 and v1.2 rows record fixing for
the appearance and progression types, recurring here on the next subsystem wired. New `DisciplineState`
bullet; the `SeasonLoop` bullet extended with the unpaired optional tally, the `Discipline` accessor,
the two `disciplineOrNull` parameters and the internal `IFixtureDisciplineDriver` seam (round-3 M16))
**Last Updated (prior):** August 13, 2026, later same day (v1.7 — ERR-030-035's consumers half, #44 C1/C2 landing: FR-SN-013's seam-occupancy sentence updated — #44's suspension view HAS joined the seam, not "at its own T-phase" as a future event; only #36 remains a future joiner)
**Last Updated (prior):** August 13, 2026 (v1.6 — ERR-030-035, #44 T1 (roadmap C1): FR-SN-021's `Save` signature refreshed to nine arguments with the new required, null-rejecting `discipline` parameter, and `Load`'s return description gains the reconstructed `Discipline`)
**Last Updated (prior):** August 11, 2026 (v1.5 — ERR-028-019 back-prop: new **F10** for `PlayerCareerStates.RequireBirthWorldDayWithinClock` (AR pass 6 M2(b)) — a #28 `BirthWorldDay` anchor ahead of the world clock, refused at `SeasonLoop` composition and at `SeasonSaveManager` Save/Load, sibling to F8's cursor-vs-clock rule but a DIFFERENT invariant: an anchor, checked ahead-only, never for lag)
**Last Updated (prior):** August 10, 2026 (v1.4 — ERR-030-032: AR pass 5 over the #28 T1/T2a landing found this section three parameters and one landing stale in two places — FR-SN-021 still showed the seven-argument `Save` signature after #28 T1 added the required, null-rejecting `progression` parameter, and §2.2 declared no #28 type at all, the ERR-030-028 gap recurring on the very next subsystem to wire)
**Last Updated (prior):** August 9, 2026 (v1.3 — ERR-028-014: F8 grows a fourth persisted per-player cursor (#28's progression `LastAdvancedWorldDay`) and states the #28 exception to the sentinel exemption its #29/#41 siblings carry — the sweep-stopped-at-a-grep-boundary class, corrected here in the same pass as `appendices.md` Appendix B.1)
**Last Updated (prior):** August 8, 2026, later still (v1.2 — ERR-030-030: FR-SN-034 stops mandating #28 as a null seam — #28 T2a made slot 1 LIVE, same as #29/#41's slots 2/4)
**Last Updated (prior):** August 8, 2026, later same day (v1.1 — balance-pass AR pass 12 M1+M2+L5: FR-SN-034 stops mandating #29/#41 as null seams, §2.2 learns the career/appearance types exist, FR-SN-032/F5 cover AdvanceDays and the roll's unplayed-fixture refusal)
**Last Updated (prior):** August 8, 2026 (v1.0 — balance-pass AR pass 11 M1+M2: FR-SN-013's availability seam corrected to LIVE (the §3.4 v1.4 correction had stopped one section short of the FR an implementer reads first), FR-SN-021's signature refreshed three landings forward, + F7/F8 — the composition-pairing and cursor-vs-clock refusals five landings of code had enforced with no normative source)
**Last Updated (prior):** July 27, 2026 (v0.9 — back-props ERR-030-016 / -020 / -021 / -022 landed atomically with the ten-spec approval wave: the tick order reconciled after the duplicate `ERR-030-007` filing, FR-SN-013b's `ManagedClubId` made an explicit optional, FR-SN-034 extended to #32/#35/#53/#54)
**Last Updated (prior):** July 25, 2026 (v0.8 — back-props ERR-030-008 board tick-order + ERR-030-009 JobSecurity derived band; prior v0.7 ERR-030-007 academy, v0.6 ERR-030-006 staff, v0.5 ERR-030-004, v0.4 ERR-030-003, v0.3 ERR-030-002, v0.2 PASS-1)
**Last Updated (prior):** July 24, 2026 (v0.8 — back-prop ERR-030-009 #44 availability-filter null seam in FR-SN-013; prior v0.7 ERR-030-007, v0.6 ERR-030-006, v0.5 ERR-030-004, v0.4 ERR-030-003, v0.3 ERR-030-002, v0.2 PASS-1)
**Version:** 2.8
**Status:** APPROVED
**Source:** `docs/tracking/season-competition-loop-design.md` v0.2

---

## 2.1 Functional requirements

FR prefix **FR-SN**. MUST/SHOULD per RFC-2119. The requirements were authored as a forward design
(the #21–#26 posture); the implementation has since landed — T0–T3, the #29/#41 T2 wiring and the
balance pass all live in `src/season-save/` (currency corrected at the lint sweep, August 8, 2026 —
the outline's pass-13 L4 class, in the FR preamble).

### Fixture generation

| ID | Requirement | Level | KD |
|---|---|---|---|
| FR-SN-001 | Fixture generation MUST be a pure, deterministic function of `(clubIds, seed)` — same inputs ⇒ byte-identical `Fixture[]`, with no `System.Random` / `DateTime` / ambient state. | MUST | KD-5 |
| FR-SN-002 | For `N` clubs the schedule MUST be a **double** round-robin: every ordered pair `(home, away)` with `home ≠ away` appears exactly once (`N·(N−1)` fixtures over `2·(N−1)` rounds). | MUST | KD-5 |
| FR-SN-003 | Within any one round, each club MUST appear in at most one fixture (no club plays twice in a round). | MUST | — |
| FR-SN-004 | Generation MUST reject `N < 2` (fail-loud) and MUST handle odd `N` via the standard bye rotation (circle method with a phantom club). | MUST | F1 |

### League table

| ID | Requirement | Level | KD |
|---|---|---|---|
| FR-SN-005 | The table MUST hold, per club: Played, Won, Drawn, Lost, GoalsFor, GoalsAgainst, GoalDifference (= GF − GA), Points. | MUST | — |
| FR-SN-006 | `ApplyResult(home, away, homeGoals, awayGoals)` MUST update both clubs' rows: +3 Pts to the winner (or +1 each on a draw), P/W/D/L, and GF/GA/GD, with points values in the `[GT]` catalogue (App. A). | MUST | — |
| FR-SN-007 | The ordered table view MUST apply the pinned Stage-0 tie-break order **Points → GoalDifference → GoalsFor → ClubId** (ascending ClubId as the final deterministic tiebreak). The order MUST be a total order (no two clubs ever compare equal). | MUST | KD-6 |
| FR-SN-008 | `ApplyResult` MUST reject a result for a club not in the table, a self-fixture (`home == away`), or a negative goal count (fail-loud). | MUST | F2 |

### Calendar & match-day flow

| ID | Requirement | Level | KD |
|---|---|---|---|
| FR-SN-009 | `SeasonCalendar` MUST hold a cursor over the fixture rounds (which round is next) and the mapping from round → calendar day. | MUST | KD-4 |
| FR-SN-010 | `AdvanceToNextFixtureDay()` MUST advance the world one `WorldStore.AdvanceDay()` per intervening calendar day up to (and including) the next fixture day, in the fixed KD-2 tick order. | MUST | KD-2 |
| FR-SN-011 | The calendar cursor's "next fixture day" MUST always be `≥` the current `WorldClock` day; a restore MUST re-validate this invariant and fail-loud on violation. | MUST | KD-4 |
| FR-SN-012 | `AdvanceAndPlayNextRound(ISquadProvider)` MUST resolve **every** fixture in the round at the cursor (all `N/2` of them) and apply **all** their results to the table, then advance the cursor by one round. A successful round command MUST resolve the whole round. The owned-squad cancellation overload may stop during shutdown (§3.4). On cancellation the caller MUST discard the in-memory loop without saving or publishing it and resume with a fresh loop from the last completed save. | MUST | KD-2 / KD-9 |
| FR-SN-013 | Each fixture in the round MUST be resolved to a `MatchResult` (scoreline + per-club goals), `ApplyResult`-ed to the table, and emit the FR-SN-016 match-outcome event — the managed club's fixture (`SeasonState.ManagedClubId`) through the real `MatchEngine` (squads via `ISquadProvider.ResolveByClubId` → `ConfigureSquads`), the others through the round-resolution model (FR-SN-013a). **Availability-filter seam (ERR-030-009, at #44's approval; LIVE since #29/#41 T2 — corrected at the balance-pass AR pass 11, M1, after §3.4's v1.4 correction stopped one section short of this FR):** the resolved squad MUST be filtered through the composed availability view (a value-copy reduction) **between resolve and configure**, on **both** clubs of **every** fixture on **both** resolution paths — a club missing four first-choice players must be rated as such whether or not a human is watching (§3.4). The seam is occupied by #41's FR-MD-023 medical-availability view and, since #44's C1/C2 landing (August 13, 2026, ERR-030-035), #44's own suspension view; #36 call-ups join it at its own T-phase, composing order-independently because every consumer is a removal (ERR-030-016 — a property to preserve). The flow is resolve → *filter* → configure. | MUST | KD-9 |
| FR-SN-013a | Non-managed fixtures MUST be resolved by a **deterministic** round-resolution model. The Stage-2 minimal identity MAY resolve every fixture (managed and non-managed) through the full `MatchEngine`; the **quick-sim** deepening resolves non-managed fixtures via a deterministic result model drawing from the `DOMAIN_TAG_SEASON_LOOP` sub-stream (FR-SN-027) — a documented Stage-2+ seam, not a rewrite. Either way, all `N/2` results apply to the table (FR-SN-012). | MUST | KD-9 |
| FR-SN-013b | `SeasonState` MUST carry a `ManagedClubId` (the human manager's club); it selects which of the round's fixtures runs through the full `MatchEngine` under the human's tactical influence (`SetTeamTactic`, #21), the rest through the round-resolution model. `ManagedClubId` MUST be serialized in the season blob. **Amended by ERR-030-021 (at #54's approval): `ManagedClubId` MUST become an explicit OPTIONAL**, because an **unemployed** manager is otherwise structurally unrepresentable — today's constructor throws when the id is not in the club set, so a career between jobs cannot be saved at all. When absent, **every** fixture in the round resolves through the round-resolution model and no `MatchEngine` runs. ◑ Spec-text-first: the text lands at approval, the representation change and its **`SEASON_STATE_FORMAT_VERSION` bump** at #54 T2 — **to be combined with `ERR-030-009`'s queued bump on the same block** so existing saves face **one** refusal boundary rather than two. | MUST | KD-9 |

### Board objectives & job-security

| ID | Requirement | Level | KD |
|---|---|---|---|
| FR-SN-014 | `BoardState` MUST hold the literal Stage-0 objective (`FinishAtOrAbove(position P)`) and a job-security scalar / state. **Amended at #45's approval (ERR-030-009):** #30 remains sole owner of the **objective**, but from **#45 T2** the job-security half MUST be a **derived band** (`JobSecurityBand`, a `u8` enum) projected on read from #45's per-club board confidence — **not** independent state. Holding an independent scalar alongside #45's confidence would be two truths for one quantity, diverging at the first restore with nothing to detect it. Consequences: the season block loses its last `float`, and the representation change is a `SEASON_STATE_FORMAT_VERSION` bump (pre-T2 saves rejected fail-loud, no migration — #50's subject). | MUST | KD-6 |
| FR-SN-015 | Board evaluation MUST run at the season boundary (pass/fail against final position) and MUST expose a running "on track?" read from the current table position (a projection, not a mutation of the objective). | MUST | KD-6 |

### Match-outcome producer (NOT ingest)

| ID | Requirement | Level | KD |
|---|---|---|---|
| FR-SN-016 | Each played fixture MUST emit exactly one structured `MatchResult` match-outcome event, deterministic in the result it summarizes. | MUST | KD-3 |
| FR-SN-017 | #30 MUST NOT wire the match-outcome event into #22's phase-1 ingest, and MUST NOT add an ingest entry point to #22. #30 is the **producer only**; ingest activation is gated on #33 (`FR-LW-032`). | MUST | KD-3 |
| FR-SN-018 | When #30 references the world layer it MUST reference only `WorldStore`'s public surface, never `living-world` internals (FR-LW-003). | MUST | KD-3 |

### Save / restore

| ID | Requirement | Level | KD |
|---|---|---|---|
| FR-SN-019 | Season state MUST persist as a **third opaque sub-blob** in `SeasonSaveCodec`, with its own `SEASON_STATE_FORMAT_VERSION`; the codec MUST NOT parse the world or match sub-blobs. | MUST | KD-1 |
| FR-SN-020 | The outer `SEASON_SAVE_FORMAT_VERSION` MUST bump **1 → 2**; the world blob (`WORLD_STORE_FORMAT_VERSION`) and match blob (`MATCH_SAVE_FORMAT_VERSION`) MUST stay byte-untouched. | MUST | KD-1 |
| FR-SN-021 | `SeasonSaveManager.Save`/`Load` MUST carry the season alongside the world and optional match; capture MUST complete before the file is opened (the blob-before-file precedent). *(Signature as amended through #29/#41 T1–T2, the balance pass, #28 T1, #44 T1 and #44's adversarial-review round-4 fix — refreshed at ERR-030-039 after ERR-030-035 (#44 T1, roadmap C1) had gone one landing stale the moment the public form's own `disciplineWired` guard turned out to be bypassable; this row is the single normative copy — §4.4 points here rather than restating it, and Appendix B/B.1 covers only the byte layout, not the call:)* `Save(world, season, matchOrNull, path, trainingClubs, medicalClubs, appearanceClubs, progression, discipline, disciplineWired, finances, transfersOrNull, competitions)` — the three career-block sets, `progression` (a `ProgressionEngine`, #28 KD-4), `discipline` (a `DisciplineState`, #44 Appendix B) and `finances` (a `ClubFinanceEntry[]`, #40 FR-FN-020, added at #40 T1b / ERR-030-049) are all REQUIRED and null-rejecting (T1 AR: an omitted set must not compile into an empty save; `progression`, `discipline` and `finances` follow the identical rule at #28 T1 / #44 T1 / #40 T1b); `disciplineWired` (a `bool`, ERR-030-039) is a tenth, REQUIRED, never-defaulted parameter carrying the fact "a #44 subsystem is driven behind this save at all" — it is NOT derivable from `discipline` itself, because FR-DC-017 drops a tally row the instant it reaches `(0, 0)`, so an empty `DisciplineState` is indistinguishable between "legitimately drained to zero" and "no subsystem wired", and a prior form that hardcoded this flag `true` bypassed the destination-guard it exists to drive — `transfersOrNull` is required and carries the transfer wiring fact (null for unwired, ERR-030-054). `competitions` is required and rejects null (ERR-030-060). The `Save(loop, matchOrNull, path)` overload forwards the loop's registry; `Load(path, …) → SeasonSaveContents` (world, season, the three career-block sets, the reconstructed `Progression` — never null, #28's restored roster authority per KD-4 — the reconstructed `Discipline` — never null, #44's restored tally state — the reconstructed `Finances` — never null, #40's restored per-club entries in ascending `ClubId` order, empty until #40 T2 bootstraps them — transfers, the reconstructed non-null competition registry, and optional match). **#40 deliberately gets no `financesWired` companion to `disciplineWired`**: FR-FN-025 makes a club's entry permanent once `CreateInitial` creates it, so an emptied destination is unambiguously a drop and Appendix B.1's emptiness key is sound for it — the flag exists for #44 only because FR-DC-017 makes an empty tally canonical there. | MUST | KD-1 |
| FR-SN-022 | Save→restore of the full season state (table + fixtures + calendar + board) MUST be byte-identical through one file (round-trip determinism). | MUST | — |
| FR-SN-023 | The season codec MUST throw on an unsupported `SEASON_STATE_FORMAT_VERSION` or `SEASON_SAVE_FORMAT_VERSION`, an out-of-bounds length prefix (overflow-safe bound), or trailing bytes. Appendix B defines the supported v8 and v9 frame layouts. | MUST | F3 |
| FR-SN-024 | A save may land **mid-sequence** in the KD-2 day-advance; a restore MUST equal an uninterrupted advance (`save@day-N mid-advance → restore → advance to N+K == an uninterrupted run`). | MUST | KD-2 |

| FR-SN-035 | A played fixture MUST keep its home and away goals in `SeasonState`, and both MUST be saved. For every club the saved scores MUST add up to its table row (P, W, D, L, GF, GA); the codec MUST refuse a season where they do not, both when writing and when reading, and MUST refuse a score on an unplayed fixture. Points are not part of this check, because they depend on the `[GT]` points values. The boundary roll replaces the fixtures; FR-SN-036 keeps the finished ones. A load MUST NOT emit match-outcome events for them (FR-SN-016). *(Added December 30, 2026 by ERR-030-062.)* | MUST | KD-5 |
| FR-SN-036 | The boundary roll MUST add the season that ends to `SeasonState.PastSeasons` as an immutable `SeasonRecord`: its season number, every club's fixtures with their scores, and the world day of each round. At most `PAST_SEASON_LIMIT` records are kept and the oldest makes room. Records MUST be in ascending order of season number, all before the current season, and MUST be saved; the codec MUST refuse a record that breaks a rule, including a fixture in a round without a day, a fixture without a result, a club outside the career's club set, a club without a match, or more goals than a table row can hold. A finished table is not stored, because it follows from the scores. *(Added December 31, 2026 by ERR-030-063; the last four rules by ERR-030-064.)* | MUST | KD-5 / KD-6 |

### Determinism & neutrality

| ID | Requirement | Level | KD |
|---|---|---|---|
| FR-SN-025 | The whole loop MUST run on the world tick (`WorldClock`), never the 10 Hz / 60 Hz match loops (the world-tick-cadence convention, §1.2). | MUST | §1.2 |
| FR-SN-026 | A no-fixture day MUST advance the world **byte-identically** to a bare `WorldStore.AdvanceDay()` (behaviour-neutral world floor). | MUST | KD-8 |
| FR-SN-027 | Any genuinely stochastic season event MUST draw through a dedicated season RNG sub-stream (`DOMAIN_TAG_SEASON_LOOP = 0x22`, `SubsystemOrdinals.SeasonLoop = 84`); fixture generation is deterministic-from-seed and needs no draw for the single-league case. | MUST | KD-5 |
| FR-SN-028 | The concrete fixture list MUST be serialized in the season blob (not regenerated on load), so a loaded season is independent of generator-version drift. | MUST | KD-5 |

### Multi-season continuity

| ID | Requirement | Level | KD |
|---|---|---|---|
| FR-SN-029 | The season-boundary roll MUST be a single restartable, round-trip-deterministic transform (finalize table → evaluate board → regenerate fixtures for the next season → advance ages [null seam] → reset table). Before settlement, every fixture MUST be played and `WorldStore.CurrentWorldTick` MUST be greater than the final fixture day; callers complete that day through `AdvanceDays(1)`. A refused roll changes no state and a successful roll does not advance the world clock (§3.5, ERR-030-053). | MUST | KD-6 |
| FR-SN-030 | A two-run simulated season from the same seed MUST reach a byte-identical final table (end-to-end determinism). | MUST | — |
| FR-SN-031 | The boundary roll MUST preserve well-defined insertion points between "finalize table" and "regenerate fixtures" without changing the surrounding steps: (a') #43's promotion/relegation transform, and (b') #40's finance-settlement step (appended by ERR-030-003 at #40's approval, positioned after (a') so budgets reflect the post-promotion division). | SHOULD | KD-6 |

### Command surface & view model

| ID | Requirement | Level | KD |
|---|---|---|---|
| FR-SN-032 | `SeasonLoop` MUST be the sole writer of season state; season state MUST be mutable only through the public command API (`AdvanceToNextFixtureDay`, `AdvanceDays` — the bounded free-advance, refused past the season's last fixture day and past the next season's opening day, KD-4 — `AdvanceAndPlayNextRound`, the boundary roll), never by field access. | MUST | KD-7 |
| FR-SN-033 | `SeasonViewModel` MUST expose the table + fixture list + calendar position as **read-only value copies** for #37/#38; reading MUST NOT mutate season state or affect the save digest (observer-neutral). | MUST | KD-7 |
| FR-SN-034 | Every world-tick spec #30 must tick **whose own T-phase has not yet landed** (#33/#31/#34/#42/#45/#32/#35/#53/#54 today) MUST be a **documented null seam** in the KD-2 tick order, never an invented interface (FR-LW-031). **#29 and #41 are no longer in that set** *(amended at the balance-pass AR pass 12, M1 — this row had continued to mandate them as null seams after #29/#41 T2 made slots 2 and 4 LIVE, contradicting §3.3's slot list)*: `SeasonLoop.RunCareerDaySteps` drives `AdvanceTrainingDay` at slot 2 and `AdvanceMedicalDay` at slot 4 (§3.3.2). **#28 is no longer in that set either** *(amended August 8, 2026 by ERR-030-030 — #28 T2a made slot 1 LIVE the same day)*: `RunCareerDaySteps` drives `ProgressionEngine.AdvanceDay` at slot 1, ahead of #29's slot 2, and the null-seam MUST applies only to the specs still unlanded. The injuries seam (#41) was appended as step 4 by ERR-030-002 at #41's approval; the transfers seam (#31) was appended as step 5 by ERR-030-004 at #31's approval; the staff seam (#34) was appended as step 6 by ERR-030-006 at #34's approval (both deep-tier position reservations — empty at minimal); the academy seam (#42) was appended as step 7 by ERR-030-007 at #42's approval (a latched one-shot that goes live at #42's own T-phase); the board seam (#45) was appended as step 8 by ERR-030-008 at #45's approval (one bounded integer drift per **modelled** club, also live at #45's own T-phase). **Extended July 27, 2026 (the ten-spec approval wave) to #32/#35/#53/#54, and reconciled:** `ERR-030-007` had been filed **twice** (#42 academy *and* #32 scouting), leaving two step 7s and two step 8s — §3.3.1 records the reconciliation. #32 scouting is **step 9**; the #35 media-expiry seam is **step 10** (ERR-030-022); the #54 tenure seam is **step 11** (ERR-030-021, after board because it reads that day's confidence); `AdvanceDay` remains **step 12**. **T3b1 (ERR-030-052):** #40 daily accounting is live at **11a**, outside pre-round replay and immediately before step 12, with zero amounts and the sole #40-owned disabled gate; it adds no daily cursor. The #53 facilities seam is **step 0** (ERR-030-020) — numbered zero rather than inserted as a new 1 because it must precede its same-day consumers (steps 2/4/7) *and* the slots six approved specs cite by number must not move. | MUST | KD-2 |

## 2.2 Data structures

- **`Fixture`** (readonly struct): `RoundIndex (int)`, `HomeClubId (int)`, `AwayClubId (int)`,
  `Played (bool)`, `HomeGoals (int)`, `AwayGoals (int)`. The goals are 0 until the fixture is played.
  `Played` and the goals are set once, together; the rest is the immutable schedule. The table stays
  the standings of record, and FR-SN-035 ties the two *(ERR-030-062; v2.8 kept the result on the table only)*.
- **`SeasonRecord`** (sealed class, immutable): `SeasonNumber (int)`, `Fixtures`, `Calendar (SeasonCalendar)` with the
  cursor after the last round. One finished season (FR-SN-036).
- **`LeagueTableRow`** (value type): `ClubId (int)`, `Played/Won/Drawn/Lost (int)`,
  `GoalsFor/GoalsAgainst (int)`, `GoalDifference (int, = GF−GA)`, `Points (int)`.
- **`LeagueTable`** (sealed class over `LeagueTableRow[]`): `ApplyResult(...)`, `OrderedView()`
  (returns rows in the FR-SN-007 tie-break order — read-only copy).
- **`SeasonCalendar`** (value type): `NextRoundIndex (int)`, `RoundToDay (int[])` (round → world-day),
  the KD-4 cursor.
- **`BoardObjective`** (readonly struct): `TargetPositionOrBetter (int)`.
- **`BoardState`** (value type): `Objective (BoardObjective)`, `JobSecurity`. **From #45 T2 (ERR-030-009)** `JobSecurity` is a **derived `JobSecurityBand` enum** over #45's per-mille board confidence — projected on read, never stored as independent truth. Until #45 T2 it remains #30's own scalar.
- **`MatchResult`** (readonly struct): `HomeClubId`, `AwayClubId`, `HomeGoals`, `AwayGoals`,
  `RoundIndex`, `WorldDay` — the match-outcome producer payload (KD-3).
- **`SeasonState`** (sealed class): `Seed (ulong)`, `ManagedClubId (int)`, `ClubIds (int[])`,
  `Fixtures (Fixture[])`, `Table (LeagueTable)`, `Calendar (SeasonCalendar)`, `Board (BoardState)`,
  `SeasonNumber (int)` — the season sub-blob's serialized surface. `PastSeasons (SeasonRecord[])` holds the
  finished seasons, oldest first (FR-SN-036).
- **`SeasonLoop`** (sealed class, the composition root): owns `SeasonState`; holds references to the
  `WorldStore` and the active-or-null `MatchEngine` (the managed club's in-progress fixture); since
  #29/#41 T2 also holds the optional **career PAIR** — `PlayerCareerStates` + the `ISquadProvider` it
  was bound to (half-supplying or later swapping the provider is refused, F7); since **#44's C1/C2
  landing (ERR-030-035)** also holds the optional, UNPAIRED `DisciplineState` — unlike the career pair
  and the progression store, #44 has no day step, no cursor and no roster dependency, so nothing here
  can fall out of step with it — taken as `disciplineOrNull` on both the public constructor and
  `Restore`, and exposed read-only via `Discipline`; internally also takes an `IFixtureDisciplineDriver`
  (round-3 M16) — a constructor-injected collaborator the per-round serve+commit step is driven
  through, defaulting to a thin pass-through over the loop's own `DisciplineRules`, so a test can
  substitute a failing collaborator without process-static state (FR-CS-051..054); since **#40 T1b's
  review correction (ERR-030-050)** also holds a canonical snapshot copy of `ClubFinanceEntry[]`, accepted
  as `financesOrNull` by `Restore` and kept private — unlike `Discipline`, no public property is exposed;
  the state reaches persistence only through the assembly-internal `FinanceEntriesForSave()` clone, so
  populated finance state loaded from the frame survives `Save(SeasonLoop, ...)`. Empty is legal before
  T2; once non-empty, its ClubIds exactly match `SeasonState.ClubIds`. T2 still owns `CreateInitial` and `SettleFinances`, not this carrier;
  exposes
  the command API (`AdvanceToNextFixtureDay`, `AdvanceDays`, `AdvanceAndPlayNextRound(ISquadProvider)`,
  `RollToNextSeason`, `View`) + `Snapshot()`/`Restore()` for the season sub-blob.
- **`ClubFinanceEntry[]`** (#40-owned entries, loop-held since T1b / ERR-030-050): the persisted
  current-season finance carrier. `SeasonLoop` snapshot-copies and canonicalizes it at composition,
  holds it in the private `_finances` field with NO public accessor, and forwards a defensive copy on the
  loop save path through the assembly-internal `FinanceEntriesForSave()`. Empty is the legal
  pre-T2 state; non-empty ClubIds MUST exactly equal `SeasonState.ClubIds`. Runtime bootstrap and mutation
  remain T2 responsibilities.
- **`DisciplineState`** (#44-owned, `TacticalDirector.Discipline`; added at ERR-030-035, #44 C1/C2
  landing — the identical gap ERR-030-028/ERR-030-032 filed against the appearance and progression
  types on the exact prior subsystems to wire, recurring here on the next one). The per-player,
  per-`CompetitionId` card/ban tally (#44 §2.2/Appendix B). Serialized as the season frame's seventh
  mandatory sub-blob (`DISC`, `DISCIPLINE_SAVE_FORMAT_VERSION`, `SEASON_SAVE_FORMAT_VERSION` **5 → 6**).
  The sole mutator is `DisciplineRules`, held internally by `SeasonLoop` and never handed out; #44
  itself has no day step and registers no RNG stream (FR-DC-019), so it needs none of F8's per-cursor
  machinery.
- **`PlayerCareerStates`** (sealed class, #30-owned since #29/#41 T2): the three parallel per-club
  career state sets — #29 training, #41 medical, #30 appearance — keyed `(ClubId, PlayerId)` with
  globally-unique player ids (ERR-041-019), the single place #30 calls either sibling subsystem from,
  and the owner of the shared per-cursor clock predicates (F8). *(Added at AR pass 12 M2 — this
  section declared no career and no appearance state three landings after both became load-bearing,
  which is how the APPR layout came to ship unspecified, ERR-030-028.)*
- **`AppearanceState`** (struct, per player): `RecentBits (u32)` — the lazily-shifted appearance
  day-bitmask, shifted at READ time — and `BitsAsOfWorldDay (u32)` — the day the bits are anchored to
  (never ahead of the clock, F8). Byte layout pinned in Appendix B.1 (ERR-030-028).
- **`ClubAppearanceStates`** (sealed class): one club's `PlayerIds`/`AppearanceState[]` pair — the
  appearance third of the career triple, serialized as the `APPR` sub-blob.
- **`ProgressionEngine`** (#28-owned, `TacticalDirector.PlayerProgression`; added at ERR-030-032, AR
  pass 5 over the #28 T1/T2a landing — this section declared no #28 type at all, the identical gap
  ERR-030-028 filed against the appearance types one landing earlier, on the exact next subsystem to
  wire). **The ROSTER AUTHORITY (#28 KD-4), not an overlay.** `SeasonLoop` holds it optionally, drives
  its daily step at KD-2 slot 1 (`AdvanceDay`), and — when it is populated — projects the season's
  `ISquadProvider` from it rather than from any separately-supplied one (§4.3/§3.3). Serialized as the
  season frame's `PROG` sub-blob (`PROGRESSION_SAVE_FORMAT_VERSION`, Appendix B), the block that made
  `SEASON_SAVE_FORMAT_VERSION` 4 → 5 (ERR-030-030) — unlike training/medical/appearance state, which
  overlay a roster that still comes from the world-seed bootstrap, this block carries the evolving
  `PlayerRecord` set itself, so from frame v5 a career's roster is a function of the SAVE, never a
  from-the-seed rebuild.
- **`ProgressionSquads`** (sealed class, `src/season-save/ProgressionSquads.cs`): the `ISquadProvider`
  projection `SeasonLoop` builds over a populated `ProgressionEngine` (`ResolveByClubId(clubId) =>
  progression.SquadFor(clubId)`) — the mechanism by which #28, once wired, becomes its own provider
  without #30 or `match-engine` needing a second roster-resolution surface. Lives here rather than in
  `player-progression` because `ISquadProvider` is a `match-engine` type #28 §4.1 forbids #28 to
  reference (the same reason `ProgressionSquads` was already noted in the root `CLAUDE.md` assembly map
  as living in `season-save`, one layer this section had not caught up to).
- **`ProgressionBlock`** (typed frame block, `src/season-save/ProgressionBlock.cs`): the compile-time
  half of ERR-028-004/ERR-029-005's "a format version is not a format identifier" rule for the #28 sub-blob
  — joins `TrainingBlock`/`MedicalBlock`/`AppearanceBlock` at the `SeasonSaveCodec.Encode` seam so a
  positional mistake among the frame's four same-shaped opaque payloads needs a build error, not a
  load-time one.
- **`SeasonViewModel`** (readonly struct): read-only value copies of the table view, fixture list, and
  calendar position for #37/#38.

## 2.3 Failure modes

| ID | Trigger | Response |
|---|---|---|
| F1 | `FixtureScheduler.Generate` with `N < 2` | throw (fail-loud); no partial schedule |
| F2 | `ApplyResult` with unknown club / self-fixture / negative goals | throw; table unchanged |
| F3 | Season codec: bad format version / out-of-bounds length prefix / trailing bytes | throw from `Decode`; no partial restore (the `MatchSaveCodec` posture) |
| F4 | Restore with "next fixture day < current WorldClock day" (KD-4 invariant violated) | throw; corrupt/inconsistent save rejected |
| F5 | `AdvanceAndPlayNextRound` when the cursor is past the last round (season already complete); or `RollToNextSeason` while any fixture is unplayed or the final fixture day is not completed | throw / documented no-op per §3 — complete the final fixture day with `AdvanceDays(1)` before rolling; the roll refuses incomplete fixtures or a pending final day before any boundary writes (ERR-030-053) |
| F6 | `AdvanceAndPlayNextRound` with an `ISquadProvider.ResolveByClubId` that cannot resolve the managed fixture's `ClubId` (or a non-managed fixture, when the minimal identity full-sims every fixture) | throw from the config/resolve path (the #27 `ISquadProvider` fail-loud contract) |
| F7 | A career paired wrong at composition: `SeasonLoop` constructed with a career but no provider (or vice versa — two providers would train one league and play another), with a career that does not cover the season's clubs, or `AdvanceAndPlayNextRound` invoked with a DIFFERENT provider than the pair bound at construction | throw at composition / at the call (`ArgumentException`) — every symptom of a mispair downstream is a plausible table rather than a crash (the #29/#41 T2 rule) |
| F8 | Any persisted per-player career cursor outside the coherent band relative to the world clock — the **four** persisted per-player cursors are #29/#41's `LastAdvancedWorldDay`, #28's progression `LastAdvancedWorldDay` (ERR-028-007 — the fourth cursor, added at #28 T1/T2a and enforced on the same terms as its siblings; `src/season-save/SeasonSaveManager.cs`'s own comment labels it exactly that), and the appearance anchor's `BitsAsOfWorldDay`. #29/#41/#28 cursors AHEAD of the clock or LAGGING it by ≥ 2 (ahead = the F6-idempotency silently skips the day step; lag ≥ 2 = the sibling specs' F7 gap refusal fires on every later advance and, the day steps running before the clock increment, can never close — the career wedges permanently while saving cleanly; **#28's lag case is worse still**, because `ProgressionEngine.AdvanceDay` REPLAYS a gap rather than banking one day, so a mispaired file would bank N days of growth in one call from a single day's inputs, invisibly); the appearance anchor AHEAD only (it has no gap contract). **#28 is the one exception to the sentinel exemption its siblings carry (ERR-028-014):** #29/#41's fresh state is exempt from this band check at their own never-advanced sentinel (a fresh state with no clock-anchored quantity is coherent at any clock), but the sentinel is not a legal #28 store state at all — `ProgressionEngine.SeedFrom` anchors the cursor at the seed day, never the sentinel, and `FromBlocks` refuses a lifecycle carrying it — so #28's cursor is checked against the coherent band unconditionally, with no exempted value. | throw at Save, at Load AND at composition (`InvalidOperationException`) — the save root and `SeasonLoop`'s constructor share one predicate set (`PlayerCareerStates`' per-cursor owners), so the two gates cannot drift |
| F9 | The composed availability filters leave a club unable to field the formation even with EVERY squad member pressed back in (ERR-030-029 — the §3.4 depleted-squad rule's terminal case) | throw (`InvalidOperationException`) at selection — a roster-integrity bug, not a football outcome; the back-fill itself is the defined non-throwing path, and it is **tiered** (ERR-030-042): the merely injured first (ascending remaining recovery, ties by earliest roster position), then — only once no injured player remains and the club still cannot field the formation — the suspended (earliest roster position), the selector probed after each. The tier is a separate discriminator from the ordering key, which #41 alone writes; see §3.4 for the rule and for why deriving one from the other inverts it silently |
| F10 | A #28 player's `BirthWorldDay` anchor sits AHEAD of the world clock (`ERR-028-019` back-prop, AR pass 6 M2(b)) — a DIFFERENT invariant from F8's cursor-vs-clock rule, checked ahead-only, never for lag: an anchor arbitrarily far in the PAST is the ordinary case for a generated player (#28 §3.1.1 / ERR-028-006), but one ahead of the clock is corrupt state — #28's own `GrowthProjection.AdvanceDayForPlayer` fails loud on the resulting negative `ageDays` (#28 §3.1.1's M2(a) guard), but only once a day step reaches the player; this is the boundary that refuses the pairing BEFORE that. `ProgressionSaveCodec`'s own value gates (#28 §3.5) cannot enforce this half — the codec has no world clock to bound the anchor's upper end against, only the format's own `uint.MaxValue` ceiling | throw at `SeasonLoop` composition AND at `SeasonSaveManager.Save`/`.Load` (`InvalidOperationException`) — `PlayerCareerStates.RequireBirthWorldDayWithinClock`, one shared owner both boundaries delegate to, mirroring F8's own parallel-surface discipline |

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-22 | — | Initial FR set FR-SN-001..034, data structures, failure modes F1–F6, from supplement v0.2. |
| 0.2 | 2026-07-22 | — | Section-file PASS-1: whole-round resolution (KD-9 / FR-SN-012/013a/013b / §3.4 / ManagedClubId), API-name corrections (`RunTick`→`MatchEnded`, `ResolveByClubId`), `uint` world-day, KD-collision + label reconciliation. See section-9 §9.3. |
| 0.3 | 2026-07-23 | — | Back-prop ERR-030-002 (at #41 approval): FR-SN-034 tick-order null-seam enumeration extended to include Injuries #41 (appended as step 4). |
| 0.4 | 2026-07-23 | — | Back-prop ERR-030-003 (at #40 approval): FR-SN-031 now enumerates two insertion points — (a') #43 promo/rel and (b') #40 finance settlement (after (a')). |
| 0.5 | 2026-07-23 | — | Back-prop ERR-030-004 (at #31 approval): FR-SN-034 tick-order null-seam enumeration extended to include Transfers #31 (appended as step 5, a deep-tier position reservation). |
| 0.6 | 2026-07-23 | — | Back-prop ERR-030-006 (at #34 approval): FR-SN-034 tick-order null-seam enumeration extended to include Staff #34 (appended as step 6, a deep-tier position reservation; `AdvanceDay` → step 7). |
| 0.7 | 2026-07-24 | — | Back-prop ERR-030-007 (at #42 approval): FR-SN-034 tick-order null-seam enumeration extended to include Youth Academy #42 (appended as step 7; `AdvanceDay` → step 8). |
| 0.8 | 2026-07-25 | — | Back-props ERR-030-008 + ERR-030-009 (at #45 approval): FR-SN-034 enumeration + `AdvanceDay` → step 9 for the new board seam (step 8); FR-SN-014 and the §2.2 `BoardState` entry amended so that from #45 T2 `JobSecurity` is a **derived band** over #45's confidence rather than independent state — #30 keeps the objective and its evaluation; only the job-security half becomes a projection. |
| 0.9 | 2026-07-27 | — | Back-props landed atomically with the ten-spec approval wave: **ERR-030-020** (#53 facilities seam, numbered **step 0** — see §3.3.1 for why it is 0 and not a new 1), **ERR-030-021** (#54 tenure seam at step 11 + `ManagedClubId` becomes an explicit OPTIONAL so an unemployed career is representable, ◑ bump at T2, to be combined with ERR-030-009's), **ERR-030-022** (tick-order reconciliation — `ERR-030-007` had been filed twice, leaving two step 7s and two step 8s; #32 scouting → 9, #35 media expiry → 10, `AdvanceDay` → 12), **ERR-030-016** (the resolve→filter→configure seam admits more than one consumer; the current pair composes order-independently **because both are removals**, stated as a property to preserve). FR-SN-013b + FR-SN-034 amended. |
| 1.0 | 2026-08-08 | — | **Balance-pass AR pass 11 (M1 + M2)**: FR-SN-013's ERR-030-009 clause still read "MAY be filtered … empty until #44 T2" while the seam has been LIVE, unconditional, both-clubs-both-paths since #29/#41 T2 — §3.4 was corrected at AR pass 5 and the sweep stopped there, leaving the requirements section an implementer reads first contradicting the section that describes the loop (three false statements in one MUST). FR-SN-021 refreshed (the four-argument signature was three landings and three parameters stale; Appendix B had moved at v0.5/v0.6, §2 had not). **F7/F8 added**: the composition-pairing refusals and the cross-blob cursor-vs-clock rule — enforced at three boundaries in two directions over three cursor kinds since the T2/pass-5/pass-6 landings — had ONE appendix sentence (one cursor kind, one direction, one boundary) as their entire normative source; the pass-9-L4 class ("a production fail-loud with no spec row"), six refusals wide at #30. |
| 1.1 | 2026-08-08 | — | **Balance-pass AR pass 12 (M1 + M2 + L5)** — pass 11's own fixes completed to their class: **FR-SN-034** still MANDATED #29/#41 as null seams one row below the FR-SN-013 pass 11 corrected (amended to landed-live at slots 2/4, the MUST restricted to unlanded specs); **§2.2** declared a `SeasonLoop` with no career pair and knew nothing of `PlayerCareerStates`/`AppearanceState`/`ClubAppearanceStates` three landings after all became load-bearing — the gap that let the APPR layout ship unspecified (ERR-030-028) and forced F7/F8 to cite undeclared members; **FR-SN-032/F5** gain `AdvanceDays` (a public command with three fail-loud refusals, absent from every list) and the roll's `RequireEveryFixturePlayed` half.**F9** (M4, ERR-030-029): the depleted-squad terminal refusal — see §3.4's new rule. |
| 1.2 | 2026-08-08 | — | **ERR-030-030** (found at #28 T2a implementation): **FR-SN-034** dropped #28 from the null-seam enumeration — #28's `AdvanceDay` went LIVE at slot 1 the same day, the identical stale-seam-text class corrected for #29/#41 at AR passes 11/12, recurring on the next subsystem to wire. See also §3.3, §3.5 step (d), and `appendices.md` Appendix A/B, corrected in the same commit. |
| 1.3 | 2026-08-09 | — | **ERR-028-014** (found at #28 implementation, August 8–9, 2026): #28's `ProgressionEngine.SeedFrom` now anchors `LastAdvancedWorldDay` at the seed day and `FromBlocks` refuses a lifecycle carrying the never-advanced sentinel, retiring that sentinel from #28's legal store states — but `AdvanceDay_FirstCall_AdvancesExactlyOneDay`'s reasoning survived nowhere else that mattered until this row: **F8** still enumerated only three cursor kinds (#29, #41, the appearance anchor) with no mention of #28's, and carried no statement of the exception. Corrected: F8 now names #28's progression `LastAdvancedWorldDay` as the fourth persisted per-player cursor (ERR-028-007), states its worse-case lag consequence (`AdvanceDay` replays a gap rather than banking one day), and states the #28-only exception to the sentinel exemption — #29/#41's fresh state carries no clock-anchored quantity so "never advanced" is exempt at any clock, while #28's fresh state derives age from `BirthWorldDay` so the same exemption would have meant something different at every clock value, which is why #28 has none. `appendices.md` Appendix B.1 corrected in the same commit (the identical duplicated-description class F8's own row exists to prevent — one paragraph, two homes). |
| 1.4 | 2026-08-10 | — | **ERR-030-032** (AR pass 5 over the #28 T1/T2a landing, no code change, found alongside #28's own ERR-028-017): two staleness gaps this section is the natural home for. **FR-SN-021** still showed `Save(world, season, matchOrNull, path, trainingClubs, medicalClubs, appearanceClubs)` — seven arguments — one landing after #28 T1 added a required, null-rejecting eighth (`progression`), and `Load`'s return description omitted `Progression` even though `SeasonSaveContents.Progression` is never null. Corrected to the eight-argument form with `progression` marked REQUIRED/null-rejecting, and `Progression` added to the `Load` description. **§2.2** declared no #28-owned type at all — the identical gap AR pass 12 filed as part of ERR-030-028 for the appearance types one landing earlier, recurring verbatim on the very next subsystem to wire. Added `ProgressionEngine` (the ROSTER AUTHORITY, KD-4, not an overlay), `ProgressionSquads` (the `ISquadProvider` projection, living in `season-save` because #28 §4.1 forbids #28 itself from referencing that `match-engine` type), and `ProgressionBlock` (the typed frame block, ERR-028-004's compile-time half), mirroring how the appearance types were added. |
| 1.5 | 2026-08-11 | — | **ERR-028-019 back-prop** (docs close-out for #28's AR passes 5-8, four production landings with no `docs/specs/` edit): new **F10** — `PlayerCareerStates.RequireBirthWorldDayWithinClock` (AR pass 6 M2(b)), refusing a #28 `BirthWorldDay` anchor ahead of the world clock at `SeasonLoop` composition and at `SeasonSaveManager.Save`/`.Load`. This is NOT a restatement of F8 — F8 governs the four persisted per-player CURSORS (checked both ahead and for lag); F10 governs #28's birth ANCHOR (checked ahead-only, since an anchor arbitrarily in the past is ordinary). Both rules share the same two-boundary, one-shared-owner discipline. See `player-progression-lifecycle/section-3.md` §3.5 for the #28-side citation and Appendix B.1 for the full mechanism. No code changed by this back-prop. |
| 1.6 | 2026-08-13 | — | **ERR-030-035** (#44 T1, roadmap C1): **FR-SN-021** refreshed again — `Save(world, season, matchOrNull, path, trainingClubs, medicalClubs, appearanceClubs, progression, discipline)`, the ninth argument `discipline` (a `DisciplineState`, #44 Appendix B) REQUIRED and null-rejecting on the identical terms as `progression`; `Load`'s return description gains the reconstructed `Discipline` (never null, #44's restored per-player tally). |
| 1.7 | 2026-08-13 | — | **ERR-030-035, consumers half** (#44 C1/C2 landing): FR-SN-013's seam-occupancy sentence stopped one landing short of the FR-SN-021 byte-layout half above — it still described #44 joining "at its own T-phase" after #44 had actually joined. Corrected: the seam is occupied by #41's medical view and #44's suspension view; only #36 remains a future joiner. |
| 1.8 | 2026-08-13 | — | **M21**, a fifth adversarial-review pass over the #44 C1/C2 landing (cites ERR-030-035): §2.2 declared no `DisciplineState` and no #44-holding fields on `SeasonLoop` at all — the identical gap this section's own v1.2 (career pair/appearance types) and v1.4 (`ProgressionEngine`) rows record closing on the two prior subsystems wired, recurring verbatim on #44. New `DisciplineState` bullet (the #44-owned per-player tally, `DISC` sub-blob, `SEASON_SAVE_FORMAT_VERSION` 5 → 6). `SeasonLoop`'s bullet extended: the optional, UNPAIRED `DisciplineState` (no day step, no cursor, so nothing to fall out of step with — unlike the career pair), the `Discipline` read-only accessor, `disciplineOrNull` on both the constructor and `Restore`, and the internal `IFixtureDisciplineDriver` seam (round-3 M16) the per-round serve+commit step is driven through. |
| 1.9 | 2026-08-15 | — | **M26** (#44 adversarial-review round 4, `open-issues.md`): **FR-SN-021** was nine arguments — `Save(world, season, matchOrNull, path, trainingClubs, medicalClubs, appearanceClubs, progression, discipline)` — against `SeasonSaveManager.Save`'s real ten (verified by reading `src/season-save/SeasonSaveManager.cs`'s live signature): ERR-030-039 (v2.23, filed and fixed the same round as v1.6/v1.8 above) had promoted a tenth, required, never-defaulted `disciplineWired: bool` parameter onto the public form after finding the prior `discipline`-implies-wired reasoning bypassable — a fix this section never picked up. Refreshed to the true ten-argument signature, with `disciplineWired`'s purpose stated (it is not derivable from `discipline`, since FR-DC-017 makes an empty tally ambiguous between "drained" and "unwired"). Also notes this row as the SINGLE normative copy of the signature — `section-4.md` §4.4 already points here rather than restating it (AR pass 13 M3 deleted that second copy), and Appendix B/B.1 covers only the byte layout, not the call — so no third copy exists to reconcile. |
| 2.0 | 2026-08-15 | — | **`ERR-030-042`** (reviewed High, spec-only): **F9**'s parenthetical gloss on the depleted-squad back-fill — "least-injured first, selector-probed" — restated §3.4's single-ordering-key description of a rule the code has implemented in TWO TIERS since the #44 C1/C2 landing (injured first; a suspended player only once no injured one remains — #44 §2.3/§7.2's owner decision, which #30's own spec set never stated). F9 now names both tiers, states that the tier is a discriminator separate from the ordering key #41 alone writes, and points at §3.4, where the rule, the requalified inheritance ("the INVARIANT, not the ordering") and the zero-default trap are stated in full. NO code change — the code is correct. |
| 2.1 | 2026-09-10 | — | **ERR-030-049** (#40 T1b): FR-SN-021's `Save` signature refreshed to eleven arguments with the new required, null-rejecting `finances` (`ClubFinanceEntry[]`, #40 FR-FN-020), and `Load`'s return description gains the reconstructed `Finances` (never null, ascending `ClubId`, empty until #40 T2 bootstraps the entries). The row also now records why #40 gets **no** `financesWired` companion to `disciplineWired` — FR-FN-025 makes a finance entry permanent once created, so Appendix B.1's emptiness key is sound for it, whereas FR-DC-017 makes #44's empty tally canonical and forced the wiring key there. §2.2 is deliberately untouched: unlike the M21 finding at v1.8, `SeasonLoop` holds no #40 type at T1b; it acquires one at T2 with the resume seam, and that is when a §2.2 bullet is owed. |
| 2.2 | 2026-09-10 | — | **ERR-030-050 review correction.** §2.2 now records the T1b `SeasonLoop` finance carrier, `financesOrNull` restore seam, the private-with-no-public-accessor holding whose only persistence surface is the assembly-internal `FinanceEntriesForSave()` clone, and current-season ClubId coherence. T2 remains the producer phase for `CreateInitial` and `SettleFinances`. Supersedes v2.1's claim that all loop-held finance state was deferred. |
| 2.3 | 2026-10-08 | — | **T3b1 / ERR-030-052.** FR-SN-034 includes finance completion slot 11a without renumbering existing slots. |
| 2.4 | 2026-10-09 | — | **ERR-030-053 / PR #491 Codex review.** require final fixture day completion before the atomic boundary roll. |
| 2.5 | 2026-11-18 | — | Define the opt-in shutdown cancellation contract for FR-SN-012. |
| 2.6 | 2026-11-19 | — | Owner approved the v2.5 FR-SN-012 wording as stated: a successful round command resolves the whole round; only the owned-squad cancellation overload may stop during shutdown (§3.4), and the caller then discards the loop and resumes from the last completed save. No requirement text changed. |
| 2.7 | 2026-12-22 | — | Align FR-SN-023 with the v8 and v9 frame layouts in Appendix B. |
| 2.8 | 2026-12-22 | — | Update the normative save and load signatures for transfers and the required competition registry (ERR-030-060). |
| 2.9 | 2026-12-30 | — | **ERR-030-062** (owner request): FR-SN-035 added; `Fixture` carries its score. |
| 2.10 | 2026-12-31 | — | **ERR-030-063** (owner request): FR-SN-036 and `SeasonRecord` added; FR-SN-035 points to it. |
| 2.11 | 2026-12-31 | — | **ERR-030-064**: FR-SN-036 names four more broken records that are refused: a missing result, an unknown club, a club without a match, and a goal count no table can hold. |
#endregion
