# Personalities, Morale & Squad Dynamics #33 — Section 3: Algorithms

**Created:** July 23, 2026
**Last Updated:** December 24, 2026 (v0.7 — transfer drop and repeated player ids, ERR-030-061)
**Last Updated (prior):** December 23, 2026 (v0.6 — morale reasons, ERR-033-006/-007)
**Last Updated (prior):** December 23, 2026 (v0.5 — ERR-033-006 pointer)
**Last Updated (prior):** December 23, 2026 (v0.4 — T0 implementation)
**Last Updated (prior):** July 27, 2026 (v0.3 — back-prop landed atomically with the ten-spec approval wave; see the version-history row)
**Last Updated (prior):** July 23, 2026 (v0.2 — AR-1 fix pass; prior v0.1 initial)
**Version:** 0.7
**Status:** APPROVED

---

All arithmetic is **integer per-mille** (FR-HS-004). The only float in the whole spec is the single
`StrengthPermille / 1000f` conversion at the #22 route boundary (§3.4). No stochastic draw occurs at the
minimal tier (FR-HS-009).

## 3.1 The world-day step — `AdvanceHumanSystemsDay` (FR-HS-009..012)

Invoked once per player per world day at #30's pre-declared tick-order slot 3 (§4). The input is a set of
**values** #30 routes in. #33 references neither #30 nor the match engine. `strength[c]` below is the player's
stored strength for cause `c`, in signed per-mille (FR-HS-029).

```
AdvanceHumanSystemsDay(ref MoraleState m, strength[], playerId, in PersonalityProfile p,
                       in HumanSystemsDayInput input, worldDay):
    # Validate everything first (F1/F4/F8), then the F6 idempotency / gap guard
    if m.LastAdvancedWorldDay != HS_NOT_ADVANCED_SENTINEL:
        if worldDay == m.LastAdvancedWorldDay:  return          # no-op (already advanced)
        if worldDay != m.LastAdvancedWorldDay + 1:  throw       # day gap — #30 advances one day at a time (F6)

    # 1. Update the reasons.
    for each event cause c:     strength[c] := Clamp(strength[c] * FADE[c] / 1000, -CAP[c], CAP[c])
    for each standing cause c:  strength[c] := Clamp(input.StandingPermille[c],    -CAP[c], CAP[c])

    # 2. Assemble the target. Each term truncates separately.
    total  := Sum over c of ( strength[c] * Sensitivity(c, p) / 1000 )
    target := Clamp(m.EquilibriumPermille + total, 0, 1000)

    # 3. Drift morale toward the target by a bounded integer step (no float, no draw).
    m.MoralePermille := DriftPermille(m.MoralePermille, target, MORALE_DRIFT_STEP_PERMILLE)

    m.LastAdvancedWorldDay := worldDay

RecordReason(strength[], cause, deltaPermille):                 # event causes only; delta in [-1000, 1000] (F8)
    strength[cause] := Clamp(strength[cause] + deltaPermille, -CAP[cause], CAP[cause])
```

- **Integer division truncates toward zero** everywhere, for both signs.
- **A fade reaches exactly 0.** Every `FADE` is below 1000, so truncation removes at least 1‰ a day.
- **`RecordReason` never touches `MoralePermille`** (FR-HS-002) and does not read the day cursor (FR-HS-012). An
  event recorded on day *D* after that day's step fades once and then acts at day *D+1*'s step. An event recorded
  just before the step on day *D* does the same at day *D*.
- **Several deltas for one cause on one day** are added and clamped in call order. The root MUST use one fixed
  order, because a clamp makes the order observable.
- `DriftPermille(cur, tgt, step)` moves `cur` toward `tgt` by at most `step` per-mille: `cur + sign(tgt−cur)
  · min(step, |tgt−cur|)`. Deterministic, monotone, idempotent at `cur == tgt`.
- **Trait sensitivity**, in per-mille. A cause has at most one trait, and a neutral trait gives exactly `1000`.
  `k = MORALE_TRAIT_SENSITIVITY_STEP_PERMILLE`.

  | Cause | Trait | `Sensitivity` | Range at `k = 30` |
  |---|---|---|---|
  | `RecentResults` | Temperament | `1000 − k × (Temperament − TRAIT_NEUTRAL)` | 1270 (trait 1) to 700 (trait 20) |
  | `SettlingIn`, `LongInjury` | none | `1000` | — |

- The **pairwise relationship** projection (`AdvanceRelationshipDay`, the same F6 guard) drifts each
  club-scoped pair's `StrengthPermille` toward a co-appearance/result-derived target by
  `RELATIONSHIP_DRIFT_STEP_PERMILLE`, or holds at the neutral baseline when the minimal dial keeps drift off
  (FR-HS-011). T0 uses the hold policy. New edges seed neutral and the day step holds each
  committed strength while advancing the club cursor.

### 3.1.1 The first causes (FR-HS-031/-033)

**Recent results.** `RecordClubResult(playerIds, result, expectation)` calls `RecordReason` once per player with
the per-mille value below. It validates every argument and player, and refuses a repeated player, before changing any of them.

| Result | Favourite | Even | Underdog |
|---|---:|---:|---:|
| Win | +20 | +40 | +60 |
| Draw | −20 | 0 | +20 |
| Loss | −60 | −40 | −20 |

#30 owns the expectation (#30 §3.3.3) and passes only the category. **Results are compared with expectation**
because otherwise weak clubs would be unhappy all season for doing as well as expected: in 20 simulated seasons it
cut the lasting gap between strong and weak clubs from 81‰ to 26‰.

**Settling in.** `OnClubChanged(playerId)` sets every strength except `LongInjury` to 0, then records
`MORALE_SETTLING_IN_PERMILLE` (−60) under `SettlingIn`. At `FADE = 985` it reaches 0 after 60 days. New-game
squads and #28 regens do not record it.

**Long injury.** `LongInjuryStandingPermille(recoveryDaysRemaining)` returns `MORALE_LONG_INJURY_PERMILLE` (−60)
when at least `MORALE_LONG_INJURY_MIN_DAYS` (28) remain, else 0. `recoveryDaysRemaining` is `≥ 0` (F8). At #41's
current tiers (7, 21 and 60 days) only the longest qualifies.

**No playing-time cause exists** (FR-HS-032, ERR-033-007). Until a manager can choose a line-up, the selector
fields the best available eleven every match, so any penalty for not playing would hit the same players at every
club all season, with nothing the manager could do about it.

## 3.2 Clique / chemistry derivation (FR-HS-020/021)

Cliques are a **pure derived read** over the pairwise store — never persisted (KD-4):

```
DeriveCliques(clubPairwise):                 # returns groups; no state written
    # A clique is a connected component whose edges are MUTUALLY-strong pairs (matching #22's "mutual > 0.6").
    build undirected graph G on club players;
        add edge {a,b} iff pairwise(a,b).StrengthPermille > CLIQUE_THRESHOLD_PERMILLE
                        AND pairwise(b,a).StrengthPermille > CLIQUE_THRESHOLD_PERMILLE      # BOTH directions
    return connected components of G with >= 2 members
```

The **mutuality** rule (both ordered directions must exceed the threshold) matches #22's clique definition
verbatim (living-world §1 "clique at **mutual** > 0.6" / §3.1 "cliques form at mutual > 0.6") — a one-sided
strong tie (a→b = 700, b→a = 500) is **not** a clique edge on either side, so #33's derived cliques never
diverge from #22's own clique consumers (e.g. `DressingRoomSplit`). `CLIQUE_THRESHOLD_PERMILLE = 600`
corresponds **exactly** to #22's `0.6` float threshold: a pair at permille `600` is **not** a clique edge
(`600 > 600` is false; `600/1000f > 0.6f` is false), and permille `601` **is** (`601/1000f > 0.6f`) — the
cross-representation is proven, not assumed (§5, Appendix B). **Chemistry** (a squad-level scalar, e.g. mean
intra-squad `StrengthPermille`) is derived the same way and stored nowhere.

## 3.3 Morale-value read accessors (FR-HS-023..025)

`MoraleOf(in MoraleState) → int` is the read-only projection OUT (match via the #27 seam, #31/#35/#45 reads).
No accessor mutates #33 state. **There is no write path INTO #33 morale at all** — this keeps the coupling
one-directional and the determinism ordering simple.

`ReasonsOf(playerId, destination) → count` copies the player's non-zero causes in ascending `MoraleCause` order
(FR-HS-034). `Σ EffectPermille` equals the `total` that the same strengths give in §3.1.

**How #35 and #46 affect morale (ERR-033-004, amended by ERR-033-006).** Neither assigns `MoralePermille`. Each
produces a bounded delta, and the root calls `RecordReason` with **that producer's own cause**. The two causes are
allocated when #35 T2 and #46 T3 land (FR-HS-030). ERR-033-003 had the root add every producer into one anonymous
`ExternalDeltaPermille`. That hid the reason from the player, and it is retired. Its advantage stays: a new
producer adds one enum value and no field.

**ERR-033-002 (at #35's approval) — roster-lifecycle lockstep extends to routed inputs.** FR-HS-027 drops a
player's #33 entries at the season-boundary churn; a **producer-side pending delta** for a player who has
just retired or been transferred must be dropped with them. Otherwise an undelivered delta outlives its
subject and lands on whoever next holds that `PlayerId`. **The rule is what must exist, not where it is
filed** — it may equivalently be stated producer-side. For a transfer, #30 §3.3.3 makes the drop, before
`OnClubChanged`. Player ids are stable since ERR-031-005, so the delta would otherwise follow the player himself
to his new club.

## 3.4 The #22 read-surface assembly (KD-1 — the load-bearing path)

Per world day, after slot 3 has produced the committed pairwise store, the `TacticalDirector.SeasonSave` root
assembles the `HumanSystemsView` and routes it into #22:

```
BuildHumanSystemsView(clubPairwise):         # ONLY the pairwise scalar (FR-HS-015) — no baseline
    for each pair (a,b) with a live club-scoped relationship:
        emit fromPlayerId=a, toPlayerId=b, edge = pair.StrengthPermille / 1000f      # the sole float
    # (ordered pairs: a→b and b→a are distinct entries, matching #22's per-ordered-pair Trust storage)

RouteIntoLivingWorld(view, worldStore):      # owned by the SeasonSave root, NOT #30, NOT living-world
    for each (from,to,edge) in view:
        worldStore.Memory.SetPlayerEdgeMirror(from, to, edge)    # NEW #22 seam (FR-HS-018); [0,1] gated
    # #22 then runs its WorldLoop; phase-2 consumes the refreshed PlayerEdge mirror (arc reads are #22's own).
```

`SetPlayerEdgeMirror` is the **one new** `MemoryStore` method #33's T-phase adds (none sets `PlayerEdge` on a
live edge today). It sets the `PlayerEdge` field + the `PlayerEdge` `ActiveLayers` bit on the (existing or
freshly created) edge, gated finite in `[0,1]` (NaN fails closed — the `InsertEdge` posture); it does **not**
touch `Affinity`/`Trust`, episodes, pins, or arcs, so `ApplyEvent`'s refusal and `T-LW-U-035` are unaffected.
At the minimal tier the route runs with an **empty** view (KD-8) ⇒ no `SetPlayerEdgeMirror` calls ⇒ #22
byte-identical.

## 3.5 Worked example (behaviour-neutral minimal)

Club 7, world day 0 → 1. Every player: `MoraleState.Create()` (morale 500, equilibrium 500), all traits 10,
every club-scoped pairwise `StrengthPermille = 500` (neutral). After one `AdvanceHumanSystemsDay` per player
with a **neutral** committed input (no match that day): target `= 500`, `DriftPermille(500, 500, step) = 500`
— morale unchanged; every pairwise holds at 500. `DeriveCliques` returns **no** clique (no pair `> 600`).
`BuildHumanSystemsView` at the minimal empty-view setting emits nothing ⇒ #22 byte-identical (T-HS-NEU-001).
A save→restore here is field-identical (T-HS-DET-001). This is the KD-8 identity the deep tier modulates.

## 3.6 Worked example (a defeat, then a win)

A player with neutral traits, morale 500 and no reasons. His club is the favourite and loses on day 0 (−60‰).
It wins an even match on day 7 (+40‰). Each result is recorded after that day's step.

| Day | `RecentResults` after the step | Target | Morale | Recorded after the step |
|---:|---:|---:|---:|---|
| 0 | 0 | 500 | 500 | −60 → strength −60 |
| 1 | −57 | 443 | 480 | |
| 2 | −54 | 446 | 460 | |
| 3 | −51 | 449 | 449 | |
| 4 | −48 | 452 | 452 | |
| 5 | −45 | 455 | 455 | |
| 6 | −42 | 458 | 458 | |
| 7 | −39 | 461 | 461 | +40 → strength 1 |
| 8 | 0 | 500 | 481 | |
| 9 | 0 | 500 | 500 | |

At Temperament 20 (sensitivity 700) the lowest morale is 463, on day 2, instead of 449. Day 1 is 480 for both
because the 20‰ step still limits the first day.

#region VersionHistory
| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-07-23 | — | Initial §3 (`AdvanceHumanSystemsDay`, clique derivation, the #22 read-surface assembly + `SetPlayerEdgeMirror`, worked example). Status IN REVIEW. |
| 0.2 | 2026-07-23 | — | AR-1 (M): clique rule made **mutual** (both directions > 600, matching #22). |
| 0.3 | 2026-07-27 | — | **ERR-033-003 / -004 / -002**: §3.1 consumes `ExternalDeltaPermille` as an additive term (0 ⇒ unchanged, so behaviour-neutral until delivered); §3.3 states that there is **no write path into #33 morale at all** and that #46's man-management seam is the routed delta, closing the reading under which #46 would assign `MoralePermille` directly and contradict FR-HS-002; and records the roster-lifecycle drop rule for pending deltas. |
| 0.4 | 2026-12-23 | — | Records the minimal morale coefficients and the relationship hold policy used at T0. |
| 0.5 | 2026-12-23 | — | §3.1 points to ERR-033-006 (open). No normative text changed. |
| 0.6 | 2026-12-23 | — | **ERR-033-006** (owner-approved): §3.1 rewritten around remembered reasons (`RecordReason`, fade, caps, trait sensitivity); new §3.1.1 (first three causes) and §3.6 (worked example); §3.3 gives #35 and #46 their own causes and adds `ReasonsOf`. **ERR-033-007**: the benching penalty is removed. |
| 0.7 | 2026-12-24 | — | PR #601 review: §3.3 names where a transfer drops pending deltas (**ERR-030-061**); §3.1.1 refuses a repeated player. |
#endregion
