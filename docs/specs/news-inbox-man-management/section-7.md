# News, Inbox & Man-Management #46 — Section 7: Future Extensions & T-Phase Plan

**Created:** July 27, 2026
**Last Updated:** December 24, 2026 (v0.6 — ERR-030-061: the hook is renamed `OnPlayerDeparted`)
**Last Updated (prior):** December 24, 2026 (v0.5 — ERR-030-061: the transfer-drop finding is decided)
**Last Updated (prior):** December 23, 2026 (v0.4 — ERR-046-001: man-management deltas go to their own #33 morale cause)
**Last Updated (prior):** November 2, 2026 (v0.3 — §7.6 records ERR-031-005 consequences under roadmap C6; prior: October 30, 2026 (v0.2 — §7.5 records implementation-time findings under roadmap C6; prior: July 27, 2026 (v0.1 — initial section-file set)))
**Version:** 0.6
**Status:** APPROVED

---

## 7.1 T-phase plan

| Phase | Content | Behaviour |
|---|---|---|
| **T0** | The assembly + `SourceTag` / `ItemKind` / `InboxIntent` + `PayloadSchema` + the value types + `InboxStore` (`Append` / `Query` / read marks) and their tests. No projectors, no adapter, no man-management. | **Inert** — the feed is empty and every surface is still exercisable (§4.1) |
| **T1** | `InboxSaveCodec` + the round-trip / fail-loud / ordinal-stability suite. Still not composed into the season save. | **Inert** |
| **T2** | **First non-inert phase.** Compose the sub-blob (bumps `SEASON_SAVE_FORMAT_VERSION`); land the **#30 match projector** at its site; add `InboxTextBoundary` and the base-locale catalogue rows. **Man-management stays off.** | **Live**, and **behaviour-neutral at the #33 seam**: items are stored and nothing anyone simulates from changes |
| **T3** | The deep tier: man-management (`TryTalkToPlayer`, the pending deltas, the ERR-030-024 drain generalization), plus the #35 / #44 / #45 / #31 projectors **as their producers land**. | **Named activation** — the first phase in which #46 changes morale |

**T2 is behaviour-neutral in a stronger sense than #35's**, and the reason is worth naming: #35's T2
neutrality is a property of its *authored catalogue* (a non-zero consequence row moves morale), whereas
#46's minimal tier has **no consequence path at all** — man-management is deep-tier. So #46's T2 is neutral
by *construction*, not by data.

**Each projector lands with its producer, never ahead of it** (FR-LW-031). This is why the T-phase table
lists four of them under T3 rather than pinning a date: #46 does not wait on #31/#35/#44/#45, and none of
them waits on #46.

**The predicted T3 failure is the drain.** Composing #46 without calling `TryTakePendingDelta` at #30's step 3 leaves
talks recorded and never delivered, with every #46-local test green (§5.5 T-NW-I-002). T3 also allocates #46's
`MoraleCause` in #33 and sets its cap and fade (ERR-046-001) before talk values are authored: a talk now lasts for
days or weeks, so measure a season before accepting them.

## 7.2 Deep-tier extensions (designed for, not built)

- **Richer filtering and categorisation** — `InboxFilter` gains predicates. Pure query-side; touches no
  stored state and no schema.
- **The remaining projectors** (#35 press, #44 discipline, #45 board, #31 transfers) — each is root-side
  code plus an `ItemKind` append and a payload schema. **Additive by construction**: a new `SourceTag`
  extends `InboxCursors`' array rather than reordering it (FR-NW-012).
- **Post-match statistics in an item** — possible **only** if the root captures #37's view models at
  emission time, because #37 holds no state and cannot be called after the fact (§1.4(c)). That is a
  *root* extension, not a #46 change, and it widens a payload schema rather than adding a mechanism.
- **A "mark all as unread" or pinning affordance** — pinning would need a bounded pinned-set with the same
  log-bounded discipline as the exception set (FR-NW-018); recorded so it is not implemented as a per-item
  flag, which is the shape KD-6 rejected.
- **Morale-sensitive man-management outcomes** — wanted eventually, and **only** available as a **routed
  committed value** the root supplies *into* the interaction (FR-NW-006). Never a #46-side accessor call,
  which would be the FR-HS-025 two-way coupling.

## 7.3 Explicitly not planned

- **Reading morale.** Not at any tier, through any surface (FR-NW-006). FR-HS-025 bars two-way coupling
  with a consumer, and #46 is the one consumer that also causes a write. §5.8's structural assertion is
  the mechanical defence.
- **Writing morale directly.** #46 causes a #33-owned mutation and never performs one (KD-3). A
  `ApplyManManagementDelta` mutator would give #33 two write sites, where FR-HS-002's whole value comes
  from having one.
- **Owning any producer's logic.** No press question (#35), no suspension rule (#44), no board state
  (#45). Closed structurally by KD-2's reference direction rather than by discipline.
- **A per-item read flag.** It would grow a byte per item forever and make *"mark all read"* an O(n)
  rewrite of the whole blob (KD-6).
- **A query that writes.** Not as a cleanup, not as a cache, not as a "compact while we're here"
  (FR-NW-020). It would collapse the KD-7 argument and oblige #46 to take a tick slot.
- **A stored rendered string, or a stored `InboxIntent`.** The first bakes the save's locale (FR-LC-006);
  the second couples a save to a catalogue ordinal (FR-NW-030).
- **An unbounded archive.** See R-1.

## 7.4 Risks carried

- **R-1 — the retention window will be argued with.** A player who wants a career-long news archive meets
  `INBOX_RETENTION_DAYS`. The knob is `[GT]`, but an unbounded log is a **save-size commitment**, not a
  tuning choice. If archival history is wanted it should be its own compact aggregate — the #22
  `ColdStore` compression pattern — not a raised bound. Standing option, not a debt.
- **R-2 — the payload schema is a convention inside a versioned blob.** `Payload`'s per-`(SourceTag,
  ItemKind)` meaning has no version of its own, so changing what slot 3 of a match item means silently
  re-reads every old item. FR-NW-011 makes it APPEND-only and F2 makes the *arity* checkable — but the
  *meaning* of an existing slot is still only protected by discipline, which is the residual risk. A
  meaning change must be treated as an `INBOX_SAVE_FORMAT_VERSION` bump.
- **R-3 — "the inbox should just read the producers directly"** is the tempting simplification that would
  make #46 reference five specs and re-open the FR-LW-031 bar that currently lets it be authored at all
  (§4.1). KD-2's structural assertion (T-NW-BOUND-001) is what catches it.
- **R-4 — #46's emission ordering is inherited, not owned.** Projectors run inside #30's pinned tick
  order at their producers' steps, so if that order is renumbered, #46's inter-source item ordering on a
  given day changes with it. #46 cites no step number, so nothing in it needs renumbering — but the
  *observable feed order* is downstream of a sequence #46 does not control. Stated so it is not later
  read as a #46 defect.
- **R-5 — ERR-033-003 supersedes a back-prop of a supplement that is itself unapproved.** If #35 lands
  first and unchanged, #46's approval must rename the field before either has an implementation. Cheap
  now, expensive after #35 T2. Sequencing note, not a design risk.
- **R-6 — closed by ERR-046-001.** The shared `ExternalDeltaPermille` field needed a clamp outside #46. Each producer
  now has its own #33 cause and cap.

## 7.5 Findings recorded against implemented code (roadmap C6, October 30, 2026)

Recorded, not applied. This spec has no `src/` assembly, so under roadmap C6 these findings are discharged
in the landing named in each bullet, in the same commit as the code they govern. Found by the October 30,
2026 wide check of assembly-less specs against implemented code on `main`. The normative text above is
unchanged.

- **Save-block integration (#30 Appendix B rules added after this spec's approval).** From the phase that
  composes this block into the season frame (**T2**):
  (a) a guard against overwriting a populated destination block (ERR-030-036), keyed **per family**: on
  emptiness only if a destination that once carried this state can never legitimately present as empty
  (the #28 / #40 case); otherwise on an explicit wiring fact passed through **every** public write entry point
  (the #44 case, ERR-030-038 / ERR-030-039). Provisional reading: an empty inbox is the ordinary state, so a wiring fact is likely
  required. Confirm the classification against Appendix B at landing.
  (b) A `SeasonLoop.Restore` resume parameter as soon as the frame can carry populated state (ERR-030-050).
  (c) Where the block is club-keyed, the equivalent of #40's current-season club-universe coherence rule
  (ERR-030-050).
  (d) Composition in `client-app`'s `CareerSession` (`StartNew` / `Resume`, landed October 18, 2026) as well as
  in `SeasonLoop` — a second composition root this plan predates.

## 7.6 Findings recorded after ERR-031-005 (roadmap C6, November 2, 2026)

Recorded, not applied (roadmap C6), on the same terms as §7.5. Cause: **ERR-031-005** (owner decision,
October 19, 2026; #31 FR-TX-021..023 v0.8) replaced the packed-id transfer **re-key** with a **re-home under
the unchanged `PlayerId`**, deleted #31's `OnPlayerRekeyed` hook (FR-TX-022 is now a capacity preflight),
ruled that nothing derives a club from an id, and made `ProgressionEngine.NextPlayerId` the career's single
post-genesis id allocator. Transfers are live in careers (`SeasonLoop.SubmitTransferBid` →
`SeasonTransferRoster`, #31 T2). ERR-031-005 corrected the specs that have code (#27, #28, #31, #44); this
spec has none, so its affected text is listed here and rewritten at the landing named.

- **The #31 projector has a producer.** Transfers are live in careers (#31 T2, `SeasonLoop.SubmitTransferBid`),
  so the #31 projector §7.1 T3 lists "as its producer lands" can now be built.

- **FR-NW-028's drop boundary does not cover transfers.** It drops an undelivered `PendingDelta` whose target
  leaves the managed roster "in lockstep with #33's FR-HS-027", but that boundary is #28's season-boundary
  churn (regen and retirement). A transfer out of the managed club, now live, reaches no such boundary.
  **Decided by ERR-030-061 (December 24, 2026):** the delta is dropped when the bid is accepted (FR-NW-028, #30 §3.3.3),
  as for #35. T3 builds the drop with the drain.

- **#28's season boundary is live and staged (ERR-028-025, October 19, 2026).** #30 §3.5 now prepares
  #28's boundary plan at step (d), commits it after (e), and then drops each retiree's per-player state by
  iterating `boundary.RetiredPlayerIds` (the #44 FR-DC-013 line); anything that can fail is staged before the
  commits, as (d′) and (d″) are. Hook `OnPlayerDeparted` (FR-NW-028) for a retiring player the same way at T3, so a roll that
  fails before the commits leaves this spec's state untouched and a re-run does not drop twice.

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-27 | — | Initial §7 (T0–T3 with T2's neutrality identified as stronger than #35's — neutral by construction rather than by authored data — deep-tier extensions, the not-planned list, risks R-1..R-6 incl. the inherited-ordering property as R-4 and the residual payload-*meaning* risk as R-2, which FR-NW-011's arity check does not cover). Status IN REVIEW. |
| 0.2 | 2026-10-30 | — | §7.5: C6 findings recorded from the wide check against implemented code (save-block integration). No normative text changed. |
| 0.3 | 2026-11-02 | — | §7.6: C6 findings recorded after ERR-031-005 (ERR-031-005: #31 producer, FR-NW-028 boundary; #28 staged season boundary). No normative text changed. |
| 0.4 | 2026-12-23 | — | **ERR-046-001**: the T3 failure note and R-6 follow #46's own #33 cause. |
| 0.5 | 2026-12-24 | — | **ERR-030-061** (PR #601 review): §7.6 records that an accepted transfer drops undelivered deltas; T3 builds it. |
| 0.6 | 2026-12-24 | — | **ERR-030-061** (PR #601 second review): §7.6 names `OnPlayerDeparted`. |
#endregion
