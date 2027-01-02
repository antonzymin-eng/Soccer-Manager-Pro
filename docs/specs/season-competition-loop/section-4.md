# Season & Competition Loop Specification #30 — Section 4: Architecture

**Created:** July 22, 2026
**Last Updated:** December 31, 2026 (v1.10 — ERR-030-063: `SeasonRecord.cs` in the file layout)
**Last Updated (prior):** December 30, 2026 (v1.9 — ERR-030-062: §4.6 the saved score is on the fixture; the event list stays on the loop)
**Last Updated (prior):** December 22, 2026 (v1.8 — Record the v9 competition block and season-save composition (ERR-030-060).)
**Last Updated (prior):** November 5, 2026 (v1.7 — ERR-030-059 / DOC-L4: complete optional transfer ownership, restore/persistence and mutation API inventory.)
**Last Updated (prior):** November 5, 2026 (v1.6 — ERR-030-059: list live owner transfer diagnosis and headroom observer wrappers.)
**Last Updated (prior):** October 18, 2026 (v1.5 — ERR-030-054: the §4 file-map frame-version line carried to 8 for #31 T1)
**Last Updated (prior):** October 9, 2026 (v1.4 — ERR-030-053: document the final-day precondition without a new save cursor)
**Last Updated (prior):** October 8, 2026 (v1.3 — live finance state participates in daily identity accounting without additional persistence)
**Last Updated (prior):** September 11, 2026 (v1.2 — T2b review correction: legacy empty finance initialization is Restore-only; generic composition remains validation-only/fail-loud)
**Last Updated (prior):** September 11, 2026 (v1.1 — ERR-030-051 / #40 T2b: live bootstrap/settlement and finance observer/query/command surfaces on the #30 composition root)
**Last Updated (prior):** September 10, 2026 (v1.0 — ERR-030-050: the T1b resume/composition surface includes `SeasonLoop.Restore(..., financesOrNull)` and loop-held finance state. Prior update follows)
**Last Updated (prior):** September 10, 2026 (v0.9 — ERR-030-049, #40 T1b: §4.2's frame-version delta line
1 → 7, `FinanceBlock.cs` added to the file layout, and BOTH asmdef lines annotated — the production
one gains `ClubFinances` and the tests one names it too, because Unity asmdef references are not
transitive. §4.3's `SeasonLoop` holdings list is deliberately untouched: T1b adds no loop state, and
the resume seam lands at T2 with the producer)
**Last Updated (prior):** August 15, 2026, later (v0.8 — ERR-030-043, extending ERR-030-035, found in a
reviewed-findings pass: §4.3's `SeasonLoop` holdings list still had no #44 entry — ERR-030-035 (v0.7)
amended §4.2's file layout for the same landing but left this list untouched, the THIRD recurrence of
this section's own recorded omission class after the v0.4 and v0.6 rows below. New bullet naming
`_discipline`/`_disciplineRules`/`Discipline`/`_disciplineDriver`, verified against
`src/season-save/SeasonLoop.cs`)
**Last Updated (prior):** August 13, 2026 (v0.7 — ERR-030-035, #44 T1 (roadmap C1): §4.2's `SEASON_SAVE_FORMAT_VERSION` delta line 1 → 6, and `DisciplineBlock.cs` added to the file layout)
**Last Updated (prior):** August 10, 2026 (v0.6 — ERR-030-032: AR pass 5 over the #28 T1/T2a landing found this section stale in three more places — §4.2's `SEASON_SAVE_FORMAT_VERSION` delta line still read 1 → 4 after #28 T1's 4 → 5 bump, and was missing `ProgressionBlock.cs`/`ProgressionSquads.cs`; §4.3's `SeasonLoop` holdings list had no mention of `_progression`, the `Progression` property, or its three constructor refusals)
**Last Updated (prior):** August 8, 2026, later same day (v0.5 — AR pass 14 L4: §4.2's leftover 1 → 2 delta line corrected to 1 → 4; the tests list marked illustrative)
**Last Updated (prior):** August 8, 2026 (v0.4 — balance-pass AR pass 13 M3: §4 was three landings stale — §4.4's third signature copy deleted in favour of Appendix B, §4.3 gains the career pair + AdvanceDays, §4.2 the eight T1/T2/D2 files)
**Last Updated (prior):** July 26, 2026 (v0.3 — ERR-030-012 §4.5 keyed-not-cursor correction + ERR-030-013 §4.6 producer-record location, both found at #30 T2 implementation; prior v0.2 section-file PASS-1 reconciliation, §9.3)
**Version:** 1.8
**Status:** APPROVED
**Source:** `docs/tracking/season-competition-loop-design.md` v0.2

---

## 4.1 Assembly placement

The season loop lives in the existing **`TacticalDirector.SeasonSave`** assembly (`src/season-save/`)
— the composition/persistence layer that already sits **above both** `match-engine` and
`living-world` and is the only assembly permitted to reference both (FR-LW-003 keeps those two
independent; the season root is their `match-viewer`-over-`match-engine` layer class). #30 adds no new
cross-layer reference direction: it extends a root that already references
`TacticalDirector.MatchEngine` + `TacticalDirector.LivingWorld` + `TacticalDirector.DeterministicSim`,
and (for FR-SN-012's `ConfigureSquads` / `ISquadProvider`) the `TacticalDirector.PlayerDatabase`
reference the season-save tests already carry.

```
                 TacticalDirector.SeasonSave   (season loop lives here — above both)
                    │            │
        ┌───────────┘            └───────────┐
   match-engine                         living-world
   (#1..#17 substrate)                  (#22 — never references match-engine, FR-LW-003)
        │                                    │
        └──────────── deterministic-sim ─────┘   (#16 — referenced by all)
```

**No new assembly.** `SeasonLoop`, `FixtureScheduler`, `LeagueTable`, `SeasonCalendar`, `BoardState`,
`MatchResult`, `SeasonState`, `SeasonViewModel` are new files under `src/season-save/`, alongside
`SeasonSaveManager`/`SeasonSaveCodec`/`SeasonSaveConstants`.

## 4.2 File layout (proposed — pinned at T-phase)

```
src/season-save/
├── season-save.asmdef            ← existing; gains PlayerDatabase ref (already in the tests asmdef); + ClubFinances at #40 T1b (ERR-030-049), an intra-Tier-7 edge
├── SeasonSaveConstants.cs        ← existing; SEASON_SAVE_FORMAT_VERSION 1 → 9 across #30 T1 / #29-#41 T1 / D2 / #28 T1 / #44 T1 / #40 T1b / #31 T1 / #43 T1 (ERR-030-060) (ERR-030-032 — this line read "1 → 4", one landing stale; ERR-030-035 carries it to 6, ERR-030-049 to 7, ERR-030-054 to 8); + SEASON_STATE_FORMAT_VERSION
├── SeasonSaveCodec.cs            ← existing; Encode/Decode gain the season block (§4.4)
├── CompetitionBlock.cs          ← opaque COMP wrapper for the #43 T1 encoding (ERR-030-060)
├── SeasonSaveContents.cs         ← reconstructed season and competition registry
├── SeasonSaveManager.cs          ← existing; Save/Load gain the season parameter (§4.4)
├── SeasonState.cs                ← NEW: the serialized season surface (§2.2)
├── SeasonRecord.cs               ← one finished season (FR-SN-036, ERR-030-063)
├── Fixture.cs                    ← NEW
├── FixtureScheduler.cs           ← NEW: static, pure Generate(clubIds, seed) → Fixture[]
├── LeagueTableRow.cs             ← NEW
├── LeagueTable.cs                ← NEW: ApplyResult + OrderedView (tie-break)
├── SeasonCalendar.cs             ← NEW
├── BoardObjective.cs             ← NEW
├── BoardState.cs                 ← NEW
├── MatchResult.cs                ← NEW: the match-outcome producer payload
├── SeasonViewModel.cs            ← NEW: read-only surface for #37/#38
├── SeasonLoop.cs                 ← NEW: the composition root (sole writer; command API; Snapshot/Restore)
├── SeasonStateCodec.cs           ← NEW: the season sub-blob codec (§3.6) — pure, testable in memory
├── PlayerCareerStates.cs         ← #29/#41 T2 (§2.2): the three parallel per-club career sets — the
│                                    #30-side owner of both subsystems' state + the F8 cursor predicates
├── AppearanceState.cs            ← balance pass D2 (§2.2 / Appendix B.1): the lazily-shifted day-bitmask
├── ClubAppearanceStates.cs       ← balance pass D2: one club's appearance third of the career triple
├── AppearanceWindow.cs           ← balance pass D2: the windowed read + the [1,31] runtime guard
├── AppearanceSaveCodec.cs        ← balance pass D2: the APPR sub-blob codec (Appendix B.1)
├── AppearanceBlock.cs            ← balance pass D2: the typed frame block (ERR-029-005's compile-time half)
├── TrainingBlock.cs              ← #29/#41 T1: typed frame block for the #29 sub-blob
├── MedicalBlock.cs               ← #29/#41 T1: typed frame block for the #41 sub-blob
├── ProgressionBlock.cs           ← #28 T1 (ERR-030-032, this list was missing it): typed frame block for the #28 PROG sub-blob
├── ProgressionSquads.cs          ← #28 T2a (ERR-030-032): the ISquadProvider projection over a populated ProgressionEngine — lives here because ISquadProvider is a match-engine type #28 §4.1 forbids #28 to reference
├── DisciplineBlock.cs            ← #44 T1 (ERR-030-035): typed frame block for the #44 DISC sub-blob
├── FinanceBlock.cs               ← #40 T1b (ERR-030-049): typed frame block for the #40 FNCE sub-blob
└── tests/                        (illustrative — `file-manifest.md` is the authoritative inventory)
    ├── season-save-tests.asmdef  ← existing; + ClubFinances at #40 T1b (asmdef references are not transitive in Unity, so the test assembly names it even though season-save already does)
    ├── FixtureSchedulerTests.cs  ← NEW
    ├── LeagueTableTests.cs       ← NEW
    ├── SeasonStateCodecTests.cs  ← NEW
    ├── SeasonLoopTests.cs        ← NEW: day-advance / play-fixture / boundary-roll / round-trip
    └── SeasonSaveManagerTests.cs ← existing; extended for the season parameter
```

## 4.3 The `SeasonLoop` composition root

`SeasonLoop` (sealed) is the **sole writer** of `SeasonState` (KD-7 / FR-SN-032). It holds:

- `SeasonState _state` — the season sub-blob's surface (owned; never handed out by reference).
- `WorldStore _world` — the day-advance substrate (referenced, not owned; #22 owns its lifecycle).
- `MatchEngine _activeMatch` — the in-progress fixture, or null between fixtures (KD-3 / KD-1
  matchPresent flag).
- the optional **career PAIR** (since #29/#41 T2, §2.2): `PlayerCareerStates _career` + the
  `ISquadProvider` it was bound to — half-supplied or later swapped is refused (§2.3 F7), and the
  career's cursors are clock-checked at construction (F8).
- the optional **`ProgressionEngine _progression`** (since #28 T2a — added at ERR-030-032, AR pass 5;
  this list omitted it entirely). When populated it **is** the roster authority (#28 KD-4): the
  constructor derives the season's `ISquadProvider` from it via `ProgressionSquads` rather than
  accepting a separately-supplied one, and exposes it read-only as the `Progression` property. Three
  constructor refusals enforce this (§2.3 F7's #28 half): a progression store and a separately-supplied
  squad provider are mutually exclusive (supplying both is refused — a separate provider would be the
  day-0 bootstrap, stale by exactly the growth the store has banked); a populated store must cover
  every one of the season's clubs (refused otherwise, for the same half-resolved-round reason the
  #29/#41 career coverage check exists); and a squad provider supplied with **neither** a career **nor**
  a populated progression store behind it is refused at construction — the #29/#41-predates-#28 rule
  that "a bare `ISquadProvider` on its own drives nothing" still holds, a populated progression store
  being the one thing that changes it (it drives KD-2 slot 1 by itself, so it needs no career beside it).
  The store's cursors are clock-checked at construction on the same terms as the career pair (ERR-028-007).
- the optional **`DisciplineState _discipline`** (since #44 T1/T2, roadmap C1→C2, §2.2 v1.8 — this list
  omitted it entirely; `ERR-030-043`, extending `ERR-030-035`, which amended §4.2's file layout for the
  same landing but left this holdings list untouched). Unpaired, unlike the career/progression holdings
  above: the tally carries no per-club dimension and no per-player world-day cursor, so none of the
  clock checks above apply to it. `SeasonLoop` also holds a `DisciplineRules _disciplineRules` view over
  it, exposes the tally read-only via the `Discipline` property (the surface `SeasonSaveManager.Save`'s
  discipline block argument comes from), and binds an internal `IFixtureDisciplineDriver
  _disciplineDriver` collaborator that `AdvanceAndPlayNextRound` drives each fixture — production wires
  `RulesFixtureDisciplineDriver` over `_disciplineRules`; a test may substitute a failing implementation
  to prove the serve+commit block's ordering. All four travel together: `disciplineOrNull` is accepted
  on both the constructor and `Restore` (a resumed career cannot carry its outstanding suspensions
  without it), and a driver supplied without its companion state is refused at construction.
- the **`ClubFinanceEntry[] _finances`** live finance state (T1b carrier; T2b producer/mutator,
  ERR-030-050/051). `League.CreateLoop` bootstraps exactly one entry per canonical league squad for a new
  game. `Restore(..., financesOrNull)` validates populated persisted state and is the **only** path that
  upgrades an empty T1b pre-producer finance block to one initial entry per restored `SeasonState.ClubId`;
  ordinary constructor composition never manufactures finance state. The low-level generic constructor may
  still carry the explicit legacy/unwired empty representation for compatibility, but finance reads/commands
  and season settlement fail loud on it. Non-empty entries exactly cover `_state.ClubIds`. T3b1's daily identity pass runs at
  day-completion slot 11a outside pre-round career replay, using the sole #40-owned disabled gate
  (ERR-030-052). Explicit generic empty state skips that daily pass and remains unwired; no cursor or
  save-format change is introduced.
  `FinanceView(clubId)` returns a detached observer value;
  `AvailableTransferBudget(clubId)` and `ApplyTransaction(clubId, ...)` route through #40's canonical
  ledger; `FinanceEntriesForSave()` remains an internal defensive-copy persistence bridge. At the season
  boundary #30 stages #40's (b') settlement and installs it only after the fallible season commit succeeds.

- the optional **`TransfersState _transfers`** (#31; ERR-030-059). Constructor composition accepts
  `transfersOrNull`, validates it with `SeasonTransfersCoherence.Require`, and retains a clone rather
  than the caller's mutable object. A populated state belongs to the season's managed club; when a
  roster provider is resolvable, every tracked contract names a player on that club's roster.
  `Restore` threads the persisted state through the same constructor validation/clone path; null means
  #31 is unwired and remains null, including valid current-format optional-empty saves. No transfer
  state is manufactured by Restore. `TransfersForSave()` is the **internal** persistence bridge: the
  save root reads the carried state without granting clients another writer. The public
  `TransfersSnapshot()` returns a detached clone (or null), taken on the sim thread and marshaled to
  presentation. `SubmitTransferBid` writes through #31, while the staged season-boundary step replaces
  the carried state after `BeginNextSeason`; these retain #31's ownership/gating rules.

**Transfer observer seams (ERR-030-059).** `SeasonLoop.DiagnoseTransferBid(in Offer) → TransferBidIssue`
delegates to #31 `TransferCommands.Diagnose` with the live world day, carried transfers state and production
roster port. `RemainingTransferBudget(int clubId) → long` delegates to #31's read over the club's #40
entry, subtracting committed spend only for the managed club; unwired/other-club spend is zero. Both are
SIM-THREAD ONLY, read-only, and published to the UI only as detached values alongside the
`TransfersSnapshot()` described above. An unwired diagnosis fails
loud; no observer invents transfers state. No save/schema/RNG change.

Public command API (the only mutation path, FR-SN-032): `AdvanceToNextFixtureDay()`, `AdvanceDays(n)`
(the bounded free-advance — refused past the season's last fixture day and past the next season's
opening day, KD-4), `AdvanceAndPlayNextRound(ISquadProvider)` (resolves the whole round, KD-9),
`RollToNextSeason()` (requires every fixture played and the world clock past the final fixture day;
complete a pending day through `AdvanceDays(1)` before settlement, ERR-030-053), the #40-facing
`FinanceView(clubId)` / `AvailableTransferBudget(clubId)` /
`ApplyTransaction(clubId, ...)` surfaces, and `SubmitTransferBid(in Offer)` (#31 FR-TX-025),
called on the sim thread between rounds with #31 state and #28 roster authority wired. The bid retains
#31 window, terms/direction, budget and squad gates; #40 finance is staged and installed only after
#31 returns Accepted following the roster commit. Read-only observation includes `View()` → `SeasonViewModel` (FR-SN-033) and
`Snapshot()` for the season sub-blob; `Restore(...)` composes the resumed loop. It is **not** on the 60 Hz hot
path (§1.2 world-tick cadence), so allocation / `new` / exceptions are permitted — the
`SeasonSaveManager` / `WorldStore` precedent. The normative resume composition is `SeasonLoop.Restore(..., financesOrNull)` followed by `SeasonSaveManager.Save(loop, matchOrNull, path)`: populated entries are preserved, while an empty persisted T1b block is migrated at Restore before the loop is constructed (ERR-030-050 / T2b review).

## 4.4 The `SeasonSaveManager` / `SeasonSaveCodec` surface (FR-SN-019..021)

**The authoritative signature and frame layout live in FR-SN-021 (§2.1) and Appendix B / B.1 — this
section deliberately no longer restates them.** *(AR pass 13 M3: this section held the THIRD copy of the
signature — pass 11 corrected the §2 copy after "three landings and three parameters stale", and this
copy plus its v1→2 frame text had drifted identically. A third copy is not re-synchronised; it is
deleted — the parallel-surface rule applied to spec text.)* What this section keeps is the one
architecture-level rule the frame does not state: `Save` captures every blob **before** opening the
file — the blob-before-file / atomic temp→fsync→rename contract (§4.6.1.1) — and the world/match
sub-blobs stay opaque and byte-untouched at every frame change (FR-SN-020).

## 4.5 RNG-stream registration (FR-SN-027 / KD-5)

> **Corrected at #30 T2 implementation (ERR-030-012).** The paragraph below described a registered,
> cursor-positioned `DeterministicRngService` stream. That is **incompatible with §3.4.1's own
> requirement** that the round-resolution model's draws be *keyed on the fixture* rather than
> cursor-positioned, so that resolving a round's fixtures in any order yields the same table
> (T-SN-CAL-003c) — a cursor makes each scoreline depend on how many fixtures were drawn before it.
> T2 therefore realizes the season sub-stream as a **keyed derivation**: `DOMAIN_TAG_SEASON_LOOP` is
> folded into `FixtureKey(seasonSeed, seasonNumber, roundIndex, homeClubId, awayClubId)`, which is that
> tag's first consumer and satisfies ERR-030-001's "code const at T2's first draw site".
> `SubsystemOrdinals.SeasonLoop = 84` is **not** allocated in code at T2: a subsystem ordinal exists
> only to key a *registered* stream, so a code const with no stream behind it would be the zero-consumer
> phantom FR-LW-031 forbids. Ordinal 84 stays reserved in #16 §3.4's spec text for the first genuinely
> cursor-positioned season event (a #43 cup draw is the likely first), which will register
> `season-loop.season-events` as described below.

**Superseded description, retained for the reservation it records:** `SeasonLoop` would register a
`DeterministicRngService` stream at construction (or reuse the `WorldStore`'s service) with siteId
`"season-loop.season-events"`, `SubsystemOrdinals.SeasonLoop = 84`, `entityId: SeasonNumber`. The
generator is a pure static that takes an already-drawn permutation (or the identity), so
`FixtureScheduler` is testable without a season boot — the #27 `RosterGenerator` stateless posture.
Back-prop (§7): `DOMAIN_TAG_SEASON_LOOP = 0x22` + `SubsystemOrdinals.SeasonLoop = 84` land in #16 §3.4
at approval (only #30's row; `0x20`/`0x21` stay gaps for #28/#29 per KD-5's honesty note).

## 4.6 The #22 producer-not-consumer boundary (KD-3 / FR-SN-016..018)

`SeasonLoop.EmitMatchOutcome(result)` records the `MatchResult` and is the phase-1
**producer**. It **does not** call any #22 ingest method — none exists (`WorldLoop` phase-1 has no
interface, FR-LW-031), and #30 **must not add one** (FR-SN-017). The only #22 surface #30 touches is
`WorldStore`'s public API (`AdvanceDay`/`Snapshot`/`Restore`/`CurrentWorldTick`), never `living-world`
internals (FR-SN-018 / FR-LW-003).

> **Where the record lives — corrected at #30 T2 (ERR-030-013).** This section originally said
> `EmitMatchOutcome` records the result "in `SeasonState`". It cannot: §2.2 and Appendix B give
> `SeasonState` no outcome collection, and adding one would be a `SEASON_STATE_FORMAT_VERSION` bump
> carrying a payload with **no consumer** — #22 ingest does not exist and FR-SN-017 forbids #30 from
> creating it. T2 therefore keeps the producer record **loop-scoped and transient**
> (`SeasonLoop.MatchOutcomes`, a read-only value-copy collection); the *durable* record of what happened
> is the league table, which is serialized. FR-SN-016's requirement is unchanged and satisfied — exactly
> one structured, deterministic `MatchResult` is emitted per played fixture — and #33 subscribes to this
> surface when it lands, at which point whether the payload also needs persisting is a #33-side decision
> co-defined with `FR-LW-027`/`FR-LW-032`.
>
> **Amended by ERR-030-062 (December 30, 2026).** The client now reads past scores, so each played fixture keeps its
> score in `SeasonState` and in the save (FR-SN-035). `MatchOutcomes` stays loop-scoped: it is the event stream, and
> a load must not emit old results again. Screens read past scores from `SeasonState.Fixtures`, never from this list.

The eventual ingest is a #22 wiring change at #33's landing
(`FR-LW-032`), co-defining the payload against `FR-LW-027`/`FR-LW-032`/living-world KD-9/KD-10 — a #22 edit, not a
#30 one.

## 4.7 The CS0104 hazard note (carried from #27 T1)

`SeasonState` / `MatchResult` are new names in `SeasonSave`, so no collision today. But `SeasonLoop`
already sees `MatchEngine.MatchEngine` (namespace == class, requiring the `TacticalDirector.MatchEngine.MatchEngine`
fully-qualified form the existing `SeasonSaveManager` uses) and, via `ConfigureSquads`,
`PlayerDatabase.PlayerAttributes` (the #27 v1.73 CS0104 class). The T-phase implementer must
fully-qualify `MatchEngine` and any `player-database` type that shares a bare name with a
`match-engine` type **from the first line that needs it**, not discover it via a failed build (the
#27 §4 / `src/CLAUDE.md` v1.73 lesson).

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-22 | — | Initial architecture: SeasonSave-assembly extension, file layout, SeasonLoop root, the codec/manager signature change, RNG registration, the #22 producer boundary, CS0104 hazard. |
| 0.2 | 2026-07-22 | — | Section-file PASS-1 reconciliation (whole-round KD-9 command/API rename, living-world-KD disambiguation, KD/FR label fixes). See section-9 §9.3. |
| 0.3 | 2026-07-26 | — | **ERR-030-012** (found at T2 implementation): §4.5's registered cursor-positioned season stream contradicts §3.4.1's keyed-draw requirement (T-SN-CAL-003c order-independence). T2 realizes the sub-stream as a keyed derivation folding `DOMAIN_TAG_SEASON_LOOP` into the fixture key — that tag's first consumer, satisfying ERR-030-001 — and does NOT allocate `SubsystemOrdinals.SeasonLoop = 84` in code, since an ordinal with no registered stream is the FR-LW-031 phantom; ordinal 84 stays spec-reserved for the first cursor-positioned season event. **ERR-030-013** (same landing): §4.6's "records the `MatchResult` in `SeasonState`" is not implementable — §2.2 / Appendix B give `SeasonState` no outcome collection, and adding one would bump `SEASON_STATE_FORMAT_VERSION` for a payload FR-SN-017 forbids a consumer for; the producer record is loop-scoped and transient, the durable record is the serialized table. |
| 0.4 | 2026-08-08 | — | **Balance-pass AR pass 13 (M3)**: §4 had been untouched through T1/T2/D2 and every AR pass while `src/CLAUDE.md` orders implementers to read it before coding — §4.4 held the THIRD copy of the Save/Encode signature (the class pass 11 fixed in §2), still showing four arguments, the v1→2 bump and a five-field frame against today's seven-argument Save, version 4 and eight-field frame; §4.3's state list had no career pair and no `AdvanceDays`; §4.2's layout missed all eight T1/T2/D2 files. §4.4's copy DELETED in favour of a pointer to Appendix B (a third copy is not re-synchronised); the rest brought current. |
| 0.5 | 2026-08-08 | — | **Balance-pass AR pass 14 (L4)**: the pass-13 M3 rewrite left `SEASON_SAVE_FORMAT_VERSION 1 → 2` five lines above the D2 files it added — the contradiction the fix was closing, re-introduced one block apart; corrected to 1 → 4, tests list marked illustrative. |
| 0.6 | 2026-08-10 | — | **ERR-030-032** (AR pass 5 over the #28 T1/T2a landing, no code change, found alongside #28's own ERR-028-017): the pass-14 fix corrected the frame-version line to "1 → 4" one landing before #28 T1 bumped it again to 5 — corrected, and `ProgressionBlock.cs`/`ProgressionSquads.cs` added to §4.2's file layout, missing since their T1/T2a landing. §4.3's `SeasonLoop` holdings list, updated at pass-13 M3 to add the #29/#41 career pair, had no equivalent entry for `_progression` — added, naming the `Progression` property and the three constructor refusals (mutual exclusion with a separately-supplied provider, season-coverage, and the no-career-no-provider case) that make it the roster authority when populated. |
| 0.7 | 2026-08-13 | — | **ERR-030-035** (#44 T1, roadmap C1): §4.2's frame-version line 1 → 6 (the mandatory #44 `DISC` discipline sub-blob), and `DisciplineBlock.cs` added to the file layout, mirroring the `ProgressionBlock.cs` row. |
| 0.8 | 2026-08-15 | — | **ERR-030-043** (extends ERR-030-035; reviewed-findings pass): §4.3's `SeasonLoop` holdings list, last touched at v0.6 to add the career pair and `_progression`, had no equivalent entry for #44 — v0.7's ERR-030-035 fix amended §4.2's file layout for the same landing but did not reach this list, the THIRD instance of this section's own recorded omission class. New bullet: the optional, unpaired `DisciplineState _discipline`, the `DisciplineRules _disciplineRules` view, the read-only `Discipline` property, and the internal `IFixtureDisciplineDriver _disciplineDriver` collaborator — all four verified against `src/season-save/SeasonLoop.cs` (fields, the `disciplineOrNull` constructor and `Restore` parameters, the property, and the driver's construction-time companion-state refusal). |
| 0.9 | 2026-09-10 | — | **ERR-030-049** (#40 T1b): §4.2's frame-version delta line 1 → 6 becomes 1 → 7 for the mandatory #40 `FNCE` sub-blob; `FinanceBlock.cs` joins the file layout beside `DisciplineBlock.cs`; `season-save.asmdef` is annotated with its new intra-Tier-7 `ClubFinances` reference and the tests asmdef with the same name, since Unity does not make asmdef references transitive and the Linux gate's generated csprojs do — a difference that would surface only in the Unity host. §4.3's `SeasonLoop` holdings list is deliberately NOT amended, which is the omission class rows 0.4 / 0.6 / 0.8 above each recorded: T1b adds no loop-held state, and #30 Appendix B.1 v1.6 now says the resume seam is owed at the phase that wires the producer (#40 T2), not at the phase that composes the block. |
| 1.0 | 2026-09-10 | — | **ERR-030-050 review correction.** §4.3 now represents the actual T1b composition surface: loop-held canonical finance state (private `_finances`, no public property), `Restore(..., financesOrNull)`, the internal defensive-copy `FinanceEntriesForSave()`, and forwarding by `Save(SeasonLoop, ...)`; T2 retains only bootstrap/settlement production. This expressly supersedes v0.9's deliberate omission while preserving that row historically. |
| 1.1 | 2026-09-11 | — | **ERR-030-051 / #40 T2b.** §4.3 promotes `_finances` from persistence-only carrier to live composed state, records `League.CreateLoop` bootstrap ownership, the observer/query/command surfaces, and staged-(b')/post-commit installation semantics. |
| 1.2 | 2026-09-11 | — | **T2b review correction.** Separates ordinary finance-set validation from compatibility migration: only `SeasonLoop.Restore` may initialize an empty persisted T1b block; generic composition may retain the explicit legacy/unwired empty representation, on which finance use and settlement fail loud. |
| 1.3 | 2026-10-08 | — | **T3b1 / ERR-030-052.** live finance state participates in daily identity accounting without additional persistence. |
| 1.4 | 2026-10-09 | — | **ERR-030-053 / PR #491 Codex review.** document the final-day precondition without a new save cursor. |
| 1.5 | 2026-10-18 | — | **ERR-030-054** (#31 T1): `SeasonSaveConstants.cs` file-map line carries `SEASON_SAVE_FORMAT_VERSION` 1 → 8 (the mandatory `XFER` transfers sub-blob). |
| 1.6 | 2026-11-05 | — | ERR-030-059: list live owner transfer diagnosis and headroom observer wrappers. |
| 1.7 | 2026-11-05 | — | ERR-030-059 / DOC-L4: complete optional transfer ownership, restore/persistence and mutation API inventory. |
| 1.8 | 2026-12-22 | — | Record the v9 competition block and season-save composition (ERR-030-060). |
| 1.9 | 2026-12-30 | — | **ERR-030-062**: §4.6 separates the saved score (`SeasonState.Fixtures`) from the session's event list (`SeasonLoop.MatchOutcomes`). |
| 1.10 | 2026-12-31 | — | **ERR-030-063**: §4.2 lists `SeasonRecord.cs`. |
#endregion
