# Competition Structure #43 — Section 7: Future Extensions & T-Phase Plan

**Created:** July 24, 2026
**Last Updated:** December 24, 2026 (v0.9 — Record the version stamp prerequisite for two-division career saves and the knockout finding deferred to T3.)
**Last Updated (prior):** December 23, 2026 (v0.8 — Record the T2 round-robin and promotion implementation seams and remaining career integration.)
**Last Updated (prior):** December 22, 2026 (v0.7 — Carry the loaded registry through all resume paths when T2 adds variable state.)
**Last Updated (prior):** December 22, 2026 (v0.6 — Record the required save and restore arguments and reference #30's T1 guard exemption.)
**Last Updated (prior):** December 22, 2026 (v0.5 — Record T1 persistence, compatibility and the composition boundary.)
**Last Updated (prior):** December 22, 2026 (v0.4 — record the T0 league partition binding).
**Last Updated (prior):** October 30, 2026 (v0.3 — §7.4 records implementation-time findings under roadmap C6; prior: July 24, 2026 (v0.2 — cross-set AR pass 3; prior v0.1 initial))
**Version:** 0.9
**Status:** APPROVED

---

## 7.1 T-phase implementation plan (post-APPROVED)

- **T0** — [`TacticalDirector.Competition` assembly](../../../src/competition/competition.asmdef): `CompetitionFormat` / `Competition` /
  `CompetitionSet` + the instance-0 binding + `CompetitionConstants`. Behaviour-neutral by
  construction (KD-8 — the registry is inert on the season path).
- **T1** — `CompetitionSaveCodec` (`COMPETITION_SAVE_FORMAT_VERSION` = 1) + composition into #30's
  season save (outer `SEASON_SAVE_FORMAT_VERSION` 9, §4.4). Version 8 loads with the
  implicit league binding. The codec validates the single canonical binding and its version.
- **T2** — a **second round-robin division** (another instance over #30's pure machinery) +
  division membership + `ApplyPromotionRelegation` at (a') — landing the **#30 (a') execution
  hook** (the first half of the soft-reserved ERR-030-008: the transform's membership output
  applied to `SeasonState.ClubIds` via #30's command API before roll step (c); its own reviewed
  #30 change).
- **T3** — knockout cups: `BracketState`, `DrawRound` keyed draws (the **first draw site —
  promotes `_RESERVED_0x2C_` → `DOMAIN_TAG_COMPETITION = 0x2C` / `SubsystemOrdinals.Competition =
  94`**, spec-text-first, ERR-016 pattern), the merged fixture-day view + the **deep
  multi-competition fixture-day driver** (the second half of ERR-030-008), and the
  `GroupThenKnockout` format (group-assignment draws, `GroupAssign` purpose).

**T2 implementation status.** The additional round-robin registry, standings and fixture
records, COMP v2 codec, and two-division membership transform are implemented. The
`SeasonCompetitionRoundRobin` composition seam reuses #30 to generate fixtures, apply
scores and stage the final-table swap. Live careers still use the singleton registry.
`SeasonState` currently requires the managed club to belong to instance 0 and career
composition uses that same club set for finance, roster and resume. Before enabling
both divisions in the career loop, carry the entire club universe through those owners
and allow the managed club to continue in its new division. The (a') commit, second-division
fixture-day advancement and variable-registry career save guard remain part of that landing.

That landing must also make the client's sidecar stamp (`CareerSaveSlots.NestedFormatStamp`) record
the COMP version actually written. The stamp is currently the constant v1. A v2 save stamped as v1
would be listed as loadable by a build that can only read v1, instead of as incompatible.

## 7.2 Deferred (recorded, not built)

- **Seeded draws / country protection.** Real cup draws use seeding pots and same-country
  avoidance; the Stage-5 extension adds pot structure over the same keyed mechanism (more
  purposes, APPEND-only).
- **Two-legged ties / away goals / replays / modelled extra time.** Knockout pairings resolve as
  single matches at the deep entry, a level scoreline decided by the FR-CP-026 keyed tie-break;
  multi-leg aggregation, replays, and a modelled extra-time/shootout (replacing the abstract
  tie-break draw as a reviewed change) are format extensions over `BracketState` (append fields
  behind the version gate).
- **Byes / preliminary rounds.** FR-CP-027 refuses non-power-of-two knockout entrant/group counts
  at config validation; bye structure (odd entry lists, staggered entry rounds — the real-cup
  shape) is the extension that lifts that gate, over the same keyed-draw mechanism.
- **Continental qualification.** League finish → continental entry is a season-boundary rule
  reading final standings (the (a') neighbourhood); deferred with the continental instance.
- **Fixture-congestion rescheduling.** The merged view slots deterministically; postponement /
  rescheduling (weather, pile-ups) is a Stage-5 calendar extension.
- **Per-competition prize money (#40) / suspension scoping (#44) / tournament overlay (#36) /
  bracket screens (#38).** Deferred consumers of #43's surfaces; no interface built (FR-LW-031).

## 7.3 Seam contracts recorded for downstream authors

- **#30 (season loop):** the (a') insertion point (FR-SN-031) is #43's transform site — before
  #40's (b'); the T-phase ERR-030-008 coordinations are (i) the (a') execution hook (T2) and
  (ii) the deep fixture-day driver (T3). The root calls the #30 fixture and table helpers per instance
  and passes their values across the assembly boundary.
- **#40 (finances):** reads post-promotion standings at (b') — already recorded from #40's side;
  per-competition prize money is #40's deep extension reading #43's per-competition finishes.
- **#44 (discipline, future):** scopes suspensions by the `CompetitionId` #43 carries on
  fixtures/results (FR-CP-020).
- **#36 (national teams, future):** overlays the calendar/competition model; the merged
  fixture-day view is the congestion surface it must respect.
- **#38 (UI, future):** renders competition/bracket view models (read-only value copies,
  FR-CP-022); MUST NOT mutate #43 state directly.

## 7.4 Findings recorded against implemented code (roadmap C6, October 30, 2026)

The October 30, 2026 review recorded these findings for the corresponding implementation phases.

- **#44 league partition key (T0).** [`DisciplineConstants.LeagueCompetitionKey`](../../../src/discipline/DisciplineConstants.cs)
  references [`CompetitionConstants.LEAGUE_COMPETITION_ID`](../../../src/competition/CompetitionConstants.cs).
  The tier-7 dependency runs from discipline to competition. The #44 Appendix A entry records
  the binding. Per-competition suspension scoping remains a deep-tier change.

- **Save-block integration (T1, #30 Appendix B.1).** Every v9 write carries the same valid league
  binding. Long-form Save and `SeasonLoop.Restore` require a non-null registry.
  `CareerSession.Resume` forwards the loaded registry. The approved v8 exception supplies the
  implicit league binding during load. #30 Appendix B.1 records the narrowly scoped T1 guard
  exemption and requires an overwrite guard and a club-coherence check in the same change as
  the first writable variable registry (ERR-030-060). At that landing, verify that every
  resume path takes the loaded registry. T1 constructor defaulting is the genesis convenience.

- **Knockout tie-break (T3).** The football-judgment review's one #43 finding is that FR-CP-026
  resolves a level tie with no reference to either team. The code it governs is T3 and does not
  exist yet, so the finding stays open until that landing.

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-24 | — | Initial §7 (T-phase plan T0–T3, deferred extensions, downstream seam contracts), promoted from design supplement v0.3. Status IN REVIEW. |
| 0.2 | 2026-07-24 | — | Cross-set AR pass 3 (M-1/M-2 follow-through): the multi-leg deferral row re-anchored on the FR-CP-026 tie-break baseline; new **byes / preliminary rounds** deferral row (the extension lifting the FR-CP-027 power-of-two gate). |
| 0.3 | 2026-10-30 | — | §7.4: C6 findings recorded from the wide check against implemented code (#44 literal mirror, save-block integration). No normative text changed. |
| 0.4 | 2026-12-22 | — | Links the T0 assembly and records the compiler-checked discipline partition key in §7.4. |
| 0.5 | 2026-12-22 | — | Record T1 persistence, compatibility and the composition boundary. |
| 0.6 | 2026-12-22 | — | Record the required save and restore arguments and reference #30's T1 guard exemption. |
| 0.7 | 2026-12-22 | — | Carry the loaded registry through all resume paths when T2 adds variable state. |
| 0.8 | 2026-12-23 | — | Record the T2 round-robin and promotion implementation seams and remaining career integration. |
| 0.9 | 2026-12-24 | — | Record the version stamp prerequisite for two-division career saves and the knockout finding deferred to T3. |
#endregion
