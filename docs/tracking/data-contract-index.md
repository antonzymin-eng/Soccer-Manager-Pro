# Data-Contract Index — where each entity is defined

> **Created:** August 21, 2026
> **Purpose:** Answer one question fast — *"where is `<entity>` defined, and where is it implemented?"*
> — for the data that crosses assembly boundaries. It is a **map**, not a definition.
> **Governance:** not a spec, not a design supplement. It confers no authority and settles no
> question. It is a lookup table over facts that already exist elsewhere.

---

## 0. What this file is NOT — read this before adding to it

This index exists **instead of** a `DATA_SCHEMA.md`-style master document, and the distinction is
the whole point. This project's recurring structural defect is the **parallel surface**: a second
place that says the same thing, drifts, and then two documents disagree with no rule about which
wins. It has been found here as `LineupSelector.CanSelect` (a hand-copied second selection walk,
#29/#41 T2 AR pass 1 H3), as the **three** copies of `SeasonSaveManager.Save`'s signature (#30 §4 /
Appendix B / the catalogue, AR pass 13), and as the two hand-copied five-predicate cursor walks
collapsed at AR pass 9. A master schema document would be the same defect at the widest possible
scope.

So, three hard rules:

1. **Restate nothing.** No field lists, no C# types, no ranges, no units, no formulas, no version
   *values*. A row may name a type and point at its owner. The moment a row tells you what is *in*
   a type, it has become a second source of truth and must be cut back to a pointer.
2. **The pointer targets win, always.** If this file disagrees with a spec section, with a file's
   own `// Spec:` header, or with `src/`, **they are right and this file is stale**. Fix the row;
   never "reconcile" by editing the spec to match the index.
3. **Rows, not columns.** Adding a row for a new entity is routine. Adding a *column* that carries
   semantics (a type, a size, a default, a range) turns the index into a schema — refused.

**Verify any row in one command.** Every production `.cs` file in this tree carries a `// Spec:`
header naming its owning spec and section — **682 of 682 non-test `src/*.cs` files, measured
August 21, 2026** — and that header, not this file, is the authority:

```bash
grep -m1 '^// Spec:' src/<assembly>/<Type>.cs
```

`docs/specs/SPEC_INDEX.md` maps spec number → folder. The root `CLAUDE.md` assembly map is the
reliable index of which assemblies exist. `docs/tracking/file-manifest.md` is the authoritative
file inventory. This file adds only the entity → (spec §, assembly) hop those three do not make.

---

## 1. Player and squad

| Entity | Owning spec § | Assembly | Type(s) |
|---|---|---|---|
| Canonical player record | #27 §2.2.3 | `player-database` | `PlayerRecord` — `PlayerId` stable and career-unique; genesis allocation `clubId*CLUB_SQUAD_SIZE+local`, later ids from `ProgressionEngine.NextPlayerId` only (ERR-031-005) |
| Canonical player attributes | #27 §2.2.1 | `player-database` | `PlayerAttributes` (`TacticalDirector.PlayerDatabase`) — **see §9 hazard 1** |
| Player position | #27 §2.2.2 | `player-database` | `PlayerPosition` |
| Squad (roster container) | #27 §2.2.4 | `player-database` | `Squad` (sealed, immutable) |
| Player-database constants | #27 §2.2.5 | `player-database` | `PlayerDatabaseConstants` |
| Per-player personality and morale | #33 §2.2 | `human-systems` | `HumanSystemsState`, `PersonalityProfile`, `MoraleState`, `MoraleCause`, `MoraleReason` |
| Club relationships and derived squad dynamics | #33 §3.2 | `human-systems` | `PairwiseRelationshipStore`, `CliqueDeriver`, `HumanSystemsView` |
| Per-layer attribute projections | `player-attribute-projection-design.md` | consuming assembly, one each | `DtAgentAttributes`, `GoalkeeperAgentAttributes`, `HeadingAgentAttributes`, `PassAgentAttributes`, `PerceptionAgentAttributes`, `ShotAgentAttributes`, `AgentMovement.PlayerAttributes` |
| Roster resolution at the match boundary | `match-engine-design.md` | `match-engine` | `ISquadProvider` |
| **Career roster authority** (evolving attributes) | #28 KD-4 | `player-progression` | `ProgressionEngine` — the sole writer |
| Career roster → `ISquadProvider` projection | #30 §2.2 | `season-save` | `ProgressionSquads` (lives here because #28 §4.1 forbids #28 to reference a `match-engine` type) |

> **The one thing to know here.** Since #28 T1/T2a a career's roster is a function of the **save**,
> not of the world seed (#28 KD-4). If you need "the current squad", ask `ProgressionSquads` when a
> career is populated — not `League`, and not a seed rebuild.

---

## 2. Club, league, season

| Entity | Owning spec § | Assembly | Type(s) |
|---|---|---|---|
| Club | `league-bootstrap-design.md` KD-2/KD-3 | `season-save` | `Club` |
| League (also the default squad provider) | `league-bootstrap-design.md` KD-9 | `season-save` | `League : ISquadProvider`, `LeagueBootstrap`, `ClubNameCatalogue` |
| Fixture, with its score once played (FR-SN-035) | #30 §2.2 | `season-save` | `Fixture` |
| Finished season: every club's scores and dates, at most ten (FR-SN-036) | #30 §2.2 | `season-save` | `SeasonRecord` |
| League table | #30 §2.2 | `season-save` | `LeagueTable`, `LeagueTableRow` |
| Competition registry and league binding | #43 §4.3, §7.1 T0 | `competition` | `CompetitionSet`, `Competition`, `CompetitionConstants` |
| Additional round-robin division | #43 §2.2, §3.1, §3.4 | `competition` (records), `season-save` (composition) | `RoundRobinDivision`, `RoundRobinFixtureRecord`, `RoundRobinStandingRecord`, `PromotionRelegation`, `SeasonCompetitionRoundRobin` |
| Competition save block (`COMP`) | #43 Appendix B / #30 Appendix B.1 | `competition` (codec), `season-save` (frame slot) | `CompetitionSaveCodec`, `CompetitionBlock`, `SeasonSaveContents.Competitions` |
| Season calendar / day cursor | #30 §2.2 | `season-save` | `SeasonCalendar` |
| Board objective & job security | #30 §2.2 | `season-save` | `BoardObjective`, `BoardState` (job security becomes a derived read over #45 at its T2) |
| Club finance state and read model | #40 §2.2, §3 | `club-finances` | `ClubFinances`, `FinancesViewModel` |
| Club finance transaction seam | #40 §2.2, §3.2 | `club-finances` | `FinanceTransaction`, `FinanceLedger` |
| Managed transfer state | #31 §2.2, §3 | `transfers` | `Contract`, `TransferWindow`, `ClubTransferState`, `TransfersState` |
| Transfer negotiation / manager command seam | #31 §2.2, §3.2–§3.3 | `transfers` | `Offer`, `NegotiationOutcome`, `TransferCommands` |
| Transfer roster consumer port | #31 §4.5 | `transfers` | `ITransferRosterPort` |
| Season-boundary roster mutation (retire + 1:1 regen) | #28 §3.4 (ERR-028-025), #30 §3.5 (d) | `player-progression` (`ProgressionEngine.PrepareSeasonBoundary` / `CommitSeasonBoundary`), `season-save` (`SeasonLoop.RollToNextSeason`) | `SeasonBoundaryPlan` |
| Manager transfer command + production roster port | #31 §3.3–§3.5 / §7.1 T2, #30 §3.5 (ERR-030-056; window ERR-031-011; counterparty ledger left unposted as the interim option (b) with the owner decision open, ERR-031-013/015) | `season-save` (`SeasonLoop.SubmitTransferBid`, `SeasonTransferRoster`), `transfers` (`TransferCommands`) | `TransferSubmissionOutcome` (incl. `SquadDepleted`) |
| Transfers save sub-blob (`XFER`) | #31 §4.4 / Appendix B (ERR-031-003) | `transfers` (codec), `season-save` (frame v8 slot, `TransfersBlock`, `SeasonTransfersCoherence`) | `TransfersSaveCodec`, `SeasonSaveContents.Transfers` |
| Match outcome payload | #30 §2.2 | `season-save` | `MatchResult` |
| Season state (serialized surface) | #30 §2.2, Appendix B | `season-save` | `SeasonState` |
| Season composition root | #30 §2.2 | `season-save` | `SeasonLoop` |
| Season read model for UI/analytics | #30 §2.2 | `season-save` | `SeasonViewModel` |

---

## 3. Per-player career state (three parallel sets, one owner)

| Entity | Owning spec § | Assembly | Type(s) |
|---|---|---|---|
| **Owner of all three sets** | #30 §2.2 | `season-save` | `PlayerCareerStates` — keyed `(ClubId, PlayerId)`; the single place #30 calls either sibling from |
| Training state | #29 §2.2 | `training-system` | `ClubTrainingStates`, `TrainingSchedule` |
| Medical / injury state | #41 §2.2 | `injuries-medical` | `ClubInjuryStates` |
| Appearance record | #30 Appendix B.1 | `season-save` | `ClubAppearanceStates`, `AppearanceState` |
| Progression / career state | #28 §2.2, §3.5 | `player-progression` | `ClubCareerStates` |
| Discipline tallies and suspensions | #44 §2.2, §3 | `discipline` | `DisciplineState`, `DisciplineEntry`, `DisciplineRules`, `Availability` |

> Player ids are **globally unique**, not club-scoped — `ERR-041-019` / `ERR-027-004`. #27 FR-SQ-010
> was amended to say so; the keyed injury draw depends on it.

---

## 4. Match runtime and determinism

| Entity | Owning spec § | Assembly | Type(s) |
|---|---|---|---|
| RNG service and per-stream state | #16 §2.3, §3.2 | `deterministic-sim` | `DeterministicRngService`, `RngStreamState`, `SubsystemOrdinals` |
| Replay position / phase identity | #16 §2.3, §5.10 | `deterministic-sim` | `ReplayCursor`, `PhaseId`, `ReplayEngine`, `TickOrchestrator` |
| Despawn ledger (Tier A state) | #16 §2.3, §3.2.5.3 | `deterministic-sim` | `DespawnLog`, `DespawnEntry` |
| Environment fingerprint / divergence | #16 §4.8 | `deterministic-sim` | `EnvironmentFingerprint`, `DivergenceDetector`, `DivergenceClass`, `DeterminismTier` |
| Snapshot header | #16 §2.3, §4.8 | `deterministic-sim` | `SnapshotHeader`, `SnapshotPayload`, `SnapshotCodec` |
| Build identity (`buildHash`) | #16 §2.3.2 | `deterministic-sim`, `match-engine` | `BuildIdentity`, `BuildModule`, `SnapshotHeader.BuildHash`, `MatchEngineBuildIdentity` (declares the closure) |
| Match world-state snapshot (the live one) | `match-engine-design.md` | `match-engine` | `SNAPSHOT_SCHEMA_VERSION` in `MatchEngineConstants` — **see §9 hazard 2** |
| Match clock / phase | #16, #8 | `deterministic-sim`, `decision-tree` | `MatchClock`, `MatchPhase`, `MatchContext` |
| Per-layer AI snapshots | #14, #15 | `defensive-ai`, `attacking-ai` | `DefensiveSnapshot`, `AttackingSnapshot`, and their `*AgentSnapshot` rows. **`DefensiveSnapshot.MarkMovementActive` (W13.1, `ERR-014-010`):** a per-tick producer input (default false, **not serialized**) that activates anti-chaos Invariant 4 (one marker per opponent) and the 1 → 3 → 4 → 2 invariant order; the shipped engine writes it only under the default-off `MarkMovementEnabled`. **`DefensiveSnapshot` frame contract (`ERR-014-008`):** every position and velocity is in the *defending team's canonical attack-toward-+X frame* (own goal at x = 0 for BOTH teams; the composition root rotates the away team before filling it), and #14 is canonical-only: the team id never selects a goal. Specified at #14 §2.3, documented on `DefensiveSnapshot`; `MatchEngine.FillDefensiveSnapshot` is the producer |
| Match statistics | #37 §2.2 | `match-analytics` | `MatchAnalyticsResult`, `MatchAnalyticsAggregator`, `MatchEngineObservation` |

> **Six of `#16 §2.3`'s nine names do not resolve to types — now filed as `ERR-016-009`.**
> `DeterminismContext`, `RngStreamKey`, `ToleranceRow` and `ComparatorRegistry` have **zero textual
> presence in `src/` at all**; `RngCursor` and `RngStreamKey`'s triple are *fields on*
> `RngStreamState`; `PhaseDigest` is a computation whose preimage is locked by the golden-vector
> corpus. **This was recorded here as an observation on August 21 and escalated to a filed ERR on
> August 22** — §4.2 has been explicitly non-normative since its own v0.7 and §4.4's module paths match
> no directory in the flat tree, so §2.3 was the de facto type manifest it was never marked as. **#16
> §2.3 v1.2 now carries the authoritative per-row mapping table**; read it rather than this note.
> **`buildHash` is CLOSED as of August 22, 2026** — #16 §2.3.2 defines it and it exists as
> `BuildIdentity` / `SnapshotHeader.BuildHash` (row above), so the `DeterminismContext` mapping row
> reads **SPLIT**, not SPLIT + GAP. `ToleranceRow`/`ComparatorRegistry` remain Stage-1+ deferrals and
> are tracked in `open-issues.md` beside the `Fingerprint = null` remainder they share a contract
> with. Verify with `git ls-files 'src/*' | xargs grep -l '\bDeterminismContext\b'`.

> `match-analytics` is presentation-layer derivation: **no sim assembly may reference it**, and that
> is enforced mechanically.

---

## 5. Save formats — where the version constants live

Deliberately **no version values here** — a table of numbers goes stale the first time anyone bumps
one, and a stale version number is worse than no table. The constant name and its file are stable;
read the value from the file.

| Format | Constant | File |
|---|---|---|
| Season save frame (the root) | `SEASON_SAVE_FORMAT_VERSION` | `src/season-save/SeasonSaveConstants.cs` |
| Legacy season frame (league-only reader) | `SEASON_SAVE_FORMAT_VERSION_LEGACY_LEAGUE` | `src/season-save/SeasonSaveConstants.cs` |
| Competition sub-blob (`COMP`) | `COMPETITION_SAVE_MAGIC`, `COMPETITION_SAVE_FORMAT_VERSION`, `COMPETITION_DIVISION_SAVE_FORMAT_VERSION` | `src/competition/CompetitionConstants.cs` |
| Season sub-blob | `SEASON_STATE_FORMAT_VERSION` | `src/season-save/SeasonLoopConstants.cs` |
| Appearance sub-blob (`APPR`) | `APPEARANCE_SAVE_FORMAT_VERSION` | `src/season-save/SeasonSaveConstants.cs` |
| Progression sub-blob (`PROG`) | `PROGRESSION_SAVE_FORMAT_VERSION` | `src/player-progression/PlayerProgressionConstants.cs` |
| Training sub-blob | `TRAINING_SAVE_FORMAT_VERSION` | `src/training-system/TrainingSystemConstants.cs` |
| Medical sub-blob | `MEDICAL_SAVE_FORMAT_VERSION` | `src/injuries-medical/InjuriesMedicalConstants.cs` |
| Finance sub-blob (`FNCE`) | `FINANCE_SAVE_FORMAT_VERSION` | `src/club-finances/ClubFinancesConstants.cs` |
| Discipline sub-blob (`DISC`) | `DISCIPLINE_SAVE_FORMAT_VERSION` | `src/discipline/DisciplineConstants.cs` |
| Match save | `MATCH_SAVE_FORMAT_VERSION` | `src/match-engine/MatchEngineConstants.cs` |
| World store / world snapshot (#22) | `WORLD_STORE_FORMAT_VERSION`, `WORLD_SNAPSHOT_FORMAT_VERSION` | `src/living-world/LivingWorldConstants.cs` |
| Scenario manifest (#19) | `SCENARIO_MANIFEST_FORMAT_VERSION` | `src/testing-strategy/TestingStrategyConstants.cs` |
| Career slot sidecar (`.slot`, client-owned; not a season-save sub-blob) | `CAREER_SLOT_META_FORMAT_VERSION` | `src/client-app/ClientAppConstants.cs` |

> **The rule these blocks were bought with:** *a format version is not a format identifier*
> (`ERR-029-005` / `ERR-041-009` / `ERR-028-004`). Every sub-blob is magic-led and typed at the frame
> seam, because four same-shaped `byte[]` payloads at one call site decoded each other's bytes
> cleanly, completely and silently. Byte layouts are pinned in **#30 Appendix B**; do not restate one
> here. Bumping any of these is governed by the `snapshot-schema-bump` skill.

---

## 6. Tactics

| Entity | Owning spec § | Assembly | Type(s) |
|---|---|---|---|
| Team tactic | #21 §2.2.1 | `tactical-instructions` | `TeamTactic` |
| Requested/effective kickoff formation observation | #12 FR-PA-039, #21 §4.6.1 | `match-engine` → `match-viewer` | `MatchFormationState` → `LiveMatchFrame.Formations` |
| Player instructions | #21 §2.2.2 | `tactical-instructions` | `PlayerInstructions` |
| Per-agent resolved tactic | #21 §2.2.3 | `tactical-instructions` | `PlayerTactic` |
| Tactic enums (APPEND-only) | #21 §2.2.4, Appendix A | `tactical-instructions` | see §2.2.4 |
| Tactic presets | #26 | `tactical-instructions` | `ITacticPresetCatalogue` + implementations |
| Engine-side tactic config | `match-engine-design.md` | `match-engine` | `TeamTacticConfig`, `PlayerTacticConfig` |
| AI-side tactical context | #8 | `decision-tree` | `TacticalContext`. **W13.1 / W13.1c per-agent mark carrier** (`ERR-008-027`, `ERR-008-028`): `HasMarkTarget` (bool), `MarkTarget` (world metres) and `MarkTargetSpeed` (m/s, 0 = no marked man), written only by `MatchEngine.RunMechanicsAI` under `MatchEngineConstants.MarkMovementEnabled` (default off); rebuilt every stride, **not serialized**; a position, a flag and a speed — no #14 type reaches #8 |

---

## 7. Presentation

| Entity | Owning doc | Assembly | Type(s) |
|---|---|---|---|
| Render models, pitch projection, markings | `interactive-unity-client-design.md` §5-P4a | `match-client-core` | `MatchRenderProjection`, `AgentRenderModel`, `BallRenderModel`, `PitchViewProjection`, `PitchMarkings`, `MatchRoster` |
| Shell decisions (speed ladder, control gating) | `interactive-unity-client-design.md` §5-P5a | `match-client-core` | `PlaybackSpeedLadder`, `MatchControlAvailability`, `MatchControlLockReason` |
| Screen **identity type** | #38 | `ui-framework` | `ScreenId` — the type; it carries no screen list |
| The four screens + navigation graph | `interactive-unity-client-design.md` §5-P5a / v0.17 | `client-app` | `ClientScreens` (the catalogue), `ClientScreenFlow`, `ClientAppConstants` |
| UI framework substrate | #38 | `ui-framework` | T0 substrate only — no screens, no UGUI binding |
| Localization keys, templates, renderer | #49 §2.2, §3.2 | `localization` | `LocalizationKey`, `TextTemplateId`, `TemplateCatalogue`, `ILocalizer` / `Localizer` |

---

## 8. Specified but NOT implemented — no assembly exists

These entities have an **APPROVED spec and no code**. There is nothing in `src/` to point at, and
that is the single most important thing this index can tell you: an APPROVED spec says nothing
about whether an implementation exists. This table is a navigational snapshot; verify it against
`src/` before relying on it.

| Spec | Folder | Entities it will own |
|---|---|---|
| #32 | `scouting-player-knowledge/` | scout reports, knowledge/uncertainty over `PlayerRecord` |
| #34 | `staff-backroom/` | staff records, roles, staff contracts |
| #35 | `media-press-interactions/` | press events, interview state |
| #36 | `national-teams-international/` | national squads, call-ups |
| #39 | `steam-packaging-release/` | build/release artefacts |
| #42 | `youth-academy-intake/` | intake cohorts, youth candidates |
| #45 | `board-ownership-dynamics/` | board confidence, ownership |
| #46 | `news-inbox-man-management/` | inbox items, man-management interactions |
| #47 | `new-game-setup-db-editor/` | **authored** starting data (incl. new-game `PotentialAbility`) |
| #48 | `match-presentation-depth/` | commentary/presentation depth |
| #50 | `save-migration-versioning/` | cross-version save migration |
| #51 | `audio-sound-design/` | audio events and mixing |
| #53 | `club-infrastructure-facilities/` | facilities, infrastructure levels |
| #54 | `manager-career-reputation/` | manager tenure, reputation, job market |

> **Do not write an interface against a row in this table.** "Write interfaces only when both sides
> are specified" (root `CLAUDE.md`; `ERR-001`/`ERR-004`), and **`path-to-playable-roadmap.md` C6**:
> a spec with no assembly is not hardened, extended or wired ahead of its own T0 landing. Findings
> against these specs are recorded and discharged at T0.

---

## 9. Name hazards — same word, different thing

**1. There are two `PlayerAttributes` types, and they are not interchangeable.**

| | Canonical | Locomotion |
|---|---|---|
| Namespace | `TacticalDirector.PlayerDatabase` | `TacticalDirector.AgentMovement` |
| Owner | #27 §2.2.1 | #2 §3.5.1, §4.5.1 |
| Role | the career-authoritative record | one of ~7 per-layer projections fed *from* the canonical record |

The other projections (`DtAgentAttributes`, `PassAgentAttributes`, `ShotAgentAttributes`,
`GoalkeeperAgentAttributes`, `HeadingAgentAttributes`, `PerceptionAgentAttributes`) are named
distinctly and are less likely to be confused; `AgentMovement.PlayerAttributes` is the one that
shares its name with the canonical type. The field-by-field mapping and its scale semantics live in
`player-attribute-projection-design.md` — **not here**.

**2. There are two `SNAPSHOT_SCHEMA_VERSION` constants.**

| File | Governs |
|---|---|
| `src/match-engine/MatchEngineConstants.cs` | the live match world-state snapshot — **this is the one the `snapshot-schema-bump` skill means** |
| `src/deterministic-sim/DeterministicSimConstants.cs` | #16's own snapshot contract |

Bumping the wrong one is silent.

**3. "Squad" is overloaded three ways** — `PlayerDatabase.Squad` (the roster container, #27 §2.2.4),
`ISquadProvider` (the match-boundary resolution seam, `match-engine`), and `ProgressionSquads` (the
career-roster projection, `season-save`). They are three different layers of the same word.

---

## Version History

| Version | Date | Change |
|---------|------|--------|
| v1.14 | December 23, 2026 | §1 points to the #33 morale-reason contracts (`MoraleCause`, `MoraleReason`). |
| v1.13 | December 23, 2026 | Points to the #33 T0 player and squad contracts in §1 and removes #33 from §8. Authored as v1.7 on `codex/human-systems-t0`; renumbered at the merge with main. |
| v1.12 | December 24, 2026 | Map the #43 T2 division records, composition seam and COMP v2 constant. |
| v1.11 | December 22, 2026 | Map the v8 read layout, competition save block and owning constants. |
| v1.10 | December 22, 2026 | Add the #43 T0 registry pointer and move #43 out of the no-assembly table. |
| v1.9 | November 16, 2026 | Merge main `3871c9ac` into W13: main's #434 v1.7 and W13's v1.7/v1.8 rows are all kept (W13's v1.7 marked branch-local W13). No row content changed. |
| v1.8 | November 12, 2026 | W13.1 / W13.1c (`ERR-014-010`, `ERR-008-027`, `ERR-008-028`): the `TacticalContext` row states the per-agent mark carrier (`HasMarkTarget` / `MarkTarget` / `MarkTargetSpeed`, not serialized) and the per-layer AI snapshots row states `DefensiveSnapshot.MarkMovementActive` (per-tick input, not serialized). No serialized contract changed; implementation is on branch `claude/great-sagan-rpcmhp`, unmerged, switched off by default. |
| v1.7 | November 10, 2026 | #434: maps the concrete requested/effective formation observation to its owning engine producer and frame consumer; definitions remain in #12/#21. |
| v1.7 (branch-local W13) | November 10, 2026 | W13.0 (`ERR-014-008`): the per-layer AI snapshots row states the `DefensiveSnapshot` canonical-frame contract. No other row changed; implementation is on branch `claude/great-sagan-rpcmhp`, unmerged. |
| v1.6 | October 30, 2026 | Cross-document consistency review at `38395f8`: §8 still listed #44 and #49 as having no assembly although `src/discipline/` and `src/localization/` exist — both rows removed and pointed at instead (§3 discipline row, §7 localization row). §5: `SEASON_STATE_FORMAT_VERSION` re-pointed to `SeasonLoopConstants.cs` (it was never in `SeasonSaveConstants.cs`); `DISCIPLINE_SAVE_FORMAT_VERSION` and `CAREER_SLOT_META_FORMAT_VERSION` rows added. No version values added. |
| v1.5 | October 21, 2026 | #31 T2 AR round 5 (ERR-031-015): the Manager-transfer-command row no longer says the counterparty ledger is untouched "by design" — it is the interim option (b) with the (a)-vs-(b) owner decision open (§7.2, open-issues `transfer-counterparty-ledger`). Pointer wording only; no contract changed. |
| v1.4 | September 21, 2026 | PR #407 closeout: removed #31 from the “Specified but NOT implemented” table now that this same index already points at the live `transfers` assembly and its managed-state / negotiation / roster-port surfaces. No contract definition changed. |
| v1.3 | September 6, 2026 | #40 T0 + T1a landing: registered `ClubFinances` / `FinancesViewModel` and the finance transaction seam under `club-finances`, added the standalone `FINANCE_SAVE_FORMAT_VERSION` pointer, and removed #40 from the no-assembly table. The §8 percentage was deliberately removed rather than creating another volatile cardinality claim. |
| v1.2 | August 22, 2026 | `ERR-016-009`'s `buildHash` half CLOSED. New §4 row **Build identity (`buildHash`) → #16 §2.3.2 → `deterministic-sim`, `match-engine` → `BuildIdentity` / `BuildModule` / `SnapshotHeader.BuildHash` / `MatchEngineBuildIdentity`**, and the note above it updated: the `DeterminismContext` mapping row reads SPLIT rather than SPLIT + GAP, and only `ToleranceRow`/`ComparatorRegistry` remain deferred. Every named type verified to exist per this file's own landing rule. No other row changed. |
| v1.1 | August 22, 2026 | The §4 note on unresolved `#16 §2.3` names is **superseded by `ERR-016-009`**, filed the same day: the count is **six of nine**, not four (the note omitted `ToleranceRow` and `ComparatorRegistry`), and it is a filed defect rather than the observation this file first recorded. #16 §2.3 v1.1 now carries the authoritative per-row mapping table, so the note points there instead of restating it — §0 rule 2 working as intended: the pointer target won. The two open items it surfaces (`buildHash` has no representation anywhere in `src/`; `ToleranceRow`/`ComparatorRegistry` are Stage-1+ deferrals) are tracked in `open-issues.md` beside the `Fingerprint = null` remainder on the same contract. No row in any table changed. |
| v1.0 | August 21, 2026 | Initial index. Created after a proposed `DATA_SCHEMA.md` master-schema document was rejected as a parallel surface over #27/#30/#16, which already own these contracts — this file is the pointer-only alternative that was adopted instead. Covers player/squad, club/league/season, the three career-state sets, match runtime and determinism, save-format constant locations, tactics, presentation, the 20 specified-but-unimplemented entity sets, and three name hazards (two `PlayerAttributes` types, two `SNAPSHOT_SCHEMA_VERSION` constants, three senses of "Squad"). §0's three rules — restate nothing, the pointer targets win, rows not columns — are what keep it from becoming the document it replaced. |
