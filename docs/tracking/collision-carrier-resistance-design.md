# Ball-carrier fall resistance (ERR-003-014) — design proposal

**Created:** December 18, 2026
**Version:** 0.2
**Status:** DRAFT. Design supplement, not an approved spec. Nothing here is implemented, measured or
authorized. Every constant is a proposal and every decision in §8 belongs to the owner.
**Purpose:** Specify the two things Collision System #3 FR-05 requires but leaves undefined: how the
collision pass learns who carries the ball, and the effective-Strength formula for that carrier.
Implementation waits for the owner's decisions and lands through `err-file-and-backprop`: spec and
code in the same commit.

**Base facts:** branch `claude/elegant-cerf-mxs0tn` at `4a3d8b7` (main `d6d5b88` plus the
grounded-carrier test). ERR-003-014 is filed on `codex/collision-spec-3-audit` (`eb39837`), which is
not merged at the time of writing (a trial merge reported four tracking-document conflicts); this note
uses that ID and must be checked against the log when that branch lands. Tracking entry: [`open-issues.md#collision-movement-handoff-contract`](open-issues.md#collision-movement-handoff-contract).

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
baseFallThreshold = FALL_FORCE_BASE + Strength          × FALL_FORCE_PER_STRENGTH    (raw attribute)
fallThreshold     = FALL_FORCE_BASE + effectiveStrength × FALL_FORCE_PER_STRENGTH    (carrier-adjusted)
stumbleThreshold  = baseFallThreshold × STUMBLE_THRESHOLD_FRACTION                    (NOT carrier-adjusted; §5.1)
P(fall)           = clamp01((F − fallThreshold) / FALL_PROBABILITY_RANGE)       opposing team, F > fallThreshold
P(stumble)        = clamp01((F − stumbleThreshold) / (rampTop − stumbleThreshold))         F > stumbleThreshold, outside the fall zone
rampTop           = sameTeam ? baseFallThreshold : fallThreshold                       (§8 D8)
```

For a non-carrier `fallThreshold == baseFallThreshold`, and every line reduces to today's code. For
a carrier only the fall boundary moves. The stumble boundary stays where it is, and the stumble ramp
ends at the moved fall boundary, so P(stumble) still reaches 1 exactly where the fall zone begins
(continuity, as today).

**Ordering invariant:** `fallThreshold > stumbleThreshold` must hold, or the stumble ramp divides by
a non-positive width. With `STUMBLE_THRESHOLD_FRACTION = 0.5` it reduces to
`500 + 50·s·k > 250 + 25·s` for every Strength `s` in 1–20, which holds for every scale `k ≥ 0.5`.
(At `s = 20`, any `k > 0.25` holds; the 0.5 floor keeps margin.) The load-time guard in §6 enforces
the range, so the invariant cannot be broken from config.

| Symbol | Unit | Valid range | Tag | Value |
|---|---|---|---|---|
| `Strength` | attribute points | 1–20 (integer) | `[CROSS]` #27 | per player |
| `CARRIER_STRENGTH_SCALE` | dimensionless | **[0.5, 1.0]**; 1.0 = identity | `[GT]` | **proposed land value 1.0**; candidate 0.8 (§8 D3) |
| `effectiveStrength` | attribute points (float) | 0.5–20.0 | `[DERIVED]` | — |
| `FALL_FORCE_BASE` | N | — | `[GT]` existing | 500 |
| `FALL_FORCE_PER_STRENGTH` | N/point | — | `[GT]` existing | 50 |
| `STUMBLE_THRESHOLD_FRACTION` | dimensionless | — | `[GT]` existing | 0.5 |
| `FALL_PROBABILITY_RANGE` | N | — | `[GT]` existing | 500 |
| `baseFallThreshold` | N | 550–1,500 | `[DERIVED]` | — |
| `fallThreshold` | N | 525–1,500 | `[DERIVED]` | — |
| `stumbleThreshold` | N | 275–750 | `[DERIVED]` | — |
| `F` (impact force) | N | ≥ 0 | `[DERIVED]` (§3.3, ERR-003-001) | j / `CONTACT_DURATION_S` |

`EvaluateFallOrStumble` takes both the raw `int strength` (stumble boundary) and `float effectiveStrength`
(fall boundary).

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
| Carrier | 8.0 | 500 + 8.0 × 50 = 900 N | 500 N (unchanged) | (1,366.444 − 900) / 500 = **0.932888** |

The non-carrier value reproduces the audit's 0.732889 (rounded).

Stumble zone, same player, F = 700 N: the non-carrier has P(stumble) = (700 − 500) / (1,000 − 500) = 0.40,
and the carrier (700 − 500) / (900 − 500) = 0.50. Both make exactly one draw.

Codex's case, F = 475 N: below the 500 N stumble boundary for both, so **neither draws**, at any
scale. (Had the stumble boundary moved with the carrier, as v0.1 proposed, the carrier's would be
450 N, and the carrier would draw at scale 0.8 but not at 1.0.)

Range check at scale 0.8: a Strength-1 carrier's threshold goes from 550 N to 540 N; a Strength-20
carrier's from 1,500 N to 1,300 N. At scale 1.0 every threshold is unchanged.

## 5. Determinism

### 5.1 Why the stumble boundary does not move (v0.2 change)

All contacts in one collision pass share one RNG stream, consumed pair by pair (`ref rng`). How many
`NextFloat()` calls a contact makes therefore decides which number every **later** contact in that
pass, and every later pass, receives.

In today's code a contact makes exactly one draw when F > stumbleThreshold, whether it lands in the
stumble zone or the fall zone (ERR-003-013's single draw), and none otherwise. v0.1 derived the
stumble boundary from the carrier-adjusted fall boundary, so a carrier contact between the two
stumble boundaries went from no draw to one draw. Codex's example: Strength 10 at 475 N draws
nothing at scale 1.0 and one stumble draw at scale 0.8. The next contact in the same pass then reads
a different number and can knock down a **non-carrier**. Discarding the stumble output does not
prevent this, because the draw itself has been consumed.

v0.2 keeps the stumble boundary on the raw attribute (§4.1). The draw-eligibility predicate,
`F > stumbleThreshold`, then does not depend on the carrier input or the scale. So:

- **Per-contact draw count is invariant** under the carrier input and the scale.
- **The draw sequence is invariant.** Every contact receives the same number at any scale.
- **Only the carrier's own outcome can change.** A contact in (fallThreshold, baseFallThreshold] moves
  from the stumble zone to the fall zone and reads the same number against a different probability.
  A contact in the stumble zone reads the same number against a steeper ramp.

Indirect effects remain, through behaviour rather than the RNG: a carrier who now falls stops moving,
which changes later contacts, positions and draws on later ticks. Those are the intended consequence
and are what §7's characterization measures.

The alternative, moving the stumble boundary with the carrier, is §8 D7. It needs the mixed-contact
test in §7 to document the cross-contact effect instead of excluding it.

### 5.2 Other properties

- **No new RNG stream, domain tag or draw site.**
- **Identity at 1.0 is exact.** `(float)Strength × 1.0f == (float)Strength` for integers 1–20, and
  `500 + s × 50` is exact in float. A landing at 1.0 must therefore be byte-identical, and the
  per-tick digest comparison in §7 must show it, not assume it.
- **Same-team contacts.** They never enter the fall branch, and their stumble boundary is the raw
  one. The only path for the carrier input is the stumble ramp's upper end, which is `fallThreshold`
  for same-team contacts too in today's code. Choose one of two options and record it in
  the spec. (a) Accept it, since a carrier is also less stable against a team-mate. (b) Use
  `baseFallThreshold` for same-team ramps. Recommended: **(b)**. FR-05 concerns challenges, and (b)
  makes same-team contacts entirely independent of the carrier input.

## 6. Spec and code changes when implemented

1. **#3 FR-05 (§2):** replace the parenthetical with a pointer to the §3.3.1 formula. Version row.
2. **#3 §3.3.1:** add `CARRIER_STRENGTH_SCALE` with tag, range and the §4.3 worked example; add the
   carrier rule to the response pseudocode; define the §3.1 carrier input and its capture point.
   Version row.
3. **#3 §3.4 / §4:** the `UpdateCollisions` contract gains `controlledCarrierId`. Version rows.
4. **Code:**
   - `FallThresholdConstants.CarrierStrengthScale` (`Config.GetFloat`, default per §8 D3), validated
     at load time. `GameplayConfig.GetFloat` only parses: it accepts `NaN`, `Infinity` and any finite
     value. The catalogue therefore passes the value through a guard that throws unless
     `0.5f <= value && value <= 1.0f`. Written that way, `NaN` fails both comparisons. The guard is a
     static method the initializer calls, so tests can exercise it directly, matching the existing
     fail-loud catalogue guards;
   - `CollisionResponse` takes effective Strength;
   - `CollisionSystem.UpdateCollisions` takes the carrier id;
   - `MatchEngine.RunResolvePhase` computes it.
   Spec and code land together, but ERR-003-014 stays **open** until §6.1's second step.

### 6.1 Rollout and closure

1. **Identity landing.** Plumbing, formula, guard and tests, with the default at **1.0**. Digests are
   unchanged and carrier resistance is unchanged. **ERR-003-014 stays open**, with its status
   updated to "plumbing landed at identity; requirement unmet".
2. **Value landing.** After the §7 characterization and the owner's approval, change the compiled
   default to the verified value below 1.0. **That commit closes ERR-003-014.**

**How the value reaches production.** No production composition root calls
`GameplayConfigHolder.Bind` (`src/project-constants/GameplayConfigHolder.cs`). Every `Config.GetFloat`
therefore returns its literal fallback, and **the compiled default is the shipped value**. The value
landing is a one-literal code change. If a composition root later binds an on-disk config, a file
value overrides the default, and the load-time guard keeps it in range. A test asserts the compiled
default equals the value recorded in the spec, so a drift between the two fails the gate.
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
| **Mixed contacts, same pass** | One pass holds a carrier contact at F between the two candidate stumble boundaries (e.g. Strength 10 at 475 N), followed by an opposing non-carrier contact in its unsaturated fall band. At scale 1.0 and at 0.8, the second contact's draw value, zone and outcome are identical, and the stream cursor after the pass is identical. That locks §5.1's invariance. Under the D7 alternative, the same test instead documents the divergence. |
| Stumble ramp | At F = 700 N, Strength 10: P(stumble) 0.40 non-carrier, 0.50 carrier at 0.8 (§4.3), one draw each |
| Load-time guard | 0.5 and 1.0 accepted; 0.49, 1.01, `NaN`, `+Infinity` and `−Infinity` throw |
| Shipped default | Equals the value recorded in #3 §3.3.1 |

**Engine (match-engine), mirrored home/away:**

- The carrier id is the possessor only for a `Controlled` ball. It is −1 for a placed restart ball,
  a pass in flight, a loose ball and `OutOfPlay`, and follows §8 D2 for keeper hand control.
- A real head-on contact in the unsaturated band changes only the carrier's draw.
- **Scale 1.0:** per-tick digests identical to the base on the six standard seeds, full matches.

**Characterization at the chosen scale** (same seeds, before/after, non-certifying Linux, then pinned
Unity), per match:

- **Grounded-carrier spells:** entries into GROUNDED by an agent who is the controlled carrier at
  the collision pass that knocked them down. Also carrier knockdowns as a share of all collision
  knockdowns.
- **Tackle outcomes against grounded carriers,** counted at resolution in `TryResolveTackles`, where
  the carrier's movement state is read when the outcome is decided: `BALL_WON` and `BALL_LOOSE`
  (dispossessions), with `MISSED` and `FOUL` alongside for the denominator.
- **Passes started by a grounded carrier** (see the grounded-pass open issue).
- Fouls and cards.

v0.1's "possession changes within 3 s of a carrier knockdown" is dropped. It also counted passes and
changes after the carrier had got up, so it could not attribute a dispossession to the knockdown.

The counters are an observation-only instrument (env-gated or a test seam). Arming it must leave the
per-tick digests unchanged, the same rule as the collision trace seam.

No acceptance band is proposed until the owner names a realism source (§8 D4).

**Sequencing:** a value other than 1.0 is a behaviour change. It must not land inside an open
measurement window. The collision → grounded preregistration (`collision-grounded-review-preregistration.md`)
is on hold, and any non-identity value changes its baseline.

## 8. Owner decisions

| ID | Decision | Recommendation |
|---|---|---|
| D1 | Formula family: A (multiplicative), B (point offset) or C (needs FR-05 amendment) | **A** |
| D2 | Does a goalkeeper with the ball in hand count as a carrier? | **No.** A keeper holding the ball is not carrying it at their feet, and the Laws protect a keeper in hand possession from challenge; the penalty models a carrier who cannot brace. A keeper with the ball at their feet counts. |
| D3 | Landing value and closure | **Land at 1.0** (byte-identical), with ERR-003-014 kept **open**. Close it only when a measured, owner-approved value below 1.0 becomes the compiled default (§6.1). The candidate 0.8 is a judgment with no data behind it. |
| D4 | Realism source for carrier knockdown and dispossession rates | Owner to name acceptable data. Until then, sign checks only. |
| D5 | Populate `VictimHasBall` from the same input | **Not in this change.** Decide with the foul census. |
| D6 | Order relative to the grounded-pass gap | Decide the grounded-pass rule first or alongside. Otherwise the characterization measures a grounded carrier who can still pass. |
| D7 | Does the carrier adjustment move the stumble boundary? | **No** (§5.1). The fall boundary moves and the stumble boundary stays on the raw attribute, so the per-contact draw count, and with it every other contact's roll, is unchanged. The alternative, moving the stumble boundary too, changes other contacts' rolls within the same pass; if chosen, the mixed-contact test documents it. |
| D8 | Same-team stumble ramp for a carrier | **(b):** use `baseFallThreshold`, so same-team contacts ignore the carrier input (§5.2). |

## Version history

| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-12-18 | — | Initial draft: carrier input and capture point, Option A formula with worked example, alternatives, determinism, spec/code changes, verification and owner decisions. |
| 0.2 | 2026-12-18 | — | Codex review of `e1616eb`. (P2) The stumble boundary stays on the raw attribute, so the per-contact draw count is invariant (§4.1, §5.1); ordering invariant, same-team ramp (D8), the D7 alternative and the mixed-contact test added. (P2) ERR-003-014 stays open through the identity landing and closes with the verified value (§6.1); production value path and load-time range guard (NaN- and Infinity-safe) specified. (P3) Measurement counts tackle outcomes against grounded carriers and grounded-carrier spells directly; the 3 s possession-change proxy is dropped. |
