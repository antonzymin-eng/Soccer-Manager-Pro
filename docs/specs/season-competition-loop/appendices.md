# Season & Competition Loop Specification #30 — Appendices

**Created:** July 22, 2026
**Last Updated:** December 31, 2026 (v1.18 — ERR-030-063: season state format 3, with finished seasons)
**Last Updated (prior):** December 30, 2026 (v1.17 — ERR-030-062: season state format 2, with match scores)
**Last Updated (prior):** December 24, 2026 (v1.16 — ERR-030-061: renumbered id only)
**Last Updated (prior):** December 23, 2026 (v1.15 — ERR-030-061: result-expectation constants, due with #33 T2)
**Last Updated (prior):** December 22, 2026 (v1.14 — Record the competition constants, required save and restore seam, and the T1 guard exemption (ERR-030-060).)
**Last Updated (prior):** December 22, 2026 (v1.13 — Align the version catalogue and the planned #50 cutoff with the v8 reader.)
**Last Updated (prior):** December 22, 2026 (v1.12 — Record the v9 competition frame and v8 read compatibility.)
**Last Updated (prior):** November 20, 2026 (v1.11 — #44 T3 adds the quick-sim card discriminators and probability defaults.)
**Last Updated (prior):** October 20, 2026 (v1.10 — ERR-030-058 (AR round 3, wording): the third cross-blob rule said "Four guards implement it today" while listing five (the #31 `RequireDestinationCarriesNoTransfers` guard was appended by ERR-030-054 without the count); now "Five", re-verified against `SeasonSaveManager`'s five `RequireDestinationCarriesNo*` methods. Prior update follows)
**Last Updated (prior):** October 20, 2026 (v1.9 — ERR-030-055: Appendix B.1's transfers-coherence paragraph claimed "none of the three can write or admit what another refuses" — false, because the roster authority differs by site; narrowed to what the code guarantees. Prior update follows)
**Last Updated (prior):** October 18, 2026 (v1.8 — ERR-030-054 (#31 T1): Appendix A's frame-version row 7 → 8 and Appendix B's frame gains the mandatory #31 `XFER` transfers sub-blob between the finance block and the optional match block; new `TRANSFERS_SAVE_MAGIC` / `TRANSFERS_SAVE_FORMAT_VERSION` rows; B.1's third cross-blob rule gains #31 as its fifth family, keyed on wiring because a wired #31 state always encodes its club record; a fourth cross-blob rule (transfers coherence) is stated; `SeasonLoop.Restore` gains `transfersOrNull`. Prior update follows)
**Last Updated (prior):** September 10, 2026 (v1.7 — ERR-030-050 supersedes ERR-030-049's producer-wired narrowing; every persisted family is expressible on Restore as soon as its frame can be populated, and non-empty finance state must exactly match SeasonState.ClubIds. Prior update follows)
**Last Updated (prior):** September 10, 2026 (v1.6 — ERR-030-049: Appendix A's frame-version row 6 → 7 and Appendix B's frame gains the mandatory #40 `FNCE` finance sub-blob between the discipline block and the optional match block, for #40 T1b; new `FINANCE_SAVE_MAGIC` / `FINANCE_SAVE_FORMAT_VERSION` rows; "five mandatory career sub-blobs" → six. Appendix B.1's third cross-blob rule gains #40 as its fourth family, keyed on emptiness rather than on a wiring flag because FR-FN-025 leaves #40 no legitimate drained state — the property v1.4's re-key turned on)
**Last Updated (prior):** August 13, 2026, later still (v1.5 — ERR-030-039 back-prop: v1.4's own MUST — the wiring fact is "passed to the write, not re-derived from the block" — was satisfied at only ONE of `SeasonSaveManager`'s two write entry points; the public long form forwarded a hardcoded "wired", so the guard was bypassed on the form every external caller reaches. B.1 now requires the fact on EVERY public write entry point, as a required never-defaulted parameter, and records why non-nullness cannot stand in for it: the empty value each parameter documents as its own "tracks none" spelling is exactly what an unwired caller passes)
**Last Updated (prior):** August 13, 2026, later still (v1.4 — ERR-030-038 back-prop: v1.3's THIRD cross-blob rule was stated as "refuse to overwrite a populated block with an EMPTY one", which is a sound proxy only for families with no legitimate empty state; #44 is the counter-example (FR-DC-017 makes the empty tally the canonical clean state) and keying its guard on emptiness refused a correct save and made a career's own file permanently unsaveable. The rule now keys on the writing composition — is the family wired at all — passed to the write rather than re-derived from the block)
**Last Updated (prior):** August 13, 2026, later same day (v1.3 — ERR-030-036 back-prop: Appendix B gains the THIRD cross-blob rule — no block family may be silently emptied over a populated destination, one guard per family because the families share no key, plus the `SeasonLoop.Restore` expressibility half the same finding exposed)
**Last Updated (prior):** August 13, 2026 (v1.2 — ERR-030-035: Appendix A's frame-version row 5 → 6 and Appendix B's frame gains the mandatory #44 discipline sub-blob, for #44 T1)
**Last Updated (prior):** August 11, 2026 (v1.1 — ERR-028-019 back-prop: Appendix B.1 gains the anchor-vs-clock rule (§2.3's new F10) as a paragraph adjacent to the existing cursor-vs-clock rule — a DIFFERENT invariant (#28's `BirthWorldDay` anchor, checked ahead-only) sharing the same two-boundary, one-shared-owner mechanism)
**Last Updated (prior):** August 9, 2026 (v1.0 — ERR-028-014: Appendix B.1's cursor-vs-clock paragraph corrected from "all three ... cursors" / "exempt in every case" to the fourth (#28) cursor kind and the #28-only exception to the sentinel exemption, with the reason carried in full — the sweep-stopped-at-a-grep-boundary class, corrected here in the same pass as `section-2.md`'s F8 row)
**Last Updated (prior):** August 8, 2026, later still (v0.9 — ERR-030-030: Appendix A's frame-version row 4 → 5 and Appendix B's frame gains the mandatory #28 progression sub-blob, for #28 T1)
**Last Updated (prior):** August 8, 2026, later same day (v0.8 — balance-pass AR pass 13 M4: Appendix A's frame-version row corrected 2 → 4 and the three #30-owned appearance constants catalogued)
**Last Updated (prior):** August 8, 2026 (v0.7 — balance-pass AR pass 11 M2: the cross-blob cursor rule stated in full in Appendix B)
**Last Updated (prior):** August 8, 2026 (v0.6 — **ERR-030-028**: new **B.1** pins the appearance sub-blob's byte layout field by field — it was specified in NO spec, existing only in `AppearanceSaveCodec.cs`'s own comment, while F3 makes the first written layout the format permanently (the ERR-029-004 class, on the block created one landing after that ERR was filed); + the four sibling MUSTs and the deliberate no-`[GT]`-gating-on-decode decision)
**Last Updated (prior):** August 7, 2026 (v0.5 — the #29/#41 balance pass D2 (ERR-041-010(b)): Appendix B's outer-frame description gains the three mandatory career sub-blobs — the #29 training and #41 medical blocks (frame v2→3, landed at their T1 and previously unrecorded here) and the new #30 appearance block (frame v3→4), between the season block and the optional match block)
**Last Updated (prior):** July 27, 2026 (v0.4 — back-props ERR-030-017 (#47 conditional authored sub-blob) + ERR-030-019 (#50 `SaveOriginStamp` in the outer frame) landed atomically with the ten-spec approval wave; Appendix B's outer-frame description amended)
**Last Updated (prior):** July 25, 2026 (v0.3 — ERR-030-010 Appendix C venue correction, found at #30 T0)
**Version:** 1.16
**Status:** APPROVED
**Source:** `docs/tracking/season-competition-loop-design.md` v0.2

---

## Appendix A — Constant catalogue (`SeasonLoopConstants`)

All values proposed; magnitudes are illustrative pending a Stage-2 balance pass (the #21 §9.2
precedent — the spec's contract is the shapes/directions, the `[GT]` numbers are tunable).

| Constant | Tag | Value | Meaning |
|---|---|---|---|
| `SEASON_SAVE_FORMAT_VERSION` | `[FIXED]` | 9 | outer season-frame version (owned by `SeasonSaveConstants`) — 1 → 2 at #30 T1 (the season block), 2 → 3 at #29/#41 T1 (the training + medical blocks), 3 → 4 at the balance pass D2 (the appearance block; Appendix B), 4 → 5 at #28 T1 (ERR-030-030): the mandatory `PROG` career-state sub-blob, 5 → 6 at #44 T1 (ERR-030-035): the mandatory `DISC` discipline sub-blob, 6 → 7 at #40 T1b (ERR-030-049): the mandatory `FNCE` finance sub-blob, 7 → 8 at #31 T1 (ERR-030-054): the mandatory `XFER` transfers sub-blob, 8 → 9 at #43 T1 (the mandatory `COMP` competition sub-blob). The codec reads v8 and v9 as described in Appendix B. General migration remains deferred under D-10 / #50. *(Row corrected at AR pass 13 M4 — it read 2 while Appendix B in this same file described the v4 frame; corrected again August 8, 2026 — it read 4 while #28 T1 shipped the v5 frame the same day.)* |
| `SEASON_SAVE_FORMAT_VERSION_LEGACY_LEAGUE` | `[FIXED]` | 8 | accepted league-only read layout (ERR-030-060 and the one-off D-10 exception) |
| `COMPETITION_SAVE_MAGIC` | `[CROSS]` | `"COMP"` | competition block identifier owned by #43 Appendix A |
| `COMPETITION_SAVE_FORMAT_VERSION` | `[CROSS]` | 1 | competition block version owned by #43 Appendix A |
| `SEASON_STATE_FORMAT_VERSION` | `[FIXED]` | 3 | the season sub-blob's own version; 2 added match scores (ERR-030-062), 3 added finished seasons (ERR-030-063) |
| `PAST_SEASON_LIMIT` | `[FIXED]` | 10 | finished seasons a career keeps (FR-SN-036); the upper end of the owner's five to ten seasons for match data (fast match simulation design, S-10) |
| `APPEARANCE_SAVE_MAGIC` | `[FIXED]` | `"APPR"` | the appearance sub-blob's self-identifying leading tag (Appendix B.1; the ERR-029-005/ERR-041-009 rule — a format version is not a format identifier) |
| `APPEARANCE_SAVE_FORMAT_VERSION` | `[FIXED]` | 1 | the appearance sub-blob's own version (Appendix B.1) |
| `DISCIPLINE_SAVE_MAGIC` | `[FIXED]` | `"DISC"` | the #44 discipline sub-blob's self-identifying leading tag (owned by `DisciplineConstants`; the ERR-029-005/ERR-041-009/ERR-044-001 rule — a format version is not a format identifier) |
| `DISCIPLINE_SAVE_FORMAT_VERSION` | `[FIXED]` | 1 | the #44 discipline sub-blob's own version (owned by `DisciplineConstants`; see #44 Appendix B for its byte layout) |
| `FINANCE_SAVE_MAGIC` | `[FIXED]` | `"FNCE"` | the #40 finance sub-blob's self-identifying leading tag (owned by `ClubFinancesConstants`; the ERR-029-005/ERR-041-009/ERR-044-001 rule — a format version is not a format identifier) |
| `FINANCE_SAVE_FORMAT_VERSION` | `[FIXED]` | 1 | the #40 finance sub-blob's own version (owned by `ClubFinancesConstants`; see #40 §4.4 for its byte layout) |
| `TRANSFERS_SAVE_MAGIC` | `[FIXED]` | `"XFER"` | the #31 transfers sub-blob's self-identifying leading tag (owned by `TransfersConstants`; ERR-031-003 — #31 Appendix B had specified the block version-first with no magic, the ERR-029-005 class) |
| `TRANSFERS_SAVE_FORMAT_VERSION` | `[FIXED]` | 1 | the #31 transfers sub-blob's own version (owned by `TransfersConstants`; see #31 Appendix B for its byte layout) |
| `APPEARANCE_BITMASK_MAX_WINDOW_DAYS` | `[FIXED]` | 31 | the structural ceiling of the u32 appearance day-bitmask — `AppearanceWindow` fail-louds a configured window outside `[1, 31]` at the reading site, and #41's `APPEARANCE_WINDOW_DAYS` `[GT]` is bounded by it (its catalogue lock hard-codes the 31 because #41 sits below `season-save` and cannot read this constant). *(Catalogued at AR pass 13 M4 — load-bearing since D2, previously in no spec: ERR-030-028's class on a constant.)* |
| `WIN_POINTS` | `[GT]` | 3 | points for a win |
| `DRAW_POINTS` | `[GT]` | 1 | points for a draw |
| `LOSS_POINTS` | `[GT]` | 0 | points for a loss |
| `DEFAULT_OBJECTIVE_POSITION` | `[GT]` | (per-club) | the board's "finish at or above" target |
| `DOMAIN_TAG_SEASON_LOOP` | `[CROSS]` | `0x22` | mirror of `DeterministicSimConstants.DOMAIN_TAG_SEASON_LOOP` (#16 §3.4; allocated at approval) |
| `SUBSYSTEM_ORDINAL_SEASON_LOOP` | `[CROSS]` | 84 | mirror of `SubsystemOrdinals.SeasonLoop` (#16; allocated at approval) |
| `QUICK_SIM_HOME_CARD_KEY` | `[FIXED]` | `0x27AE3C510D65F829` | home starter card discriminator within the #30 fixture key |
| `QUICK_SIM_AWAY_CARD_KEY` | `[FIXED]` | `0xD6B49580A31F27EC` | away starter card discriminator within the #30 fixture key |
| `QuickSimYellowProbability` | `[GT]` | 0.045 | yellow probability per quick-sim starter, config section `season-save` |
| `QuickSimStraightRedProbability` | `[GT]` | 0.008 | straight-red probability per quick-sim starter, same config section |
| `ResultExpectationGap` | `[GT]` | 1.5 | rating points (> 0) at which a club becomes favourite or underdog (§3.3.3); due with #33 T2 |
| `ResultExpectationHomeAdvantage` | `[GT]` | 0.5 | rating points (≥ 0) added to the home club for expectation only (§3.3.3). Separate from `QuickSimHomeAdvantageRating`, so tuning scorelines does not move morale; due with #33 T2 |

`WIN/DRAW/LOSS_POINTS` are the association-football 3/1/0 convention (§8.2); a `[GT]` catalogue value,
not a physical constant, so a rules variant (e.g. 2/1/0) is a config change.

## Appendix B — Season-state sub-blob byte layout (KD-1 / §3.6)

The season block, in order (all via `CanonicalSerializer`; every length prefix via an overflow-safe
`ReadCount`, `0 ≤ n ≤ remaining`):

| # | Field | Type | Notes |
|---|---|---|---|
| 1 | version | u32 | `SEASON_STATE_FORMAT_VERSION`; gate first (F3) |
| 2 | seed | u64 | the season seed |
| 3 | seasonNumber | i32 | multi-season counter |
| 3a | managedClubId | i32 | the human manager's club (KD-9 / FR-SN-013b) |
| 4 | clubCount | count | `ReadCount` |
| 5 | clubIds[] | i32 × clubCount | the roster world |
| 6 | fixtureCount | count | `N·(N−1)` |
| 7 | fixtures[] | (round i32, home i32, away i32, played u8, homeGoals i32, awayGoals i32) × fixtureCount | the serialized schedule (KD-5) with the scores of played fixtures; goals are 0 while played = 0, and must add up to rows 10 (FR-SN-035) |
| 8 | calendar | (nextRoundIndex i32, roundCount count, roundToDay[] u32) | the cursor (KD-4); day values are `uint` to match `WorldStore.CurrentWorldTick` |
| 9 | tableRowCount | count | = clubCount |
| 10 | tableRows[] | (clubId, P, W, D, L, GF, GA, GD, Pts) i32 × 9 × rows | ClubId order |
| 11 | board | (targetPosition i32, jobSecurityPerMille i32) | the objective + security |
| 12 | pastSeasonCount | count | 0 to `PAST_SEASON_LIMIT` (FR-SN-036) |
| 13 | pastSeasons[] | (seasonNumber i32, fixtureCount count, fixtures[] as row 7, roundCount count, roundToDay[] u32) × pastSeasonCount | finished seasons, oldest first, in ascending order and before row 3 |

> **Row 11 pinned at #30 T1 (ERR-030-011).** The v0.1 row left the representation open as
> `jobSecurity f32/u8` — neither of which the implementation uses. #30 T0 resolved `BoardState` to an
> integer per-mille in `[0, JobSecurityScale]`, following the integer-arithmetic convention every later
> management spec standardized on (#41's AR-1 moved that spec's whole model float → integer per-mille;
> #40 uses integer currency; #33 uses per-mille scalars), and recorded the row as a back-prop
> candidate. T1 is where it became a real byte layout, so the row is now pinned to `i32`. Integers also
> make the sub-blob round-trip exact with no NaN gate.


The outer `SeasonSaveCodec` frame nesting this block, **as amended by the July 27, 2026 approval wave,
the #29/#41 landings (T1 frame v3; the balance pass frame v4), #28 T1 (ERR-030-030, frame v5), #44
T1 (ERR-030-035, frame v6), #40 T1b (ERR-030-049, frame v7), #31 T1 (ERR-030-054, frame v8), and #43 T1 (frame v9)**:

`SEASON_SAVE_FORMAT_VERSION (u32) → SaveOriginStamp{ WorldGenerationVersion i32, BuildId i32 } →
matchPresent flag (u8) → hasAuthoredDb flag (u8) → [len u32]world → [len u32]season →
[len u32]training → [len u32]medical → [len u32]appearance → [len u32]progression →
[len u32]discipline → [len u32]finance → [len u32]transfers → [len u32]competition →
([len u32]match iff matchPresent) → ([len u32]authoredDb iff hasAuthoredDb)`

Trailing bytes after the declared content ⇒ throw (F3).

**The eight mandatory career sub-blobs.** The #29 training block (`TRAINING_SAVE_FORMAT_VERSION`,
FR-TR-018, frame v2→3), the #41 medical block (`MEDICAL_SAVE_FORMAT_VERSION`, FR-MD-017, same bump),
the #30 appearance block (`APPEARANCE_SAVE_FORMAT_VERSION`, ERR-041-010(b), frame v3→4), the #28
progression block (`PROGRESSION_SAVE_FORMAT_VERSION`, FR-PG-016/017, frame v4→5, ERR-030-030), the
#44 discipline block (`DISCIPLINE_SAVE_FORMAT_VERSION`, roadmap C1, frame v5→6, ERR-030-035) and the
#40 finance block (`FINANCE_SAVE_FORMAT_VERSION`, FR-FN-020, frame v6→7, ERR-030-049) and the #31
transfers block (`TRANSFERS_SAVE_FORMAT_VERSION`, FR-TX-012, frame v7→8, ERR-030-054) and #43’s
competition block (frame v8→9) sit between the season block and the optional match block, in that order, all eight **mandatory** — career
state has no absent case, only an empty one (a zero-club/zero-entry block), so no presence flags are
added and a later wiring change needs no further frame bump. Each is typed at the `Encode` seam
(`TrainingBlock` / `MedicalBlock` / `AppearanceBlock` / `ProgressionBlock` / `DisciplineBlock` /
`FinanceBlock` / `TransfersBlock` / `CompetitionBlock`) and
self-identified by a
leading magic (ERR-029-005 / ERR-041-009 / ERR-028-004 / ERR-044-001: a format version distinguishes
generations of
one format, never one format from another). The appearance block is #30's own domain — the per-player
fielded-XI record that supplies #41's FR-MD-010 `MatchLoad`, which neither sibling block may carry
(each is forbidden to describe the other's domain). The discipline block is #44's own domain — the
sparse per-player `(Yellows, BanMatchesRemaining)` tally; see #44 Appendix B for its own byte layout
(magic-led `DISC`, the same B.1 discipline this appendix applies to the appearance block), not
duplicated here. The finance block is #40's own domain — the `ClubId`-keyed six-field `ClubFinances`
record; see #40 §4.4 for its own byte layout (magic-led `FNCE`, same discipline), likewise not
duplicated here. It is the one mandatory block whose set is keyed by **club** with no player
dimension at all, and — unlike its five siblings — its entries never churn: FR-FN-025 makes a club's
entry permanent from the moment `ClubFinances.CreateInitial` creates it, which is why #40 needs no
wiring flag at the write (see B.1). The transfers block is #31's own domain — the managed club's
contracts, window and committed spend; see #31 Appendix B for its own byte layout (magic-led `XFER`,
ERR-031-003), not duplicated here. Its club count is a WIRING fact rather than a content count: the
block carries 0 club records when no #31 subsystem is wired and exactly 1 when one is, even after every
contract has expired or been sold, because a #31 state cannot exist without its managed club — which is
why its B.1 guard keys on that count without repeating ERR-030-038.

**The progression block is different in kind from its three siblings: it carries the ROSTER itself,
not an overlay on one.** Training/medical/appearance each hold state keyed against a roster that
still comes from elsewhere (the world-seed bootstrap); #28's block holds the complete evolving
`PlayerRecord` — identity **and** the `[1,20]` attributes, per #28 KD-4 — plus its `PlayerLifecycle`
overlay, because from this frame version a career's `[1,20]` attributes are no longer a pure function
of the world seed (they grow). **This retires roadmap A3's property that a career could be reopened
from the world seed alone**: from v5, a club's roster comes from the save file's progression block,
never from re-running the bootstrap over `WorldGenerationVersion`/`Seed`. Bootstrap generation is
still a pure function of the world seed — that is what makes a *new* game reproducible, and it is
exactly what `ProgressionEngine.SeedFrom` consumes at new-game — it is simply no longer how an
*existing* career gets its rosters back. See #28 §3.5 for the progression block's own byte layout
(magic-led `PROG`, mirroring this appendix's B.1 discipline for the appearance block); it is not
duplicated here, the same split as the training/medical blocks, each pinned in its own spec. *(Note
the `SaveOriginStamp` / `hasAuthoredDb` elements above remain future amendments landing at #50/#47 T1;
the frame in code today is
`version → matchPresent → world → season → training → medical → appearance → progression →
discipline → finance → transfers → competition → [match]`.)*

The [competition block](../competition-structure/appendices.md#appendix-b--competition-sub-blob-layout-kd-6)
persists the singleton league binding with the `COMP` identifier. The v8 reader uses the same
frame layout through transfers, then reads any optional match. The save manager supplies the
implicit league binding for v8 under the approved one-off D-10 exception. Subsequent writes use v9. Frames older than v8 remain unsupported (ERR-030-060).

**B.1 The appearance sub-blob's byte layout (ERR-030-028, balance-pass AR pass 5).** Pinned here
because **each supported version keeps its original byte layout** — the exact reasoning ERR-029-004 / ERR-041-008 recorded when the sibling #29/#41
blocks got their layouts pinned, which this block shipped without (the same defect class, one landing
later, on the block created by the landing that fixed it in the siblings):

```
EncodeAppearance(clubs) -> bytes            # canonicalized; DecodeAppearance is the exact inverse
    WriteU32(APPEARANCE_SAVE_MAGIC)          # "APPR" — BEFORE the version (ERR-029-005: a version
                                             # gates generations of ONE format, never one format
                                             # from another; every sub-blob sits at version 1)
    WriteU32(APPEARANCE_SAVE_FORMAT_VERSION) # 1
    WriteU32(clubCount)
    per club, ascending ClubId:              # canonical order — the block is a MAP, order is not state
        WriteI32(clubId)                     # club identity is WRITTEN, never implied by list order
                                             # (the ERR-041-008 rule: order-carried identity is an
                                             # implicit agreement with a sibling blob KD-2 forbids)
        WriteU32(playerCount)
        per player, ascending PlayerId:
            WriteI32(playerId)
            WriteU32(recentBits)             # the day-bitmask (bit k = fielded on anchor − k)
            WriteU32(bitsAsOfWorldDay)       # the anchor day bit 0 refers to
```

MUSTs, mirroring #29 §4.4 / #41 §4.4: the magic is checked before the version and a block without it
is refused; keys are strictly ascending on decode (every career lookup is a binary search over them);
trailing bytes after the declared content throw (F3); the coherence gates run on encode as well as
decode, so the codec can never write a block its own decode refuses. **Deliberately NO `[GT]` gating
on decode:** `recentBits` is structurally valid at any value — bits outside the configured window are
dead weight the read masks off — and gating it against `AppearanceWindowDays` would turn a window
retune into data loss (the ERR-029-004 rule). The cross-blob cursor-vs-clock rule is stated here in full (AR pass 11 M2 — this paragraph previously
covered one cursor kind, one direction, one boundary; corrected again at **ERR-028-014** for a fourth
cursor kind and a fourth, non-uniform exemption): **all four persisted per-player cursors must sit
inside the coherent band relative to the world clock, checked at Save, at Load AND at `SeasonLoop`
composition** (§2.3 F8). The #29/#41 `LastAdvancedWorldDay` cursors, and #28's progression
`LastAdvancedWorldDay` (ERR-028-007 — the fourth, added at #28 T1/T2a), are all checked in BOTH
directions — AHEAD of the clock means the sibling specs' F6 idempotency silently skips the day step
until the clock catches up; LAGGING by two or more is WORSE, because their F7 gap refusal then fires on
every later advance and, the career day-steps running before the clock increment (§3.3.2), the gap can
never close: the career wedges permanently while the file saves and reloads cleanly (**#28's lag case
compounds this** — `ProgressionEngine.AdvanceDay` REPLAYS a gap rather than banking one day, so a
mispaired restore would bank N days of growth from a single day's inputs, invisibly). The appearance
anchor is checked AHEAD-only — a lazily-shifted bitmask has no gap contract (shifting is the read's
job).

**The sentinel (never-advanced) is exempt for #29/#41 only — it is NOT exempt for #28, and is not a
legal #28 store state at all (ERR-028-014).** The reason is the load-bearing part, not the exception
itself: #29's and #41's fresh states carry no clock-anchored quantity — a freshly created training or
medical record means exactly the same thing ("never advanced") on world day 0 as on world day 40,000 —
so their sentinel cursor is coherent at any clock and the band check waves it through unconditionally.
#28's fresh state is the only one of the four that DOES carry a clock-anchored quantity: a player's age
is derived from `BirthWorldDay` (§3.1.1), so a never-advanced #28 state would mean something different
at every clock value it was paired against — the premise the siblings' exemption rests on is false for
#28, and inheriting the exemption verbatim would have left the gate with a hole shaped exactly like the
state every new game starts in. Accordingly `ProgressionEngine.SeedFrom` anchors the cursor at the seed
day it is handed (never at the sentinel), and `FromBlocks` refuses a lifecycle carrying the sentinel
outright — so #28's cursor is checked against the coherent band unconditionally, with no exempted value.

All four boundaries evaluate ONE predicate set —
`PlayerCareerStates`' per-cursor owners — so the save root's gate and the composition gate cannot drift
(the parallel-surface rule). `SeasonSaveManager` owns the file-boundary halves as the only layer holding
the world blob and the career blocks together.

**The sibling anchor-vs-clock rule (ERR-028-019 back-prop, §2.3's new F10) — a DIFFERENT invariant,
sharing the mechanism above but not the predicate.** #28's `BirthWorldDay` is an ANCHOR, not one of the
four cursors above — a player's age is derived from it (#28 §3.1.1), and an anchor arbitrarily far in
the PAST is the ORDINARY case for a generated player (#28's `BirthWorldDay` is signed and typically
negative at new-game, ERR-028-006), so this rule is checked AHEAD-only, never for lag, unlike the
bidirectional cursor rule above. An anchor ahead of the world clock is corrupt state: #28's own
`GrowthProjection.AdvanceDayForPlayer` fails loud on the resulting negative `ageDays` (its M2(a) guard),
but only once a day step actually reaches that player — this rule is the boundary that refuses the
pairing BEFORE a day step can. `ProgressionSaveCodec`'s own value gates (#28 §3.5) cannot enforce this
half at all: the codec has no world clock to bound the anchor's upper end against, only the format's own
`uint.MaxValue` ceiling, which rules out anchors that cannot correspond to ANY reachable world day, not
anchors ahead of THIS particular clock. `PlayerCareerStates.RequireBirthWorldDayWithinClock` is the
shared owner, called from the SAME two boundaries as the cursor rule above — `SeasonLoop`'s per-player
composition walk and `SeasonSaveManager`'s block-level walk (Save AND Load) — alongside the cursor check
in both, so the two rules cannot drift from each other by one boundary gaining a call the other lacks.

**The THIRD cross-blob rule: no block family may be silently emptied over a populated destination
(ERR-030-036, the #44 C1/C2 adversarial review's H1).** The two rules above govern *coherence between*
blobs. This one governs the *destination*, and it is stated here because — like them — it can only be
enforced by the layer that holds the whole file: `SeasonSaveManager.Save` **MUST refuse to overwrite a
populated block with one the writing composition cannot account for**, per block family, reading the
destination back before it writes. Five guards implement it today —
`RequireDestinationCarriesNoRoster` (#28's store, ERR-028-008), `RequireDestinationCarriesNoCareer`
(the #29/#41/#30 career triple), `RequireDestinationCarriesNoDiscipline` (#44's tally,
ERR-030-036), `RequireDestinationCarriesNoFinances` (#40's per-club entries, ERR-030-049), and
`RequireDestinationCarriesNoTransfers` (#31's managed-club state, ERR-030-054). All five
pass an unreadable, foreign or older-frame destination through unchanged: an
empty block *creating* a file, or overwriting an already-empty one, is the honest composition and stays
legal.

**What "cannot account for" means — and why it is NOT simply "is empty" (ERR-030-038).** The rule's
trigger is a *predicate on the writing composition*, and emptiness is only a sound proxy for it in
families **with no legitimate empty state**. That is true of the first two: #28's block IS the roster
(KD-4), and a career roster never legitimately empties, so a zero-club store is proof the store was
dropped; the same holds for the #29/#41/#30 triple, whose clubs come and go only with the roster.
**#44 is the counter-example, and the generalisation to it was wrong.** FR-DC-017 makes the empty
tally the **canonical clean state**: an entry reaching `(Yellows = 0, BanMatchesRemaining = 0)` MUST be
dropped immediately — mid-season, the moment a ban is served out with no residual yellows, and again
for every yellows-only row at the boundary sweep — precisely so that an all-zero entry and an absent
entry are never both encodable. An empty `DISC` block is therefore the ordinary output of a correctly
wired season, and keying the refusal on it made a correctly wired, correctly *resumed* career unable to
overwrite its own file the first time its last suspension was served, and unable to do so until fresh
cards accrued (the destination keeps the old rows forever). The predicate that actually distinguishes
the loss is **whether a #44 subsystem is wired behind the save at all** — a fact that exists at the
call site (`SeasonLoop.Discipline` is null or it is not) and is destroyed by the `?? new
DisciplineState()` the save root applies. It MUST therefore be **passed to the write, not re-derived
from the block**. A family whose state has a legitimate empty case MUST key its guard this way; only a
family with no legitimate empty case may key on emptiness.

**#40 sits on the #28 side of that line, and the reason is worth stating precisely (ERR-030-049).**
FR-FN-025 makes a club's `ClubFinances` entry permanent from the moment `ClubFinances.CreateInitial`
creates it: clubs do not churn as players do, and no season boundary removes an entry. So although a
finance-less save is legal — indeed it is the *only* thing a save can carry until #40 T2 wires the
bootstrap — a destination that once carried entries can never legitimately present as carrying none.
That is exactly what the emptiness key requires, and it is why `RequireDestinationCarriesNoFinances`
takes no companion wiring flag. The distinction the two keys turn on is not "can this save be empty"
(every family's can) but "can this **destination** have emptied legitimately"; #44's can, #28's and
#40's cannot.

**#31 keys on wiring, and needs no companion flag to do it (ERR-030-054).** #31's state HAS a legitimate
drained case — every contract expired at the boundary or sold — so emptiness would be the ERR-030-038
mistake. But the block encodes wiring directly: a `TransfersState` cannot exist without its
`ManagedClubId`, so a wired career writes its one club record with zero contracts, and only an unwired
composition writes zero club records. The write entry point's required `transfersOrNull` parameter
carries the fact (null = unwired; never defaulted by any overload, per ERR-030-039), the block preserves
it, and `RequireDestinationCarriesNoTransfers` refuses a zero-club write over a destination carrying a
club record.

**And it MUST be passed by every write entry point — no entry point may answer for its caller
(ERR-030-039).** v1.4's rule above was satisfied at one of `SeasonSaveManager`'s two write entry points
and re-derived from nothing at all at the other: the wiring flag landed on an *internal* overload while
the public long form forwarded a hardcoded "wired", on the reasoning that a caller handing over a
`DisciplineState` drives the subsystem by construction. That reasoning excludes only `null`. The empty
value each of these parameters documents as its own "this season tracks none" spelling — `new
DisciplineState()`, `Array.Empty<…>()`, an empty store — is exactly what an unwired caller passes, so a
form that assumes wiring from non-nullness assumes it from the very value that denies it, and over a
populated destination that is the loss with the guard bypassed. A wiring predicate carried on a
signature is only as strong as the *weakest* signature that reaches the write: an overload that supplies
it on the caller's behalf does not simplify the contract, it deletes it. The rule is therefore
structural — **the fact is a required, never-defaulted parameter of every public write entry point**, on
the same terms and for the same reason as the block parameters that reject `null`.

**Why it is a separate rule rather than a clause of the two above, and why each family needs its own
guard.** Every block family is optional-but-not-absent — it has an empty case, never a missing one — so
"this save carries none" and "this save dropped what the file had" are byte-identical at the frame, and
only the destination *plus the writing composition* distinguishes them (the destination alone is enough
only where an empty block is itself impossible in a correct save — see ERR-030-038 above). The failure
is therefore always silent: every other block survives intact around the hole, the frame version is
unchanged, and `Load` succeeds. It is also *per
family*, not one shared predicate, because the families share no key: #28's store is club-keyed, the
career triple is `(ClubId, PlayerId)`-keyed, and **#44's tally is `(PlayerId, CompetitionId)`-keyed with
no club dimension at all** — which is exactly how a resumed career with a populated store and populated
career blocks passed the first two guards while deleting every ban and every yellow it held. #44's case
is also the least recoverable of the three: FR-DC-014 retains no card ledgers, only the running
`(Yellows, BanMatchesRemaining)` tally, so a forgiven suspension cannot be re-derived from anything else
in the file — where #28's roster loss at least leaves the bootstrap. **A block family added to the frame
after this rule MUST bring its own guard**; inheriting a sibling's predicate is what made ERR-030-036 the
third recurrence of ERR-028-008's shape.

**Competition registry at T1 (ERR-030-060).** The long-form writer requires a non-null
`CompetitionSet` and the loop writer forwards the loop's registry. Both can encode only the one
canonical v1 league binding. That invariant is the T1 exception to a separate destination guard.
The first phase that writes variable competition state MUST add the competition overwrite guard
and cross-blob club-coherence check in the same change.

The `SeasonLoop` composition boundary carries the other half: **every persisted block family must be
expressible on the resume path as soon as its frame can contain populated state**, or the correct resume
cannot be written and the guard above becomes the only thing standing between a resumed career and the
loss. `SeasonLoop.Restore`'s parameter list is that surface (`careerOrNull`, `careerSquadsOrNull`,
`progressionOrNull`, `disciplineOrNull`, `financesOrNull`, `transfersOrNull`, and the required
`competitions` argument from `SeasonSaveContents.Competitions` at #43 T1 (ERR-030-060)). Whether the runtime producer is wired is
irrelevant: a populated block can arrive from `Load`, and a subsequent `Save(SeasonLoop, ...)` MUST
preserve it. `ERR-030-050` expressly supersedes `ERR-030-049`'s producer-wired narrowing without rewriting
that historical row. #40 T1b therefore owns the finance carrier and resume seam; T2 owns only production
and mutation (`CreateInitial` and the step-(b′) `SettleFinances` call).

**Transfers coherence (ERR-030-054, narrowed by ERR-030-055).** A non-null #31 state MUST belong to
`SeasonState.ManagedClubId`, and every contract MUST name a player the managed club's roster carries.
One owner (`SeasonTransfersCoherence`) enforces it at three sites, with a roster authority that differs by
site: at loop composition against the loop's **resolved roster provider** (the `SeasonLoop` constructor's
or `Restore`'s provider), and at `Save` and `Load` against the **file's own `PROG` projection** only —
and only when the file carries one (a careerless save has no roster in the file, so roster membership
cannot be checked there). The **managed-club rule is unconditional** at all three sites. The three sites
therefore agree on the managed-club rule always, and on roster membership only when the provider and the
`PROG` projection describe the same roster; this paragraph does not promise that what composition admits
`Save` accepts, or the reverse, for a loop composed over a roster provider that is not its progression
store. The roster rule is the only thing that can refuse an orphan contract: `TransfersState` and the
transfers codec check no player membership (ERR-031-005), and the codec's own contract-count cap is
`CLUB_SQUAD_SIZE` on both encode and decode (`TransfersState.InsertContract`).

**Current-season finance coherence (ERR-030-050).** Before T2, an empty finance set is legal. Once the set
is non-empty, its `ClubId`s MUST equal `SeasonState.ClubIds` exactly: no missing season club, no foreign
club, and no duplicate (the finance codec's canonical uniqueness gate still applies). The shared rule is
enforced on Save, Load, and `SeasonLoop` composition. It is keyed to the **current `SeasonState` club
universe**, not an old destination's ClubIds, because Save As may target no existing file—or a file from a
different season—while the blocks being composed must still describe one coherent current season.
`RequireDestinationCarriesNoFinances` remains a separate N→0 protection: it prevents an empty writing
composition from overwriting a populated destination, but it is not the predicate for partial or wrong
non-empty state.

**`SaveOriginStamp` (ERR-030-019, at #50's approval)** sits in the **frame**, immediately after the
version and **before any length-prefixed blob**. The placement is load-bearing rather than aesthetic:
#50's classifier reads version fields **without parsing any sub-blob**, and a stamp inside the season
block would force it to parse into one in order to classify — defeating the property that makes
classification both cheap and safe. `WorldGenerationVersion` is the migration input; `BuildId` is
**diagnostic only** and MUST NOT be a migration input, since migrating off a build number would make two
builds sharing a format falsely incompatible. **This carries a `SEASON_SAVE_FORMAT_VERSION` bump at
#50's T1.** That rollout is planned to reject pre-stamp saves. The current codec reads the v8 and v9
layouts described in Appendix B.

**The authored-database sub-blob (ERR-030-017, at #47's approval)** is written **only when
`hasAuthoredDb`**. A generated game writes **no block at all — not an empty one**, which is what keeps a
generated save byte-identical to pre-#47 rather than merely similar. The flag and the block's presence
MUST agree in both directions, and a mismatch fails loud: a generated save carrying a stale authored
block would load the wrong rosters as silently as an authored save missing its block would regenerate
them. The frame does not parse the block (FR-ED-011); `AUTHORED_DB_SAVE_FORMAT_VERSION` is #47's.

**Both additions are conditional or fixed-width, and neither touches the world, season or match blobs.**

## Appendix C — Worked 4-club round-robin schedule

`clubIds = [10, 11, 12, 13]`, identity permutation, circle method (M = 4, index 0 pinned):

| Round | Fixture 1 | Fixture 2 |
|---|---|---|
| 0 | 10 v 13 | 11 v 12 |
| 1 | 12 v 10 | 11 v 13 |
| 2 | 10 v 11 | 12 v 13 |
| 3 | 13 v 10 | 12 v 11 |
| 4 | 10 v 12 | 13 v 11 |
| 5 | 11 v 10 | 13 v 12 |

> **Corrected at #30 T0 (ERR-030-010).** Rounds 1 and 4 previously read `10 v 12 / 13 v 11` and
> `12 v 10 / 11 v 13` — the venues were inverted because this table (and the identical §3.7 one) was
> hand-derived without applying §3.1's round-parity venue rule. The **pairings were always right**;
> only the home/away side of the odd first-leg round (and its second-leg mirror) changed, so the set
> of 12 ordered pairs below is unchanged. Measured at the Stage-2 target size of 20 clubs, the
> unparried form gives the pinned club **all 19** first-leg fixtures at home; with parity every club
> lands in 8–10 of an ideal 9–10.

- 12 fixtures = `N·(N−1) = 4·3` (FR-SN-002).
- Every ordered pair appears once: `{10v13, 10v12, 10v11, 13v10, 12v10, 11v10, 11v12, 13v11, 12v13,
  12v11, 11v13, 13v12}` — all 12 ordered pairs of distinct clubs.
- Each club appears exactly once per round (FR-SN-003): round 0 = {10,13,11,12}, etc.
- Rounds 0–2 are the first leg, 3–5 the second leg with venues reversed (round offset `M−1 = 3`).

## Appendix D — Table tie-break worked example

Two clubs tied through the first three keys:

| Club | P | W | D | L | GF | GA | GD | Pts |
|---|---|---|---|---|---|---|---|---|
| 10 | 3 | 2 | 0 | 1 | 5 | 3 | +2 | 6 |
| 11 | 3 | 2 | 0 | 1 | 5 | 3 | +2 | 6 |

Points equal (6=6) → GD equal (+2=+2) → GF equal (5=5) → **ClubId ascending**: 10 orders above 11.
The final key is `ClubId`, and clubIds are unique (F2 keeps each club to one row), so the comparator
is a **total order** — no two rows ever compare equal (FR-SN-007).

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-22 | — | Initial appendices: constant catalogue, season-state byte layout, worked 4-club schedule, tie-break worked example. |
| 0.2 | 2026-07-22 | — | Section-file PASS-1: whole-round resolution (KD-9 / FR-SN-012/013a/013b / §3.4 / ManagedClubId), API-name corrections (`RunTick`→`MatchEnded`, `ResolveByClubId`), `uint` world-day, KD-collision + label reconciliation. See section-9 §9.3. |
| 0.3 | 2026-07-25 | — | **ERR-030-010** (found at #30 T0 implementation): Appendix C rounds 1 and 4 venue-corrected — the table was hand-derived without §3.1's round-parity venue rule. Pairings unchanged, so the 12-ordered-pair completeness bullet is unaffected; justification (20-club venue distribution) recorded inline. |
| 0.4 | 2026-07-27 | — | **ERR-030-019** (#50) + **ERR-030-017** (#47), landed atomically with the ten-spec approval wave. Appendix B's outer-frame description gains the `SaveOriginStamp` (`WorldGenerationVersion` + `BuildId`) immediately after the version field and **before any length-prefixed blob** — the placement is load-bearing, since #50's classifier must read the generation version without parsing a sub-blob, and `BuildId` is recorded as **diagnostic only** so it can never become a migration input; and the **conditional** authored-database sub-blob, written only when `hasAuthoredDb`, with the flag/blob agreement required in both directions and failing loud. The world, season and match blobs are byte-untouched by both. |
| 0.5 | 2026-08-07 | — | **Balance pass D2 (ERR-041-010(b))**: Appendix B's frame gains the mandatory #29 training / #41 medical blocks (v2→3 — a T1 change this appendix had missed) and the #30 appearance block (v3→4): the per-player fielded-XI record supplying FR-MD-010's `MatchLoad`, #30-owned because neither sibling block may describe the other's domain. All three mandatory (career state has an empty case, never an absent one), typed at the Encode seam, magic-led per ERR-029-005/ERR-041-009. |
| 0.6 | 2026-08-08 | — | **ERR-030-028** (balance-pass AR pass 5, M1): new **B.1** — the appearance sub-blob's byte layout pinned field by field (magic → version → clubCount → {clubId, playerCount} → {playerId, recentBits, bitsAsOfWorldDay}), the four MUSTs its siblings carry, and the deliberate no-`[GT]`-gating-on-decode decision. The layout had shipped into every v4 save while specified in no spec — F3 makes the first written layout the format permanently, the exact ERR-029-004 reasoning, missed on the very next block. |
| 0.7 | 2026-08-08 | — | **Balance-pass AR pass 11 (M2)**: the cursor-vs-clock paragraph stated in FULL — the prior single sentence covered the appearance anchor's ahead direction at the save root only, while the enforced rule spans three cursor kinds, two directions and three boundaries (§2.3's new F8; one shared predicate set). |
| 0.8 | 2026-08-08 | — | **Balance-pass AR pass 13 (M4)**: Appendix A still said `SEASON_SAVE_FORMAT_VERSION = 2` — the identical wrong value pass 5 M6 fixed in the manifest, left in the OWNING catalogue, contradicting Appendix B in the same file — and carried no rows for `APPEARANCE_SAVE_MAGIC` / `APPEARANCE_SAVE_FORMAT_VERSION` / `APPEARANCE_BITMASK_MAX_WINDOW_DAYS`, the last load-bearing (the `AppearanceWindow` runtime guard reads it; #41's lock hard-codes its value) and in NO spec anywhere — ERR-030-028's class on a constant, one appendix over from where that ERR landed. |
| 0.9 | 2026-08-08 | — | **ERR-030-030** (found at #28 T2a implementation): Appendix A's `SEASON_SAVE_FORMAT_VERSION` row 4 → 5 for the mandatory #28 `PROG` sub-blob. Appendix B's outer-frame nesting string gains `[len u32]progression` between `appearance` and the optional `match`; "three mandatory career sub-blobs" → four; new paragraph explaining the #28 block carries the ROSTER itself (KD-4) rather than an overlay, so from v5 a career's rosters come from the save file, not from re-running the bootstrap on the world seed — retiring roadmap A3's from-seed-alone reopening property. Byte layout not duplicated here; see #28 §3.5. |
| 1.0 | 2026-08-09 | — | **ERR-028-014** (found at #28 implementation, August 8–9, 2026): Appendix B.1's cross-blob cursor-vs-clock paragraph still said "all three persisted per-player cursors" and "the sentinel ... is exempt in every case" — both false the day #28's progression cursor became the fourth (ERR-028-007) and #28's own sentinel exemption was retired as the defect it was. Corrected to name all four cursor kinds, state #28's worse-case lag consequence (`AdvanceDay` replays a gap rather than banking one day), and carry the full reason #28 alone has no sentinel exemption: #29/#41's fresh state carries no clock-anchored quantity (so "never advanced" is coherent at any clock), while #28's fresh state derives age from `BirthWorldDay` (so it is not) — `SeedFrom` anchors the cursor at the seed day and `FromBlocks` refuses a carried sentinel accordingly. Landed in the same pass as `section-2.md`'s F8 row, the section that paragraph exists to describe. |
| 1.1 | 2026-08-11 | — | **ERR-028-019 back-prop** (docs close-out for #28's AR passes 5-8, four production landings — `39c385a`, `cf5abf0`, `8556ddd`, `b798ce2` — with no `docs/specs/` edit at all): Appendix B.1 gains a new paragraph for `PlayerCareerStates.RequireBirthWorldDayWithinClock` (AR pass 6 M2(b)), the anchor-vs-clock rule §2.3's new F10 states — a DIFFERENT invariant from the cursor-vs-clock paragraph immediately above (an ANCHOR, checked ahead-only, never for lag, since an anchor arbitrarily in the past is ordinary for #28), sharing its two-boundary (`SeasonLoop` composition, `SeasonSaveManager` Save/Load) one-shared-owner mechanism. This rule had NO normative text anywhere in `docs/specs/` before this pass despite being enforced in `src/season-save/` since `cf5abf0` (August 11, 2026). No code changed by this back-prop. |
| 1.2 | 2026-08-13 | — | **ERR-030-035** (#44 T1, roadmap C1): Appendix A's `SEASON_SAVE_FORMAT_VERSION` row 5 → 6 for the mandatory #44 `DISC` discipline sub-blob, plus new `DISCIPLINE_SAVE_MAGIC` / `DISCIPLINE_SAVE_FORMAT_VERSION` rows. Appendix B's outer-frame nesting string gains `[len u32]discipline` between `progression` and the optional `match`; "four mandatory career sub-blobs" → five; the frame-in-code note updated. Byte layout not duplicated here; see #44 Appendix B. |
| 1.3 | 2026-08-13 | — | **ERR-030-036 back-prop** (the #44 C1/C2 adversarial review's H1, spec + code same commit): Appendix B gains the **third cross-blob rule** — `Save` MUST refuse to overwrite a populated block family with an empty one, read back from the destination, with **one guard per family** because the families share no key (#28 club-keyed, the career triple `(ClubId, PlayerId)`-keyed, #44's tally `(PlayerId, CompetitionId)`-keyed and club-less), and a MUST that any family added to the frame hereafter brings its own guard. Recorded as a REFUSAL rule beside — not folded into — the F8 cursor and F10 anchor walks, since `DisciplineState` has neither a per-player world-day cursor nor a club dimension; that asymmetry is precisely how a resumed career with a populated store and populated career blocks passed both existing guards while deleting every ban and yellow it held, and FR-DC-014 keeps no ledgers to recompute them from. Also states the composition-boundary half the same finding exposed: every persisted family must be expressible on `SeasonLoop.Restore`'s parameter list, or the correct resume cannot be written at all — which is what #44's tally was until this fix. |
| 1.4 | 2026-08-13 | — | **ERR-030-038 back-prop** (the #44 C1/C2 adversarial review's H3, spec + code same commit — a defect IN v1.3's own fix): v1.3 stated the third cross-blob rule as "MUST refuse to overwrite a populated block with an **empty** one, per block family", and explicitly extended it to #44. The generalisation was **over-broad**: emptiness is evidence of loss only for a family with no legitimate empty state, which is true of #28's roster and the #29/#41/#30 triple and **false for #44**, where FR-DC-017 makes the empty tally the canonical clean state (a served ban with no residual yellows is dropped mid-season; the boundary sweep drops every yellows-only row). Keyed on emptiness, `RequireDestinationCarriesNoDiscipline` refused a **legitimate** save: a correctly wired, correctly resumed loop whose last row cleared could never overwrite its own file again, and stayed unsaveable until fresh cards accrued, with the thrown message instructing the operator to do exactly what they had already done. Appendix B.1 now states the trigger as a predicate on the **writing composition** — is this family wired behind the save at all — carried to the write rather than re-derived from the block, since the `?? new DisciplineState()` at the save root destroys the distinction; and records that only a family with no legitimate empty case may key on emptiness. No frame, layout or version change. |
| 1.5 | 2026-08-13 | — | **ERR-030-039 back-prop** (the #44 C1/C2 adversarial review's H4, spec + code same commit — a defect in the reach of v1.4's own fix): B.1 v1.4 required the wiring fact to be **passed to the write, not re-derived from the block**, and `SeasonSaveManager` satisfied it at one of its two write entry points. The flag landed on an *internal* `Save` overload; the public long form forwarded `disciplineWired: true` unconditionally, on the reasoning that a caller handing over a `DisciplineState` drives #44 by construction. That excludes only `null` — and `new DisciplineState()` is precisely what an unwired caller passes, since the `discipline` parameter's own documentation sanctions it as the way to say "no cards recorded yet". So the guard was live on the internal form and bypassed on the one every external caller reaches, and two identical public saves (the second with a fresh tally) took a populated destination from one row to zero with no refusal — demonstrated by execution against the built assemblies. B.1 now states the rule structurally: the wiring fact MUST be a **required, never-defaulted parameter of every public write entry point**, on the same terms as the block parameters that reject `null`, because a wiring predicate is only as strong as the weakest signature that reaches the write and an overload supplying it on the caller's behalf deletes the contract rather than simplifying it. Code: the forwarding overload is deleted and `disciplineWired` promoted onto the public long form (`SeasonSaveManager.cs` v1.25); no frame, layout or version change. |
| 1.6 | 2026-09-10 | — | **ERR-030-049** (#40 T1b): Appendix A's `SEASON_SAVE_FORMAT_VERSION` row 6 → 7 for the mandatory #40 `FNCE` finance sub-blob, plus new `FINANCE_SAVE_MAGIC` / `FINANCE_SAVE_FORMAT_VERSION` rows (both owned by `ClubFinancesConstants`). Appendix B's outer-frame nesting string gains `[len u32]finance` between `discipline` and the optional `match`; "five mandatory career sub-blobs" → six; the frame-in-code note updated. Byte layout not duplicated here; see #40 §4.4. B.1's third cross-blob rule gains #40 as its **fourth** family (`RequireDestinationCarriesNoFinances`) and records why it keys on **emptiness** rather than on a wiring flag: FR-FN-025 makes a club's entry permanent once `CreateInitial` creates it, so unlike #44 a #40 destination cannot have emptied legitimately — the key turns on what the DESTINATION can do, not on whether this save's set may be empty (every family's may). Also narrows v1.3's `SeasonLoop.Restore` expressibility MUST to the phase that wires a family's **producer**: a frame-only landing with no producer has no resume to get wrong, so #40 T1b is complete without a `financesOrNull` and T2 owes it alongside `CreateInitial` and the step-(b′) `SettleFinances` call. |
| 1.7 | 2026-09-10 | — | **ERR-030-050 review correction.** Restores Appendix B.1's original, unconditional persisted-family rule: every family must be expressible on `SeasonLoop.Restore` once its frame can be populated; `financesOrNull` is T1b, not T2. Adds the current-season finance coherence invariant (empty legal pre-T2; non-empty ClubIds exactly equal `SeasonState.ClubIds` on Save/Load/composition), explains why destination ClubIds are the wrong key for Save As, and preserves the N→0 destination guard as a separate protection. `ERR-030-049` remains historical and is expressly superseded only on its producer-wired narrowing. |
| 1.8 | 2026-10-18 | — | **ERR-030-054** (#31 T1): Appendix A's `SEASON_SAVE_FORMAT_VERSION` row 7 → 8 for the mandatory #31 `XFER` transfers sub-blob, plus new `TRANSFERS_SAVE_MAGIC` / `TRANSFERS_SAVE_FORMAT_VERSION` rows; Appendix B's frame gains the block between finance and the optional match block ("six mandatory career sub-blobs" → seven); B.1's third cross-blob rule gains the fifth guard, keyed on the block's club count (a wiring fact); new transfers-coherence rule (one owner, three boundaries); `SeasonLoop.Restore` gains `transfersOrNull`. No migration (D-10 / #50). |
| 1.9 | 2026-10-20 | — | **ERR-030-055** (wording correction, spec + test same pass): B.1's transfers-coherence paragraph ended "so none of the three can write or admit what another refuses" — false: composition checks roster membership against the loop's resolved roster provider, `Save`/`Load` against the file's `PROG` projection only (none for a careerless save), so a state composed over a provider that is not the progression store can be admitted at one site and refused at another. Narrowed to what the code guarantees: managed-club rule always, roster membership against the `PROG` projection when the file carries one and against the composition's provider at composition. Orphan-contract negatives added at `Load` and at composition (`SeasonSaveTransfersTests`). |
| 1.10 | 2026-10-20 | — | **ERR-030-058** (AR round 3, wording correction, spec-text only — the code was already right): the third cross-blob rule's "Four guards implement it today" corrected to "Five"; the sentence lists `RequireDestinationCarriesNoRoster`, `…NoCareer`, `…NoDiscipline`, `…NoFinances` and `…NoTransfers` (five `private static` methods in `SeasonSaveManager.cs`). The header `**Version:**` line, stale at 1.8 since the v1.9 row, is brought to 1.10. |
| 1.11 | 2026-11-20 | — | #44 T3 adds the quick-sim card discriminators and probability defaults. |
| 1.12 | 2026-12-22 | — | Record the v9 competition frame and v8 read compatibility. |
| 1.13 | 2026-12-22 | — | Record the #43 T1 bump in the version catalogue and distinguish current v8 read support from the planned #50 cutoff. |
| 1.14 | 2026-12-22 | — | Record the competition constants, required save and restore seam, and the T1 guard exemption (ERR-030-060). |
| 1.15 | 2026-12-23 | — | **ERR-030-061**: `ResultExpectationGap` and `ResultExpectationHomeAdvantage` added to Appendix A, due with #33 T2. |
| 1.16 | 2026-12-24 | — | The morale-feed back-prop is renumbered to **ERR-030-061**, because PR #600 already used its first id. No other change. |
| 1.17 | 2026-12-30 | — | **ERR-030-062**: `SEASON_STATE_FORMAT_VERSION` 1 → 2; Appendix B row 7 gains the home and away goals. |
| 1.18 | 2026-12-31 | — | **ERR-030-063**: `SEASON_STATE_FORMAT_VERSION` 2 → 3, `PAST_SEASON_LIMIT`, and Appendix B rows 12 and 13. |
#endregion
