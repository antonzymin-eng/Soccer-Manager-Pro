// File:     src/collision-system/CollisionSystem.cs
// Modified: 2026-12-17 [v1.15] (ERR-003-012: document the Stage 0 stumble scratch output)
// Modified: 2026-12-14  [v1.14] (LastPassTruncated only when a candidate pair stays unexamined; read-only rescan)
// Modified: 2026-12-12  [v1.13] (collision trace seam: off-by-default per-pair contact records, pass truncation flag, examined-pair set; ERR-003-011 onset citation)
// Modified: 2026-10-16 (owner-approved re-handling fix)
// Created:  2026-05-25
// Modified: 2026-09-22  [v1.11] (W3 review: canonical min/max ordering for read-only observation events; feed non-authoritative for W3 membership)
// Modified: 2026-09-22  [v1.10] (W3: read-only same-frame AGENT_BALL candidate publication; physical response stays in UpdateCollisions/Resolve)
 // Modified: 2026-09-11  [v1.9] (W4: transient applied-deflection feedback; CollisionEvent ABI unchanged)
// Author:   —
// Spec:     Collision System #3 §3.4.1, §4.1.3, §4.4.4, Code Standards #20
// Purpose:  Main collision system — orchestrates spatial hash, narrow phase, and response.
//           Call UpdateCollisions() once per 60 Hz frame after Agent Movement and Ball Physics.

using System;
using System.Collections.Generic;

using UnityEngine;
using Unity.Profiling;

using TacticalDirector.AgentMovement;
using TacticalDirector.BallPhysics;

namespace TacticalDirector.CollisionSystem
{
    /// <summary>
    /// Frame orchestrator for collision detection and response.
    /// Zero heap allocations per frame after construction. Collision System #3 §3.4.1.
    /// Not thread-safe; single-threaded execution only.
    /// </summary>
    public sealed class CollisionSystem
    {
        private static readonly ProfilerMarker s_updateMarker =
            new ProfilerMarker("CollisionSystem.Update");

        private readonly SpatialHashGrid _spatialHash;
        private CollisionPairBitfield _processedPairs;
        private DeterministicRNG _rng;

        // Contact-ONSET tracking (FR-07 as amended by ERR-003-011; §3.4.1 — see the AGENT_AGENT emit
        // gate in ProcessAgentAgent). Onset is defined over consecutive EXECUTED passes: a pair emits
        // when it is recorded on this pass and was not recorded on the previous executed pass, so a
        // pair skipped (both grounded) or not reached (MaxCollisionPairs) re-emits while overlapping.
        // These are the ONLY cross-tick fields in this class, so they are the whole of its
        // serializable state (CaptureContactState).
        private CollisionPairBitfield _contactPairsThisTick;
        private CollisionPairBitfield _contactPairsPrevTick;

        private readonly CollisionEvent[] _eventBuffer;
        private int _eventCount;

        // Collision trace seam (observation only; off by default). Never serialized and never read
        // by simulation code: enabling it changes no outcome, RNG draw or digest.
        private bool _isContactRecording;
        private AgentAgentContactRecord[] _contactRecords;
        private int _contactRecordCount;

        // Parallel output arrays — caller allocates once and passes each frame.
        // Indexed by agent index (0–21).
        private readonly Vector3[] _pendingVelocityImpulse;
        private readonly Vector3[] _pendingPositionCorrection;
        private readonly bool[] _pendingGrounded;
        private readonly bool[] _pendingStumble;
        private readonly float[] _pendingImpactForce;

        // Per-frame agent physical snapshot cache — populated once per frame in the insert pass
        // and reused by the broad-phase and narrow-phase loops (avoids 3× recomputation per agent).
        private readonly AgentPhysicalProperties[] _snapshots;
        private readonly bool[] _snapshotValid;

        /// <summary>
        /// Constructs the system with pre-allocated buffers. Call once per match.
        /// </summary>
        /// <param name="agentCapacity">Number of agents. MUST equal SpatialHashConstants.AgentCapacity —
        /// the CollisionPairBitfield virtual-slot layout (ball mapped to BallVirtualIndex = AgentCapacity)
        /// and the 256-bit bitfield budget assume this binding.</param>
        /// <exception cref="ArgumentException">Thrown when agentCapacity does not match the bitfield slot layout.</exception>
        public CollisionSystem(int agentCapacity = 22) // default = SpatialHashConstants.AgentCapacity; literal required for default param
        {
            if (agentCapacity != SpatialHashConstants.AgentCapacity)
            {
                throw new ArgumentException(
                    $"agentCapacity ({agentCapacity}) must equal SpatialHashConstants.AgentCapacity " +
                    $"({SpatialHashConstants.AgentCapacity}); CollisionPairBitfield slot layout is wired " +
                    $"to BallVirtualIndex = AgentCapacity.",
                    nameof(agentCapacity));
            }
            if (SpatialHashConstants.BallVirtualIndex != SpatialHashConstants.AgentCapacity)
            {
                throw new InvalidOperationException(
                    $"SpatialHashConstants invariant violated: BallVirtualIndex " +
                    $"({SpatialHashConstants.BallVirtualIndex}) must equal AgentCapacity " +
                    $"({SpatialHashConstants.AgentCapacity}). See CollisionPairBitfield pair-index formula.");
            }

            _spatialHash = new SpatialHashGrid();
            _processedPairs = new CollisionPairBitfield();
            _eventBuffer = new CollisionEvent[SpatialHashConstants.MaxCollisionPairs];

            int n = agentCapacity;
            _pendingVelocityImpulse = new Vector3[n];
            _pendingPositionCorrection = new Vector3[n];
            _pendingGrounded = new bool[n];
            _pendingStumble = new bool[n];
            _pendingImpactForce = new float[n];
            _snapshots = new AgentPhysicalProperties[n];
            _snapshotValid = new bool[n];
        }

        /// <summary>Per-call scratch: agents whose confirmed contact applied a ball response.
        /// Reset before every UpdateCollisions; never inferred from coarse observation contacts.</summary>
        public uint AppliedBallTouchMask { get; private set; }

        /// <summary>
        /// True when the last <see cref="UpdateCollisions"/> call stopped its pair loop at the
        /// MaxCollisionPairs ceiling while at least one broad-phase candidate pair was still
        /// unexamined. Reaching the ceiling on the final candidate is not a truncation. Per-call output.
        /// </summary>
        public bool LastPassTruncated { get; private set; }

        /// <summary>True while per-pair contact recording is enabled (collision trace seam).</summary>
        public bool IsContactRecording => _isContactRecording;

        /// <summary>
        /// Enables or disables per-pair contact recording (collision trace seam). Off by default.
        /// The record buffer is allocated on first enable, never on the frame path. Recording is
        /// observation only: it changes no response, RNG draw, event or serialized state.
        /// </summary>
        public void SetContactRecording(bool enabled)
        {
            if (enabled && _contactRecords == null)
            {
                _contactRecords = new AgentAgentContactRecord[MaxAgentPairs];
            }
            _isContactRecording = enabled;
            _contactRecordCount = 0;
        }

        /// <summary>Number of agent-agent records written by the last pass while recording.</summary>
        public int ContactRecordCount => _contactRecordCount;

        /// <summary>Returns the record at <paramref name="index"/> from the last pass.</summary>
        /// <exception cref="ArgumentOutOfRangeException">Index outside [0, ContactRecordCount).</exception>
        public AgentAgentContactRecord GetContactRecord(int index)
        {
            if ((uint)index >= (uint)_contactRecordCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            return _contactRecords[index];
        }

        /// <summary>
        /// Captures the set of pairs the last pass examined in the broad/narrow phase (the per-pass
        /// dedupe bitfield as the pass left it). A pair absent from this set was not a candidate on
        /// a completed pass, or was never reached on a truncated one (<see cref="LastPassTruncated"/>).
        /// Read it with <see cref="CollisionPairBitfield.RestoreWords"/> and IsSet.
        /// </summary>
        public void CaptureExaminedPairs(out ulong w0, out ulong w1, out ulong w2, out ulong w3)
        {
            _processedPairs.CaptureWords(out w0, out w1, out w2, out w3);
        }

        // Agent-agent pairs for AgentCapacity agents: 22 × 21 / 2 = 231 [DERIVED].
        private static readonly int MaxAgentPairs =
            SpatialHashConstants.AgentCapacity * (SpatialHashConstants.AgentCapacity - 1) / 2;

        /// <summary>
        /// Captures the system's complete cross-tick state — the set of agent pairs in contact as of
        /// the last <see cref="UpdateCollisions"/> call, which the contact-ONSET emit gate compares
        /// the next tick against. Every other field is either injected, per-frame scratch cleared at
        /// the top of <see cref="UpdateCollisions"/>, or reconstructed from the frame seed, so this is
        /// provably the whole of the serializable surface.
        /// </summary>
        public CollisionContactState CaptureContactState()
        {
            _contactPairsThisTick.CaptureWords(out ulong w0, out ulong w1, out ulong w2, out ulong w3);
            return new CollisionContactState(w0, w1, w2, w3);
        }

        /// <summary>
        /// Restores the state captured by <see cref="CaptureContactState"/>, so a match resumed from a
        /// snapshot mid-contact does not re-emit an onset event for a contact that was already open.
        /// </summary>
        public void RestoreContactState(in CollisionContactState state)
        {
            _contactPairsThisTick.RestoreWords(state.Word0, state.Word1, state.Word2, state.Word3);
        }

        /// <summary>
        /// W3 read-only AGENT_BALL observation pass. Evaluates Collision #3's existing coarse
        /// agent-ball overlap against the current world snapshot and publishes matching events
        /// without applying collision response, changing contact-onset state, touching the full
        /// collision event buffer, or mutating the ball/agents.
        ///
        /// This is an observation feed only. Its Stage-0 cylinder / AgentReachHeight geometry is NOT
        /// W3 contest membership and is NOT authoritative for Heading #10 head-contact eligibility or
        /// Goalkeeper #11 hand/head body-part classification. High aerials may correctly publish zero
        /// records while #10/#11 mechanic-owned geometry still forms a W3 contest.
        /// </summary>
        public void PublishAgentBallContacts(
            AgentState[] agentStates,
            PlayerAttributes[] agentAttrs,
            in BallState ball,
            float matchTime,
            ICollisionEventConsumer eventConsumer)
        {
            if (eventConsumer == null)
            {
                return;
            }

            int count = agentStates.Length;
            if (count > SpatialHashConstants.AgentCapacity || agentAttrs.Length < count)
            {
                throw new ArgumentException(
                    $"Per-agent array length mismatch. count={count}; capacity={SpatialHashConstants.AgentCapacity}; " +
                    $"attrs={agentAttrs.Length}.",
                    nameof(agentStates));
            }

            if (IsInvalidVector(ball.Position))
            {
                return;
            }

            for (int agentId = 0; agentId < count; agentId++)
            {
                AgentPhysicalProperties snap =
                    AgentPhysicalProperties.From(in agentStates[agentId], in agentAttrs[agentId]);
                if (IsInvalidVector(snap.Position))
                {
                    continue;
                }

                if (!CollisionDetection.CheckAgentBallCollision(in snap, in ball, out Vector3 contactPoint))
                {
                    continue;
                }

                // Match the full Resolve event contract: entity ids are canonicalized low -> high.
                // The read-only observation path must not invent a second ordering convention.
                int lo = SpatialHashConstants.BALL_ENTITY_ID <= agentId
                    ? SpatialHashConstants.BALL_ENTITY_ID : agentId;
                int hi = SpatialHashConstants.BALL_ENTITY_ID <= agentId
                    ? agentId : SpatialHashConstants.BALL_ENTITY_ID;
                var evt = new CollisionEvent
                {
                    MatchTime = matchTime,
                    Type = CollisionType.AGENT_BALL,
                    Entity1ID = lo,
                    Entity2ID = hi,
                    ContactPoint = contactPoint,
                    ImpactForce = 0f,
                    FoulData = default
                };
                eventConsumer.OnCollisionEvent(in evt);
            }
        }

        /// <summary>
        /// Performs broad phase, narrow phase, response, and event publishing for one frame.
        /// Modifies agentStates (velocity, position) and collision output arrays in place.
        /// </summary>
        /// <param name="agentStates">In/out: agent kinematic state. Velocity and Position modified.</param>
        /// <param name="agentAttrs">Read-only agent attributes (Strength, Agility).</param>
        /// <param name="agentTeamIds">Read-only team identifiers per agent.</param>
        /// <param name="agentIsGoalkeeper">Read-only goalkeeper flags per agent.</param>
        /// <param name="knockdownOut">Out: true when collision triggers GROUNDED. Consumed by AgentMovementSystem.UpdateAllAgents().</param>
        /// <param name="knockdownForceOut">Out: normalised impact force [0,1] for GROUNDED dwell scaling. Consumed by AgentMovementSystem.</param>
        /// <param name="stumbleOut">Out: per-agent collision stumble signal with knockdown priority. Stage 0 MatchEngine uses this as scratch (B4).</param>
        /// <param name="ball">In/out: modified when agent-ball contact is detected.</param>
        /// <param name="matchSeed">Match-level seed for deterministic RNG.</param>
        /// <param name="frameNumber">Current frame index for per-frame RNG seeding.</param>
        /// <param name="matchTime">Current match time (s) for event timestamps.</param>
        /// <param name="eventConsumer">Receives one CollisionEvent per confirmed collision.</param>
        public void UpdateCollisions(
            AgentState[] agentStates,
            PlayerAttributes[] agentAttrs,
            int[] agentTeamIds,
            bool[] agentIsGoalkeeper,
            bool[] knockdownOut,
            float[] knockdownForceOut,
            bool[] stumbleOut,
            ref BallState ball,
            ulong matchSeed,
            int frameNumber,
            float matchTime,
            ICollisionEventConsumer eventConsumer)
        {
            UpdateCollisions(
                agentStates, agentAttrs, agentTeamIds, agentIsGoalkeeper,
                knockdownOut, knockdownForceOut, stumbleOut,
                ref ball, matchSeed, frameNumber, matchTime, eventConsumer,
                out _);
        }

        /// <summary>
        /// W4 composition overload. Runs the identical collision pipeline and reports whether at least
        /// one confirmed AGENT_BALL contact applied a real Ball Physics deflection during this call.
        /// The result is per-call output only: no latch is retained and CollisionEvent remains unchanged.
        /// </summary>
        /// <param name="ballDeflected">True iff BallCollisionHandler changed ball flight at least once.</param>
        public void UpdateCollisions(
            AgentState[] agentStates,
            PlayerAttributes[] agentAttrs,
            int[] agentTeamIds,
            bool[] agentIsGoalkeeper,
            bool[] knockdownOut,
            float[] knockdownForceOut,
            bool[] stumbleOut,
            ref BallState ball,
            ulong matchSeed,
            int frameNumber,
            float matchTime,
            ICollisionEventConsumer eventConsumer,
            out bool ballDeflected)
        {
            using var _ = s_updateMarker.Auto();
            ballDeflected = false;
            AppliedBallTouchMask = 0u;

            int count = agentStates.Length;

            // AR-2 M-1/L-1: validate all per-agent input/output array lengths against the
            // ctor-fixed buffer capacity. The ctor guarantees _snapshots.Length == AgentCapacity;
            // an oversize agentStates would otherwise IOOR on _snapshotValid[i] with an opaque
            // diagnostic before the broad phase runs.
            if (count > _snapshots.Length
                || agentAttrs.Length < count
                || agentTeamIds.Length < count
                || agentIsGoalkeeper.Length < count
                || knockdownOut.Length < count
                || knockdownForceOut.Length < count
                || stumbleOut.Length < count)
            {
                throw new ArgumentException(
                    $"Per-agent array length mismatch. count={count}; capacity={_snapshots.Length}; " +
                    $"attrs={agentAttrs.Length}; teams={agentTeamIds.Length}; " +
                    $"gk={agentIsGoalkeeper.Length}; knockdown={knockdownOut.Length}; " +
                    $"knockdownForce={knockdownForceOut.Length}; stumble={stumbleOut.Length}.",
                    nameof(agentStates));
            }

            // Frame seed: XOR match seed with frame index in both halves for better distribution.
            ulong frameSeed = matchSeed ^ (ulong)frameNumber ^ ((ulong)frameNumber << 32);
            _rng = new DeterministicRNG(frameSeed);
            _processedPairs.Clear();
            // Roll the contact-onset window forward: what was in contact this tick becomes the
            // previous tick's set, and the new set accumulates as the narrow phase confirms pairs.
            _contactPairsPrevTick = _contactPairsThisTick;
            _contactPairsThisTick.Clear();
            _eventCount = 0;
            _contactRecordCount = 0;
            LastPassTruncated = false;

            // Clear per-frame output arrays.
            for (int i = 0; i < count; i++)
            {
                _pendingVelocityImpulse[i] = Vector3.zero;
                _pendingPositionCorrection[i] = Vector3.zero;
                _pendingGrounded[i] = false;
                _pendingStumble[i] = false;
                _pendingImpactForce[i] = 0f;
                _snapshotValid[i] = false;
                knockdownOut[i] = false;
                knockdownForceOut[i] = 0f;
                stumbleOut[i] = false;
            }

            // Phase 1 — populate spatial hash and snapshot cache (single pass).
            _spatialHash.Clear();

            for (int i = 0; i < count; i++)
            {
                AgentPhysicalProperties snap =
                    AgentPhysicalProperties.From(in agentStates[i], in agentAttrs[i]);
                if (IsInvalidVector(snap.Position)) continue;

                // Non-finite velocity is sanitised to zero rather than skipping the agent —
                // positions are valid, so penetration separation must still run. Without this
                // gate a NaN velocity flowed into vRel → j → ImpactForce and published NaN
                // into the CollisionEvent stream (impulse application was saved only by
                // NaN comparisons evaluating false).
                if (IsInvalidVector(snap.Velocity))
                {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    Debug.LogWarning($"[CollisionSystem] Non-finite velocity for agent {i} sanitised to zero");
#endif
                    snap.Velocity = Vector3.zero;
                }

                _snapshots[i] = snap;
                _snapshotValid[i] = true;
                _spatialHash.Insert(i, snap.Position, snap.HitboxRadius);
            }

            // Ball only contributes to the broad phase when it is within agent-reach height —
            // a high aerial ball cannot collide with any ground agent (CheckAgentBallCollision
            // would reject the narrow-phase test anyway; skipping insert avoids wasted query work).
            if (!IsInvalidVector(ball.Position)
                && ball.Position.z <= CollisionPhysicsConstants.AgentReachHeight)
            {
                _spatialHash.Insert(SpatialHashConstants.BALL_ENTITY_ID, ball.Position,
                    SpatialHashConstants.BallRadius);
            }

            // Phases 2/3/4 — broad phase query, narrow phase, response.
            // The MaxCollisionPairs safety valve counts CONFIRMED collisions, not broad-phase
            // candidates (ERR-003-004): candidate-pair iteration is already bounded by the
            // 253-pair dedupe bitfield, while a goalmouth scramble (~15 clustered agents)
            // produces 100+ candidates and the old candidate-counted valve silently dropped
            // collision response for the higher-indexed half of the roster.
            int confirmed = 0;
            bool pairLimitReached = false;

            for (int i = 0; i < count && !pairLimitReached; i++)
            {
                if (!_snapshotValid[i]) continue;

                AgentPhysicalProperties snapI = _snapshots[i];
                List<int> nearby = _spatialHash.Query(snapI.Position, snapI.HitboxRadius);

                for (int k = 0; k < nearby.Count; k++)
                {
                    int j = nearby[k];
                    if (j == i) continue;

                    int lo = j < i ? j : i;
                    int hi = j < i ? i : j;

                    if (_processedPairs.IsSet(lo, hi)) continue;
                    _processedPairs.Set(lo, hi);

                    bool collided = j == SpatialHashConstants.BALL_ENTITY_ID
                        ? ProcessAgentBall(
                            agentTeamIds, agentIsGoalkeeper, i, ref ball, matchTime, ref ballDeflected)
                        : ProcessAgentAgent(agentTeamIds, i, j, matchTime);

                    if (collided && ++confirmed >= SpatialHashConstants.MaxCollisionPairs)
                    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                        Debug.LogWarning($"[CollisionSystem] MaxCollisionPairs ({SpatialHashConstants.MaxCollisionPairs}) reached; remaining pairs skipped this frame");
#endif
                        pairLimitReached = true;
                        break;
                    }
                }
            }

            // Trace accuracy only: the pass is truncated iff the ceiling stopped the loop while a
            // candidate pair was still unexamined. Reaching the ceiling on the last candidate is not a
            // truncation. Read-only scan: no pair is processed, marked or drawn, so behaviour is unchanged.
            if (pairLimitReached)
            {
                LastPassTruncated = AnyCandidatePairUnexamined(count);
            }

            // Apply accumulated impulses and corrections to agent states.
            for (int i = 0; i < count; i++)
            {
                if (_pendingVelocityImpulse[i].sqrMagnitude > CollisionPhysicsConstants.MinResponseSqrMagnitude)
                {
                    ref AgentState s = ref agentStates[i];
                    s.Velocity += new Vector2(
                        _pendingVelocityImpulse[i].x,
                        _pendingVelocityImpulse[i].y);
                }

                if (_pendingPositionCorrection[i].sqrMagnitude > CollisionPhysicsConstants.MinResponseSqrMagnitude)
                {
                    ref AgentState s = ref agentStates[i];
                    s.Position += new Vector2(
                        _pendingPositionCorrection[i].x,
                        _pendingPositionCorrection[i].y);
                }

                if (_pendingGrounded[i])
                {
                    knockdownOut[i] = true;
                    knockdownForceOut[i] = Mathf.Clamp01(
                        _pendingImpactForce[i] / CollisionPhysicsConstants.MaxCollisionForceRef);
                }
                else if (_pendingStumble[i])
                {
                    stumbleOut[i] = true;
                }
            }

            // Publish events.
            for (int i = 0; i < _eventCount; i++)
            {
                eventConsumer?.OnCollisionEvent(in _eventBuffer[i]);
            }
        }

        // Broad-phase candidates left unexamined after the MaxCollisionPairs break: any pair the spatial
        // hash offers that the per-pass dedupe bitfield has not recorded. Rare (ceiling reached);
        // allocation-free (the grid's query buffer is reused).
        private bool AnyCandidatePairUnexamined(int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (!_snapshotValid[i]) continue;
                AgentPhysicalProperties snapI = _snapshots[i];
                List<int> nearby = _spatialHash.Query(snapI.Position, snapI.HitboxRadius);
                for (int k = 0; k < nearby.Count; k++)
                {
                    int j = nearby[k];
                    if (j == i) continue;
                    int lo = j < i ? j : i;
                    int hi = j < i ? i : j;
                    if (!_processedPairs.IsSet(lo, hi)) return true;
                }
            }
            return false;
        }

        /// <returns>True when a collision was confirmed and processed (counts toward the
        /// MaxCollisionPairs valve); false when the narrow phase rejected the pair or both
        /// agents are grounded (no response, no event — a chronically overlapped grounded
        /// pair must not emit 60 zero-force events per second against the event budget).</returns>
        private bool ProcessAgentAgent(
            int[] teamIds,
            int id1,
            int id2,
            float matchTime)
        {
            AgentPhysicalProperties snap1 = _snapshots[id1];
            AgentPhysicalProperties snap2 = _snapshots[id2];

            if (!CollisionDetection.CheckAgentAgentCollision(in snap1, in snap2, out CollisionManifold manifold))
            {
                return false;
            }

            bool sameTeam = teamIds[id1] == teamIds[id2];

            if (snap1.IsGrounded && snap2.IsGrounded)
            {
                // Not recorded in the onset set, so the pair re-emits on the next pass that
                // processes it (FR-07, ERR-003-011).
                if (_isContactRecording)
                {
                    RecordContact(id1, id2, sameTeam, isProcessed: false, isOnset: false,
                        in snap1, in snap2, default);
                }
                return false;
            }

            AgentAgentCollisionResult response = CollisionResponse.CalculateAgentAgentResponse(
                in snap1, in snap2, in manifold, sameTeam, ref _rng);

            _pendingVelocityImpulse[id1] += response.VelocityImpulse1;
            _pendingVelocityImpulse[id2] += response.VelocityImpulse2;
            _pendingPositionCorrection[id1] += response.PositionCorrection1;
            _pendingPositionCorrection[id2] += response.PositionCorrection2;

            if (response.TriggerGrounded1)
            {
                _pendingGrounded[id1] = true;
                // Always keep the highest impact force across multiple same-frame collisions.
                if (response.ImpactForce > _pendingImpactForce[id1])
                {
                    _pendingImpactForce[id1] = response.ImpactForce;
                }
            }

            if (response.TriggerGrounded2)
            {
                _pendingGrounded[id2] = true;
                if (response.ImpactForce > _pendingImpactForce[id2])
                {
                    _pendingImpactForce[id2] = response.ImpactForce;
                }
            }

            if (!_pendingGrounded[id1] && response.TriggerStumble1)
            {
                _pendingStumble[id1] = true;
            }

            if (!_pendingGrounded[id2] && response.TriggerStumble2)
            {
                _pendingStumble[id2] = true;
            }

            ContactTypeClassifier.DetermineInstigatorAndVictim(
                in snap1, in snap2, manifold.Normal,
                out int instigatorIdx, out int victimIdx);

            int instigatorId = instigatorIdx == 0 ? id1 : id2;
            int victimId     = instigatorIdx == 0 ? id2 : id1;

            var foulSnapInstigator = instigatorIdx == 0 ? snap1 : snap2;
            var foulSnapVictim     = instigatorIdx == 0 ? snap2 : snap1;

            // manifold.Normal points snap1 → snap2; ForceDirection and Classify are both
            // documented instigator → victim, so flip when the instigator is snap2
            // (ERR-003-002 — the unflipped form sign-inverted both surfaces for half the pairs).
            Vector2 instigatorToVictim = instigatorIdx == 0 ? manifold.Normal : -manifold.Normal;

            var foulData = new ContactForceData
            {
                ForceMagnitude = response.ImpactForce,
                ForceDirection = new Vector3(instigatorToVictim.x, instigatorToVictim.y, 0f),
                Type = ContactTypeClassifier.Classify(
                    in foulSnapInstigator, in foulSnapVictim, instigatorToVictim),
                InstigatorAgentID = instigatorId,
                VictimAgentID = victimId,
                VictimHasBall = false,
                InstigatorPlayingBall = false
            };

            // Contact-ONSET emit gate. The physical response above runs every tick the overlap
            // persists — that is genuine physics and must not be gated, or agents would sink into
            // each other. The EVENT is different: a CollisionEvent means "a contact happened", and
            // two players leaning on each other for one second is ONE contact, not sixty.
            //
            // Measured before this gate (docs/tracking/match-engine-design.md §5.Z.13): 94-112
            // agent-agent contact events per second, while only ~1.4% of the 231 agent pairs were
            // within the ~0.84 m combined hitbox at any instant and agents were >= 3 m apart 97.5%
            // of the time. The stream was not agents barging into each other; it was the same few
            // sustained overlaps re-emitting at 60 Hz. §5.Z.9 had recorded the suspects as "#12
            // agent spacing or #3's 60-degree BehindDotThreshold cone" — the separation histogram
            // refutes both, and this is the actual producer.
            int lo = id1 < id2 ? id1 : id2;
            int hi = id1 < id2 ? id2 : id1;
            bool wasInContact = _contactPairsPrevTick.IsSet(lo, hi);
            _contactPairsThisTick.Set(lo, hi);

            if (!wasInContact)
            {
                RecordEvent(matchTime, CollisionType.AGENT_AGENT, id1, id2,
                    new Vector3(manifold.ContactPoint.x, manifold.ContactPoint.y, 0f),
                    response.ImpactForce, foulData);
            }

            if (_isContactRecording)
            {
                RecordContact(id1, id2, sameTeam, isProcessed: true, isOnset: !wasInContact,
                    in snap1, in snap2, in response);
            }

            return true;
        }

        // Collision trace seam: copies one pair's response into the observation buffer, in the
        // canonical low/high order. Reads only; called only while recording is enabled.
        private void RecordContact(
            int id1,
            int id2,
            bool sameTeam,
            bool isProcessed,
            bool isOnset,
            in AgentPhysicalProperties snap1,
            in AgentPhysicalProperties snap2,
            in AgentAgentCollisionResult response)
        {
            if (_contactRecordCount >= _contactRecords.Length)
            {
                return; // Unreachable: each agent pair is processed at most once per pass.
            }

            bool firstIsLow = id1 < id2;
            // ClosingSpeed is measured along id1 → id2; the sign is symmetric under the swap
            // ((v1 − v2)·n = (v2 − v1)·(−n)), so it needs no flip for the canonical order.
            ref AgentAgentContactRecord r = ref _contactRecords[_contactRecordCount++];
            r.LowAgentId = firstIsLow ? id1 : id2;
            r.HighAgentId = firstIsLow ? id2 : id1;
            r.IsSameTeam = sameTeam;
            r.IsProcessed = isProcessed;
            r.IsOnset = isOnset;
            r.ClosingSpeed = response.ClosingSpeed;
            r.ImpactForce = response.ImpactForce;
            r.LowWasGrounded = firstIsLow ? snap1.IsGrounded : snap2.IsGrounded;
            r.HighWasGrounded = firstIsLow ? snap2.IsGrounded : snap1.IsGrounded;
            r.LowDrawZone = firstIsLow ? response.DrawZone1 : response.DrawZone2;
            r.LowDrawProbability = firstIsLow ? response.DrawProbability1 : response.DrawProbability2;
            r.LowFell = firstIsLow ? response.TriggerGrounded1 : response.TriggerGrounded2;
            r.LowStumbled = firstIsLow ? response.TriggerStumble1 : response.TriggerStumble2;
            r.HighDrawZone = firstIsLow ? response.DrawZone2 : response.DrawZone1;
            r.HighDrawProbability = firstIsLow ? response.DrawProbability2 : response.DrawProbability1;
            r.HighFell = firstIsLow ? response.TriggerGrounded2 : response.TriggerGrounded1;
            r.HighStumbled = firstIsLow ? response.TriggerStumble2 : response.TriggerStumble1;
        }

        /// <returns>True when agent-ball contact was confirmed and routed to Ball Physics.</returns>
        private bool ProcessAgentBall(
            int[] teamIds,
            bool[] isGoalkeeper,
            int agentId,
            ref BallState ball,
            float matchTime,
            ref bool ballDeflected)
        {
            AgentPhysicalProperties snap = _snapshots[agentId];

            if (!CollisionDetection.CheckAgentBallCollision(in snap, in ball, out Vector3 contactPoint))
            {
                return false;
            }

            // BodyPart hardcoded to Torso at Stage 0 — body-part classification is deferred until
            // BallCollisionHandler.OnAgentCollision is wired to BallPhysics.BallCollision.ApplyAgentContact
            // (see BallCollisionHandler.cs TODO; Collision System #3 §3.4.3 / Stage 0+1).
            var data = new AgentBallCollisionData
            {
                ContactPoint = contactPoint,
                AgentPosition = snap.Position,
                AgentVelocity = snap.Velocity,
                BodyPart = BallPhysics.BodyPart.Torso,
                AgentID = agentId,
                TeamID = teamIds[agentId],
                IsGoalkeeper = isGoalkeeper[agentId]
            };

            // W4: contact truth and response truth are distinct. A confirmed overlap still
            // counts toward the collision valve and emits the existing CollisionEvent; only an
            // actually-applied Ball Physics response becomes the keeper new-threat signal.
            if (BallCollisionHandler.OnAgentCollision(ref ball, in data))
            {
                AppliedBallTouchMask |= 1u << agentId;
                ballDeflected = true; // OR-reduce across AGENT_BALL contacts in this call.
            }

            RecordEvent(matchTime, CollisionType.AGENT_BALL, agentId,
                SpatialHashConstants.BALL_ENTITY_ID, contactPoint, 0f, default);

            return true;
        }

        private void RecordEvent(
            float matchTime,
            CollisionType type,
            int e1, int e2,
            Vector3 contactPoint,
            float impactForce,
            ContactForceData foulData)
        {
            // Defensive only — the confirmed-collision valve in UpdateCollisions caps
            // processing at MaxCollisionPairs, so the buffer cannot overflow via that path.
            if (_eventCount >= SpatialHashConstants.MaxCollisionPairs)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogWarning("[CollisionSystem] Event buffer full; collision event dropped");
#endif
                return;
            }

            // Sort so Entity1ID <= Entity2ID (BALL_ENTITY_ID = -1 sorts first); CollisionEvent
            // XML doc binds consumers to this ordering invariant.
            int lo = e1 <= e2 ? e1 : e2;
            int hi = e1 <= e2 ? e2 : e1;

            _eventBuffer[_eventCount++] = new CollisionEvent
            {
                MatchTime = matchTime,
                Type = type,
                Entity1ID = lo,
                Entity2ID = hi,
                ContactPoint = contactPoint,
                ImpactForce = impactForce,
                FoulData = foulData
            };
        }

        private static bool IsInvalidVector(Vector3 v)
        {
            return !float.IsFinite(v.x) || !float.IsFinite(v.y) || !float.IsFinite(v.z);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                                                    |
// | 1.0     | 2026-05-25 | —      | Initial draft.                                                                           |
// | 1.1     | 2026-05-25 | —      | Adversarial review fix pass. H-1: stumbleOut[] param added; _pendingStumble now surfaced.|
// |         |            |        | H-2: _pendingGroundedDuration[] replaced with _pendingImpactForce[]; knockdownForceOut   |
// |         |            |        | now stores normalised impact force via MaxCollisionForceRef (not normalised duration).   |
// |         |            |        | ProcessAgentAgent: accumulate highest ImpactForce per agent across multiple collisions.  |
// | 1.2     | 2026-05-25 | —      | Pass-3 fix. P3-1: 0.0001f literals replaced with                                        |
// |         |            |        | CollisionPhysicsConstants.MinResponseSqrMagnitude (FR-CS-016).                          |
// | 1.3     | 2026-06-05 | —      | AR-1 fix pass. H-1: ctor validates agentCapacity == SpatialHashConstants.AgentCapacity  |
// |         |            |        | (throws ArgumentException) and BallVirtualIndex == AgentCapacity invariant (L-6).       |
// |         |            |        | M-1: AgentPhysicalProperties[] snapshot cache populated once per frame; ProcessAgent*   |
// |         |            |        | read cached snapshots instead of recomputing per pair.                                  |
// |         |            |        | M-2: ball insert gated on ball.Position.z <= AgentReachHeight (aerial ball skips broad  |
// |         |            |        | phase since narrow phase would reject it).                                              |
// |         |            |        | L-3: RecordEvent sorts (e1, e2) so Entity1ID <= Entity2ID matches XML doc.              |
// |         |            |        | L-4: goto PublishEvents replaced with pairLimitExceeded bool + outer-loop guard.        |
// |         |            |        | L-5: ProcessAgentBall gains Stage 0 deferral comment beside hardcoded BodyPart.Torso.   |
// |         |            |        | IsInvalidPosition rewritten with !float.IsFinite (parity with SpatialHashGrid M-3).     |
// | 1.4     | 2026-06-05 | —      | AR-2 fix pass. M-1/L-1: UpdateCollisions validates count <= _snapshots.Length and every |
// |         |            |        | per-agent input/output array (attrs/teams/gk/knockdown/knockdownForce/stumble) is >=    |
// |         |            |        | count before iterating; oversize agentStates previously IOOR'd on _snapshotValid[i]     |
// |         |            |        | with an opaque diagnostic. Now throws ArgumentException naming all mismatched lengths.  |
// | 1.5     | 2026-06-05 | —      | AR-3 follow-through. M-1: OnCollisionEvent call site adopts `in` modifier; matches      |
// |         |            |        | the updated ICollisionEventConsumer signature (zero-copy publish).                      |
// |         |            |        | L-2: ProcessAgentAgent no longer writes manifold.Entity1ID/Entity2ID (fields removed).  |
// | 1.6     | 2026-06-10 | —      | AR-7 fix pass. M-1 (ERR-003-002): ForceDirection + Classify normal flipped to           |
// |         |            |        | instigator→victim when instigatorIdx == 1 (was always manifold.Normal = snap1→snap2).   |
// |         |            |        | M-3 (ERR-003-004): MaxCollisionPairs valve counts narrow-phase CONFIRMED collisions     |
// |         |            |        | (ProcessAgentAgent/ProcessAgentBall return bool), not broad-phase candidates — crowded  |
// |         |            |        | set pieces no longer silently drop response for half the roster.                        |
// |         |            |        | L-1: snapshot pass sanitises non-finite velocity to zero with dev-build warning (NaN    |
// |         |            |        | previously published into CollisionEvent.ImpactForce). L-2: both-grounded overlaps no   |
// |         |            |        | longer record zero-force events every frame; RecordEvent buffer-full drop gains a       |
// |         |            |        | dev-build warning. IsInvalidPosition renamed IsInvalidVector (now also gates velocity). |
// | 1.7     | 2026-06-12 | —      | Build fix (dotnet CI gate): using UnityEngine.Profiling -> Unity.Profiling.             |
// |         |            |        | ProfilerMarker's actual namespace is Unity.Profiling; the old using was CS0246 under    |
// |         |            |        | Unity and the Linux compile gate alike, so this assembly could not have compiled        |
// |         |            |        | in-engine. No functional change.                                                        |
// | 1.8     | 2026-07-27 | —      | Shot-outcome design KD-6: ProcessAgentBall populates                        |
// |         |            |        | AgentBallCollisionData.AgentPosition (the deflection-normal input).         |
// | 1.9     | 2026-09-11 | —      | W4: source-compatible UpdateCollisions overload reports whether any      |
// |         |            |        | AGENT_BALL response actually changed ball flight. The signal is transient |
// |         |            |        | per call; CollisionEvent and cross-tick state remain unchanged.           |
// | 1.10    | 2026-09-22 | —      | W3: + PublishAgentBallContacts read-only candidate feed for same-frame    |
// |         |            |        | consumers. No response/contact-state mutation; full collision stays in Resolve. |
// | 1.11    | 2026-09-22 | —      | W3 review: read-only observation events now use the same canonical min/max entity ordering as Resolve; feed is explicitly non-authoritative for W3 membership. (Renumbered from a duplicate "1.9" at the #439 close-out.) |
// | 1.12 | 2026-10-16 | — | Own-release re-handling: physical touch / law contact gate and canonical v27 restart history; focused regression coverage. |
// | 1.13 | 2026-12-12 | — | Collision trace seam (off by default; observation only): per-pair AgentAgentContactRecord buffer incl. both-grounded skips, LastPassTruncated, CaptureExaminedPairs. The both-grounded skip now reads the team relation first (pure lookup, no behaviour change). Onset comment cites FR-07 as amended by ERR-003-011. No RNG, event, response or serialized-state change. |
// | 1.14 | 2026-12-14 | — | Codex re-review: LastPassTruncated is set only when a candidate pair was left unexamined after the MaxCollisionPairs break (read-only rescan, AnyCandidatePairUnexamined); reaching the ceiling on the last candidate no longer reports truncation. No behaviour, RNG or event change. |
// | 1.15 | 2026-12-17 | — | ERR-003-012: document per-agent stumble signal priority and its Stage 0 scratch consumer. XML comment only. |
#endregion
