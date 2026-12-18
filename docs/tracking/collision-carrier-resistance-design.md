# Ball-carrier fall resistance (ERR-003-014) — design proposal

**Created:** December 18, 2026
**Version:** 0.1
**Status:** DRAFT. Design supplement, not an approved spec. Nothing here is implemented, measured or
authorized. Every constant is a proposal and every decision in §8 belongs to the owner.
**Purpose:** Specify the two things Collision System #3 FR-05 requires but leaves undefined: how the
collision pass learns who carries the ball, and the effective-Strength formula for that carrier.
Implementation waits for the owner's decisions and lands through `err-file-and-backprop`: spec and
code in the same commit.

**Base facts:** branch `claude/elegant-cerf-mxs0tn` at `4a3d8b7` (main `d6d5b88` plus the
grounded-carrier test). ERR-003-014 is filed on `codex/collision-spec-3-audit` (`eb39837`), which is
not merged at the time of writing; this note uses that ID and must be checked against the log when
that branch lands. Tracking entry: [`open-issues.md#collision-movement-handoff-contract`](open-issues.md#collision-movement-handoff-contract).

---

## 1. The gap

Collision #3 FR-05 (`collision-system/section-2.md`, acceptance criteria):

> Fall probability: function of impact force magnitude, agent Strength (1–20), and possession
> status (ball-carrier has reduced fall resistance — modelled as reduced effective Strength)

Production ignores possession:

- `CollisionSystem.UpdateCollisions` receives agent states, attributes, team IDs and keeper flags,
  but no possession input.
- `CollisionResponse.EvaluateFallOrStumble(int strength, …)` gets the raw attribute
  (`CollisionResponse.cs:111`, `:118`).
- `ContactForceData.VictimHasBall` is hard-coded `false` (`CollisionSystem.cs:610`). Nothing in
  `src/` reads it.

Codex's audit probe showed this: a mirrored 1,366.444 N opposing-team contact gave
P(fall) = 0.732889 with and without a carrier.

FR-05 states the requirement but gives no formula, constant, valid range, worked example or input
contract. Those are what this note proposes.

## 2. What the change does and does not do

Measured on this branch (`GroundedCarrierPossessionTests` v1.1, tackles suppressed, home and away
mirrored): a carrier knocked down by a collision **keeps** possession. The ball stays `Controlled`
and attached for the whole GROUNDED spell (122 ticks ≈ 2.0 s in the fixture).

So this change does **not** release the ball. It changes how often carriers go down. Whether that
changes possession depends on what a grounded carrier can do and suffer, which is measured in §7:

| Grounded carrier | Today | Source |
|---|---|---|
| Dribble | Blocked | Decision Tree #8 §3.1.5.1 gate (4); `OptionGenerator.cs:621` |
| Shoot | Blocked | Shot Mechanics #6 §4.3.2; `ShotExecutor.IsApprovedShotState` |
| Pass | **Allowed** | No movement-state gate in #8 or #5. Logged as [`grounded-carrier-pass`](open-issues.md#grounded-carrier-pass) |
| Be tackled | Allowed, no adjustment | `MatchEngine.TryResolveTackles` reads no carrier state |
| Move | No (GROUNDED) | Agent Movement #2 |

Out of scope, each a separate decision:

- automatic ball release on knockdown;
- a Balance term (Codex's Strength + Balance + speed proposal). Balance already drives tackle
  retention (Defensive AI #14 §3.6.5.3), so its role should be decided there first;
- the grounded-pass gap;
- populating `ContactForceData.VictimHasBall` (§6.3).

## 3. The carrier input

### 3.1 Definition

The **controlled carrier** for a collision pass is:

```
carrierId = (_ball.State == BallStateType.Controlled
             && 0 <= _possessingAgentId < SQUAD_SIZE
             && !HasGoalkeeperHandControl(_possessingAgentId))     # §8 D2
            ? _possessingAgentId
            : NO_CARRIER (-1)
```

It is evaluated by the composition root (`MatchEngine.RunResolvePhase`) **immediately before**
`_collisionSystem.UpdateCollisions`, the same capture point the collision trace already uses
(`TraceBeforeCollisions`, `CollisionBallContext.Held`).

Consequences of that capture point:

- **Included:** a carrier holding the ball after the AI phase (tackles) and the Physics phase.
- **Excluded:**
  - a designated restart taker over a placed `Stationary` ball (`CollisionBallContext.Dead`);
  - a pass in flight;
  - a loose ball;
  - an `OutOfPlay` ball.
- **Same-frame acquisition counts from the next frame.** First touch (`RunFirstTouch`) and loose-ball
  pickup (`RunLooseBallPickup`) run later in the same Resolve (`MatchEngine.cs:6167`, `:6175`). An
  agent who gains the ball there is not the carrier for that frame's collision pass. This is a
  one-frame (16.7 ms) lag and is stated, not fixed.

### 3.2 Interface

`UpdateCollisions` gains one argument, `int controlledCarrierId`, with `-1` meaning none. Both public
overloads take it, so no caller can omit it by accident. The collision system copies it into the pass
and uses it only to pick which agent's Strength is scaled.

- **Layering:** an `int` from the composition root into a Physics-layer assembly. Collision #3 takes
  no new assembly reference.
- **Snapshot:** none. `_possessingAgentId` (via `MatchContext.PossessingAgentId`) and `_ball` are
  already serialized, and the input is recomputed each pass from them. No cross-tick state is added,
  so `SNAPSHOT_SCHEMA_VERSION` stays at 31.
- **Validation:** a value outside `[-1, SQUAD_SIZE)` throws (fail loud). A value naming a grounded,
  inactive or sent-off agent is legal: that agent's response is already skipped by the existing
  `a1Active` / `a2Active` and both-grounded rules.

## 4. The formula

### 4.1 Proposed form (Option A, multiplicative effective Strength)

```
effectiveStrength = isControlledCarrier ? Strength × CARRIER_STRENGTH_SCALE : Strength
fallThreshold     = FALL_FORCE_BASE + effectiveStrength × FALL_FORCE_PER_STRENGTH
stumbleThreshold  = fallThreshold × STUMBLE_THRESHOLD_FRACTION                        (unchanged rule)
P(fall)           = clamp01((F − fallThreshold) / FALL_PROBABILITY_RANGE)   for opposing-team F > fallThreshold
```

| Symbol | Unit | Valid range | Tag | Value |
|---|---|---|---|---|
| `Strength` | attribute points | 1–20 (integer) | `[CROSS]` #27 | per player |
| `CARRIER_STRENGTH_SCALE` | dimensionless | **[0.5, 1.0]**; 1.0 = identity | `[GT]` | **proposed land value 1.0**; candidate 0.8 (§8 D3) |
| `effectiveStrength` | attribute points (float) | 0.5–20.0 | `[DERIVED]` | — |
| `FALL_FORCE_BASE` | N | — | `[GT]` existing | 500 |
| `FALL_FORCE_PER_STRENGTH` | N/point | — | `[GT]` existing | 50 |
| `STUMBLE_THRESHOLD_FRACTION` | dimensionless | — | `[GT]` existing | 0.5 |
| `FALL_PROBABILITY_RANGE` | N | — | `[GT]` existing | 500 |
| `fallThreshold` | N | 525–1,500 | `[DERIVED]` | — |
| `F` (impact force) | N | ≥ 0 | `[DERIVED]` (§3.3, ERR-003-001) | j / `CONTACT_DURATION_S` |

`EvaluateFallOrStumble` changes its parameter from `int strength` to `float effectiveStrength`.

**Why Option A.** It matches FR-05's wording ("reduced effective Strength") literally. It is one
unit-free constant and needs no clamp, because the scale is in (0, 1]. The carrier keeps the
non-carrier ordering, so a strong carrier still out-resists a weak one. Its reading is that a player
carrying the ball cannot fully brace, so the Strength-derived part of resistance shrinks while the
base part stays.

**Its cost.** The absolute reduction grows with Strength. At 0.8 a Strength-1 carrier loses 10 N and
a Strength-20 carrier loses 200 N, so a weak carrier is barely affected.

### 4.2 Alternatives considered

| Option | Form | FR-05 wording | Note |
|---|---|---|---|
| **B: fixed point offset** | `max(0, Strength − CARRIER_STRENGTH_OFFSET)` | Conforms | Same N reduction for everyone above the floor; needs the clamp; weak carriers lose most relative resistance. |
| **C: scale the whole threshold** | `fallThreshold × k` | **Does not conform** | Reduces the base too. Would need an FR-05 amendment, not just a back-prop. |
| **D: Codex's speed × Balance penalty** | `Strength × (1 − penalty(speed, Balance))` | Conforms for Strength; adds Balance | Out of scope (§2). Its speed term partly double-counts: impact force already grows with closing speed. |

### 4.3 Worked example

Strength 10, F = 1,366.444 N (Codex's probe force), opposing team, scale 0.8:

| | effectiveStrength | fallThreshold | stumbleThreshold | P(fall) |
|---|---|---|---|---|
| Non-carrier | 10.0 | 500 + 10.0 × 50 = 1,000 N | 500 N | (1,366.444 − 1,000) / 500 = **0.732888** |
| Carrier | 8.0 | 500 + 8.0 × 50 = 900 N | 450 N | (1,366.444 − 900) / 500 = **0.932888** |

The non-carrier value reproduces the audit's 0.732889 (rounded).

Range check at scale 0.8: a Strength-1 carrier's threshold goes from 550 N to 540 N; a Strength-20
carrier's from 1,500 N to 1,300 N. At scale 1.0 every threshold is unchanged.

## 5. Determinism

- **No new RNG stream, domain tag or draw site.**
- **Draw eligibility changes.** A contact is drawn only in the stumble zone (F > stumbleThreshold)
  or the fall zone (opposing team, F > fallThreshold). Lowering a carrier's thresholds moves some
  contacts from no draw to a stumble draw, or from a stumble draw to a fall draw. The number of
  `NextFloat()` calls per pass can therefore change. That shifts every later draw in the same stream,
  and match digests diverge.
- **Identity at 1.0 is exact.** `(float)Strength × 1.0f == (float)Strength` for integers 1–20, and
  `500 + s × 50` is computed exactly in float. So a landing at 1.0 is byte-identical. That must be
  shown by the per-tick digest comparison (§7), not asserted.
- **Same-team contacts.** These never draw a fall, but the stumble zone uses the reduced threshold,
  so a same-team carrier contact can change stumble draws. Stage 0 discards stumble output
  (open-issues entry above), so that changes the RNG sequence but not agent behaviour.

## 6. Spec and code changes when implemented

1. **#3 FR-05 (§2):** replace the parenthetical with a pointer to the §3.3.1 formula. Version row.
2. **#3 §3.3.1:** add `CARRIER_STRENGTH_SCALE` with tag, range and the §4.3 worked example; add the
   carrier rule to the response pseudocode; define the §3.1 carrier input and its capture point.
   Version row.
3. **#3 §3.4 / §4:** the `UpdateCollisions` contract gains `controlledCarrierId`. Version rows.
4. **Code:**
   - `FallThresholdConstants.CarrierStrengthScale` (`Config.GetFloat`, default per §8 D3);
   - `CollisionResponse` takes effective Strength;
   - `CollisionSystem.UpdateCollisions` takes the carrier id;
   - `MatchEngine.RunResolvePhase` computes it.
   Spec, code and ERR-003-014 resolution land together.
5. **§6.3 `VictimHasBall`:** the same input could set it truthfully. It has no consumer today, so it is
   behaviour-neutral, but a future foul consumer would inherit its meaning. Recommended: leave it
   `false` in this change and decide it with the foul census (§8 D5).

## 7. Verification

**Unit (collision-system):**

| Case | Expectation |
|---|---|
| Unsaturated band (non-carrier threshold < F < threshold + 500 N) | Carrier P(fall) > non-carrier P(fall) at equal F and Strength; exact values match §4.3 |
| Carrier-only zone (carrier threshold < F ≤ non-carrier threshold) | Carrier is in the fall zone and draws; non-carrier is in the stumble zone (`DrawZone` differs) |
| Saturated (F ≥ non-carrier threshold + 500 N) | Both P = 1. Records that the effect exists only below saturation |
| Pair order | Carrier as `a1` and as `a2` give mirrored results |
| Same team | No fall either way; stumble uses the reduced threshold |
| Scale = 1.0 | Every output bit-identical to the carrier-unaware path |
| Non-carrier control | Every case repeats with the carrier id on a third agent; the pair's outputs are unchanged |
| Out-of-range id | Throws |

**Engine (match-engine), mirrored home/away:**

- The carrier id is the possessor only for a `Controlled` ball. It is −1 for a placed restart ball,
  a pass in flight, a loose ball and `OutOfPlay`, and follows §8 D2 for keeper hand control.
- A real head-on contact in the unsaturated band changes only the carrier's draw.
- **Scale 1.0:** per-tick digests identical to the base on the six standard seeds, full matches.

**Characterization at the chosen scale** (same seeds, before/after, non-certifying Linux, then pinned
Unity), per match:

- carrier knockdowns;
- passes made while grounded (see the open issue);
- tackles resolved against a grounded carrier;
- possession changes within 3 s of a carrier knockdown;
- fouls and cards.

No acceptance band is proposed until the owner names a realism source (§8 D4).

**Sequencing:** a value other than 1.0 is a behaviour change. It must not land inside an open
measurement window. The collision → grounded preregistration (`collision-grounded-review-preregistration.md`)
is on hold, and any non-identity value changes its baseline.

## 8. Owner decisions

| ID | Decision | Recommendation |
|---|---|---|
| D1 | Formula family: A (multiplicative), B (point offset) or C (needs FR-05 amendment) | **A** |
| D2 | Does a goalkeeper with the ball in hand count as a carrier? | **No.** A keeper holding the ball is not carrying it at their feet, and the Laws protect a keeper in hand possession from challenge; the penalty models a carrier who cannot brace. A keeper with the ball at their feet counts. |
| D3 | Landing value | **Land at 1.0** (plumbing, formula and tests, byte-identical), then set the value in a separate measured change. The candidate 0.8 is a judgment with no data behind it. |
| D4 | Realism source for carrier knockdown and dispossession rates | Owner to name acceptable data. Until then, sign checks only. |
| D5 | Populate `VictimHasBall` from the same input | **Not in this change.** Decide with the foul census. |
| D6 | Order relative to the grounded-pass gap | Decide the grounded-pass rule first or alongside. Otherwise the characterization measures a grounded carrier who can still pass. |

## Version history

| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-12-18 | — | Initial draft: carrier input and capture point, Option A formula with worked example, alternatives, determinism, spec/code changes, verification and owner decisions. |
