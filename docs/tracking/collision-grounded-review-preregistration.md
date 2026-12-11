# Collision → grounded → recovery review — preregistration

**Created:** December 11, 2026
**Status:** DRAFT v0.2 — awaiting owner approval. Nothing below has been run. Measurement also
waits for the recording seam in §8, which is its own reviewed landing.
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
| Contact and response | `MatchEngine.RunResolvePhase` → `CollisionSystem.UpdateCollisions` (`MatchEngine.cs:6032`) → `ProcessAgentAgent` | The response (separation, impulse and fall/stumble roll) runs on **every tick** a pair overlaps. Impulse and the fall roll apply only while the pair is still closing (`vRel > 0`, `CollisionResponse.cs`). A pair is skipped only when **both** players are grounded, so a grounded player can be hit again. |
| Event emission | `ProcessAgentAgent`, contact-onset gate (`CollisionSystem.cs:525–534`) | One `AGENT_AGENT` `CollisionEvent` per contact, emitted on the **first** tick of the overlap (§3.4.1). A fall rolled on a later tick of the same overlap has no event at that tick. |
| Fall decision | `CollisionResponse.EvaluateFallOrStumble` | Opposing-team contacts only. Fall threshold = `FallForceBase` (500 N) + Strength × `FallForcePerStrength` (50 N). P(fall) = excess ÷ `FallProbabilityRange` (500 N), clamped. Above the threshold, a failed fall roll becomes a stumble. Impact force = impulse ÷ `ContactDurationS` (0.15 s, ERR-003-001). |
| Knockdown hand-off | `_isCollisionKnockdown` / `_collisionForces`, written in Resolve(N), read by `_movement.UpdateAllAgents` in Physics(N+1) (`MatchEngine.cs:5793`) | One-tick-lag contract (design note §3). |
| GROUNDED and recovery | Agent Movement #2 §3.1.5 | Dwell base `GroundedMinDwellBase` 1.0 s, clamped to `GroundedDwellClampMin`–`GroundedDwellClampMax` (0.5–2.5 s). A fresh knockdown while grounded re-captures the entry (`AgentMovementSystem.cs:217`). |
| Collision foul | `MatchFlowCollisionConsumer.OnCollisionEvent`, Resolve(N) | Candidate requires all of: `AGENT_AGENT`, `ContactType.FROM_BEHIND`, opposite teams, `ForceMagnitude` ≥ `FoulImpactForceThresholdN` (1200 N), and the global cooldown closed (`FoulCooldownTicks` = 180). At most one candidate per tick. Call probability `min(1, FoulCallProbability × F ÷ 1200 N)`, with `FoulCallProbability` = 0.030. The observer seam sees every event before these gates. |
| Tackle foul | `TryResolveTackles`, AI phase (10 Hz stride) | #14 §3.6.5 outcome `FOUL`. Bypasses the collision-foul cooldown (D-04). |

Tick phase order (#16 FR-DS-001): Input → Intent → AI (stride) → Physics → Resolve → Events → Snapshot.

Step 0 re-reads every row against the measured tree and records any difference before measurement.
It also records whether any consumer reads `ContactForceData.VictimHasBall` or
`InstigatorPlayingBall`, which `ProcessAgentAgent` sets to `false` unconditionally.

## 3. Event ordering the instrument must respect

- **Contact and fall.** These come from the response record (§8), written in Resolve(N) for every
  agent pair the response processes. The record holds the pair, the onset flag, closing speed,
  impact force, each side's fall and stumble result, and each side's grounded state. It also holds
  the ball's position, velocity and height as `UpdateCollisions` saw them. The `CollisionEvent`
  stream (`TestOnly_SetCollisionObserver`) is used only to link episodes to foul candidates. It
  cannot identify the fall-causing contact, because it records only the onset of an overlap.
- **GROUNDED entry.** It appears at the end of tick N+1, because movement consumes the flag in
  Physics(N+1). Each entry at N+1 is linked to the response record(s) at N that set a fall for that
  agent. If several contacts set it, all are kept, and the one with the highest force is marked
  (the engine keeps the maximum, `CollisionSystem.cs:457–463`). An entry with no such record is an
  **integrity failure**: it is reported and stops the analysis until it is explained.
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

A **contact spell** is one pair's run of consecutive ticks with a response record, from onset to
the first tick without one. An **episode** is a spell that sets a fall for at least one participant.
Each episode records:
- the spell length;
- the tick offset of the fall within the spell (onset or later);
- whether the fallen player was already grounded (a re-hit).

Spells with no fall are counted (the contact denominator) but are not traced in detail.

**Ball state at contact.** This comes from two sources:
- the response record's ball kinematics in Resolve(N);
- the possessor and pass-in-flight receiver at the end of tick N−1, which is the state Resolve(N)
  starts from, and at the end of tick N.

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

**Defect verdicts.** H1, H2 and H4 are **descriptive**. Their cut-offs (50%, 25%, 20%, 5% and the
1.0 s repeat window) are fixed here so that reporting cannot drift after the fact, but crossing
them is not evidence of a defect. A defect verdict needs a **contract breach**: a statement in an
approved spec (#2, #3, #14 or #16) or an engine contract that the measured tree violates. The breach
must be reproduced under §5.5.

### 5.1 H1 — most knockdowns are not ball contests (descriptive)
- **Above threshold:** non-contest episodes ≥ 50% of episodes, holding for each team separately.
- **Below threshold:** < 25%. Between the two, record the share.

### 5.2 H2 — knockdowns chain (descriptive)
- **Above threshold:** repeat-contact episodes ≥ 20% of episodes.
- **Below threshold:** < 5%.

### 5.2a H5 — sustained overlaps re-roll the fall
- **Measurement:** the share of falls set on a tick after the onset of their spell, and the fall
  rate per spell as a function of spell length.
- **Contract question:** step 0 reads Collision System #3 (§3.4.1 and the fall/stumble sections)
  for whether the fall decision is per contact or per tick. A spec that decides once per contact,
  set against code that rolls every closing tick, is a breach. It would be reproduced with a
  two-agent sustained-overlap test, mirrored, and filed through `err-file-and-backprop`. If the
  spec is silent, record the finding as PLAUSIBLE and as an owner question, not a defect.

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

- **Prerequisite: response-record seam (production code, its own landing).** No existing accessor
  exposes per-pair fall results. The engine buffers only per-agent knockdown flags and the maximum
  force (`_isCollisionKnockdown`, `_collisionForces`), and the event stream records only onsets. The
  seam has these requirements:
  - **Storage:** a preallocated struct array in `CollisionSystem`, sized for the 231 agent pairs,
    filled in `ProcessAgentAgent` only while a recording flag is on. The flag is off by default.
  - **Hot-path rules:** a branch on a bool, with no interface call, virtual dispatch or allocation
    in the inner loop (src/CLAUDE.md game-loop rules).
  - **Access:** cleared at the start of each `UpdateCollisions` and read after the tick through a
    `TestOnly_` accessor on `MatchEngine`.
  - **Not saved:** it is not serialized; within-tick observation state, as `_prevTickBallPosition` is.
  - **Locks:** digest neutrality (identical snapshot digests with recording on and off over a full
    match) and a Unity pinned-host compile per D-01a.
  - **Review:** the seam lands, is reviewed and is merged **before** any match in §7 runs. The
    measured tree in §9 is a commit that contains it.
- **New fixture:** a new env-gated, assertion-free fixture `CollisionGroundedTraceTests`
  (`TD_COLLISION_TRACE=1`) in `src/match-engine/tests/`. It reads the response record and the
  existing `TestOnly_*` accessors named in §3. It changes no production code beyond the seam.
- **Outputs:** an episode CSV (one row per episode × participant), a per-tick response-record extract for episodes, an integrity report (unlinked entries, which should be zero), and
  a per-match summary.
- **Before the run:** the fixture must pass a non-vacuity check on one seed:
  - every GROUNDED entry with reason `COLLISION` links to a fall record;
  - at least one episode appears in each of C, P and L, or the absence is reported;
  - the per-match total of collision entries equals the `MarkingFlip_FullMatchMeasurement` count on
    the same seed and arm.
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
| 0.2 | 2026-12-11 | — | Second Codex review. Contact and fall now come from a per-pair response record (new §8 prerequisite seam), because `CollisionEvent` records only an overlap's onset and the fall roll runs every closing tick. Episodes are contact spells. H1/H2/H4 cut-offs are descriptive; defect verdicts need a reproduced contract breach. New H5 (sustained-overlap re-roll). Ball state at contact specified. |
| 0.1 | 2026-12-11 | — | Draft for owner approval. Scope per the December 11 Codex review: chain 1 narrowed to collision → grounded → recovery, foul census alongside. |
