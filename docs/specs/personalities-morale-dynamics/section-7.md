# Personalities, Morale & Squad Dynamics #33 — Section 7: Future Extensions & T-Phase Plan

**Created:** July 23, 2026
**Last Updated:** December 23, 2026 (v0.8 — T0b code landed, ERR-033-006/-007)
**Last Updated (prior):** December 23, 2026 (v0.7 — morale reasons, ERR-033-006/-007)
**Last Updated (prior):** December 23, 2026 (v0.6 — ERR-033-005)
**Last Updated (prior):** December 23, 2026 (v0.5 — T0 implementation)
**Last Updated (prior):** November 2, 2026 (v0.4 — §7.5 records ERR-031-005 consequences under roadmap C6; prior: October 30, 2026 (v0.3 — §7.4 records implementation-time findings under roadmap C6; prior: July 23, 2026 (v0.2 — AR-1 fix pass; prior v0.1 initial)))
**Version:** 0.8
**Status:** APPROVED

---

## 7.1 T-phase implementation plan (post-APPROVED)

- **T0 (implemented)** — `TacticalDirector.HumanSystems` assembly: value types (`MoraleState`, `PersonalityProfile`,
  `PairwiseRelationship`, `HumanSystemsView`, `MentoringPlan`), the deterministic `AdvanceHumanSystemsDay` /
  `AdvanceRelationshipDay` / `DeriveCliques`, `PairwiseRelationshipStore`, `HumanSystemsConstants`.
  Behaviour-neutral by construction (KD-8).
- **T0b (landed December 23, 2026)** — Reworks the T0 morale step to §3.1/§3.1.1: the reason strengths,
  `RecordReason`, `RecordClubResult`, `OnClubChanged`, `ReasonsOf` and F8, with T-HS-REA-001..010/-013. The retired
  constants (Appendix A) and T-HS-MOR-001 are removed. Still referenced by nothing, so still behaviour-neutral.
- **T1** — `HumanSystemsSaveCodec` (`HUMAN_SYSTEMS_SAVE_FORMAT_VERSION` = 1) + composition into #30's season
  save (the `SeasonSaveCodec` sub-blob; #30's composing outer format-version bump coordinated here). Fail-loud
  gates.
- **T2** — Wire `AdvanceHumanSystemsDay` at #30's **pre-declared slot 3** (a *fill* of the FR-SN-034 null
  seam — no #30 spec-text back-prop, contrast #41's ERR-030-002); wire the roster lifecycle
  (regen-insert / retire-remove) at #28's season boundary; record each played fixture's
  results and each completed transfer, and supply the long-injury standing value (#30 §3.3.3). **Add the `MemoryStore.SetPlayerEdgeMirror` seam
  to #22** (M3 — none exists today) and the `SeasonSave`-root phase-2 route, **default-empty (no-op,
  `T-LW-U-035` green)**; record the seam + primitive-param shape in #22 (ERR-022-NNN). Expose morale read
  accessors for later consumers. **No RNG stream registered (draw-free).**
- **T3** — Deep tier (each defaulting to its Stage-2 identity via `deepHumanSystemsEnabled`): the **H-Gate
  split** (morale = f(Confidence, SelfEfficacy)); **trait-variety generation** (a keyed draw at roster/regen
  time); **stochastic morale/personality reactions** (the first draw site — promotes
  `DOMAIN_TAG_HUMAN_SYSTEMS = 0x25` / `SubsystemOrdinals.HumanSystems = 87`, spec-text-first, ERR-016, keyed
  on `(playerId, worldDay, purpose)`); **mentoring propagation** + the #34 staff-driven pairing seam;
  **cross-club relationships**; and the **real-canon #22 activation** (flowing a non-empty view — a named,
  separately-reviewed, **non-behaviour-neutral** step per KD-8).

## 7.2 Deferred (recorded, not built)

- **The real-canon #22 activation.** T2 will supply an empty view to the phase-2 seam. Flowing real #33 canon — at
  which point a pairwise edge can cross `600‰`, form a clique, and change #22 arc behaviour — is a named,
  separately-reviewed activation, **not** behaviour-neutral (KD-8). (Also gated on #22's own arc-trigger
  seam — the `world.arcs` stream — being registered, itself a KD-10 dormant item.)
- **A per-entity morale VALUE routed to #22 arc triggers** (XC-022-001) — distinct from the pairwise
  `PlayerEdge` scalar; added when #22's arc triggers wire up to read morale. Not part of the minimal phase-2
  mirror (those triggers are dormant).
- **Morale causes that need something else first (ERR-033-006/-007).** Each is allocated only when its source is
  built (FR-HS-030):

  | Cause | Needs |
  |---|---|
  | Playing time against squad role — **next in the owner's order** | A manager line-up choice and a squad-role field (FR-HS-032) |
  | Contract running down | A contract-renewal flow (#31 §7). Every genesis contract has the same length, and only the managed club has contracts. |
  | Blocked move | Bids from AI clubs and transfer requests (#31) |
  | Individual performance | Per-player ratings (#37 has team totals only), including for quick-simulated matches |
  | Pay against team-mates | Varied wages (#31 genesis wages are equal) |

- **Later morale causes that are new systems:** morale spreading through cliques, isolated signings, leaders and
  troublemakers, fans, media speculation, personal life (Master Vol 2), youth schooling (Master Vol 3), broken
  promises, captaincy and playing out of position. Determination could speed up the fading of negative reasons.
- **The H-Gate confidence/self-efficacy split.** Stage-2 morale is one collapsed scalar; the split is a
  deep-tier extension on the same field via the config dial (KD-2).
- **Trait variety + stochastic reactions.** The genuine first draw site (promotes `0x25`/87, KD-6). Traits
  are neutral-seeded at minimal.
- **Cross-club relationships.** Minimal is club-scoped (O(squad²)); cross-club (national team, ex-teammates)
  is an O(global²) deep-tier extension.
- **A dedicated #27 personality-trait append.** Traits live in #33-owned state at minimal; moving them into
  #27's `PlayerRecord` is a recorded deep-tier #27 append (avoids a minimal-tier #27 schema ripple, KD-2).
- **Mentoring propagation + #34 staff pairing.** The ledger structure (`MentoringPlan`) exists today, empty;
  the propagation math and the #34 override producer are deep-tier (KD-5).

## 7.3 Seam contracts recorded for downstream authors

- **#22 (Living World):** #33 is the FR-LW-004 `PlayerEdge` producer (XC-022-002). #22 MUST consume the
  routed scalar **read-only** (mirror via `SetPlayerEdgeMirror`, refuse via `ApplyEvent`), MUST NOT write back
  into #33, and MUST NOT expect a baseline from #33 (its `Affinity`/`Trust` baseline `b` is #22-owned). The
  phase-2 wire-up is a #22 **code** change (one new seam + the route), **no schema/arc-logic change**. The new
  `SetPlayerEdgeMirror` seam validates `value ∈ [0,1]` only; the **SeasonSave root MUST supply player↔player
  ids** (PlayerEdge is valid only on player↔player pairs, `RelationshipLayer.cs`), enforced by the root's F7
  club-universe check — the seam relies on that caller contract, so #22 SHOULD add a defensive player↔player
  assertion when the id-kind predicate exists.
- **#30 (season loop):** owns the slot-3 invocation timing and the routing of #33's view to the `SeasonSave`
  root; #30 stays **producer-only** for #22 (FR-SN-017) and is **not** the #22 router. #33 MUST NOT reference
  #30.
- **The match engine / #27:** morale reaches the match only through the #27 attribute-projection seam,
  read-only; wiring it is the match's own reviewed change (KD-3). #33 MUST NOT gain a match-tick surface.
- **#31/#35/#45 (future):** read morale through the accessors.
- **#35 / #46 (future):** each supplies a per-player delta that the root records under that producer's **own event
  cause** (ERR-033-006). The landing that builds the producer allocates the cause and sets its fade and cap. A delta
  now adds to a capped strength that lasts for weeks, not a one-day nudge, so authored values MUST be chosen
  against that cap.
- **#45 (future):** supplies its board value as a **standing** cause at its T3 (ERR-045-003).
- **#30 (morale feedback):** once the match engine reads morale, results change morale and morale changes results.
  Expectation uses squad ratings, not morale, and strengths are capped, but that loop MUST be measured before the
  connection is made.
- **#34 (staff, future):** becomes the producer of a non-identity mentoring pairing via the routing seam;
  MUST supply a valid plan (`MentoringPlan.None` is the identity) and MUST NOT add a second mentoring path.
- **#27 (squad/player data):** the `Squad.ClubId` / `PlayerId` enumeration #33 keys per-player state and the
  F7 club-universe check on MUST remain the authoritative identity source; #33 MUST NOT gain a competing
  identity notion.

## 7.4 Findings recorded against implemented code (roadmap C6, October 30, 2026)

These findings were recorded before the `src/` assembly existed. Under roadmap C6 they are discharged
in the landing named in each bullet, in the same commit as the code they govern. Found by the October 30,
2026 wide check of assembly-less specs against implemented code on `main`. The normative text above is
unchanged.

- **Save-block integration (#30 Appendix B rules added after this spec's approval).** From the phase that
  composes this block into the season frame (**T1**):
  (a) a guard against overwriting a populated destination block (ERR-030-036), keyed **per family**: on
  emptiness only if a destination that once carried this state can never legitimately present as empty
  (the #28 / #40 case); otherwise on an explicit wiring fact passed through **every** public write entry point
  (the #44 case, ERR-030-038 / ERR-030-039). Provisional reading: per-player morale tracks the roster, but the pairwise relationship
  store can legitimately be empty, which points to a wiring fact. Confirm the classification against Appendix B at landing.
  (b) A `SeasonLoop.Restore` resume parameter as soon as the frame can carry populated state (ERR-030-050).
  (c) Where the block is club-keyed, the equivalent of #40's current-season club-universe coherence rule
  (ERR-030-050).
  (d) Composition in `client-app`'s `CareerSession` (`StartNew` / `Resume`, landed October 18, 2026) as well as
  in `SeasonLoop` — a second composition root this plan predates.

## 7.5 Findings recorded after ERR-031-005 (roadmap C6, November 2, 2026)

Recorded, not applied (roadmap C6), on the same terms as §7.4. Cause: **ERR-031-005** (owner decision,
October 19, 2026; #31 FR-TX-021..023 v0.8) replaced the packed-id transfer **re-key** with a **re-home under
the unchanged `PlayerId`**, deleted #31's `OnPlayerRekeyed` hook (FR-TX-022 is now a capacity preflight),
ruled that nothing derives a club from an id, and made `ProgressionEngine.NextPlayerId` the career's single
post-genesis id allocator. Transfers are live in careers (`SeasonLoop.SubmitTransferBid` →
`SeasonTransferRoster`, #31 T2). ERR-031-005 corrected the specs that have code (#27, #28, #31, #44); this
spec had none at the time, so its affected text is listed here and rewritten at the landing named. T0 landed
December 23, 2026; both bullets below remain due at T2.

- **Transfers are live, and the club-scoped pair store has no transfer rule.** Per-player `MoraleState` /
  `PersonalityProfile` are keyed by `PlayerId` (FR-HS-002), so they follow a transferred player, as #31
  FR-TX-023 now asserts, except that the change of club resets most morale reasons (FR-HS-033). The pairwise store, however, is club-scoped (FR-HS-003), and FR-HS-027's roster
  lifecycle covers regen and retirement only. A transferred player's edges would stay in his old club's store
  as cross-club pairs, which the minimal tier does not model. Define the transfer rule (drop or move his pairs)
  and its call site at `SeasonLoop.SubmitTransferBid` by T2. FR-HS-027's "lands on whoever next holds that
  `PlayerId`" rationale is also obsolete: ids are never reassigned.
  **T0 constraint (December 23, 2026).** `PairwiseRelationshipStore` takes its roster from a `Squad` at
  construction and has no operation to add or remove a player. Until T2 adds one, a membership change means
  building a new store, copying each surviving strength and losing the store's day cursor.

- **#28's season boundary is live and staged (ERR-028-025, October 19, 2026).** #30 §3.5 now prepares
  #28's boundary plan at step (d), commits it after (e), and then drops each retiree's per-player state by
  iterating `boundary.RetiredPlayerIds` (the #44 FR-DC-013 line); anything that can fail is staged before the
  commits, as (d′) and (d″) are. Hook the FR-HS-027 retire-remove (and the regen-insert, which reads the plan's planned rosters) the same way at T2, so a roll that
  fails before the commits leaves this spec's state untouched and a re-run does not drop twice.

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-23 | — | Initial T-phase plan (T0–T3) + deferred extensions + downstream seam contracts. Status IN REVIEW. |
| 0.2 | 2026-07-23 | — | AR-1 (L): §7.3 records the `SetPlayerEdgeMirror` player↔player caller obligation. |
| 0.3 | 2026-10-30 | — | §7.4: C6 findings recorded from the wide check against implemented code (save-block integration). No normative text changed. |
| 0.4 | 2026-11-02 | — | §7.5: C6 findings recorded after ERR-031-005 (ERR-031-005: transfers and the club-scoped pair store; #28 staged season boundary). No normative text changed. |
| 0.5 | 2026-12-23 | — | Records the T0 domain landing and clarifies the deferred T2 mirror and #46 input. |
| 0.6 | 2026-12-23 | — | ERR-033-005: §7.5 no longer says this spec has no code, and records the T0 store's fixed roster as a T2 constraint. |
| 0.7 | 2026-12-23 | — | **ERR-033-006 / ERR-033-007**: new phase T0b before T1; T2 records results and transfers; §7.2 lists the blocked and later causes in the owner's order; §7.3 gives #35, #45 and #46 their own causes. |
| 0.8 | 2026-12-23 | — | T0b marked landed. |
#endregion
