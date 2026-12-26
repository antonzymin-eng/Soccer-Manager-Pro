# Competition Structure #43 — Section 4: Architecture

**Created:** July 24, 2026
**Last Updated:** December 22, 2026 (v0.5 — Specify the T2 round-robin mapping at the assembly boundary (ERR-043-002).)
**Last Updated (prior):** December 22, 2026 (v0.4 — Record the dependency correction and the fixed-size T1 codec gates (ERR-043-002/003).)
**Last Updated (prior):** December 22, 2026 (v0.3 — Correct the assembly direction and record T1 save composition.)
**Last Updated (prior):** December 22, 2026 (v0.2 — Record the T0 assembly and #44 league id reference.)
**Last Updated (prior):** July 24, 2026 (v0.1 — initial)
**Version:** 0.5
**Status:** APPROVED

---

## 4.1 Assembly & reference direction

The **`TacticalDirector.Competition`** assembly uses the #16 canonical serializer at T1.
The season composition root owns every call to #30’s `FixtureScheduler` and `LeagueTable`.
For each additional round-robin instance, the root converts #30's fixture and table values
to the competition-owned records in §2.2. It converts those records back when it needs
to call #30's helpers, including `LeagueTable.FromRows` on restore. The root retains the engine-facing
`SeasonState` reference and applies membership changes through #30's command API (FR-CP-002/017).

```
#44 Discipline ─────────────────► #43 Competition (league id at T0)
SeasonSave (#30 composition) ───► #43 Competition (T1 save composition)
#43 Competition ────────────────► #16 DeterministicSim (serialization at T1)
```

SeasonSave already depends on Discipline, so a reverse Competition → SeasonSave reference would
close a cycle. T2 keeps the same dependency direction by storing only competition-owned records
(ERR-043-002).

## 4.2 File layout (proposed, at T-phase)

| File | Contents |
|---|---|
| `CompetitionFormat.cs` / `Competition.cs` / `CompetitionSet.cs` | the format enum + instance + registry (KD-1) |
| `BracketState.cs` | persisted knockout rounds + coherence gates (KD-3) |
| `CompetitionDraws.cs` | `DeriveDrawOrdinal` + `DrawRound` keyed Fisher–Yates (KD-2/KD-7) |
| `PromotionRelegation.cs` | `ApplyPromotionRelegation` (KD-4) |
| `CompetitionCalendarView.cs` | the merged fixture-day view (KD-5) |
| `CompetitionSaveCodec.cs` | `COMPETITION_SAVE_FORMAT_VERSION` sub-blob encode/decode (KD-6) |
| `CompetitionConstants.cs` | the Appendix A catalogue |

## 4.3 The instance-0 binding (KD-1/KD-8)

The minimal collection is `{binding(0)}`: #43 stores an id row, nothing else. The composition root
answers any instance-0 query from #30's read surface (`SeasonViewModel`-class value copies,
FR-SN-033) and never routes league mutations through #43. Consequently the minimal-tier
behaviour-neutral proof is structural: #43 executes no code on the season path — a #43-present
season is #30's season plus an inert registry.

## 4.4 Save composition (KD-6)

`CompetitionSaveCodec.Encode(CompetitionSet) → byte[]` produces the opaque sub-blob; the root
places it after transfers and before the optional match in #30's version 9 frame. The reader
supplies the league binding for the approved v8 compatibility exception. At T1 the codec
validates the `COMP` identifier (ERR-043-003), version, instance count and league binding.
It checks the header size before reading and requires the exact v1 block size before reading the
binding (F3/F4). The multi-instance codec will enforce ascending competition and entrant ids and
validate bracket coherence. Appendix B defines the layout. The #30 season block owns the
league's fixture and table data.

## 4.5 Interface contracts recorded for the composition root & #30

- **The composition root** MUST: answer instance-0 reads from #30's surface; at deep, query the
  merged fixture-day view when >1 competition and drive per-instance round resolution through the
  same `MatchEngine`/quick-sim paths #30 uses; sequence the (a') transform (via the T-phase
  ERR-030-008 hook) so its membership output reaches `SeasonState.ClubIds` through #30's command
  API before roll step (c); and compose the sub-blob. It MUST NOT let the UI mutate #43 state
  directly (views are value copies, FR-CP-022).
- **#30** at the T-phase: (a) the outer save-version bump (T1); (b) the ERR-030-008 code-side
  coordinations — the (a') execution hook (T2) and the deep multi-competition fixture-day driver
  (T3). **No #30 spec-text change at approval** (FR-SN-031's (a') pre-exists).
- **#40** — nothing: the (b')-after-(a') ordering is already recorded on both sides.
- **#44/#36/#38** — deferred consumers of `CompetitionId`/the competition model/bracket views; no
  interface built (FR-LW-031).

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-24 | — | Initial §4 (assembly/reference direction, file layout, the instance-0 binding, save composition, root/#30 interface contracts), promoted from design supplement v0.3. Status IN REVIEW. |
| 0.2 | 2026-12-22 | — | Record the T0 assembly and #44 league id reference. |
| 0.3 | 2026-12-22 | — | Correct the assembly direction and record T1 save composition. |
| 0.4 | 2026-12-22 | — | Record the dependency correction and the fixed-size T1 codec gates (ERR-043-002/003). |
| 0.5 | 2026-12-22 | — | Specify the T2 round-robin mapping at the assembly boundary (ERR-043-002). |
#endregion
