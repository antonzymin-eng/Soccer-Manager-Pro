# Collision → grounded → recovery review — preregistration

**Created:** December 11, 2026
**Status:** DRAFT — awaiting owner approval. Nothing below has been run.
**Purpose:** Fix, before any match is run, the questions, definitions, instrument, event ordering,
seeds, decision rules and falsifiers for the second chain of the expanded engine review. The chain
is agent-agent collision → GROUNDED entry → recovery, with the foul census alongside it. It follows
the method of the [shot → goalkeeper review pilot](evidence/review-pilot-shot-gk-20261209/README.md).

**Measured tree:** the `main` commit current when this document is approved. Record its full SHA
in §9 before the first run. Measurement is non-certifying (Linux .NET shim).

---

## 1. Why this chain

- **Knockdown rate.** The [November 24 re-measurement](evidence/w13-flip-remeasurement-20261124/README.md#c0-knockdowns)
  recorded 1,884.17 collision-tagged GROUNDED entries per match with marking off and 2,904.50 with it
  on (C0, six seeds, source `4e3c9605`). Every entry was tagged `COLLISION`, and none came from a slide tackle.
- **No ball holder.** Entries with no individual ball holder rose from 1,708.33 to 2,597.67. That
  is about 87% of the increase. "No holder" includes passes in flight, so the existing figures
  cannot separate a genuinely loose ball from a pass in the air.
- **Known before W13.** The marking-off baseline predates W13. [`w13-loose-ball-knockdowns`](open-issues.md#w13-loose-ball-knockdowns)
  records it as untreated.
- **Fouls.** Fouls are low by comparison: 8.33 per 90 in the [September six-seed census](evidence/foul-card-six-seed/README.md)
  (42 collision + 8 tackle fouls over six matches). The physical-contact path and the tackle path
  feed separate foul routes. D-04 keeps the tackle-foul cooldown bypass.

No football reference exists for "grounded entries per match". The size of the number alone is
therefore **not** evidence of a defect. §5 defines what counts as one.

## 2. Mechanism as shipped (read from source, not measured)

| Step | Where | Rule |
|---|---|---|
| Contact and response | `MatchEngine.RunResolvePhase` → `CollisionSystem.UpdateCollisions` (`MatchEngine.cs:6032`) | Impulse and separation applied; `CollisionEvent` published for `AGENT_AGENT` and `AGENT_BALL` contacts. |
| Fall decision | `CollisionResponse.EvaluateFallOrStumble` | Opposing-team contacts only. Fall threshold = `FallForceBase` (500 N) + Strength × `FallForcePerStrength` (50 N). P(fall) = excess ÷ `FallProbabilityRange` (500 N), clamped. Above the threshold, a failed fall roll becomes a stumble. Impact force = impulse ÷ `ContactDurationS` (0.15 s, ERR-003-001). |
| Knockdown hand-off | `_isCollisionKnockdown` / `_collisionForces`, written in Resolve(N), read by `_movement.UpdateAllAgents` in Physics(N+1) (`MatchEngine.cs:5793`) | One-tick-lag contract (design note §3). |
| GROUNDED and recovery | Agent Movement #2 §3.1.5 | Dwell base `GroundedMinDwellBase` 1.0 s, clamped to `GroundedDwellClampMin`–`GroundedDwellClampMax` (0.5–2.5 s). A fresh knockdown while grounded re-captures the entry (`AgentMovementSystem.cs:217`). |
| Collision foul | `MatchFlowCollisionConsumer.OnCollisionEvent`, Resolve(N) | Candidate requires all of: `AGENT_AGENT`, `ContactType.FROM_BEHIND`, opposite teams, `ForceMagnitude` ≥ `FoulImpactForceThresholdN` (1200 N), and the global cooldown closed (`FoulCooldownTicks` = 180). At most one candidate per tick. Call probability `min(1, FoulCallProbability × F ÷ 1200 N)`, with `FoulCallProbability` = 0.030. The observer seam sees every event before these gates. |
| Tackle foul | `TryResolveTackles`, AI phase (10 Hz stride) | #14 §3.6.5 outcome `FOUL`. Bypasses the collision-foul cooldown (D-04). |

Tick phase order (#16 FR-DS-001): Input → Intent → AI (stride) → Physics → Resolve → Events → Snapshot.

Step 0 re-reads every row against the measured tree and records any difference before measurement.

## 3. Event ordering the instrument must respect

- **Contact.** It happens in Resolve(N), seen through `TestOnly_SetCollisionObserver`. Each
  `CollisionEvent` is stored with tick N.
- **GROUNDED entry.** It appears at the end of tick N+1, because movement consumes the flag in
  Physics(N+1). The instrument links an entry at N+1 to the opposing-team `AGENT_AGENT` event at N
  that names the agent. An entry with no such event is counted as **unlinked** and reported.
- **Agent context at contact.** Read at the end of tick N: the held `MovementCommand`
  (`TestOnly_Command`), mark target (`TestOnly_MarkTarget`), last DT action
  (`TestOnly_DtLastActionType`), possessor (`TestOnly_PossessingAgentId`) and pass-in-flight
  receiver (`TestOnly_PassInFlightReceiverId`). No phase after Resolve writes these, so the values
  are the ones in force at contact.
- **Kinematics.** End-of-tick-N positions and velocities are post-response. Pre-contact kinematics
  come from tick N−1's end state and from the event's `ImpactForce` and `FoulData`.
- **Tackle fouls.** These are logged at the AI-phase tick where `TryResolveTackles` produced them,
  never attributed to a same-tick collision.

## 4. Classification of each contact episode

An **episode** is one opposing-team `AGENT_AGENT` event that produces at least one GROUNDED entry.
Events with no entry are counted (the contact denominator) but are not traced in detail.

**Ball context at contact** (exactly one applies):
- **C — carrier contest.** One participant is the possessor.
- **P — pass in flight.** A receiver is set. Sub-split: a participant is the receiver, or neither is.
- **L — loose.** No possessor and no pass in flight.
- **D — dead ball.** The ball is not in play (restart pending).

**Ball relevance** (independent of context): the contact is a **ball contest** if any of these holds:
- a participant is the possessor or the pass receiver;
- a participant has an `AGENT_BALL` event within the same AI stride (±6 ticks);
- the ball is within `LooseBallPickupRadiusM` (shipped 1.0 m, read from the constant, not restated) of
  either participant.

**Per participant:** team role (in possession / defending), command kind, mark target held,
last DT action, speed at N−1, and GROUNDED dwell in ticks to exit.

**Repeat contact:** the same pair recorded in an earlier episode within the preceding 1.0 s (60
ticks). This window is an analysis choice, not a `[GT]`, and is fixed here.

## 5. Hypotheses, support rules and falsifiers

Primary arm: **marking off**. The marking-on arm runs on the same seeds; §5.4 uses it.

### 5.1 H1 — most knockdowns are not ball contests
- **Support:** non-contest episodes ≥ 50% of linked episodes, holding for each team separately.
- **Falsifier:** < 25%. Between 25% and 50%, record the share and do not file.
- The 50% and 25% cut-offs (and H2's 20% and 5%) are analysis thresholds fixed here, not `[GT]`s.

### 5.2 H2 — knockdowns chain
- **Support:** repeat-contact episodes ≥ 20% of linked episodes.
- **Falsifier:** < 5%.

### 5.3 H3 — the fall rule grounds players at ordinary running speeds
- **Measurement:** the distribution of pre-contact closing speed and of `ImpactForce` at
  knockdowns, against the fall threshold.
- **Defect claim:** allowed only through a programmatic check against Collision System #3's own
  worked examples and threshold rationale. Any spec–code disagreement is filed through
  `err-file-and-backprop`.
- **No filing:** a disagreement with intuition alone is recorded, not filed.

### 5.4 H4 — what marking adds
- **Measure:** per-category differences (off → on) on the same seeds. The categories are §4's
  context, contest and mark-target classes.
- **Support:** the November 24 finding is reproduced (at least half of the increase falls in P
  or L) **and** the split between P and L is reported.
- No defect is claimed from H4 alone. It informs the owner decision already open in
  `w13-loose-ball-knockdowns`.

### 5.5 Evidence bar (unchanged from the pilot)

A finding is **CONFIRMED** only when one of these holds:
- **Failing test.** A deterministic, minimal reproduction test fails on the measured tree,
  mirrored for home and away.
- **Measurement plus spec check.** A measurement reproduces it, and a programmatic check ties it to
  a spec or contract statement.

Spec-text defects need a programmatic check. A static diff alone stays **PLAUSIBLE**. Owner
decisions D-03, D-04, D-17 and KD-W1 are checked for every finding.

### 5.6 Counterfactual sizing

Only after a CONFIRMED finding. The patch changes only the implicated behaviour (for example, a
single classification or command path) and nothing else.

A broad intervention (for example, "no knockdowns at all") may be run for orientation, but it is
labelled as broad. Its effect is attributed to the broad intervention only, as in the pilot's P-1
caveat.

Report knockdowns, fouls, goals and shots, per team, off and on.

## 6. Foul census alongside

- **Run:** `FoulRateDiagnosticTests.FoulRateDiagnostic_ReportsRateVersusThreshold`
  (`TD_FOUL_DIAGNOSTIC=1`) on its frozen six #435 seeds on the measured tree, unchanged.
- **Compare:** descriptively against September's 8.33 per 90 (42 collision + 8 tackle fouls).
  Report the collision funnel, the tackle-foul count and cooldown suppressions.
- **From the trace:** for each traced episode, record whether a foul candidate was raised, called
  or suppressed by cooldown. This answers whether the many knockdowns are mostly unwhistled or
  mostly fail the `FROM_BEHIND` qualification.
- **Extend into #44** only if the census's ID-check column, or the card ledger, shows a reproducible
  mismatch.

## 7. Seeds and arms

- **Trace:** the six W13 historical seeds `0123456789ABCDEF`, `1111111111111111`,
  `2222222222222222`, `3333333333333333`, `DEADBEEFCAFEBABE` and `0F0F0F0F0F0F0F0F`. Case C0 (both
  F442), marking off and on: 12 full matches.
- **Control (step 0):** the marking-off arm's collision-entry and no-holder counts must reproduce
  the November 24 C0 values (1,884.17 and 1,708.33 per match) with the unchanged
  `MarkingFlip_FullMatchMeasurement` fixture. If they differ, the tree has moved: record the new
  values as the baseline before any analysis.
- **Foul census:** the six #435 seeds, 6 matches.

Estimated cost is 18 full matches at about 35–50 s each, plus analysis. That is an estimate from
P1c's recorded median, not a measurement.

## 8. Instrument

- **New fixture:** a new env-gated, assertion-free fixture `CollisionGroundedTraceTests`
  (`TD_COLLISION_TRACE=1`) in `src/match-engine/tests/`. It uses only the existing `TestOnly_*`
  accessors named in §3. No production code changes.
- **Outputs:** an episode CSV (one row per linked episode × participant), an unlinked-entry CSV, and
  a per-match summary.
- **Before the run:** the fixture must pass a non-vacuity check on one seed. At least one linked
  episode in each of C, P and L, or the absence is reported.
- **Configuration:** the fixture configures matches exactly as `MarkingFlip_FullMatchMeasurement`
  does for case C0 (both F442, Mixed marking scheme, ordinary instructions, GK heading enabled,
  explicit marking arm), so the step-0 control is like for like.
- **Keepers:** goalkeeper participants are reported separately.
- **Known blind spot:** a knockdown that lands on an agent who is already GROUNDED re-captures the
  entry without a new transition (`AgentMovementSystem.cs:217`), and no test accessor exposes the
  knockdown flag. Whether a re-capture also restarts the dwell timer has not been checked; step 0
  reads that code. The re-captures are reported as a limitation, not estimated.
- **Not touched:** existing instruments are reused unchanged.

## 9. Recording

Results go to `docs/tracking/evidence/collision-grounded-review-<date>/`. The record holds:
- the measured SHA;
- the toolchain;
- raw CSVs with SHA256SUMS;
- the analysis script;
- a findings table in the pilot's format (ID, severity, verdict, finding, evidence).

Findings that pass the evidence bar are filed in `open-issues.md`. ERRs go through `err-file-and-backprop`.

**Out of scope:** tuning of any `[GT]` (KD-W1), the #434 formation/Duty diagnosis (owner hold),
and the goal-rate cause hunt (D-17).

## Version history

| Version | Date | Author | Notes |
|---|---|---|---|
| 0.1 | 2026-12-11 | — | Draft for owner approval. Scope per the December 11 Codex review: chain 1 narrowed to collision → grounded → recovery, foul census alongside. |
