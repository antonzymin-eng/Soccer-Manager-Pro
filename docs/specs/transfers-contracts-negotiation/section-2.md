# Transfers, Contracts & Negotiation #31 — Section 2: Requirements, Data Structures, Failure Modes

**Created:** July 23, 2026
**Last Updated:** December 23, 2026 (v0.15 — ERR-031-018: FR-TX-023 names the #33 change-of-club rule)
**Last Updated (prior):** November 5, 2026 (v0.14 — ERR-031-017: FR-TX-030 owner diagnosis and shared remaining-budget read.)
**Last Updated (prior):** October 21, 2026 (v0.13 — AR round 5, ERR-031-015: FR-TX-005 states the unposted counterparty as the interim option (b), not a decision; FR-TX-023 no longer says #31's contracts follow a player by id)
**Last Updated (prior):** October 20, 2026 (v0.12 — AR round 3, ERR-031-013: FR-TX-009 lists every gate in the shipped order; FR-TX-005 records the unposted counterparty)
**Last Updated (prior):** October 20, 2026 (v0.11 — ERR-031-011: FR-TX-019/028 window derivation; FR-TX-029 completes every list; F6 unknown counterparty)
**Last Updated (prior):** October 20, 2026 (v0.10 — T2: ERR-031-007/008/009/010 — SquadDepleted (FR-TX-029, F9), unknown counterparty (FR-TX-026), un-contracted sale and regen lockstep terms (FR-TX-028))
**Last Updated (prior):** October 20, 2026 (v0.9 — ERR-031-006: FR-TX-009 / F2 commit confirmation completes the ERR-031-005 back-prop)
**Last Updated (prior):** October 19, 2026 (v0.8 — ERR-031-004 / ERR-031-005: capacity-based F5; stable-id FR-TX-021..023)
**Last Updated (prior):** October 18, 2026 (v0.7 — ERR-031-003: F3 gains the leading magic gate)
**Last Updated (prior):** September 14, 2026 (v0.6 — T0 review correction: typed submission outcomes, precise valuation, symmetric need)
**Last Updated (prior):** September 14, 2026 (v0.5 — T0 football-judgment close-out; prior v0.4 AR-6, v0.3 AR-3/AR-4, v0.2 AR-1, v0.1 initial)
**Version:** 0.15
**Status:** APPROVED

---

## 2.1 Functional requirements (FR-TX-001..030)

| ID | Requirement | Level | KD |
|---|---|---|---|
| FR-TX-001 | The Stage-2 **base valuation identity** MUST be a pure deterministic integer function of #27 `PlayerAttributes` + `Age` — no RNG, no #33 read, no #28 CA read. The arithmetic MUST retain the canonical attribute mean as an exact rational (`sum / ATTRIBUTE_COUNT`) through the currency calculation rather than truncate it to an integer 1..20 bucket before applying value/age multipliers. The counterparty view then applies FR-TX-002. | MUST | KD-1 |
| FR-TX-002 | Stage 2 MUST apply an **always-on deterministic positional-scarcity multiplier** derived only from the valuing club's #27 count at the player's coarse `PlayerPosition`, measured **excluding the player under negotiation** in both directions. Below-neutral stock raises value and overstock lowers it around a `1000‰` neutral pivot. Personality (#33), CA/PA (#28), and staff effects remain deep-tier multiplicative refinements; disabling/defering those producers MUST NOT remove the Stage-2 positional-need term. | MUST | KD-1 |
| FR-TX-003 | `EvaluateOffer(in Offer, long counterpartyValuation)` MUST resolve `Accepted` / `CounterOffered` / `Rejected` deterministically at minimal with **no draw**. Exact value is the acceptance pivot; a configured symmetric per-mille band around value emits `CounterOffered`; only terms beyond that band reject. The reusable evaluator is a consuming seam and MUST fail loud on every malformed `Offer` term covered by FR-TX-026. | MUST | KD-1 |
| FR-TX-004 | #31 MUST read the club spending ceiling only via #40's `AvailableTransferBudget(in ClubFinances) → long` (read-only; returns the static `TransferBudget` field). | MUST | KD-2 |
| FR-TX-005 | #31 MUST commit an accepted deal's money only via #40's `ApplyTransaction` — at minimal a buy posts **only** `{Debit,TransferFee,fee}` and a sell posts **only** `{Credit,TransferFee,fee}` (fee-only, preserving #40 FR-FN-015). The `PlayerWage` posts (buy `{Debit,PlayerWage,inWage}` / sell `{Credit,PlayerWage,outWage}`) are **deep-tier** (behind `deepTransfersEnabled`, §7). #31 MUST NOT write `ClubFinances` fields directly. The counterparty AI club's #40 entry is NOT posted at the minimal tier: that is the recorded INTERIM behaviour (option (b), KD-2), not a decision — whether to mirror-post (option (a)) is an OPEN owner decision (§7.2, open-issues `transfer-counterparty-ledger`), and until it is made AI clubs' ledgers never see transfer cash. | MUST | KD-2 |
| FR-TX-006 | #31 MUST NOT maintain a parallel cash ledger and MUST NOT expect `TransferBudget` to decrement as `ApplyTransaction` calls accumulate (the ceiling is `SettleFinances`-only, FR-FN-003/004). | MUST | KD-2 |
| FR-TX-007 | #31 MUST own a per-club `committedSpendThisWindow` counter (a spend-against-ceiling accumulator, distinct from #40's `Balance`/`WageBillAggregate`) for the affordability gate, reset to `0` at the **season boundary** (one window at minimal ⇒ boundary = window open; a deep winter window resets it at each window open). | MUST | KD-2 |
| FR-TX-008 | When an otherwise accepted buy has `fee > AvailableTransferBudget − committedSpendThisWindow`, `SubmitBid` MUST return the ordinary no-mutation result `TransferSubmissionOutcome.InsufficientBudget`; this player-reachable condition MUST NOT be represented by an exception. Invalid negative/out-of-range finance state remains fail-loud. | MUST | KD-2/F1 |
| FR-TX-009 | Every commit gate (known counterparty club — F6; window open — F4; negotiation `Accepted`; buy affordability — F1; the releasing club still names a matchday squad — F9; destination `Squad` free slot — F5) MUST pass **before any local #31/#40 mutation**, and so MUST the two buy-side contract-set invariants (the incoming player holds no managed contract, and the managed contract set is below `CLUB_SQUAD_SIZE`; either breach means the contract set and the roster disagree and is a fail-loud throw before the roster commit — AR round 5, ERR-031-015). `Rejected`, `CounterOffered`, `InsufficientBudget`, `SquadFull`, and `SquadDepleted` (FR-TX-029 / F9) are ordinary no-mutation command outcomes. After a successful roster preview, the roster commit is contractually infallible and returns nothing (an id-preserving re-home, FR-TX-021); #31 MUST confirm via the port's `TryGetPlayer` that the player is on the destination roster before applying the staged finance copy or contract/spend mutation (the FR-TX-022 form). *(ERR-031-006, completing the ERR-031-005 back-prop: originally "MUST return the previewed id; #31 MUST verify that result" — no id is previewed or returned once ids are stable.)* | MUST | KD-2/KD-7/F2 |
| FR-TX-010 | The offer/response seam (`Offer`, `NegotiationOutcome`, `EvaluateOffer`) MUST be **counterparty-generic** (keyed on a caller-supplied valuation input) so #32/#34 reuse it without duplication. `TransferSubmissionOutcome` is the separate manager-command result and MUST NOT be used as the reusable negotiation type. | MUST | KD-3 |
| FR-TX-011 | #31 MUST NOT build a #32 or #34 interface (FR-LW-031); #31's own #34-staff-influence MUST be a deferred `×1000‰` identity routing seam. | MUST | KD-3 |
| FR-TX-012 | #31 state MUST persist as an opaque, independently version-gated `TRANSFERS_SAVE_FORMAT_VERSION` sub-blob composed into #30's `SeasonSaveCodec`; the codec MUST NOT parse it. | MUST | KD-4 |
| FR-TX-013 | #31 MUST NOT bump `WORLD_STORE_FORMAT_VERSION`; durable contracts live in the season-save sub-blob (the #40 `Balance` precedent). | MUST | KD-4 |
| FR-TX-014 | The transfers sub-blob codec MUST fail loud (F3) on a `TRANSFERS_SAVE_FORMAT_VERSION` mismatch, an out-of-bounds length prefix (overflow-safe `total − offset` bound), or trailing bytes — the `SeasonSaveCodec`/`MatchSaveCodec` posture. | MUST | KD-4/F3 |
| FR-TX-015 | Deep-tier clause/loan/wage-structure fields MUST **append** to the `Contract` record behind `deepTransfersEnabled`; the minimal wage+length schema MUST NOT be rewritten. | MUST | KD-4 |
| FR-TX-016 | The minimal tier MUST register **no** RNG stream; `_RESERVED_0x23_` / `SubsystemOrdinals.Transfers = 85` MUST remain RESERVED (not promoted). | MUST | KD-5 |
| FR-TX-017 | Any deep-tier draw MUST be a **position-independent keyed draw** on `(clubId, playerId, worldDay, purpose)` (fixed-radix action-ordinal); no free-running cursor MUST be serialized. | MUST | KD-5 |
| FR-TX-018 | The serialized transfers block MUST contain no `RngCursor`/`actionOrdinal` field at minimal (draw-free). | MUST | KD-5 |
| FR-TX-019 | The transfer window MUST be a #31-owned `TransferWindow [OpenWorldDay, CloseWorldDay]` derived deterministically from #30's `SeasonCalendar` (read-only); minimal = one summer window per season, `OpenWorldDay` = the world day #30 begins the season (the new-game day at genesis, the roll day at each boundary) and `CloseWorldDay` = that season's opening fixture day + `SUMMER_WINDOW_IN_SEASON_DAYS` − 1, inclusive (§3.5). The close MUST NOT depend on when the season boundary is rolled (ERR-031-011). #31 MUST NOT mutate the calendar. | MUST | KD-6 |
| FR-TX-020 | A transfer action outside an open window MUST fail loud (F4, `IsWindowOpen`). | MUST | KD-6/F4 |
| FR-TX-021 | A committed transfer MUST re-home the moved player to the destination club **under his unchanged `PlayerId`** via a #30-owned mid-season roster-commit entry point; #31 MUST NOT mutate #27 `Squad`/`PlayerRecord` directly, and MUST NOT derive a player's club from his id — ownership is the roster port's answer. *(ERR-031-005: originally a packed-id re-key.)* | MUST | KD-7 |
| FR-TX-022 | The #31 preflight over the #30 roster adapter MUST detect whether the destination roster holds fewer than `CLUB_SQUAD_SIZE` players. If it is full, `SubmitBid` MUST return `TransferSubmissionOutcome.SquadFull` before any local mutation. A successful preview guarantees the subsequent #30 commit lands the player on the destination roster; #31 MUST confirm that through the port before any local mutation. *(ERR-031-005: originally "a free destination `localIndex`" and a previewed new id.)* Bootstrapped squads sit below the cap (ERR-031-004), so the outcome is reachable both ways. | MUST | KD-7/F5 |
| FR-TX-023 | Because a transfer keeps the player's id (ERR-031-005), **no** PlayerId-keyed state migrates — #28's lifecycle, #44's tally and #33's morale follow the player by construction, and #31 MUST NOT migrate another system's state. **One exception, owned by #33 and applied by #30 (ERR-031-018):** on an accepted transfer #30 calls #33's `OnClubChanged`, which clears the player's morale reasons except a long injury and records that the player is settling in (#33 FR-HS-033). #31 neither performs nor sees it. #31's own `Contract` is the exception to "follows the player": #31 tracks only the MANAGED club's contracts, so a contract does not travel with a player to or from an AI club — `SubmitBid` inserts one on a buy and removes one on a sale. On a buy, `SubmitBid` inserts the new managed contract (keyed by the unchanged id) only after the roster commit is confirmed; on a sell, it removes the managed contract only after that confirmation, so a port-contract breach cannot first mutate local finance/contract state. *(The originally specified `OnPlayerRekeyed` hook is deleted: nothing is ever re-keyed.)* | MUST | KD-7 |
| FR-TX-024 | A season with **no** manager transfer action MUST advance byte-identical to pre-#31 (no autonomous transfer producer at minimal). | MUST | KD-8 |
| FR-TX-025 | A manager transfer command (`SubmitBid`) MUST be the only initiator of a minimal transfer; it MUST be window- and budget-gated (FR-TX-008/020), return `TransferSubmissionOutcome`, and expose ordinary player-reachable negotiation/budget/capacity results without exceptions. The UI MUST drive it through this command seam, never mutate #31 state directly. | MUST | KD-8 |
| FR-TX-026 | A bid on a `PlayerId` outside #27's club universe, a `CounterpartyClubId` that is not a club of the league (ERR-031-010), or a malformed `Contract`/`Offer` (negative fee/wage, non-positive length), MUST fail loud (F6) at **every consuming seam**, including the reusable `EvaluateOffer`. | MUST | F6 |
| FR-TX-027 | Round-trip save→restore MUST be field-identical for `Contract` + window cursor + `committedSpendThisWindow`, including a mid-window save (and, deep, a mid-negotiation save); a full window's activity MUST be two-run deterministic from a fixed world seed. | MUST | KD-4/KD-8 |
| FR-TX-028 | At **new-career genesis** (never on load — a load reconstructs from the sub-blob) the managed club's #27 squad MUST be seeded with one `Contract` per player (default `[GT]` terms, F6/F7-valid — §3.8) so the sell/aging flows have a populated set. Contracts MUST survive `RollToNextSeason` (durable career state); at the roll each managed contract's `LengthSeasons` MUST be decremented, and a contract that **would** reach `0` MUST be **removed** (never stored as `0` — F7), the player becoming un-contracted (deep-tier re-signing/free-agency handles the sequel; §3.7) **and remaining sellable** (ERR-031-009: an un-contracted managed player is sold like any other; any contract leaves with him). The window cursor + `committedSpendThisWindow` MUST reset at the season boundary, the new window derived per FR-TX-019 — opening on the day #30 begins the season (ERR-031-008), closing `SUMMER_WINDOW_IN_SEASON_DAYS` − 1 days after the next season's opening fixture day (ERR-031-011); a retired `PlayerId`'s contract MUST be removed, and a regen joining the managed club MUST be seeded the genesis terms (§3.8), in lockstep with #28's roster lifecycle. | MUST | KD-4/KD-7 |
| FR-TX-029 | A transfer that would leave the RELEASING club (the manager's on a sale, the AI club's on a buy) unable to name a matchday squad MUST return the ordinary no-mutation outcome `TransferSubmissionOutcome.SquadDepleted`, decided before any staging (ERR-031-007). | MUST | F9 |

**FR-TX-030 (MUST, KD-2/KD-3; ERR-031-017).** #31 owns the pure, read-only
`TransferCommands.Diagnose(in Offer, uint worldDay, TransfersState) → TransferBidIssue` preflight.
`TransferBidIssue : byte` is append-only: None=0, WindowClosed=1, ManagedCounterparty=2,
UnknownCounterparty=3, UnknownPlayer=4, WrongDirection=5, FeeNegative=6, WageNegative=7,
LengthTooShort=8. Diagnose reads only terms, state and the roster port. Its first issue follows
SubmitBid's legacy order: negative player id, negative club id, negative fee, negative wage,
length < 1, managed counterparty, unknown club, closed window, unknown player, wrong ownership/direction.
`SubmitBid` MUST call Diagnose first and preserve the existing exception type/message for every issue.
None means caller-contract-valid, not accepted: negotiation, affordability, release and capacity gates remain.
No wage upper bound is introduced; ERR-031-016 remains an open owner decision.
#31 also owns `RemainingTransferBudget(in ClubFinances, TransfersState) → long`, used by SubmitBid's
buy gate and observers: money units, #40 ceiling minus committed window spend (zero for unwired state).
For a valid ceiling 100000 and committed spend 40000 the remaining amount is 60000; the existing
0 ≤ committed ≤ ceiling invariant remains fail-loud. Neither read mutates, draws or changes persistence.

## 2.2 Data structures

```csharp
// Durable contract state (serialized, KD-4). Integer amounts; deep clauses APPEND (FR-TX-015).
public struct Contract
{
    public int  PlayerId;
    public long WagePerPeriod;
    public int  LengthSeasons;
}

// Counterparty-generic negotiation seam (KD-3).
public readonly struct Offer
{ public int PlayerId; public int CounterpartyClubId; public long Fee; public long WagePerPeriod; public int LengthSeasons; public bool IsBuy; }
public enum NegotiationOutcome : byte
{ Rejected = 0, Accepted = 1, CounterOffered = 2 }

// Manager-command result. Budget/capacity are deliberately NOT negotiation outcomes.
public enum TransferSubmissionOutcome : byte
{ Rejected = 0, Accepted = 1, CounterOffered = 2, InsufficientBudget = 3, SquadFull = 4, SquadDepleted = 5 /* ERR-031-007 */ }

public struct ClubTransferState
{ public long CommittedSpendThisWindow; public TransferWindow ActiveWindow; /* deep: in-flight negotiations */ }
public readonly struct TransferWindow
{ public uint OpenWorldDay, CloseWorldDay; }
public sealed class TransfersState { /* managed-club contracts keyed by PlayerId; ClubTransferState */ }
```

## 2.3 Failure modes

| ID | Condition | Handling |
|---|---|---|
| **F1** | An otherwise accepted buy exceeds `AvailableTransferBudget − committedSpendThisWindow` | **Normal command outcome** — return `InsufficientBudget`, no mutation. Corrupt/negative finance invariants still fail loud. |
| **F2** | A commit gate/port contract would create partial local state | **Fail loud + no prior local mutation** — validate/preflight first; confirm through the port (`TryGetPlayer`) that the roster commit landed the player on the destination roster before applying staged finances/spend/contracts *(ERR-031-006: originally "verify the roster commit matches its preview")*. |
| **F3** | Transfers sub-blob: bad `TRANSFERS_SAVE_MAGIC` (checked first, ERR-031-003) / bad `TRANSFERS_SAVE_FORMAT_VERSION` / out-of-bounds length prefix / trailing bytes | **Fail loud** — the `SeasonSaveCodec` posture; no cross-version migration at Stage 0 (KD-4), nor through PM-3 (owner decision D-10 / #50, October 18, 2026: saves are breakable). |
| **F4** | A transfer action outside an open window | **Fail loud** (FR-TX-020, `IsWindowOpen`). |
| **F5** | Destination roster full (`CLUB_SQUAD_SIZE` players) during preflight | **Normal command outcome** — return `SquadFull`, no mutation. Reachable but not universal: bootstrapped squads hold 23 (ERR-031-004), so a club starts with two places of headroom. |
| **F6** | Bid on a `PlayerId` outside #27's club universe, a `CounterpartyClubId` that is not a club of the league or is the managed club itself (ERR-031-010), or malformed `Contract`/`Offer` (negative fee/wage, `LengthSeasons ≤ 0`) | **Fail loud** — magnitude/identity validity is a caller-contract bug. |
| **F7** | `default(Contract)` (`LengthSeasons = 0`) reaching a consuming seam | **Fail loud** — `LengthSeasons = 0 ∉ (0,∞)` catches the zero-value-trap record. |
| **F8** | *(deep-tier)* `ApplyTransaction` wage reversal larger than the current aggregate | Delegated to #40's F1 (fail loud). Only reachable once deep-tier wage posting is on. |
| **F9** | The releasing club would fall below a matchday squad (ERR-031-007) | **Normal command outcome** — return `SquadDepleted`, no mutation. |

**Zero-value-trap discipline (KD-8/F7):** `Contract` has no `Create()` neutral; `default(Contract)` is invalid by
design. `Offer.IsBuy` defaults `false` (sell), but every real `Offer` is constructed by the command seam with an
explicit direction, so the default is never routed unchecked.

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-23 | — | Initial §2 (FR-TX-001..028, data structures, F1..F8). Status IN REVIEW. |
| 0.2 | 2026-07-23 | — | AR-1: `Offer` gains `CounterpartyClubId`; `Contract` drops `ExpiryWorldDay`; `TransfersState` scoped to managed club. |
| 0.3 | 2026-07-23 | — | AR-3/AR-4: minimal fee-only finance, managed↔external hook model, contract aging/seeding and related clarifications. |
| 0.4 | 2026-07-23 | — | AR-6: genesis seeding never runs on load. |
| 0.5 | 2026-09-14 | — | T0 football-judgment close-out: positional-stock multiplier, deterministic counter band, explicit no-mutation negotiation results, evaluator term validation. |
| 0.6 | 2026-09-14 | — | PR #407 review correction: retain fractional attribute-mean precision; define positional stock excluding the negotiated player; separate `TransferSubmissionOutcome` from `NegotiationOutcome`; make insufficient budget/full squad normal results; move local mutation after successful matching roster commit. |
| 0.7 | 2026-10-18 | — | ERR-031-003: F3 names the leading `TRANSFERS_SAVE_MAGIC` gate, checked before the version; D-10 recorded (no migration through PM-3). |
| 0.8 | 2026-10-19 | — | ERR-031-005: FR-TX-021 re-home under the unchanged id, club never derived from the id; FR-TX-022 capacity is a roster count with commit confirmation; FR-TX-023 nothing migrates, `OnPlayerRekeyed` deleted. ERR-031-004: F5 reachable but not universal (23-player bootstrap). |
| 0.9 | 2026-10-20 | — | ERR-031-006 (ERR-031-005 back-prop completion): FR-TX-009's commit clause no longer requires the commit to return the previewed id — the commit returns nothing and #31 confirms via `TryGetPlayer` that the player is on the destination roster before any local write; F2 recovery restated to match. |
| 0.10 | 2026-10-20 | — | #31 T2: FR-TX-026 adds an unknown `CounterpartyClubId` (ERR-031-010); new FR-TX-029 + F9 `SquadDepleted` (ERR-031-007); FR-TX-028 — an un-contracted player stays sellable (ERR-031-009), the window opens on the season-begin day (ERR-031-008), regens joining the managed club get the genesis terms; `TransferSubmissionOutcome.SquadDepleted = 5`. |
| 0.11 | 2026-10-20 | — | ERR-031-011 (AR round 2, completing the ERR-031-007/008/009 back-prop): FR-TX-019 and FR-TX-028 state the window derivation (open on the season-begin day, close = opening fixture day + `SUMMER_WINDOW_IN_SEASON_DAYS` − 1, independent of roll timing); heading counts FR-TX-001..030; FR-TX-029 moved after FR-TX-028 and F9 after F8; FR-TX-009 lists `SquadDepleted` among the ordinary no-mutation outcomes; F6 names the unknown/managed counterparty that FR-TX-026 already covered. |
| 0.12 | 2026-10-20 | — | ERR-031-013 (AR round 3): FR-TX-009's gate list omitted the F6 counterparty gate and the F9 release gate (both shipped at T2) and is now in the shipped order (`SubmitBid`: F6 counterparty → F4 window → negotiation → F1 affordability → F9 release → F5 destination); FR-TX-005 states that the counterparty AI club's #40 entry is deliberately not posted (KD-2, M16). |
| 0.13 | 2026-10-21 | — | ERR-031-015 (AR round 5, L-A/L13): FR-TX-005 said the counterparty's #40 entry is "deliberately NOT posted", reading as a decision — it is the recorded interim option (b) and the (a)-vs-(b) choice is an open owner decision (§7.2). FR-TX-023 said #31's `Contract` follows the player by construction; #31 tracks only the managed club's contracts (inserted on a buy, removed on a sale), so a contract does not travel to or from an AI club; FR-TX-009 gains the two buy-side contract-set invariants (no existing contract for the incoming player, contract set below `CLUB_SQUAD_SIZE`), refused before the roster commit. |
| 0.14 | 2026-11-05 | — | ERR-031-017: FR-TX-030 owner diagnosis and shared remaining-budget read. |
| 0.15 | 2026-12-23 | — | **ERR-031-018**: FR-TX-023 names the one exception to state following the player unchanged, #33's change-of-club rule, applied by #30 at #33 T2. |
#endregion
