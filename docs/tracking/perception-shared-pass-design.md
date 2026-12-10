# Perception — shared per-heartbeat pass and perceptual memory

> **Created:** October 15, 2026
> **Status:** DESIGN SUPPLEMENT — draft v0.13 (P1a + P1b landed, Unity-verified, J-05 re-measured and E5 done on the pinned host; E4 measured and P1c landed December 9, 2026; P1c E2 on the pinned host December 10, 2026: deterministic, 7 of 8 matches identical, divergence accepted by the owner (v0.12); review fixes re-verified on the pinned host, ball and keeper perception unchanged from main (v0.13); v0.5 revised after review (advisory council integrity +
> evidence on v0.2; external review of the council's synthesis; external and automated review of
> v0.3 in PR #508)). Opens no numbered spec and changes
> no `SPEC_INDEX.md` row. It proposes amendments to Perception System **#7**, Decision Tree **#8**
> and Deterministic Simulation **#16** (all APPROVED); none of them is made here.
> **Purpose:** Records the owner's design decisions of October 14–15, 2026 for restructuring
> perception into one shared pass over all players plus a perception-filtered memory of recent
> positions. It also states the constraints that keep each landing correct, the measurements that
> must precede the behaviour changes, the landing order and what is still open. **P1a and P1b are
> implemented** (October 21, 2026, as Gate-J finding J-05 — see v0.6), and so is **P1c** in its per-observer-row form (December 9, 2026 — see v0.10); nothing else here is.
> **Evidence base:** `docs/tracking/match-engine-throughput-profile.md` v1.0 (measured at `8344024`;
> one seed, Linux .NET 8, non-certifying).

---

## 0. Governance and scope

- **Not a realism pass and not tuning.** Every numeric value below is a proposed `[GT]`
  placeholder unless marked as an owner decision. KD-W1 is unaffected until a landing wires
  something.
- **Motivation, stated narrowly.** P1 does **not** bring background fixtures through the real engine
  within reach. Roadmap C1 budgets the quick-sim at ≲ 10 ms/match, and even the ablated floor
  (~26 s/match) is ~2,600× over it. P1's value is faster live-measurement loops (W8 windows,
  diagnostics, sweeps) and cheaper calibration captures (A4a: 198 × 78 s ≈ 4.3 worker-h →
  ≈ 2.9 worker-h after the query fix), and closing a zero-allocation contract gap (§6, P1b).
  The memory work (P3–P4) is motivated by football behaviour, not speed.
- **Sequencing rules that actually exist.**
  - Roadmap §5: a behaviour-affecting merge during an A→B or B→C window invalidates that
    comparison. P1 items are digest-identical and may land with neutrality evidence. P2–P4 change
    results and must not land inside those windows.
  - Whether P2–P4 belong in PM-2 is a D-08 question (the PM-2 engine anchor and scope) or a **new
    registered decision**. D-05 governs only #434/#440 and does **not** constrain this work.
- **Interfaces only when producer and consumer are both specified** (root `CLAUDE.md`). The memory
  query is a #7 → #8 interface, so P3 cannot land before #8 specifies its consumer (§6).
- **Determinism.** No new RNG stream, domain tag or draw site is proposed. All memory state is
  deterministic and serialized (§4).

## 1. Facts this design depends on

### 1.1 Measured (throughput profile)

- Baseline 78.1 s/match. An order-preserving occupied-cell variant of the perception spatial query
  gave **53.2 s** with a **byte-identical final digest** (one seed). Additionally skipping the
  per-tick digest gave 39.9 s, and also skipping serialization gave 26.2 s.
- The per-tick snapshot payload is 35,252 B. Its serialization costs 13.7 s and its digest 13.3 s
  per match. The digest step allocates ~11.5 GB per match.
- Profile shares below that level (occlusion ≈ 3.5 s, physics ≈ 5–8%) are **low confidence**: the
  ~100 Hz sampling profile and the ablations disagree on physics.

### 1.2 Code facts at `8344024`

| Fact | Where |
|---|---|
| Each target's occlusion test recomputes every occluder's shadow wedge (`sqrt`, `asin`, `atan2` per target–occluder pair). The target bearing is computed with the same `Mathf.Atan2(delta.y, delta.x) * RAD_TO_DEG` expression in FoV and occlusion. | `OcclusionFilter.cs:131,167`; `FovCalculator.cs:67` |
| Occlusion depth ordering compares **squared** distances (`occluderDistSq >= targetDistSq`). Shadow half-angle and pressure use `.magnitude`. | `OcclusionFilter.cs:38,158`; `PressureEvaluator.cs:60` |
| Candidates arrive in grid-scan order (cell row, cell column, insertion order). That order drives the pressure float sum, the entry order of `VisibleTeammates` / `VisibleOpponents` / `BlindSidePerceivedAgents`, and ball occlusion. | `SpatialHashGrid.cs:124–139`; `PerceptionSystem.cs:375–517` |
| Players are inserted into the perception grid as points (radius 0), so perception queries never return duplicates. Collision queries can. | `MatchEngineConstants.PERCEPTION_GRID_POINT_INSERT_RADIUS = 0f`; `PopulatePerceptionGrid` |
| **No range test runs for agents today.** The 120 m square covers the whole pitch. Only the ball has a distance check. The pitch diagonal is 125.1 m. | `PerceptionSystem.cs:328`; `BallPerceptionEvaluator.cs:66` |
| Pressure sums **all** opponents in the candidate list. #7 §3.6.2 / §4.4.1 specify opponents within `PRESSURE_RADIUS` = 3.0 m. | `PressureEvaluator.cs:47–64` — **`ERR-007-006`, filed Open** |
| Pressure is **not FoV-only**. It also reaches the Decision Tree as pass urgency. #7 §3.6.3's "exactly one use: FoV narrowing" is wrong. | `MatchEngine.cs:3366–3369`; `OptionGenerator.cs:145` — part of `ERR-007-006` |
| Perception's `PressureEvaluator` is a second copy of First Touch #4's rule (`internal`, inclusive `distSq ≤ r²`). | `first-touch/PressureEvaluator.cs:26,53` |
| **#7 §3.3.6 is not implemented as written.** `RecognitionLatencyTracker.ProcessInvisible` keeps recognition confirmed through one invisible heartbeat and returns `bool`. `RunAgentPipeline` ignores the return value and outputs only entities seen this frame, so a player who leaves view disappears from the view immediately. | `RecognitionLatencyTracker.cs:124`; `PerceptionSystem.cs` second pass — **`ERR-007-007`, filed Open** |
| **The shoulder-check path skips occlusion.** #7 §3.4.3 item 2 requires blind-side entities to pass "the same FoV, occlusion, and L_rec checks", but the blind-side loop never calls `OcclusionFilter`. A player behind an opponent's body can be confirmed and copied, at true position, into `BlindSidePerceivedAgents`. | `PerceptionSystem.cs:478–517` — **`ERR-007-008`, filed Open** |
| **Pass execution re-reads the receiver's live state.** For player-targeted passes `PassExecutor.ResolveAimPoint` aims at the receiver's current position. For agent-targeted through balls it uses live position and velocity. An explicit point is honoured only for space-targeted passes with `TargetAgentId = -1`. | `PassExecutor.cs:338`, `557–583` |
| The W4 goalkeeper all-body line-of-sight query (#7 §3.2.7, `ERR-007-005`) runs in `RunMechanicsAI` **before** the perception heartbeat, and again in the 60 Hz Resolve phase. It targets the ball and skips sent-off bodies. | `MatchEngine.cs:3301` vs `3329`; `3574`; `5121`; `OcclusionFilter.cs:89–115` |
| Sent-off players are still inserted into the perception grid each heartbeat, so they remain perception targets, occluders and pressure sources. | `MatchEngine.cs:3384–3393` |
| `HandleForcedRefresh` runs the pipeline between heartbeats. It has no production caller today. | `PerceptionSystem.cs:251–280`; #7 §4.6.2 |
| A perceived agent's position and velocity are ground truth (`ConfidenceScore` = 1.0). #7 §7.1.2 plans Stage 1 position error. | `PerceptionSystem.cs` Step 4+5 |
| Pass options come **only** from `VisibleTeammates`; zero visible teammates means no pass option. | `OptionGenerator.cs:136–177` |
| Perception receives only `Decisions`, `Anticipation`, `TeamId`, `IsHalfTurned`. `SubstitutePlayer` re-projects these but resets no per-slot perception state. | `PlayerAttributeProjection.ToPerception`; `MatchEngine.cs:1622–1650` |
| Team-level AI (pressing, defensive, attacking) reads ground truth, not `FilteredView`. | `MatchEngine.cs` `Fill*Snapshot` (4222–4470) |
| The engine snapshot schema is v24. `MaxSnapshotBytes` = 65,536. #16 mandates a per-tick digest **chain** (`PrevSnapshotDigest`, `ERR_DS_DIGEST_CHAIN_BREAK`). | `MatchEngineConstants.cs:317`; `DeterministicSimConstants.cs:232,371`; #16 §3 |

## 2. Owner decisions (October 14–15, 2026)

| ID | Decision |
|---|---|
| **OD-1** | One shared perception pass per AI heartbeat computes, for every player, the inputs every observer needs: pressure, effective FoV angle, the viewing cone, occlusion and the visible set. Per-player attribute filtering then shapes what reaches each decision tree. |
| **OD-2** | **All players keep the same update cadence** (10 Hz AI heartbeat). Relevance-based or per-player tick-rate variation is rejected as a future maintenance risk. |
| **OD-3** | Memory is a **shared position history plus a per-observer visibility record**. A single last-seen record per pair was rejected: at 10 Hz it adds almost nothing over the current view and cannot hold a path. |
| **OD-4** | Memory must hold **paths**, so that a player can attempt a **blind pass** to a teammate they last saw making a run. |
| **OD-5** | Memory capability **scales continuously with mental attributes**, with no on/off thresholds (consistent with #7 §7.4.1). |
| **OD-6** | Pipeline order becomes **pressure → FoV → visibility (cone, occlusion) → range**. |
| **OD-7** | History length `H` = **30 heartbeats (3.0 s)**, reduced from the v0.1 proposal of 5 s to cut per-tick snapshot hashing. |

## 3. Design

### 3.1 Shared pass — P1 form (digest-identical)

P1 restructures the computation without changing any result. Its constraints are binding:

1. **Query fix lives in `SpatialHashGrid`** (Collision #3 code). For queries whose square is large
   relative to the occupied-cell count, iterate occupied cells inside the square **sorted by cell
   index**. Small-radius queries (collision's hitbox query) keep the original path; the profile's
   over-broad variant made collision slower. Kept in the grid, this is spec-neutral.
   - If perception instead stops calling the grid, #7 §3.0 Step 1 and §4.4.1 ("Perception does
     not implement its own proximity search") must be edited, with an ERR, in the same commit.
2. **Pair table** (directed, per heartbeat, derived, not serialized). For each ordered pair (i, j)
   it stores:
   - squared distance;
   - distance, computed with the same `.magnitude` call as today;
   - bearing i→j;
   - shadow half-angle of j from i.

   Distance, squared distance and shadow half-angle are bit-exact under symmetry (`a−b = −(b−a)` in
   IEEE arithmetic), so they **may** be computed once per unordered pair in P1. Bearings may not.
3. **Candidate order is preserved** everywhere it is observable:
   - the pressure sum;
   - the order of `Visible*` and `BlindSide*` entries;
   - ball occlusion.

   ID-order iteration is a P2 change.
4. **No Euclidean range test is added in P1.** It would change behaviour for corner-to-corner pairs.
5. **Occluders** remain exactly the set used today. The equivalence "all players ≡ within 120 m"
   holds because the square already covers the pitch, not because of geometry. Sent-off players
   stay in the set in P1, as they are today.
6. **Out of scope for the table:**
   - The **W4 goalkeeper query** keeps its own computation. It runs before the heartbeat and at
     60 Hz, so a heartbeat table would be missing or stale.
   - **`HandleForcedRefresh`** must compute its own row from its own captured positions. The API
     must not let it read the heartbeat table.

### 3.2 Shared pass — P2 form (deliberate behaviour changes)

Each item below is a separate, separately measured change (§6):

- **Pressure conformance** (resolves `ERR-007-006`): Euclidean `distSq ≤ PRESSURE_RADIUS²`.
  - Do **not** implement it as "a spatial-hash query at 3 m". On this grid that returns a 7 × 7-cell
    box, admitting opponents up to ~5.7 m away.
  - Reuse First Touch #4's evaluator (expose it, or `InternalsVisibleTo`), or keep the copy and pin
    it to #4's output with a test.
  - Patch #7 §3.6.2, §4.4.1, §4.4.2 and §3.6.3 (pressure's Decision Tree use) in the same commit.
- **OD-6 order with a range test.** The range check must precede the recognition-latency update.
- **ID-order iteration** and **symmetric bearings** (bearing j→i = bearing i→j ± 180°).
- **Sent-off players** stop being targets, occluders and pressure sources. This needs an explicit
  rule, matching how W4 already excludes them.
- **Occlusion on the shoulder-check path** (resolves `ERR-007-008`): blind-side entities pass the
  same occlusion test as forward entities, as #7 §3.4.3 already requires.

### 3.3 Perception history (OD-3, OD-4, OD-7) — P3

Ring buffers, written once per AI heartbeat **after** the shared pass:

| Buffer | Content | Size (H = 30) |
|---|---|---|
| `PositionHistory[slot][agent]` | 2D position + 2D velocity, ground truth, `float` | 22 × 16 B × 30 = 10,560 B |
| `VisibilityHistory[slot][observer]` | 22-bit mask: bit *j* set **iff** agent *j* appears in that heartbeat's built `FilteredView` for this observer (`VisibleTeammates`, `VisibleOpponents` or `BlindSidePerceivedAgents`, so shoulder-check sightings count) | 22 × 4 B × 30 = 2,640 B |
| `SlotStamp[slot]` | heartbeat number written into the slot; a sentinel marks never-filled slots | 30 × 4 B = 120 B |
| cursor | `int` | 4 B |

- **`H` is a compile-time `[FIXED]` constant**, not a `GameplayConfig` `[GT]`, because it sets the
  payload layout.
- **Boundary: `H ≥ W_MAX_hb + 1`, asserted at boot.** The current heartbeat is written into the ring
  before any query, so an `H`-slot ring holds ages `0 … H − 1`. Inclusive retention
  (`age ≤ W_MAX_hb`) therefore needs `H − 1 ≥ W_MAX_hb`; `H ≥ W_MAX_hb` alone would silently drop
  the oldest retained age. At `H` = 30 and the proposed `W_MAX_hb` = 20 the guard holds with nine
  heartbeats of headroom.
- **Per-slot stamps, not one stamp**, so sample ages stay exact after a mid-buffer restore and
  whenever a heartbeat is skipped (whether the AI phase ever skips during stoppages is unverified;
  see the §5 measurement plan).
- **Reset rules** must be specified (OQ-10). Today an incoming substitute would inherit the outgoing
  player's memory row, and everyone's memory of that slot. Sent-off players and kickoff resets also
  need rules.
- Including the ball is OQ-6.

### 3.4 Memory query and invariants — P3

`QueryMemory(observer, target, now)` returns the samples `(age, position, velocity)` from slots
with a valid stamp, `age_hb ≤ W_hb(observer)`, and the observer's bit for `target` set, newest first.

- **M-1 — no leakage.** The mask bit is set **iff** the target was in that heartbeat's built
  `FilteredView` for that observer. The test's oracle must be the built `FilteredView`, not internal
  flags: a target in the cone but still within recognition latency, or occluded, must never be
  returned.
  - **M-1 is only as sound as the view it copies.** Today the shoulder-check path can place an
    occluded player in `BlindSidePerceivedAgents` (`ERR-007-008`), and copying that view into memory
    would preserve the leak. Its repair (P2d) is therefore a **prerequisite** for E6 and P3.
- **M-2 — precision.** Returned values are never more precise than what the observer perceived at
  the sample frame. Today perceived equals true, so storing ground truth is equivalent. Once #7
  §7.1.2 adds position error, the history must store the perceived value (or an equivalent), or
  memory would be more accurate than perception.
- **M-3 — window bound.** `W_hb(observer) ≤ H − 1` for every attribute value, asserted against the
  constants (equivalently `H ≥ W_MAX_hb + 1`, §3.3).
- **M-4 — deterministic and RNG-free.**
- **M-5 — current view unchanged.** Memory is a separate channel. It is handed to #8 **by value**
  (a remembered-agents block alongside `FilteredView`), per #7 §3.0 Step 7, not as a live handle.
- **M-6 — mirrored.** Every geometry fixture has an away-team twin (ERR-008-002 pattern).

### 3.5 Attribute scaling (OD-5) — proposed, uncalibrated

Which attribute plays which role is **OQ-1**. Proposal:

- **Retention window** from `Concentration` (C, 1–20), as an integer number of heartbeats so float
  rounding cannot move a boundary:
  `W_hb(C) = W_MIN_hb + ((C − 1) × (W_MAX_hb − W_MIN_hb)) / 19` (integer division), with
  `W_MIN_hb` = 5 and `W_MAX_hb` = 20, i.e. 0.5–2.0 s. These are `[GT]` and **not established**.
  Football scanning studies measure head-turn frequency, not how long a player retains a specific
  teammate's position, so they do not set this range. The range must come from the
  observation-age measurement in §5.
- **Path projection, unbiased.** `P_proj = P_last + V_last × Δt`, with `Δt` the sample age in
  seconds, positions in metres and velocities in m/s.
  - Anticipation sets the **uncertainty**, not a systematic shortfall:
    `σ(Δt, A) = σ_RATE × Δt × (1 − 0.7 × (A − 1) / 19)`, in metres. `σ_RATE` is `[GT]`, ~1.0 m/s
    proposed.
  - v0.2 reused #7 §7.1.3's ball scalar `S(A)`, which under-projects by up to 70%: a runner at
    8 m/s seen 1.5 s ago lands 3.6 m along instead of 12 m. That is withdrawn.
  - Projection is capped at #7 §7.1.3's `T_PREDICT_MAX` (~1.5 s) unless the #7 amendment
    deliberately reconciles the two.
- **Memory confidence**: `c = 1f − (float)age_hb / W_hb(C)`, range 0–1. The division is
  **fractional**: both operands are integer heartbeat counts, and a literal integer translation
  would give `c = 1` for every retained sample, then drop straight to 0 at the boundary. Thresholds
  belong to the consumer (#7 §7.4.1).
- **Vision** governs blind-pass willingness and precision in #8 (§3.6).

**Worked example.** A midfielder with C = 15 and A = 12 last saw a teammate 10 heartbeats (1.0 s)
ago at (60.0, 30.0) m, moving at (4.0, 0.0) m/s.

- `W_hb` = 5 + (14 × 15) / 19 = 5 + 11 = **16** heartbeats (1.6 s), so the sample is retained.
- `P_proj` = (60.0 + 4.0 × 1.0, 30.0) = **(64.0, 30.0) m**.
- `σ` = 1.0 × 1.0 × (1 − 0.7 × 11/19) = **0.595 m**.
- `c` = 1 − 10/16 = **0.375**.

If the run bent or stopped, the projection is wrong by more than σ. That is the intended cost of
single-sample extrapolation. OQ-11 asks whether #8 should use the multi-sample path.

Plumbing: `Concentration` (and `Vision` if #8 consumes it through perception) is added to
`PlayerAttributeProjection.ToPerception`, so substitution re-projects it. The `_perceptionAttrs`
exclusion proof in `SerializeWorldState` is extended.

### 3.6 Consumers — P4

- **Decision Tree (#8), the blind pass.**
  - Pass candidates from **remembered** teammates, carrying projected position, σ and `c`.
  - A utility penalty that grows as `c` falls and σ grows, modulated by `Vision`.
  - Execution against the **projected** receiver point.
  - **Prerequisite: a Pass Mechanics #5 contract for that.** The ordinary executor cannot do it
    today. `ResolveAimPoint` overrides the aim with the receiver's live state for player-targeted
    passes and agent-targeted through balls, and a space-targeted pass (`TargetAgentId = -1`) drops
    the receiver's identity. P4 needs a defined request shape carrying **both** the projected aim
    point **and** the intended receiver's identity, with the executor honouring the point. That is a
    #5 amendment, approved alongside the #8 amendment. Required test: moving the unseen receiver
    after the decision must not change the aim point.
  - Opponents' remembered paths feed interception risk.
  - A blind pass in flight carries cross-tick state (projected receiver point, blind flag). That
    belongs in serialized Decision Tree / pass-executor state, the same hazard class as
    `_passInFlightReceiverId` (ERR-012-011).
- **Team-level AI** keeps reading ground truth (OQ-5).
- **Subsumable mechanisms:** the ball staleness model and §7.1.3 ball prediction (OQ-6). The
  §3.3.6 expiry is subsumable only after its own ERR resolves the spec/code mismatch (OQ-7).

## 4. Determinism and snapshot

- **One schema revision for P3 + P4** if they land together (§6). Two are needed only if separately
  landed versions expose different layouts.
- The history is written as a trailing block on the next free `SNAPSHOT_SCHEMA_VERSION` after v24,
  allocated from the landed tree per roadmap §5. Never reserve a version by calendar. Requirements:
  - exact `float` bits;
  - symmetric writer and reader;
  - a version pin and a single-field digest probe;
  - a save → restore → tick-on byte-equality test, including a restore mid-buffer;
  - the `snapshot-schema-bump` procedure.
- **Derived state is not serialized:** the pair table, pressure, FoV and current masks. A
  mid-match save/restore must reproduce the uninterrupted run's digests, which proves this.
- **Size.** About +13.3 KB per tick on a 35,252 B payload. That totals ~48.6 KB plus the event
  ledger's peak against `MaxSnapshotBytes` = 65,536. The peak must be measured (§5).
- **Cost.** About 10 s/match more by linear extrapolation. The digest part scales linearly with
  bytes; serialization may not. It must be measured (§5).
- **#16 digest-chain decision** (to be registered under the next free roadmap decision id; v0.1–v0.2
  called it "D-16", which collides with nothing yet but is unregistered).
  - Skipping per-tick digests is not permitted under current #16. Making them on-demand means a
    #16 amendment plus codec and save-format changes, because each record carries
    `PrevSnapshotDigest` and the codec enforces the chain.
  - A forced full-chain audit mode must remain, since P1's own acceptance proof uses the per-tick
    chain.
  - This decision should precede P3. Otherwise memory consumes much of the P1 gain.

## 5. Measurement plan (before the behaviour changes)

| # | Measurement | Gates | Notes |
|---|---|---|---|
| E1 | **Query sequence differential.** The old full-square scan kept as a test-only reference. Assert the **complete returned sequence, including duplicates**, is identical across a few thousand SplitMix64-seeded configurations: co-located agents, squares clipped at every edge, off-pitch and clamped positions, multi-cell (radius > 0) inserts, 21 and 20 agents. | P1a | Permanent lock. Verify it can fail: remove the sort and confirm red. |
| E2 | **Full-match digest identity, per tick.** Old and new **per-tick digest chains** compared within each runtime, over the **six frozen W8 seeds** (`w8-stage-a-preregistration.md:7`; keeper option on, default squads). Plus at least one configured-squad, keeper-option-off seed and one seed with a sending-off. Both baseline and candidate runs on the pinned Unity host as well as Linux. | P1a, P1c | Landing evidence, not a permanent lock (pinned digests break on the next behaviour change). |
| E3 | **Allocation and digest identity of the hashing fix.** Identical digest bytes and identical preimage and validation behaviour. Steady-state allocation measured after warm-up on .NET **and** Unity. | P1b | `IncrementalHash.GetHashAndReset()` still allocates the result. Zero allocation needs a reused hasher writing into a pre-allocated buffer; Unity Mono support must be checked. |
| E4 | **Function-level perception cost** via accumulating Stopwatch/ProfilerMarker scopes around FoV, occlusion, latency, shoulder checks and ball, on the post-P1a build. Not 100 Hz sampling. | P1c | P1c proceeds only if a **relative** threshold set after this measurement is met. It weighs percentage of match time saved, allocation and maintenance cost; there is no fixed seconds cutoff. |
| E5 | **Unity-host speed** pre/post P1a with `MatchEngineCapstonePerfHarnessTests` (`TD_PERF_RUN_COUNT`). | P1a close-out | Shifts the FR-PO-052 baseline. **Done v0.9:** p50 −63.5%, p99 −70.2%; baseline re-certified. |
| E6 | **Observation ages at decision time.** At each on-ball decision, for each teammate and opponent: whether they are in view, and the age of the observer's most recent sighting. Plus the distribution of not-seen gaps per pair. | OD-5 ranges, P3 | Premise check: if teammates are nearly always in view, memory is inert; if ages usually exceed `W`, memory is empty when needed. Take it after the pressure fix, or both before and after. |
| E7 | **Pressure fix effect.** Distribution of pressure scalar, effective FoV and DT pass urgency, current rule vs 3 m rule. | P2a | Offline replay gives shape; a live run gives the value. |
| E8 | **Pass outcome diagnostic**, definitions fixed **before** collection (below). | P4 | Pass events have no producer today (#37 §1.4). |
| E9 | **P3 snapshot cost and headroom.** A dummy 13.3 KB block in a scratch build (three runs), and the peak `BytesWritten` over a full match. | P3 | Replaces the linear estimate. |

**E8 pass-outcome definitions.** Each attempt is one episode with **exactly one terminal outcome**,
so the outcome counts sum to the attempt count.

- **Attempt:** the CONTACT of a PASS action by passer *P*, with intended receiver *R* (or, for a
  space-targeted pass, the intended target point plus *R* if one was named).
- **Non-terminal events, recorded on the episode but never ending it:**
  - **deflection:** any touch by any player that does not give that player control, recorded with
    the toucher's team;
  - the receiver-in-view-at-decision flag, the blind-pass flag, and the pass bearing relative to
    *P*'s facing.
- **Terminal outcomes, the first of which ends the episode:**

| Outcome | Condition |
|---|---|
| **Completed** | *R* gains control, or makes a deliberate action contact (pass, shot, clearance) |
| **Completed to another teammate** | A teammate other than *R*, including *P*, gains control or makes a deliberate action contact first. Reported separately, never folded into Completed |
| **Intercepted** | An opponent gains control or makes a deliberate action contact first |
| **Out of play** | The ball leaves the field before any control, recorded with the last toucher's team |
| **Unresolved** | A whistle stoppage, the match end, or `PASS_EPISODE_TIMEOUT` heartbeats without any terminal event. The timeout value is fixed with the instrument before collection |

- **Rates:** completion rate = Completed / attempts. All five outcomes and the deflection counts
  are reported per seed, never pooled-only.
- **Overlap:** a new attempt cannot start while an episode is open. A deliberate PASS contact by a
  teammate ends the open episode under the rows above, then opens the next one.

## 6. Landing plan

| Phase | Content | Results change? | Spec work | Gate |
|---|---|---|---|---|
| **P1a** | Order-preserving query fix inside `SpatialHashGrid`, radius-gated — **LANDED v0.6**; Unity compile done v0.7; E5 done v0.9 | No | None | E1, E2, E5; Unity compile |
| **P1b** | Allocation-free snapshot digest — **LANDED v0.6**; Unity allocation leg of E3 passed v0.7 | No | None (restores `RunTick`'s stated zero-allocation contract) | E3 |
| **P1c** | Directed pair table; shared bearing; optional symmetric distance and half-angle | No on .NET 8; rounding-level on Unity Mono, player pipeline only (v0.12, v0.13) | None | E4 threshold met; E2 (Unity divergence owner-accepted, v0.12) |
| **ERR** | `ERR-007-007`: #7 §3.3.6 spec/code mismatch; decide which side is right | Depends on resolution | Spec + code together | Owner call |
| **P2a** | Pressure conformance (3 m Euclidean), reuse of #4's evaluator, §3.6.3 fix | **Yes** | Resolves `ERR-007-006`: #7 §3.6.2/§4.4.1/§4.4.2/§3.6.3 | E7; outside W8 windows |
| **P2b** | OD-6 order with range test; sent-off exclusion | **Yes** | #7 §3.0 edit | measured separately from P2a |
| **P2c** | ID-order iteration; symmetric bearings | **Yes** | #7 §3.0 note | measured separately |
| **P2d** | Occlusion applied on the shoulder-check path | **Yes** | Resolves `ERR-007-008` (code only; the spec is already correct) | Regression test proven red pre-fix; outside W8 windows; **before E6 and P3** |
| **P3 + P4** | History, memory query, attribute plumbing, blind pass, remembered-opponent risk; **one** schema revision | **Yes** | #7 memory amendment, #8 blind-pass amendment **and** #5 projected-aim contract, all approved before code; #16 digest-chain decision first; P2d landed | E6, E8, E9; goal rate and pass completion must not move in the wrong direction beyond noise |

Blast radius for P2–P4:
- the A4a corpus and fit (KD-8);
- W8 baselines;
- scenarios with hard-coded tick windows or per-90 bands;
- the FR-PO-052 baseline;
- the Decision Tree via pass urgency (P2a).

P4 acceptance asserts outcomes, not that a candidate exists (ERR-030-014 trap):
- blind passes occur;
- their completion is monotone in Vision and Concentration in a paired-attribute scenario;
- aggregate pass completion and goals per match stay within noise.

## 7. Open questions

| ID | Question |
|---|---|
| OQ-1 | Attribute roles: Concentration → retention, Anticipation → projection uncertainty, Vision → blind-pass use? |
| OQ-2 | `W_MIN`/`W_MAX`: owner values, or derived from E6? (`H` = 30 heartbeats is decided; any `W_MAX_hb` must satisfy `H ≥ W_MAX_hb + 1`.) |
| OQ-3 | Should a remembered target reappearing near its projection get shortened recognition latency? |
| OQ-4 | Should pressure narrow FoV, and raise pass urgency, for players **off** the ball? |
| OQ-5 | Should team-level AI consume perception and memory instead of ground truth? |
| OQ-6 | Should the ball join the shared history (absorbing §3.5.2 staleness and §7.1.3)? |
| OQ-7 | §3.3.6 (`ERR-007-007`): is the spec (keep a just-lost entity for one tick) or the code (drop immediately) right? |
| OQ-8 | With #7 §7.1.2 position error, what exactly does the history store to satisfy M-2? |
| OQ-9 | Teammate occlusion (#7 §7.1.1) changes masks and therefore memory: before or after P3? |
| OQ-10 | Memory reset rules for substitution, sending-off and kickoff. |
| OQ-11 | Does #8 use the multi-sample path (curved runs), or only the newest sample? |
| OQ-12 | ~~Can Pass Mechanics #5 execute a teammate pass to a projected point?~~ **Answered in v0.4: no.** The executor overrides the aim with live receiver state, so P4 needs a #5 contract (§3.6). Remaining question: the shape of that contract. |
| OQ-13 | P2–P4 placement: inside PM-2 (D-08) or after PM-2 (new registered decision)? |

## 8. Risks

- **Ground-truth leakage** through memory (M-1) or precision (M-2). One missed check silently makes
  players omniscient.
- **Snapshot growth** consumes the P1 gain if the #16 decision is not taken first.
- **Attribution loss** if behaviour changes are bundled. P2 is split into P2a–P2d for this reason.
- **Unmeasured premise.** If E6 shows teammates are nearly always in view at decision time, P3–P4
  change little and should be re-scoped.
- **Direction of effect on goal rate is unpredicted** (currently ~12 per match on the profiled seed
  against ~2.7 in football). Blind passes may raise it; remembered-opponent risk may lower it.

## Version History

| Version | Date | Change |
|---|---|---|
| v0.13 | December 10, 2026 | **P1c review fixes (Codex review of PR #580), re-verified on the pinned host.** (1) `FovCalculator.ComputeAngularSeparationDeg` and `OcclusionFilter.IsOccludedCore` return to main's inline bodies, byte for byte, so ball field of view, ball occlusion and `KeeperPerceptionGate` evaluate exactly as before P1c under Unity's Mono; only the player pipeline reads the cache. The v0.12 instrumented run compared player targets only, so this removes that gap by construction. (2) Four tests drive `PerceptionSystem` through a move between a heartbeat and `HandleForcedRefresh`; all four fail if the cache is not rebuilt on a forced refresh. The P1c unit lock now requires agreement within 0.001° on Unity and exact bits on .NET 8: with the inline function restored, the editor's Mono differs from the cached value by 1 ulp, which the lock caught at `f0aa983f`. Pinned host: compile clean at `f0aa983f` and `b7509699`; EditMode `MatchEngine.Tests` 1,148 passed / 0 failed, `PerceptionSystem.Tests` 59 passed / 0 failed at `b7509699`; E2 at `f0aa983f` identical at every tick to the v0.12 head on all eight matches, so the comparison with base is unchanged (7 of 8 identical). Evidence: [`evidence/host-p1c-20261210/README.md`](evidence/host-p1c-20261210/README.md), section "Review fixes". |
| v0.12 | December 10, 2026 | **P1c E2 on the pinned host: deterministic, not digest-identical; owner accepted.** Unity 6000.4.9f1, batch mode, per-tick digest chains for the eight E2 matches (six frozen W8 seeds, two configured-squad seeds), base `7844594` against P1c. **7 of 8 identical at every tick.** W8 seed `000000005A5A5A5A` diverges at tick 227,916 (heartbeat 37,986, about minute 63) and does not reconverge. Base reproduced itself for all 324,000 ticks on that seed, and P1c reproduced itself on all six W8 seeds, so both arms are deterministic. **Cause, from a scratch instrumented run:** the P1c cache stores bearings, squared distances and shadow half-angles as `float`, which rounds them, while Unity's Mono kept base's inline values at higher precision. Field-of-view separations differed in the last bits on 8.7 million checks in that match, and one decision flipped: observer 17, target 1, where P1c's separation equalled the half-angle exactly (82.37567°, inside) and base's was one ulp outside. .NET 8 rounds to `float` at each step, so Linux stays identical. Unity throughput: about 103.5 → 94 s per match (−9%), against −29.5% on Linux. **Owner decision, December 10, 2026:** accept the rounding-level divergence on Unity, since the result is deterministic and base's own Unity values depended on Mono's precision. The "bit-identical" claims in `FovCalculator.cs` v1.3 and `PerceptionSystem.cs` v1.8 are corrected (comments only). Evidence: [host-p1c-20261210](evidence/host-p1c-20261210/README.md). |
| v0.11 | December 9, 2026 | **P1c timing re-measured (matched A/B); merge held.** Matched A/B, December 9, 2026 (later): the same uninstrumented harness built once against `7844594` and once against `0763de2`, one full 324,000-tick match per run, one process at a time, order rotated (A-B, B-A, A-B), Linux .NET 8, 4 vCPU, non-certifying, seed `9E3779B97F4A7C15`, configured squads. Base 48.8 / 49.1 / 50.2 s (median 49.1); candidate 34.1 / 34.6 / 34.6 s (median 34.6); **−29.5% at the median**, spread ≈3% within each arm; all six ended on digest `A3AFA644…15B6`. This supersedes the earlier 51.3 → 38.8 s (−24%), which compared two unmatched single runs taken at different times in a busy session. Pinned-host compile, EditMode, per-tick digest comparison against `7844594` and a matched timing capture are owed before merge (external review). |
| v0.10 | December 9, 2026 | **E4 measured; P1c landed (per-observer row, no symmetric table).** E4 used Stopwatch scopes in a scratch worktree, not sampling: a 100 Hz `dotnet-trace` profile put ~33% of the match in `memmove`, but a micro-benchmark shows the 35.6 KB copy costs 1.2 µs and the SHA-256 ~29 µs, so the sampler was charging native OpenSSL time to the wrong frame. At `7844594` (Linux .NET 8, seed `9E3779B97F4A7C15`, configured squads, 51.3 s/match): perception `OnHeartbeat` 20.0 s. Within it: FoV loop 16.0 s (occlusion 5.2 s over 11.9 M calls; the rest is the two `atan2` per target in `ComputeAngularSeparationDeg`), shoulder/blind side 3.8 s (up to four `atan2` per non-visible candidate), ball 0.8 s, query + dedup 0.5 s, pressure 0.2 s. **Threshold:** §5 left E4's relative threshold to be set after the measurement, and no one set it in advance. The decision to proceed was taken on the measured share (perception ≈ 38% of the match, about 70% of it recomputed per-pair trigonometry) and is open to review. **Form landed:** one row per observer, not the directed pair table. At the start of each `RunAgentPipeline` call the bearing, squared distance and shadow half-angle to all 22 agents are written to three scratch arrays (`_bearingDeg`, `_distSq`, `_shadowHalfAngleDeg`), using `FovCalculator.ComputeBearingDeg` / `ComputeFacingAngleDeg` / `SeparationFromBearingDeg` (split out of `ComputeAngularSeparationDeg`) and `OcclusionFilter.ComputeShadowHalfAngleDeg`. `OcclusionFilter.IsOccludedPrecomputed` reads them, with the cone test shared through `ShadowCovers`. Candidate order, filters and depth test are unchanged, and the arrays are derived scratch, not snapshot state. The symmetric half of the pair table was not built: the row already removes the O(N³) term, and symmetry would need a second argument that `atan2(−y, −x)` relates exactly to `atan2(y, x)`. **E2 (Linux only):** identical final chained digests on the six frozen W8 seeds (keeper option on) and two configured-squad seeds (keeper option off). **51.3 → 38.8 s/match.** Lock: `PerceptionGeometryCacheTests` (400 SplitMix64 layouts, half congested; red with the team filter removed). **Not done:** pinned-host Unity compile, EditMode, and E2 under Mono, where bit identity of floats cached in arrays versus locals is the risk to check; FR-PO-052 re-capture. |
| v0.9 | December 4, 2026 | **E5 done; FR-PO-052 re-baselined.** On the pinned host, batch mode, `MatchEngineCapstonePerfHarnessTests` at `TD_PERF_RUN_COUNT=100` (60,000 timed ticks per run), interleaved with the arm order rotated: J-05's merge `642294d1` against its first parent `2f885808`, the same match behaviour, p50 0.6146 → 0.2244 ms (−63.5%) and p99 2.7328 → 0.8132 ms (−70.2%) (medians of 6 and 3 runs). Main `1ba25e03` is within noise of the merge (p50 +2.5%, p99 −0.8%). The new certified capture is p50 0.2328 / p99 0.8310 ms (`kickoff-multi-second.cert.md` v1.3). Two findings for the record: the July-certified commit rebuilt today reads p50 +11.0% / p99 +3.7% against its own certified numbers, and a single capture's p99 spans −11% to +24% across six runs, so a +5% FR-PO-031 comparison needs a same-session control (new open issue `fr-po-031-band-inside-host-noise`). Pre-J-05 was 16% slower at p50 than the July commit: per-tick cost added between July and October, which J-05 more than removed. Evidence `docs/tracking/evidence/host-e5-1ba25e03-20261204/`. |
| v0.8 | October 30, 2026 | **J-05 development-player re-measure** at PR #520's merged head `05898cd0` (main with #518): Unity compile clean and EditMode 554 passed / 0 failed (the P1a/P1b fixtures included); in the Mono development player the 10× rung delivered 601–602 sim ticks/s in all six #520 sessions against 468–557 for a same-session `main` control, with 1× at 60 and worst p99 10.88 ms. E5 (`MatchEngineCapstonePerfHarnessTests`, FR-PO-052 baseline) is still not run. Evidence `docs/tracking/evidence/host-05898cd0-20261030/`; record `p5b-real-client-acceptance.md` v0.14 §18. |
| v0.7 | October 28, 2026 | **Pinned-host Unity verification of P1a + P1b** at PR #520 head `01a5fcdc`, after main (#519) was merged in. Full-import compile in Unity 6000.4.9f1: 0 `error CS`, 75 assemblies. EditMode, NUnit 3.5: `SnapshotDigestBackendTests` 4/4. That covers CNG active under Unity's Mono on Windows, and `Encode_SteadyState_AllocatesNothing` with Unity's `Is.Not.AllocatingGCMemory()` recorder, which is the Unity allocation leg of E3. `SpatialHashGridQueryOrderTests` 2/2 and `MatchEngineSnapshotDigestReferenceTests` 1/1 (900 ticks). The full DeterministicSim, CollisionSystem and ClientApp assemblies passed 309, with 0 failed and 12 ignored by attribute. Evidence `docs/tracking/evidence/host-01a5fcdc-20261028/`. **Still open:** the dev-player 10× re-measure (part of the Gate-J B8/B10 re-capture) and E5, the FR-PO-052 re-baseline. |
| v0.6 | October 21, 2026 | **P1a and P1b landed** as Gate-J finding J-05 (the owner's "make 10× really 10×"). P1a: `SpatialHashGrid` v1.6 — square clamped to the grid; a square covering more cells than are occupied walks the occupied list insertion-sorted into row-major order (the gate is box cells > occupied cells rather than the profile's 4× variant; collision's 3 × 3 query stays dense). P1b: `SnapshotCodec` v1.4 hashes one reused contiguous preimage through new `CngSha256` (Windows CNG, known-answer-gated) or a reused managed SHA-256. **Finding not in v0.5:** on Unity's Mono, `SHA256.Create()` is pure-managed `SHA256Managed`, so the digest was ~1.9 ms of a ~3.2 ms tick — removing the allocation alone would not have fixed J-05; the hash backend was the lever. **E1:** 18,000 seeded queries identical in order and duplicates; red with the sort removed. **E2 (Windows .NET 8 only):** six frozen W8 seeds + S0 demo, full matches, old vs new final chained digests and scorelines identical (`5A5A5A5A` has a sending-off); pinned-Unity leg not run. **E3:** independent-preimage digest equality across a chain and padding boundaries; steady-state `Encode` 0 B (.NET); Unity native-recorder leg pending. **Throughput:** Mono scratch harness 311 → 908 ticks/s (quiet run), 495–511 → 1,306–1,391 ticks per CPU-second; .NET S0 benchmark 1,697 → 2,803 ticks per CPU-second, paced 10× 398 → 590–600 delivered. E5 (FR-PO-052 baseline) not run. |
| v0.5 | October 15, 2026 | Second review round on PR #508. **History boundary corrected:** an `H`-slot ring with the current heartbeat written holds ages `0 … H − 1`, so inclusive retention needs `H ≥ W_MAX_hb + 1` (v0.2–v0.4 stated `H ≥ W_MAX`, which would drop the oldest retained age). The proposed 30 / 20 values satisfy it. M-3 and OQ-2 restated to match. **E8 pass outcomes made unambiguous:** deflection is non-terminal; every attempt has exactly one terminal outcome (Completed, Completed to another teammate, Intercepted, Out of play, Unresolved); deliberate action contacts count as gaining control; overlap rule stated. |
| v0.4 | October 15, 2026 | Review of v0.3 in PR #508 (external review plus automated review). **`ERR-007-006` / `-007` / `-008` filed Open** (`spec-error-log.md` v2.78) rather than left as candidates. New fact: the shoulder-check path skips occlusion (`ERR-007-008`), so M-1, which copies the built view, would preserve that leak; repair scheduled as **P2d**, before E6 and P3. OQ-12 answered: `PassExecutor.ResolveAimPoint` overrides a projected point with live receiver state, so P4 requires a **#5 contract** carrying the projected aim and the receiver's identity, plus a test that unseen receiver movement cannot change the aim. Confidence formula made explicitly fractional (`1f − (float)age_hb / W_hb`). |
| v0.3 | October 15, 2026 | Revised after review: advisory council (integrity and evidence) on v0.2, and an external review of the council synthesis. **Corrections:** W4 keeper query excluded from the pair table; squared distances stored; candidate order preserved in P1; no range test in P1; forced refresh computes its own row; query fix located in `SpatialHashGrid` (spec-neutral); pressure also feeds DT urgency; §3.3.6 recorded as an unimplemented spec rule (ERR candidate); D-05 does not govern this work (D-08 or a new decision does); "D-16" marked unregistered and its scope corrected (chain redefinition, audit mode kept); one schema revision if P3 + P4 land together; scanning research no longer cited as setting memory range; fixed seconds cutoff replaced by a relative threshold; hashing fix requires measured zero allocation on both runtimes. **Design changes:** P3 and P4 merged, behind approved #7 and #8 amendments; P2 split into P2a–P2c; per-slot stamps; `H` `[FIXED]`; integer heartbeat window; unbiased projection with Anticipation-scaled uncertainty (replacing the `S(A)` shortfall), capped at `T_PREDICT_MAX`; mask defined by the built `FilteredView` including shoulder checks; M-2 precision invariant; measurement plan E1–E9; motivation narrowed (not C1 parity). |
| v0.2 | October 15, 2026 | Owner decision: history buffer `H` reduced from 50 to 30 frames (5.0 → 3.0 s) to cut per-tick snapshot hashing. History size ≈ 22 KB → 13.2 KB per tick (+~63% → +~37% payload); estimated P3 snapshot cost ≈ 15–17 → ≈ 10 s/match (linear extrapolation, unmeasured). Constraint `H` ≥ `W_MAX` stated. |
| v0.1 | October 15, 2026 | Created: owner decisions OD-1–OD-6 recorded; shared pass, history/memory, attribute scaling, snapshot impact, landing phases P1–P4 and open questions drafted. Not yet reviewed (`/advisor` pending). |
