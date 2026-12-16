# Collision → grounded → recovery review — preregistration

**Created:** December 11, 2026
**Status:** DRAFT v0.6a. Approved in principle; measurement is on hold until the §8 recording seam passes the mirrored per-tick digest checks and the pinned-host Unity compile. Nothing below has been run. Measurement also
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
| Contact and response | `MatchEngine.RunResolvePhase` → `CollisionSystem.UpdateCollisions` (`MatchEngine.cs:6032`) → `ProcessAgentAgent` | The response (separation, impulse and fall/stumble roll) runs on **every tick** a pair overlaps. Impulse and the fall roll apply only while the pair is still closing (`vRel > 0`, `CollisionResponse.cs`). A pair is skipped only when **both** players are grounded. A grounded participant is inactive in the response (`CollisionResponse.cs:38–39`): it receives no impulse and gets **no** fall or stumble draw. Only the standing player can be knocked down. |
| Event emission | `ProcessAgentAgent`, contact-onset gate (`CollisionSystem.cs:525–534`) | One `AGENT_AGENT` `CollisionEvent` per onset, where onset is defined over consecutive **executed** collision passes (#3 FR-07 as amended by **ERR-003-011**, resolved December 12, 2026). A pair not recorded on the previous executed pass emits again while still overlapping: either it was skipped because both participants were grounded, or a ceiling cut-off stopped the pass before reaching it. A tick with no pass leaves the remembered set unchanged. A fall rolled on a later tick of the same overlap usually has no event at that tick, so an onset event can appear mid-spell; the trace marks such re-emitted onsets. |
| Fall decision | `CollisionResponse.EvaluateFallOrStumble` | Opposing-team contacts only. Fall threshold = `FallForceBase` (500 N) + Strength × `FallForcePerStrength` (50 N). P(fall) = excess ÷ `FallProbabilityRange` (500 N), clamped. Above the threshold, a failed fall roll becomes a stumble. Impact force = impulse ÷ `ContactDurationS` (0.15 s, ERR-003-001). |
| Knockdown hand-off | `_isCollisionKnockdown` / `_collisionForces`, written in Resolve(N), read by `_movement.UpdateAllAgents` in Physics(N+1) (`MatchEngine.cs:5793`) | One-tick-lag contract (design note §3). |
| GROUNDED and recovery | Agent Movement #2 §3.1.5 | Dwell base `GroundedMinDwellBase` 1.0 s, clamped to `GroundedDwellClampMin`–`GroundedDwellClampMax` (0.5–2.5 s). A knockdown received while already grounded resets the dwell timer (`AgentMovementSystem.cs:217–225`). The agent-agent collision path cannot deliver one, because the grounded side gets no draw. |
| Collision foul | `MatchFlowCollisionConsumer.OnCollisionEvent`, Resolve(N) | Candidate requires all of: `AGENT_AGENT`, `ContactType.FROM_BEHIND`, opposite teams, `ForceMagnitude` ≥ `FoulImpactForceThresholdN` (1200 N), and the global cooldown closed (`FoulCooldownTicks` = 180). At most one candidate per tick. Call probability `min(1, FoulCallProbability × F ÷ 1200 N)`, with `FoulCallProbability` = 0.030. The observer seam sees every event before these gates. |
| Tackle foul | `TryResolveTackles`, AI phase (10 Hz stride) | #14 §3.6.5 outcome `FOUL`. Bypasses the collision-foul cooldown (D-04). |

Tick phase order (#16 FR-DS-001): Input → Intent → AI (stride) → Physics → Resolve → Events → Snapshot.

Step 0 re-reads every row against the measured tree and records any difference before measurement.
It also records whether any consumer reads `ContactForceData.VictimHasBall` or
`InstigatorPlayingBall`, which `ProcessAgentAgent` sets to `false` unconditionally.

## 3. Event ordering the instrument must respect

- **Collision-phase capture.** Immediately before `UpdateCollisions` in Resolve(N), the seam (§8)
  captures, when recording is on:
  - the possessor and the pass-in-flight receiver;
  - the restart/dead-ball state;
  - the ball's position, velocity and height;
  - every agent's position and velocity.

  Every capture is stamped with its tick. This is the only valid sample of ball context at
  contact. Physics(N) can already have changed possession (keeper claims), and Resolve(N) changes it
  again after collisions: fouls are applied, then first touch and loose-ball pickup run
  (`MatchEngine.cs:6076`, `:6158`, `:6166`). End-of-tick samples, N−1 or N, are therefore **not** used
  for the new classification (§4).
- **Historical timestamp, recorded alongside.** The November fixture classified a GROUNDED entry
  using the possessor after the tick in which the player entered GROUNDED: the end of tick N+1,
  split into no holder, holder on the player's team, and holder on the other team
  (`MarkingFlipMeasurementTests.cs:100`, `:115–124`). The trace records that classification for
  every entry, so the historical counter can be reproduced exactly. The collision-phase P/L split
  is reported on its own terms. The two classifications are never mixed in one table.
- **Collision-pass status, per tick.** Each tick records one of three statuses:
  - **Ran:** `UpdateCollisions` executed.
  - **Skipped:** Resolve returned before `UpdateCollisions`, because the match had ended or a
    pending keeper-handling whistle fired (`MatchEngine.cs:5995`, `:6014`).
  - **Truncated:** the `MaxCollisionPairs` limit (50 confirmed contacts) stopped the pair loop
    (`CollisionSystem.cs:373`).
- **Per-pair examination state, per executed pass.** A pass-wide flag cannot say whether a given
  pair was checked and found apart, or left unexamined. The seam therefore keeps, for every one of
  the 231 agent pairs, the pass's examined-pair set (the `_processedPairs` bitfield as it stands
  when the pass ends, four 64-bit words). The analyzer derives each pair's state on each tick:
  - **Overlapping:** the pair has a response record.
  - **Apart:** the pair was examined with no contact, or the pass ran to completion without
    examining it (not a broad-phase candidate).
  - **Unknown:** the pass was Truncated and the pair is not in the examined set, or no pass
    executed that tick (Skipped).

  "Unknown" is never read as "apart".
- **Per-pair response record.** It is written in Resolve(N) for every agent pair whose overlap is
  detected, including pairs the system then skips:
  - the pair and team relation;
  - a processed/skipped flag (skipped = both grounded);
  - the onset flag;
  - closing speed and impact force;
  - per participant: active or inactive (grounded), whether a fall-zone or stumble-zone draw was
    made this tick, the probability used, and the outcome (fall, stumble, none).
- **What the event stream is for.** The `CollisionEvent` stream (`TestOnly_SetCollisionObserver`)
  is used only to link contacts to foul candidates.
- **Fall draw versus delivered knockdown.** A successful fall draw sets the knockdown flag in
  Resolve(N). **Delivery** means movement read the set flag in Physics(N+1). There are two
  expected non-deliveries, and the seam records both with the affected agents:
  - **Cancelled by whistle.** A keeper-handling whistle later in the same Resolve clears every flag:
    `FinishKeeperWhistle` at `MatchEngine.KeeperHandlingLaw.cs:143`, reached after collisions through
    `ApplyPendingKeeperHandlingOffence` and `ApplyKeeperHandControlOffence`
    (`MatchEngine.cs:6062–6064`).
  - **Full time.** After a fall on the last active tick, Input(N+1) marks the match over
    (`CheckMatchFlowTransitions`, `MatchEngine.cs:3597`, `:3643`) and Physics(N+1) returns before
    movement runs. The flag is left pending and never read.

  Both are reported as a **draw without delivery**, never as a knockdown. They are excluded from the
  integrity check, which therefore still catches a flag that movement **did** read without
  producing a GROUNDED entry.
- **GROUNDED entry.** It appears at the end of tick N+1, because movement consumes the flag in
  Physics(N+1). Each entry at N+1 is linked to the response record(s) at N that produced a delivered
  fall for that agent. If several contacts did, all are kept, and the one with the highest force is marked
  (the engine keeps the maximum, `CollisionSystem.cs:457–463`). Two cases are **integrity failures**, which are reported and stop the analysis until explained:
  - an entry with no such record;
  - a delivered fall (movement read the flag) that is not a **new** GROUNDED entry tagged
    `COLLISION` on that tick. Ending the tick grounded is not enough: the agent could already have
    been down, or grounded for another reason. The hook's integrity test enforces this, and also
    that entries and deliveries are equal in number.
- **Agent intent at contact.** Read at the end of tick N: the held `MovementCommand`
  (`TestOnly_Command`), mark target (`TestOnly_MarkTarget`) and last DT action
  (`TestOnly_DtLastActionType`). Only the AI phase writes these, and it runs before Resolve, so the
  tick-N values are the ones in force at contact.
- **Kinematics.** Taken from the collision-phase capture, before the response applies impulses.
- **Tackle fouls.** These are logged at the AI-phase tick where `TryResolveTackles` produced them,
  never attributed to a same-tick collision.

## 4. Classification of each contact episode

**Units.**
- **Processed-contact spell:** one pair's run of consecutive ticks with a detected overlap, from
  onset to the first **observed** tick with no detection.
  - **Skipped pair inside a spell:** a tick where the pair overlapped but was skipped because both
    participants were grounded stays inside the spell and is flagged. The overlap is known.
  - **Unknown ticks:** a tick where the pair's state is Unknown (§3) gives the spell **unknown
    continuity** across that gap. The analyzer neither joins nor splits silently.
  - **Reporting:** spell lengths and draw counts are reported three ways:
    1. spells with no unknown tick;
    2. spells with unknown gaps, treated as joined;
    3. the same spells treated as split at each gap.

    The headline figures are the first set. The other two bound the effect of the gaps.
- **Episode:** a spell in which at least one fall draw succeeded.
- **GROUNDED entry:** an actual transition into GROUNDED. This is the unit of the November 24
  baseline, so all comparisons with it (step-0 control, H4) use entries, not spells.

Each episode records:
- the spell length and its gap ticks, by kind;
- the number of draws each participant received and the tick offset of each;
- whether the successful draw was that participant's first eligible draw in the spell;
- whether the other participant was grounded at the time (contact with a grounded player);
- whether each successful draw was delivered or cancelled.

Spells with no fall are counted (the contact denominator) but are not traced in detail.

**Ball state at contact:** from the collision-phase capture only (§3).

**Ball context at contact.** Taken from the collision-phase capture. The categories are applied in
this order, and the first that matches is used:
- **D — dead ball.** At the collision step, either the ball is out of play, or there is a possessor
  but the ball is **not** `Controlled`. The second case is a placed restart ball with a designated
  taker: `ApplyRestart` places a `Stationary` ball and designates the taker as possessor, and the
  engine treats only a `Controlled` ball as a physical carrier (`MatchEngine.cs`, W6 rule in
  `TryResolveTackles`). D is checked before C and T, so a designated taker is never a carrier. The
  hook implements this as `CollisionTraceRecorder.BallContextAtCollision()`; a mirrored test locks
  it.
- **C — carrier contest.** One participant is the possessor, and the ball is `Controlled`.
- **T — third-party holder.** The ball is `Controlled` and held by a player who is not a participant.
- **P — pass in flight.** No holder and a receiver is set. Sub-split: a participant is the
  receiver, or neither is.
- **L — loose.** Live ball, no holder, no pass in flight.

**Ball relevance** (independent of context): the contact is a **ball contest** if any of these holds:
- a participant is the possessor or the pass receiver;
- a participant has an `AGENT_BALL` event within the same AI stride (±6 ticks);
- the ball is within `LooseBallPickupRadiusM` (shipped 1.0 m, read from the constant, not restated) of
  either participant.

**Per participant:** team role (in possession / defending), command kind, mark target held,
last DT action, speed at the collision-phase capture, and GROUNDED dwell in ticks to exit.

**Repeat contact:** the same pair recorded in an earlier episode within the preceding 1.0 s (60
ticks). This window is an analysis choice, not a `[GT]`, and is fixed here.

## 5. Hypotheses, support rules and falsifiers

Primary arm: **marking off**. The marking-on arm runs on the same seeds; §5.4 uses it.

**Defect verdicts.** H1, H2 and H4 are **descriptive**. Their cut-offs (50%, 25%, 20%, 5% and the
1.0 s repeat window) are fixed here so that reporting cannot drift after the fact, but crossing
them is not evidence of a defect. A defect verdict needs a **contract breach**: a statement in an
approved spec (#2, #3, #14 or #16) or an engine contract that the measured tree violates. The breach
must be reproduced under §5.5.

H1 and H2 are reported on both entries and episodes. The thresholds apply to entries.

### 5.1 H1 — most knockdowns are not ball contests (descriptive)
- **Above threshold:** non-contest entries ≥ 50% of entries, holding for each team separately.
- **Below threshold:** < 25%. Between the two, record the share.

### 5.2 H2 — knockdowns chain (descriptive)
- **Above threshold:** entries whose episode repeats an earlier episode of the same pair within the
  window ≥ 20% of entries.
- **Below threshold:** < 5%.

### 5.2a H5 — how many fall draws a contact gets (descriptive)
- **Measurement:** per spell and per participant, the number of fall-zone and stumble-zone draws,
  and the success rate by draw index (first eligible draw, second, and so on).
- **Separate:** a fall on a later tick that was that participant's **first** eligible draw (the
  onset force was below the threshold) from a fall on a repeated draw.
- **Not a contract question.** Collision System #3 invokes the response every frame and evaluates
  eligible falls inside it, so repeated per-tick draws match the spec. H5 says how much a sustained
  overlap adds to the fall count. Any change to that is a design decision for the owner, not a
  defect fix.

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
- **Reproduction:** using GROUNDED entries and the **historical timestamp**, the November 24
  finding is reproduced: at least half of the off → on increase has no holder at the end of the
  entry tick.
- **New split:** the off → on increase by collision-phase category (D, C, T, P, L) is reported
  separately. Its P/L split is the new information.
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

- **Prerequisite: recording seam (production code, its own landing; owner-approved December 12,
  2026).** No existing accessor exposes per-pair draws, ball context at the collision step,
  collision-pass status or knockdown cancellation. The engine buffers only per-agent knockdown flags
  and the maximum force (`_isCollisionKnockdown`, `_collisionForces`), and the event stream records
  only onsets. The seam has two parts, both off by default:
  - **In `CollisionSystem`:** a preallocated per-pair record array (231 agent pairs), filled in
    `ProcessAgentAgent` with the §3 fields, including the draws reported by
    `CollisionResponse.EvaluateFallOrStumble`. It also holds the pass's truncation flag and the
    pass's examined-pair set (four 64-bit words; §3).
  - **In `MatchEngine`:** a preallocated, tick-stamped record. It holds the §3 ball, possession and
    agent fields, written immediately before `UpdateCollisions`; the collision-pass status (Ran,
    Skipped and why, Truncated); any post-collision knockdown cancellation by `FinishKeeperWhistle`,
    with the affected agents; and, at the next Physics phase, whether movement ran and read each
    pending flag. A flag left unread because the match ended is recorded as the full-time case.

  Requirements for both parts:
  - **Hot-path rules:** a branch on a bool, with no interface call, virtual dispatch or allocation
    in the inner loop (src/CLAUDE.md game-loop rules). The draw outcomes must be recorded without
    adding, removing or reordering any RNG draw.
  - **Access:** cleared at the start of each `UpdateCollisions` and read after the tick through
    `TestOnly_` accessors.
  - **Not saved:** not serialized; within-tick observation state, as `_prevTickBallPosition` is.
  - **Acceptance criteria for the seam landing:**
    1. **Digest neutrality:** identical per-tick snapshot digests with recording on and off over a
       full match, run for a home-team and a mirrored away-team scenario.
    2. **Truncation:** a composed test drives a pass to the `MaxCollisionPairs` ceiling and shows
       that a pair beyond the cut-off is reported as unexamined, not apart.
    3. **Whistle cancellation:** a test sets a fall and then a post-collision keeper-handling
       whistle in the same Resolve, and shows a recorded cancellation and no GROUNDED entry.
    4. **Full time:** a test sets a fall on the last active tick and shows the full-time
       non-delivery record, and that movement did not run.
    5. **Re-emitted onset:** a test shows a pair still overlapping across a both-grounded skip
       re-emits an onset, matching FR-07 as amended.
    6. **Unity compile:** a pinned-host compile per D-01a.
  - **Review:** the seam lands, is reviewed and is merged **before** any match in §7 runs. The
    measured tree in §9 is a commit that contains it.
  - **Status (December 12, 2026):** implemented at `743c7bf` (`CHANGELOG-src.md` v2.272).
    Criteria 1–5 pass on the non-certifying Linux shim, including the full-match digest check for
    both kick-off teams, and the whole-tree PR gate passed. Criterion 6 (pinned-host Unity compile)
    is owed, and so is review and merge.
  - **Status (December 16, 2026):** criterion 6 is met at `38e2ba0c`: Unity 6000.4.9f1 compile with
    0 errors, and EditMode `CollisionSystem.Tests` and `MatchEngine.Tests` with 0 failures
    ([evidence](evidence/host-pr583-38e2ba0c-20261216/README.md)). The full-match digest check (criterion 1)
    was not run on Unity. Review and merge are still owed, so the hold stands.
- **New fixture:** a new env-gated, assertion-free fixture `CollisionGroundedTraceTests`
  (`TD_COLLISION_TRACE=1`) in `src/match-engine/tests/`. It reads the response record and the
  existing `TestOnly_*` accessors named in §3. It changes no production code beyond the seam.
- **Outputs:**
  - an episode CSV (one row per episode × participant);
  - a per-tick response-record extract for episodes;
  - a non-delivery table (whistle and full time);
  - an integrity report (unlinked entries and delivered falls with no entry, both expected zero);
  - a per-match summary.
- **Before the run:** the fixture must pass a non-vacuity check on one seed:
  - every GROUNDED entry with reason `COLLISION` links to a fall record;
  - at least one episode appears in each of C, P and L, or the absence is reported;
  - the per-match total of collision entries equals the `MarkingFlip_FullMatchMeasurement` count on
    the same seed and arm.
- **Configuration:** the fixture configures matches exactly as `MarkingFlip_FullMatchMeasurement`
  does for case C0 (both F442, Mixed marking scheme, ordinary instructions, GK heading enabled,
  explicit marking arm), so the step-0 control is like for like.
- **Keepers:** goalkeeper participants are reported separately.
- **Grounded re-knockdown:** not reachable through the agent-agent path (§2), so it is not counted.
  The fixture asserts this. Any knockdown flag raised for an already-grounded agent fails the
  integrity check.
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
| 0.6a | 2026-12-16 | — | Status only: §8 records criterion 6 (pinned-host Unity compile) as met at `38e2ba0c`. Review and merge still owed; the hold stands. No rule changed. |
| 0.6 | 2026-12-12 | — | Sixth Codex review (hook at `743c7bf`). D is defined at the collision step as out of play, or a possessor with a non-`Controlled` ball (a designated restart taker), and is checked before C/T. The integrity rule requires a delivered flag to be a new `COLLISION` entry. Both are implemented and locked in the hook. |
| 0.5a | 2026-12-12 | — | Status only: §8 records the seam at `743c7bf`, Linux criteria 1–5 passed, Unity compile owed. No rule changed. |
| 0.5 | 2026-12-12 | — | Fifth Codex review (of v0.4 and ERR-003-011). Delivery means movement read the flag; full time is a second expected non-delivery, beside whistle cancellation. Per-pair examination state from the examined-pair set, so a pair beyond a ceiling cut-off is Unknown, not apart. Unknown gaps give spells unknown continuity, reported three ways. The event-emission row cites ERR-003-011 as resolved, with onset over executed passes. The seam gains six acceptance criteria. Measurement held for the seam's digest checks and Unity compile. |
| 0.4 | 2026-12-12 | — | Fourth Codex review. The historical (end of entry tick) possession timestamp is recorded alongside the collision-phase one, so the November counter reproduces. New category T (live ball held by a third player). The seam distinguishes a fall draw from a delivered knockdown (keeper-whistle clearing), stamps captures with their tick, and records collision-pass status (Ran, Skipped, Truncated at the 50-contact limit). Spells keep unobserved ticks as gaps, never as separation. |
| 0.3 | 2026-12-12 | — | Third Codex review. Grounded participants get no draw, so the re-hit count is removed and replaced by "contact with a grounded player". H5 counts actual draws and is descriptive (#3 evaluates falls every frame). FR-07 event cadence vs the onset gate is recorded as a separate spec discrepancy to file. Ball context is captured at the collision step, not from tick-end samples. Unit is the processed-contact spell with skipped ticks flagged. H1/H2/H4 thresholds and the November comparison use GROUNDED entries. |
| 0.2 | 2026-12-11 | — | Second Codex review. Contact and fall now come from a per-pair response record (new §8 prerequisite seam), because `CollisionEvent` records only an overlap's onset and the fall roll runs every closing tick. Episodes are contact spells. H1/H2/H4 cut-offs are descriptive; defect verdicts need a reproduced contract breach. New H5 (sustained-overlap re-roll). Ball state at contact specified. |
| 0.1 | 2026-12-11 | — | Draft for owner approval. Scope per the December 11 Codex review: chain 1 narrowed to collision → grounded → recovery, foul census alongside. |
