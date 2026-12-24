# Competition Structure #43 — Appendices

**Created:** July 24, 2026
**Last Updated:** December 24, 2026 (v0.8 — Require agreement on a shared only match and state exactly when changed points values are refused (ERR-043-005).)
**Last Updated (prior):** December 24, 2026 (v0.7 — Pin round-robin record coherence (ERR-043-005), the seed domain (ERR-043-004) and the per-layout version value (ERR-043-006).)
**Last Updated (prior):** December 23, 2026 (v0.6 — Pin the standalone COMP v2 round-robin layout and the live v1 boundary.)
**Last Updated (prior):** December 22, 2026 (v0.5 — Define the T2 fixture and standings payload ownership (ERR-043-002).)
**Last Updated (prior):** December 22, 2026 (v0.4 — Record the COMP format-identifier back-propagation (ERR-043-003).)
**Last Updated (prior):** December 22, 2026 (v0.3 — Pin the COMP block written by T1.)
**Last Updated (prior):** July 24, 2026 (v0.2 — cross-set AR pass 3; prior v0.1 initial)
**Version:** 0.8
**Status:** APPROVED

---

## Appendix A — Constant catalogue

| Constant | Tag | Value | Notes |
|---|---|---|---|
| `COMPETITION_SAVE_MAGIC` | `[FIXED]` | `0x504D4F43` | Little-endian identifier `COMP`, checked before the version. |
| `COMPETITION_SAVE_FORMAT_VERSION` | `[FIXED]` | 1 | singleton COMP layout (KD-6). |
| `COMPETITION_DIVISION_SAVE_FORMAT_VERSION` | `[FIXED]` | 2 | standalone COMP layout with one additional division. |
| `COMPETITION_INSTANCE_SEED_DOMAIN` | `[FIXED]` | `0x434F4D5053454544` | ASCII `COMPSEED`; separates instance seeds from other keys derived from the world seed (§3.1). |
| `LEAGUE_COMPETITION_ID` | `[FIXED]` | 0 | instance 0 — the #30 league binding (FR-CP-004). |
| `PROMOTION_COUNT` / `RELEGATION_COUNT` | `[GT]` | 3 / 3 (illustrative) | the season-boundary swap sizes; MUST be equal (a squad-size-preserving swap, §3.4); balance-pass-pinned. |
| `CP_ROUND_RADIX` | `[FIXED]` | 32 | fixed ordinal radix above any bracket's round count (§3.2); never derived from a live count (append-parity). |
| `CP_SLOT_RADIX` | `[FIXED]` | 256 | fixed ordinal radix above any round's slot count (128-entrant brackets covered). |
| `CP_PURPOSE_RADIX` | `[FIXED]` | 16 | fixed ordinal radix for `CompetitionDrawPurpose` (APPEND-only; `Pairing = 0`, `GroupAssign = 1`, `ShootoutTiebreak = 2` — FR-CP-026). |
| `CUP_ROUND_SPACING_DAYS` | `[GT]` | illustrative | *(deep)* the merged-view slotting spacing (§3.5); balance-pass-pinned. |
| `CLUB_SQUAD_SIZE` / club-id universe | `[CROSS]` | #27 | entrant identity (stable `ClubId`s). |
| `_RESERVED_0x2C_` / `SubsystemOrdinals.Competition = 94` | `[CROSS]` | #16 | created by ERR-043-001; RESERVED at approval (draw-free minimal); promotes at the deep first draw. |

**Tag note:** the `[GT]` magnitudes are illustrative pending a balance pass — the reviewed contract
is the shapes (equal-count swap, fixed radices, congestion-free slotting), not the numbers (the
#21 G2 precedent). The radices are `[FIXED]` because key-parity is a load-bearing contract.

## Appendix B — Competition sub-blob layout (KD-6)

Composed into #30's `SeasonSaveCodec` frame as an opaque, independently version-gated block (the
sibling posture; every length-prefixed read `Require`-bounded against `total − offset`):

| Field | Type | Notes |
|---|---|---|
| magic | u32 | `COMPETITION_SAVE_MAGIC`; checked before the version (F3) |
| version | u32 | `COMPETITION_SAVE_FORMAT_VERSION` (1) for the league binding alone, `COMPETITION_DIVISION_SAVE_FORMAT_VERSION` (2) with an additional division; checked before the payload (F3) |
| instanceCount | u32 | Exactly 1 for v1 and 2 for v2. |
| per instance: CompetitionId | i32 | **strictly ascending** (F4); 0 = the league binding |
| per instance: Format | u8 | ordinal-stable |
| per instance: entrantCount + EntrantClubIds | u32 + i32×n | **strictly ascending `ClubId`** (F4); 0 entrants for instance 0 (lives in #30) |
| v2 additional division: fixtureCount + fixture records | u32 + records | #30 scheduler order. Record fields are round index, home and away club ids (i32 each) and played (u8, 0 or 1). The enclosing instance supplies the fixture's competition id. |
| v2 additional division: standingsCount + standings records | u32 + records | Strictly ascending `ClubId`. Each row is nine i32 values in §2.2 order. |
| future Knockout instance: roundCount; per round: entrants (drawn order) + winners | u32 + i32×… | the F4 coherence gates run at decode (winner ∈ pairing; halving) |
| future ordered division chain: divisionCount + per-division CompetitionId | u32 + i32×n | v2 has exactly two divisions and the instance ids already identify their order. |
| (trailing-byte guard) | — | `if (o != len) throw` (F3) |

**No `RngCursor`/`actionOrdinal` field** (FR-CP-014 — keyed draws). Deep extensions (two-legged
ties, seeding pots) **append** behind the version gate; the layout above is never reordered.
Instance 0 carries no fixture or standings records. The league lives in #30's blob. COMP v2
writes instance 0 first, then the positive id and RoundRobin format of the additional division,
its entrant ids, fixtures and standings. The standalone codec validates the two lists against
the entrant ids and checks played counts against the fixtures. Live career files continue to
use COMP v1 while the season loop supports only instance 0 (ERR-043-002, ERR-030-060).

**Round-robin record coherence (F4, ERR-043-005).** The decoder refuses an additional division unless:

- **Leg order.** The fixture list has two equal halves. Fixture `i` of the second half is fixture `i`
  of the first with home and away exchanged and the round index raised by the rounds per leg. This is
  the #30 §3.1 scheduler's output order, so a change to that order needs a new COMP version.
- **Goal totals.** In every row, goals for ≥ won and goals against ≥ lost. With no losses, goal
  difference ≥ won. With no wins, goal difference ≤ −lost. All values are non-negative counts except
  goal difference. **Worked example:** one win with goals 0–1 fails, since 0 < 1. One win and one
  loss with goals 1–3 passes (1–0 and 0–3).
- **Only matches.** When a completed fixture is the only match either club has played, their rows
  must describe the same score: one club's wins and goals for equal the other's losses and goals
  against. **Worked example:** clubs 5 and 9 have met once and played nobody else. If both rows show
  a 1–0 win, the division is refused.

These checks cannot prove a longer season came from real scores, because scores are not saved.
Points are not checked here. Their values are configurable and owned by #30, so the season composition
root compares them with #30's rule before it updates or ranks a division. It refuses to continue when
the active values would give any club a different total for the results already played. Other changes
are accepted. **Worked example:** after one decisive match under 3/1/0, changing the win value to 2 is
refused, while changing the draw value to 2 is accepted because nobody has drawn yet.

## Appendix C — Worked examples

**C.1 Keyed draw (§3.2).** Cup `competitionId = 5`, season 0, round 0, canonical entrants
`[3, 7, 12, 20]`: draws (mod 4, 3, 2) of `2, 0, 1` produce `[12, 7, 20, 3]` ⇒ pairings
**12 v 7, 20 v 3**. Stable across call orders, days, saves; shuffled input canonicalizes to the
same result; competition 6 drawing the same day is keyed under its own `entityId` and cannot
perturb this sequence.

**C.2 Promotion/relegation (§3.4).** Two 12-club divisions, counts = 3: div-1 finishers 10/11/12
(clubs 8, 2, 19) swap membership with div-2 finishers 1/2/3 (clubs 30, 27, 41). Step (c) then
regenerates both divisions' fixtures from the **post-swap** club sets (FR-CP-017). Every club
keeps its `ClubId`; squads, finances, and knowledge overlays are untouched (FR-CP-016). Same
standings ⇒ same swap, two runs identical.

**C.3 Minimal identity.** A singleton collection: the sub-blob is `magic=COMP (ERR-043-003), version=1, instanceCount=1,
{0, RoundRobin, 0 entrants}`. The frame adds this block while the earlier payloads retain their layouts and contents (T-CP-NEU-001).

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-24 | — | Initial appendices (constant catalogue, sub-blob layout, worked draw/promotion/identity examples), promoted from design supplement v0.3. Status IN REVIEW. |
| 0.2 | 2026-07-24 | — | Cross-set AR pass 3 (M-1 follow-through): the `CP_PURPOSE_RADIX` row enumerates `ShootoutTiebreak = 2` (FR-CP-026). |
| 0.3 | 2026-12-22 | — | Pin the COMP block written by T1. |
| 0.4 | 2026-12-22 | — | Record the COMP format-identifier back-propagation (ERR-043-003). |
| 0.5 | 2026-12-22 | — | Define the T2 fixture and standings payload ownership (ERR-043-002). |
| 0.6 | 2026-12-23 | — | Pin the standalone COMP v2 round-robin layout and the live v1 boundary. |
| 0.7 | 2026-12-24 | — | Pin round-robin record coherence (ERR-043-005), the seed domain (ERR-043-004) and the per-layout version value (ERR-043-006). |
| 0.8 | 2026-12-24 | — | Require agreement on a shared only match and state exactly when changed points values are refused (ERR-043-005). |
#endregion
