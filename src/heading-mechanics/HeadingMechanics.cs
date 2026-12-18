// File:     src/heading-mechanics/HeadingMechanics.cs
// Created:  2026-05-28
// Modified: 2026-12-07 (ERR-010-007: honor a forecast takeoff within the tactical stride)
// Modified: 2026-06-14
// Modified: 2026-07-23 (GK/Heading engine-integration Phase 2: CaptureState/RestoreState snapshot seam over
//           the per-agent cross-tick arrays, for the Match Engine v18 save/restore path)
// Modified: 2026-09-22 (W3: preserve cross-system contested duel id on a surviving Head's HeaderExecutedEvent)
// Modified: 2026-09-22 (W3: expose geometry-qualified current-frame Head participants to one composition arbitration hook before Heading duel/application)
// Modified: 2026-08-09 (ERR-010-002: contact-geometry rewritten around a single ResolveContactGeometry
//           owner read by both Update passes, carrying the 3-D contact point directly; see §3.5.1 / HeadingAim.cs)
// Modified: 2026-10-10 (#441: internal, null-by-default reachability observer; observation only, no behavior change)
// Modified: 2026-12-04 (#441: re-evaluate attempts through the last legal contact frame, including landing)
// Author:   —
// Spec:     Heading Mechanics #10 §3.2–§3.9 dispatch, §4.6, KD-9, KD-17, KD-18, Code Standards #20
// Purpose:  60 Hz physics-tick orchestrator. Manages per-agent intent tracking, jump kinematics,
//           contact resolution, duel dispatch, event publication, and failed-attempt handling.

using System;

using UnityEngine;
using Unity.Profiling;

using TacticalDirector.AgentMovement;
using TacticalDirector.BallPhysics;
using TacticalDirector.CollisionSystem;

namespace TacticalDirector.HeadingMechanics
{
    /// <summary>
    /// Optional W3 composition hook invoked once after #10 has identified its real current-frame
    /// geometry-qualified Head contacts and before #10 resolves/applies any header. The implementation
    /// may suppress prepared Head participants after combining them with other mechanic-owned geometry;
    /// Collision #3 observations are not part of this contract.
    /// </summary>
    public interface IHeadingPreparedFrameArbiter
    {
        void ArbitratePreparedHeadContacts(
            HeadingMechanics heading,
            AgentState[] agentStates,
            BallState currentBall,
            int currentFrame,
            float currentMatchTime);
    }

    /// <summary>
    /// 60 Hz physics-tick orchestrator for Heading Mechanics #10.
    /// Dispatches §3.2–§3.9 sub-systems per-agent per-frame, resolves contested duels, and
    /// publishes HeaderExecutedEvent / HeaderAttemptFailedEvent to the event bus.
    /// Constructor-injected dependencies (FR-CS-051–054). Zero heap allocation on hot path.
    /// Heading Mechanics #10 §4.6.
    /// </summary>
    public sealed class HeadingMechanics
    {
        // ── Dependencies ─────────────────────────────────────────────────────────────

        private readonly IHeadingBallSystem  _ballSystem;
        private readonly IHeadingRngService  _rng;
        private readonly HeadingDuelResolution _duelResolution;
        private readonly HeadingTelemetry    _telemetry;

        // ── Pre-allocated per-agent state ────────────────────────────────────────────

        private readonly HeaderIntent[]      _intents;
        private readonly HeaderContactState[] _contactStates;
        private readonly bool[]              _intentActive;
        private readonly int[]               _ballSnapshotFrames;
        private readonly HeadingAgentAttributes[] _agentAttrs;

        // W3 frame-local prepared Head geometry. These arrays are observation/arbitration scratch only:
        // cleared every Update, never serialized, and never used as a replacement for #10 eligibility.
        private readonly int[] _preparedHeadAgentIds;
        private readonly Vector3[] _preparedHeadCenters;
        private readonly bool[] _preparedHeadSuppressedByAgent;
        private readonly int[] _preparedHeadExternalDuelIdByAgent;
        private int _preparedHeadCount;

        // W3 same-frame feed lifecycle. True only between BeginPhysicsFrame and Update; never
        // survives a completed physics tick and therefore is not cross-tick snapshot state.
        private bool _collisionFramePrepared;

        // #441 observation hook (docs/tracking/header-reachability-441-counters.md). Null in production.
        // Read-only: it receives copies, is never serialized or digested, and no simulation path reads it.
        internal Action<HeadingReachabilitySample> TestOnly_ReachabilityObserver;

        // ── Profiler Markers ─────────────────────────────────────────────────────────

        private static readonly ProfilerMarker s_updateMarker =
            new ProfilerMarker("HeadingMechanics.Update");

        // ── Constructor ──────────────────────────────────────────────────────────────

        /// <summary>
        /// Allocates per-agent buffers and wires all dependencies.
        /// No allocation occurs during 60 Hz Update calls after this point.
        /// </summary>
        public HeadingMechanics(
            IHeadingBallSystem ballSystem,
            IHeadingRngService rng)
        {
            _ballSystem    = ballSystem;
            _rng           = rng;
            _duelResolution = new HeadingDuelResolution();
            _telemetry     = new HeadingTelemetry();

            int maxAgents = HeadingMechanicsConstants.MaxAgents;
            _intents           = new HeaderIntent[maxAgents];
            _contactStates     = new HeaderContactState[maxAgents];
            _intentActive      = new bool[maxAgents];
            _ballSnapshotFrames = new int[maxAgents];
            _agentAttrs        = new HeadingAgentAttributes[maxAgents];
            _preparedHeadAgentIds = new int[maxAgents];
            _preparedHeadCenters = new Vector3[maxAgents];
            _preparedHeadSuppressedByAgent = new bool[maxAgents];
            _preparedHeadExternalDuelIdByAgent = new int[maxAgents];
        }

        // ── Public API ───────────────────────────────────────────────────────────────

        /// <summary>
        /// Exposes the internal ICollisionEventConsumer so Collision System #3 can push
        /// AGENT_BALL events into the duel resolution buffer each frame (§4.2.1 / KD-8).
        /// </summary>
        public ICollisionEventConsumer CollisionConsumer => _duelResolution;

        /// <summary>Current-frame AGENT_BALL candidate count. Observation-only W3 diagnostic.</summary>
        public int BufferedCollisionContactCount => _duelResolution.ContactCount;

        /// <summary>
        /// Starts the current 60 Hz collision-consumption window. The composition root calls this
        /// immediately before Collision System #3 publishes the frame's AGENT_BALL contacts.
        /// </summary>
        public void BeginPhysicsFrame()
        {
            _duelResolution.ClearFrameBuffer();
            _collisionFramePrepared = true;
        }

        /// <summary>W3 current-frame geometry-qualified Head participant count.</summary>
        public int PreparedHeadContactCount => _preparedHeadCount;

        public int GetPreparedHeadContactAgentId(int index)
        {
            if ((uint)index >= (uint)_preparedHeadCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            return _preparedHeadAgentIds[index];
        }

        public Vector3 GetPreparedHeadCenter(int index)
        {
            if ((uint)index >= (uint)_preparedHeadCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            return _preparedHeadCenters[index];
        }

        /// <summary>
        /// W3 composition decision: suppress one already-prepared Head contact because another physical
        /// participant won the shared aerial arbitration. This never creates a Head participant.
        /// </summary>
        public void SuppressPreparedHeadContact(int agentId)
        {
            if ((uint)agentId >= (uint)_preparedHeadSuppressedByAgent.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(agentId));
            }

            bool found = false;
            for (int i = 0; i < _preparedHeadCount; i++)
            {
                if (_preparedHeadAgentIds[i] == agentId)
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                throw new InvalidOperationException(
                    "Cannot suppress an agent that #10 did not prepare as a Head contact this frame.");
            }

            _preparedHeadSuppressedByAgent[agentId] = true;
        }

        /// <summary>
        /// W3 records that an already-prepared Head survived a cross-system contest. This is frame-local
        /// event provenance only: it lets HeaderExecutedEvent carry the W3 duel id instead of falsely
        /// reporting the surviving Head as uncontested after the losing participants are suppressed.
        /// </summary>
        public void MarkPreparedHeadContested(int agentId, int contestedDuelId)
        {
            if ((uint)agentId >= (uint)_preparedHeadExternalDuelIdByAgent.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(agentId));
            }
            if (contestedDuelId == HeaderExecutedEvent.UncontestedDuelId)
            {
                throw new ArgumentOutOfRangeException(nameof(contestedDuelId));
            }

            bool found = false;
            for (int i = 0; i < _preparedHeadCount; i++)
            {
                if (_preparedHeadAgentIds[i] == agentId)
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                throw new InvalidOperationException(
                    "Cannot mark a W3 duel on an agent that #10 did not prepare as a Head contact this frame.");
            }

            _preparedHeadExternalDuelIdByAgent[agentId] = contestedDuelId;
        }

        /// <summary>
        /// Commits a HeaderIntent for an agent (called from the 10 Hz tactical loop).
        /// targetIntent is clamped to the pitch bounding box per FR-HE-029.
        /// contactPointIntent is clamped to the head-local envelope per FR-HE-030.
        /// </summary>
        /// <param name="agentId">Agent who will attempt the header.</param>
        /// <param name="intent">Intent committed by the tactical producer.</param>
        /// <param name="attrs">Attributes used to resolve the attempt.</param>
        /// <param name="currentBall">Ball state at commit.</param>
        /// <param name="currentFrame">Physics frame at commit.</param>
        /// <param name="earliestJumpFrame">Optional takeoff frame at or after commit. The default uses
        /// the first eligible frame from the committed tactical tick.</param>
        public void CommitIntent(
            int agentId,
            HeaderIntent intent,
            HeadingAgentAttributes attrs,
            BallState currentBall,
            int currentFrame,
            int earliestJumpFrame = -1)
        {
            if ((uint)agentId >= (uint)HeadingMechanicsConstants.MaxAgents)
            {
                return;
            }

            // FR-HE-029: clamp targetIntent to pitch bounding box.
            intent.TargetIntent = ClampToPitch(intent.TargetIntent, agentId);

            // FR-HE-030: clamp contactPointIntent to head-local envelope. ERR-010-002: this validates
            // the W9 DT-supplied override; Stage-0 geometry does not read ContactPointIntent at all
            // (§3.5.1 derives the contact point from TargetIntent at the contact frame instead — see
            // the matching note at MatchEngine.cs's HeaderIntent commit site).
            intent.ContactPointIntent = ClampToHeadEnvelope(intent.ContactPointIntent);

            if (TestOnly_ReachabilityObserver != null)
            {
                ObserveReachability(HeadingReachabilityKind.Commit, agentId, currentFrame,
                    _intentActive[agentId], default, in currentBall, 0.0f, -1, 0.0f, default, default);
            }

            _intents[agentId]           = intent;
            _agentAttrs[agentId]        = attrs;
            _intentActive[agentId]      = true;
            _ballSnapshotFrames[agentId] = currentFrame;
            _contactStates[agentId]     = HeaderContactState.CreateNew();
            if (earliestJumpFrame > currentFrame)
            {
                _contactStates[agentId].IdealContactFrame = HeadingJumpKinematics.ComputeApexFrame(earliestJumpFrame);
            }
        }

        /// <summary>Reports whether the agent still has a committed header attempt.</summary>
        public bool HasActiveIntent(int agentId) =>
            (uint)agentId < (uint)_intentActive.Length && _intentActive[agentId];

        /// <summary>
        /// Cancels any active HeaderIntent for an agent (e.g. tackle interrupt).
        /// </summary>
        public void CancelIntent(int agentId)
        {
            if ((uint)agentId >= (uint)HeadingMechanicsConstants.MaxAgents)
            {
                return;
            }

            if (TestOnly_ReachabilityObserver != null)
            {
                ObserveReachability(HeadingReachabilityKind.Cancel, agentId, -1,
                    _intentActive[agentId], default, default, 0.0f, -1, 0.0f, default, default);
            }

            _intentActive[agentId] = false;
        }

        // ── Snapshot seam (design note §2.6 / GK-Heading Phase 2) ─────────────────────

        /// <summary>
        /// Snapshot seam: bundles this orchestrator's full per-agent cross-tick state (intents + active
        /// latches, per-frame contact state, ball-snapshot frames, attributes) into a
        /// <see cref="HeadingTickState"/> view so a host snapshot layer can serialize it canonically for
        /// deterministic save/restore (parallel to the Pressing
        /// <see cref="TacticalDirector.PressingAI.PressingTickState"/> seam). The bundled arrays are the
        /// live, allocated-once instances (read-only serialization use only).
        /// </summary>
        public HeadingTickState CaptureState() =>
            new HeadingTickState(_intents, _contactStates, _intentActive, _ballSnapshotFrames, _agentAttrs);

        /// <summary>
        /// Restores this orchestrator's cross-tick state from a snapshot produced by
        /// <see cref="CaptureState"/> (deterministic save/restore — the heading analogue of the Pressing /
        /// Defensive <c>RestoreState</c> seams). Each array in <paramref name="state"/> is copied element-wise
        /// into the live, allocated-once container (the caller supplies a freshly-built view with matching
        /// <c>MaxAgents</c> length — the internal containers stay the authoritative instances). No per-tick
        /// output buffers exist outside these arrays, so forward replay from the restored tick is
        /// byte-identical.
        /// </summary>
        public void RestoreState(in HeadingTickState state)
        {
            Array.Copy(state.Intents,            _intents,            _intents.Length);
            Array.Copy(state.ContactStates,      _contactStates,      _contactStates.Length);
            Array.Copy(state.IntentActive,       _intentActive,       _intentActive.Length);
            Array.Copy(state.BallSnapshotFrames, _ballSnapshotFrames, _ballSnapshotFrames.Length);
            Array.Copy(state.AgentAttrs,         _agentAttrs,         _agentAttrs.Length);
        }

        /// <summary>
        /// 60 Hz physics tick entry point.
        /// Processes all agents with active intents: advances jump kinematics, evaluates eligibility,
        /// accumulates duel candidates, resolves duels, and publishes events.
        /// All agent states must be passed in their current frame snapshot.
        /// Heading Mechanics #10 §4.6.
        /// </summary>
        /// <param name="agentStates">Agent kinematic states indexed by agentId (AM #2 §3.5.1).</param>
        /// <param name="currentBall">Current BallState snapshot from Ball Physics #1.</param>
        /// <param name="currentFrame">Current 60 Hz physics frame index.</param>
        /// <param name="currentMatchTime">Current match time in seconds from kickoff.</param>
        public void Update(
            AgentState[] agentStates,
            BallState currentBall,
            int currentFrame,
            float currentMatchTime,
            IHeadingPreparedFrameArbiter frameArbiter = null)
        {
            using var _ = s_updateMarker.Auto();

            // W3 lifecycle: composition callers that want the same-frame AGENT_BALL candidate feed
            // call BeginPhysicsFrame, publish contacts, then Update. Direct/unit callers that invoke
            // Update alone retain the pre-W3 self-contained lifecycle and cannot accumulate stale
            // contacts/duels across calls.
            if (_collisionFramePrepared)
            {
                _duelResolution.ClearDuelBuffer();
            }
            else
            {
                _duelResolution.ClearFrameBuffer();
            }
            _collisionFramePrepared = false;

            _preparedHeadCount = 0;
            for (int i = 0; i < _preparedHeadSuppressedByAgent.Length; i++)
            {
                _preparedHeadSuppressedByAgent[i] = false;
                _preparedHeadExternalDuelIdByAgent[i] = HeaderExecutedEvent.UncontestedDuelId;
            }

            // Pass 1: per-agent eligibility check, jump kinematics, contact-frame detection.
            // Agents are iterated in index order (deterministic per #16 §3.2 entity ordering).
            for (int agentId = 0; agentId < HeadingMechanicsConstants.MaxAgents; agentId++)
            {
                if (!_intentActive[agentId])
                {
                    continue;
                }

                ref HeaderContactState contactState = ref _contactStates[agentId];
                ref HeaderIntent       intent       = ref _intents[agentId];
                HeadingAgentAttributes attrs        = _agentAttrs[agentId];
                AgentState             agentState   = agentStates[agentId];

                // Start on the first eligible frame at or after the producer's planned takeoff (§4.6).
                if (contactState.JumpStartFrame < 0)
                {
                    if (contactState.IdealContactFrame >= 0 &&
                        currentFrame < contactState.IdealContactFrame - HeadingJumpKinematics.ComputeApexFrame(0))
                    {
                        // Update already receives a fresh ball each frame while we wait for takeoff.
                        _ballSnapshotFrames[agentId] = currentFrame;
                        continue;
                    }

                    if (currentFrame >= intent.AttemptCommittedTick * HeadingMechanicsConstants.FramesPerTacticalTick &&
                        agentState.CurrentState != AgentMovementState.GROUNDED &&
                        agentState.CurrentState != AgentMovementState.STUMBLING)
                    {
                        contactState.JumpStartFrame      = currentFrame;
                        if (contactState.IdealContactFrame >= 0)
                        {
                            contactState.IdealContactFrame = HeadingJumpKinematics.ComputeApexFrame(currentFrame);
                        }
                        contactState.JumpReachM          = HeadingJumpKinematics.ComputeJumpReach(attrs);
                        contactState.PrevFrameFacingDirection = agentState.FacingDirection;
                        if (TestOnly_ReachabilityObserver != null)
                        {
                            ObserveReachability(HeadingReachabilityKind.JumpStart, agentId, currentFrame, true,
                                in agentState, in currentBall, 0.0f, contactState.JumpStartFrame,
                                contactState.JumpReachM, default, default);
                        }
                    }
                    else
                    {
                        continue;
                    }
                }

                // Compute current head Z from synthetic trajectory.
                float agentHeadZ = HeadingJumpKinematics.ComputeHeadZ(
                    contactState.JumpStartFrame,
                    contactState.JumpReachM,
                    currentFrame);

                // Evaluate eligibility.
                EligibilityResult eligibility = HeadingEligibility.Evaluate(
                    agentState,
                    agentId,
                    agentHeadZ,
                    currentBall,
                    _ballSnapshotFrames[agentId],
                    intent,
                    in contactState,
                    currentFrame,
                    currentMatchTime,
                    _ballSystem,
                    out BallState freshBall);

                // Update snapshot frame if ball was re-queried.
                if (currentFrame - _ballSnapshotFrames[agentId] > 1)
                {
                    _telemetry.WarnBallStateStale(agentId);
                }
                currentBall                   = freshBall;
                _ballSnapshotFrames[agentId]  = currentFrame;

                if (!eligibility.IsEligible)
                {
                    // An early forecast is provisional. Remember an observed early passage for
                    // failure telemetry, and keep evaluating in case the ball overlaps on a legal frame.
                    if (eligibility.MistimedDirection == MistimedDirection.Early
                        && eligibility.PredictedContactFrame == currentFrame)
                    {
                        contactState.TimingOffsetMs = (currentFrame - eligibility.IdealContactFrame)
                                                     * HeadingMechanicsConstants.FrameMs;
                    }
                    // Grounded eligibility may return an unset cached ideal frame.
                    int apexFrame = HeadingJumpKinematics.ComputeApexFrame(contactState.JumpStartFrame);
                    int lastContactFrame = HeadingJumpKinematics.ComputeLastContactFrame(
                        contactState.JumpStartFrame, apexFrame);
                    if (currentFrame >= lastContactFrame)
                    {
                        FailureCause cause = FailureCause.PositionedPoorly;
                        float timingOffsetMs = contactState.TimingOffsetMs;
                        if (timingOffsetMs < 0f)
                        {
                            cause = FailureCause.MistimedEarly;
                        }
                        else if (eligibility.MistimedDirection == MistimedDirection.Late)
                        {
                            cause = FailureCause.MistimedLate;
                            timingOffsetMs = (eligibility.PredictedContactFrame - eligibility.IdealContactFrame)
                                             * HeadingMechanicsConstants.FrameMs;
                        }
                        EmitFailedAttempt(agentId, cause, currentBall, currentMatchTime, timingOffsetMs, agentStates);
                        _intentActive[agentId] = false;
                        if (TestOnly_ReachabilityObserver != null)
                        {
                            ObserveReachability(HeadingReachabilityKind.Failed, agentId, currentFrame, true,
                                in agentState, in freshBall, agentHeadZ, contactState.JumpStartFrame,
                                contactState.JumpReachM, in eligibility, cause);
                        }
                    }
                    else if (TestOnly_ReachabilityObserver != null)
                    {
                        ObserveReachability(HeadingReachabilityKind.Pending, agentId, currentFrame, true,
                            in agentState, in freshBall, agentHeadZ, contactState.JumpStartFrame,
                            contactState.JumpReachM, in eligibility, default);
                    }

                    // Update per-frame tracking even when not eligible this tick.
                    contactState.IdealContactFrame    = eligibility.IdealContactFrame;
                    contactState.PrevFrameFacingDirection = agentState.FacingDirection;
                    continue;
                }

                // Update contact state with fresh prediction.
                contactState.PredictedContactFrame = eligibility.PredictedContactFrame;
                contactState.IdealContactFrame     = eligibility.IdealContactFrame;

                // Contact frame reached?
                if (currentFrame == eligibility.PredictedContactFrame)
                {
                    contactState.ActualContactFrame = currentFrame;  // v0.2 M-4

                    // Compute contact point actual from ball-to-head geometry.
                    Vector3 headCentre_ws = new Vector3(
                        agentState.Position.x,
                        agentState.Position.y,
                        agentHeadZ);

                    // §3.5.1 (ERR-010-002): the aimed contact geometry. contactPointIntent is DERIVED
                    // here from TargetIntent rather than read from intent.ContactPointIntent — the
                    // half-vector that realizes an aim depends on the incoming velocity at contact,
                    // which no producer can know at commit time, and #10 KD-4 locks the intent at commit.
                    ResolveContactGeometry(
                        in intent,
                        in attrs,
                        freshBall.Position,
                        freshBall.Velocity,
                        headCentre_ws,
                        agentState.FacingDirection,
                        out Vector2 contactPointActual_headLocal,
                        out Vector2 contactPointIntent_headLocal,
                        out Vector3 unusedContactPoint_ws);

                    // Compute contact quality.
                    float qualityScalar = HeadingContactQuality.Compute(
                        contactState.ActualContactFrame,
                        contactState.IdealContactFrame,
                        contactPointActual_headLocal,
                        contactPointIntent_headLocal,
                        attrs,
                        _rng,
                        out float timingOffsetMs,
                        out Vector2 contactPointError,
                        out ContactQualityLabel qualityLabel);

                    contactState.TimingOffsetMs    = timingOffsetMs;
                    contactState.ContactPointError = contactPointError;
                    contactState.ContactQualityScalar = qualityScalar;

                    // Heading #10 remains the sole authority for Head contact geometry. W3 needs one
                    // composition seam before any ball mutation, so record this real geometry-qualified
                    // participant in canonical agent order. Registration into #10's own duel happens
                    // after the optional cross-system arbiter has had a chance to suppress a loser.
                    if (_preparedHeadCount >= _preparedHeadAgentIds.Length)
                    {
                        throw new InvalidOperationException(
                            "Prepared Heading contact buffer overflow: capacity=" +
                            _preparedHeadAgentIds.Length.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".");
                    }
                    _preparedHeadAgentIds[_preparedHeadCount] = agentId;
                    _preparedHeadCenters[_preparedHeadCount] = headCentre_ws;
                    _preparedHeadCount++;
                }

                if (TestOnly_ReachabilityObserver != null)
                {
                    ObserveReachability(
                        currentFrame == eligibility.PredictedContactFrame
                            ? HeadingReachabilityKind.Prepared
                            : HeadingReachabilityKind.Pending,
                        agentId, currentFrame, true, in agentState, in freshBall, agentHeadZ,
                        contactState.JumpStartFrame, contactState.JumpReachM, in eligibility, default);
                }

                // Do not update PrevFrameFacingDirection on the contact frame; Pass 2 needs the
                // previous frame's value for DeriveHeadAngularVelocity finite-difference (§3.6 FR-HE-032).
                if (currentFrame != eligibility.PredictedContactFrame)
                {
                    contactState.PrevFrameFacingDirection = agentState.FacingDirection;
                }
            }

            // W3 composition boundary: #10 has now prepared real Head geometry, but has not resolved
            // its duel or touched the ball. The optional host may combine this with #11 Hand geometry.
            frameArbiter?.ArbitratePreparedHeadContacts(
                this, agentStates, currentBall, currentFrame, currentMatchTime);

            // Register only Head participants that survived cross-system arbitration. With no arbiter
            // this is exactly the pre-W3 canonical agent-order registration.
            for (int i = 0; i < _preparedHeadCount; i++)
            {
                int agentId = _preparedHeadAgentIds[i];
                if (_preparedHeadSuppressedByAgent[agentId])
                {
                    continue;
                }
                float baseScore = HeadingDuelResolution.ComputeBaseScore(_agentAttrs[agentId]);
                _duelResolution.RegisterDuelCandidate(agentId, currentMatchTime, baseScore);
            }

            // Pass 2: resolve duels and emit events.
            _duelResolution.ResolveAll(_rng);

            for (int agentId = 0; agentId < HeadingMechanicsConstants.MaxAgents; agentId++)
            {
                if (!_intentActive[agentId])
                {
                    continue;
                }

                ref HeaderContactState contactState = ref _contactStates[agentId];
                if (contactState.ActualContactFrame != currentFrame)
                {
                    continue;
                }

                HeadingAgentAttributes attrs      = _agentAttrs[agentId];
                ref HeaderIntent       intent     = ref _intents[agentId];
                AgentState             agentState = agentStates[agentId];
                float agentHeadZ = HeadingJumpKinematics.ComputeHeadZ(
                    contactState.JumpStartFrame,
                    contactState.JumpReachM,
                    currentFrame);

                Vector3 headCentre_ws = new Vector3(
                    agentState.Position.x,
                    agentState.Position.y,
                    agentHeadZ);

                // §3.5.1 (ERR-010-002): one owner for the contact geometry, shared with Pass 1 above.
                //
                // Pass 1 reassigns currentBall from each agent's own FR-HE-033 re-query, so by the time
                // Pass 2 runs it holds the last-evaluated agent's freshBall. That is the same physical
                // ball every agent saw this frame — the re-query reads one ball system at one frame —
                // so both passes resolve identical geometry from identical inputs. The pre-fix code
                // achieved that only by having written the same expression twice.
                //
                // The 3-D contact point is taken directly and NOT rebuilt from the 2-D head-local
                // projection. Rebuilding it (the pre-fix Pass 2) pinned contactPointActual_ws.z to the
                // head centre's z, so the §3.5 reflection normal was always horizontal and
                // reflected.z == v̂_in.z — a dropping cross was headed further DOWN and no header
                // could lift the ball. AR-3 M-1's fix, which stopped the lateral offset being injected
                // as height, is preserved: the lateral term still maps to the agent-left axis.
                ResolveContactGeometry(
                    in intent,
                    in attrs,
                    currentBall.Position,
                    currentBall.Velocity,
                    headCentre_ws,
                    agentState.FacingDirection,
                    out Vector2 contactPointActual_headLocal,
                    out Vector2 unusedAimHeadLocal,
                    out Vector3 contactPointActual_ws);

                if (_preparedHeadSuppressedByAgent[agentId])
                {
                    EmitFailedAttempt(
                        agentId,
                        FailureCause.DisturbedInDuel,
                        currentBall,
                        currentMatchTime,
                        contactState.TimingOffsetMs,
                        agentStates);
                    _telemetry.RecordDuelOutcome(false, true);
                    _intentActive[agentId] = false;
                    if (TestOnly_ReachabilityObserver != null)
                    {
                        ObserveReachability(HeadingReachabilityKind.Failed, agentId, currentFrame, true,
                            in agentState, in currentBall, agentHeadZ, contactState.JumpStartFrame,
                            contactState.JumpReachM, default, FailureCause.DisturbedInDuel);
                    }
                    continue;
                }

                // Find this agent's duel result.
                int  duelId          = _preparedHeadExternalDuelIdByAgent[agentId];
                bool isWinner        = true;
                float disturbance    = 0.0f;

                for (int d = 0; d < _duelResolution.DuelCount; d++)
                {
                    ContestedDuelContext duel = _duelResolution.GetDuel(d);
                    for (int p = 0; p < duel.ParticipantCount; p++)
                    {
                        if (_duelResolution.GetParticipantAgentId(duel.BufferStartIndex, p) == agentId)
                        {
                            // Preserve a W3 cross-system duel id when this Head is the sole survivor
                            // handed into #10. A native multi-Head #10 duel remains #10-owned.
                            if (duel.ParticipantCount > 1)
                            {
                                duelId = duel.DuelId;
                            }
                            isWinner   = duel.WinnerAgentId == agentId;
                            disturbance = _duelResolution.GetDisturbanceFactor(duel.BufferStartIndex, p);
                            break;
                        }
                    }
                }

                float effectiveQuality = contactState.ContactQualityScalar * (1.0f - disturbance);

                if (!isWinner && effectiveQuality < HeadingMechanicsConstants.MinContactQuality)
                {
                    // FR-HE-026: loser below threshold emits failed event.
                    EmitFailedAttempt(agentId, FailureCause.DisturbedInDuel, currentBall, currentMatchTime, contactState.TimingOffsetMs, agentStates);
                    _telemetry.RecordDuelOutcome(false, false);
                    _intentActive[agentId] = false;
                    if (TestOnly_ReachabilityObserver != null)
                    {
                        ObserveReachability(HeadingReachabilityKind.Failed, agentId, currentFrame, true,
                            in agentState, in currentBall, agentHeadZ, contactState.JumpStartFrame,
                            contactState.JumpReachM, default, FailureCause.DisturbedInDuel);
                    }
                    continue;
                }

                // Compute outgoing velocity.
                Vector3 outgoingVelocity = HeadingPowerAngle.ComputeOutgoingVelocity(
                    attrs,
                    intent,
                    effectiveQuality,
                    contactPointActual_ws,
                    headCentre_ws,
                    currentBall.Velocity);

                // Compute outgoing spin.
                Vector3 outgoingSpin = HeadingSpinTransfer.ComputeOutgoingSpin(
                    currentBall.AngularVelocity,
                    contactPointActual_headLocal,
                    agentState.FacingDirection,
                    contactState.PrevFrameFacingDirection);

                // Own-goal flag.
                bool ownGoalFlag = HeadingPowerAngle.ComputeOwnGoalFlag(
                    outgoingVelocity,
                    currentBall.Position,
                    attrs.TeamId);

                // Re-compute quality label for the effective quality (winner may be unchanged; loser may be disturbed).
                float timingOff  = contactState.TimingOffsetMs;
                ContactQualityLabel qualLabel;
                if (timingOff < -HeadingMechanicsConstants.EarlyLabelThresholdMs)
                    qualLabel = ContactQualityLabel.Early;
                else if (timingOff > HeadingMechanicsConstants.LateLabelThresholdMs)
                    qualLabel = ContactQualityLabel.Late;
                else
                    qualLabel = ContactQualityLabel.OnTime;

                // Apply kick to ball (winner only, or undisturbed loser — both paths reach here).
                _ballSystem.ApplyKick(outgoingVelocity, outgoingSpin, agentId, currentMatchTime);

                // Publish HeaderExecutedEvent.
                HeaderExecutedEvent evt = new HeaderExecutedEvent
                {
                    AgentId                 = agentId,
                    MatchTime               = currentMatchTime,
                    ContactQualityScalar    = effectiveQuality,
                    ContactQualityLabel     = qualLabel,
                    ContactPoint            = contactPointActual_headLocal,
                    IncomingBallState       = currentBall,
                    OutgoingVelocity        = outgoingVelocity,
                    OutgoingSpin            = outgoingSpin,
                    ContestedDuelId         = duelId,
                    OwnGoalShapedTrajectory = ownGoalFlag,
                    SetPieceContext         = intent.SetPieceContext
                };

                EventBusStub.Publish(in evt);

                _telemetry.RecordContactQuality(effectiveQuality, qualLabel);
                _telemetry.RecordDuelOutcome(isWinner, !isWinner);
                if (ownGoalFlag) _telemetry.RecordOwnGoalFlag();

                // Landing: set GROUNDED with DIVING_HEADER if appropriate (AM #2 §3.1.2).
                // Stage 0: aerial exit is managed externally; #10 just deactivates intent.
                _intentActive[agentId] = false;
                if (TestOnly_ReachabilityObserver != null)
                {
                    ObserveReachability(HeadingReachabilityKind.Executed, agentId, currentFrame, true,
                        in agentState, in currentBall, agentHeadZ, contactState.JumpStartFrame,
                        contactState.JumpReachM, default, default);
                }
            }
        }

        // ── Private helpers ──────────────────────────────────────────────────────────

        // #441: callers check TestOnly_ReachabilityObserver first, so production builds no sample.
        private void ObserveReachability(
            HeadingReachabilityKind kind,
            int agentId,
            int frame,
            bool wasActive,
            in AgentState agent,
            in BallState ball,
            float headZ,
            int jumpStartFrame,
            float jumpReachM,
            in EligibilityResult eligibility,
            FailureCause cause)
        {
            Action<HeadingReachabilitySample> observer = TestOnly_ReachabilityObserver;
            if (observer == null)
            {
                return;
            }

            observer(new HeadingReachabilitySample(
                kind, agentId, frame, wasActive, in agent, in ball, headZ,
                jumpStartFrame, jumpReachM, in eligibility, cause));
        }

        private void EmitFailedAttempt(
            int agentId,
            FailureCause cause,
            BallState ball,
            float matchTime,
            float timingOffsetMs,
            AgentState[] agentStates)
        {
            float missDistance = ComputeClosestApproach(ball, agentStates, agentId);

            HeaderAttemptFailedEvent evt = new HeaderAttemptFailedEvent
            {
                AgentId       = agentId,
                MatchTime     = matchTime,
                MissDistanceM = missDistance,
                TimingOffsetMs = timingOffsetMs,
                FailureCause  = cause
            };

            EventBusStub.Publish(in evt);
            _telemetry.RecordFailedAttempt(cause);
        }

        private float ComputeClosestApproach(BallState ball, AgentState[] agentStates, int agentId)
        {
            // Stage 0 approximation: return ball distance from last-known head position.
            // Full attempt-window sweep is a Stage 0+1 refinement.
            if (agentStates == null || (uint)agentId >= (uint)agentStates.Length)
            {
                return float.MaxValue;
            }

            ref HeaderContactState contactState = ref _contactStates[agentId];
            float headZ = HeadingJumpKinematics.ComputeHeadZ(
                contactState.JumpStartFrame,
                contactState.JumpReachM,
                contactState.PredictedContactFrame >= 0 ? contactState.PredictedContactFrame : 0);

            Vector3 headPos = new Vector3(
                agentStates[agentId].Position.x,
                agentStates[agentId].Position.y,
                headZ);

            return Vector3.Distance(ball.Position, headPos);
        }

        /// <summary>
        /// §3.5.1 (ERR-010-002) — resolves the aimed contact geometry for one contact frame.
        ///
        /// <para>Single owner of the contact point, called from BOTH passes of <see cref="Update"/>.
        /// Before ERR-010-002 each pass computed it independently from ball-vs-head geometry — the
        /// parallel-surface shape this project keeps filing against itself — and neither read
        /// <c>TargetIntent</c>, so the header was a passive mirror.</para>
        ///
        /// <para>Three outputs, because the spec needs the contact point in two frames at once:
        /// <paramref name="actual_ws"/> is the full 3-D point the §3.5 reflection normal is taken
        /// from, while <paramref name="actualHeadLocal"/> is its 2-D head-local projection, which is
        /// all §3.4's <c>pointError</c> and §3.6's spin transfer are defined over (Appendix D pins that
        /// frame as 2-D: +x facing-forward, +y agent-left). Reconstructing the world point FROM the
        /// 2-D projection — what the pre-fix Pass 2 did — forces
        /// <c>actual_ws.z == headCentre.z</c>, hence a permanently horizontal normal, hence
        /// <c>reflected.z == v̂_in.z</c>: a descending ball stayed descending and no header could ever
        /// lift the ball. The 3-D point is therefore carried directly rather than round-tripped.</para>
        ///
        /// <para>Radial magnitude is preserved from the geometric contact exactly as before; only the
        /// DIRECTION is steered. That keeps §3.6's axial-offset input and §3.4's error scale on their
        /// existing footing so this landing changes one thing.</para>
        /// </summary>
        private static void ResolveContactGeometry(
            in HeaderIntent intent,
            in HeadingAgentAttributes attrs,
            Vector3 ballPos,
            Vector3 ballVelocity,
            Vector3 headCentre_ws,
            Vector2 facingDir,
            out Vector2 actualHeadLocal,
            out Vector2 aimHeadLocal,
            out Vector3 actual_ws)
        {
            Vector3 delta = ballPos - headCentre_ws;
            float radius = HeadingMechanicsConstants.HeadContactVolumeRadiusM;

            // Radial magnitude of the geometric contact, clamped to the head surface (pre-fix behaviour).
            float magnitude = Mathf.Min(delta.magnitude, radius);

            Vector3 geometricNormal = delta.sqrMagnitude < HeadingMechanicsConstants.SURFACE_NORMAL_EPSILON_SQ
                ? Vector3.zero
                : delta.normalized;

            // The aim is solved at the NOMINAL outgoing speed — the speed this header would carry on a
            // perfect contact. Solving it at the achieved speed would be circular: achieved speed comes
            // from contact quality, which comes from the error between aim and achieved. A player aims
            // for the target expecting to strike it well, and execution then degrades what he gets.
            float nominalSpeed = HeadingPowerAngle.ComputeOutgoingSpeed(
                attrs, intent, HeadingMechanicsConstants.PERFECT_CONTACT_QUALITY);

            Vector3 aimNormal = Vector3.zero;
            if (ballVelocity.sqrMagnitude >= HeadingMechanicsConstants.DEGENERACY_EPSILON_SQ &&
                IsFiniteVector(ballVelocity))
            {
                Vector3 incident = -ballVelocity.normalized;
                Vector3 aimDirection = HeadingAim.ComputeAimDirection(ballPos, intent.TargetIntent, nominalSpeed);
                aimNormal = HeadingAim.ComputeAimNormal(incident, aimDirection);
            }

            Vector3 achievedNormal = HeadingAim.ComputeAchievedNormal(
                geometricNormal, aimNormal, NormalisedHeading(attrs));

            actual_ws = headCentre_ws + achievedNormal * magnitude;
            actualHeadLocal = ProjectToHeadLocal(achievedNormal * magnitude, facingDir);

            // A degenerate aim leaves intent equal to achieved, so pointError is zero and §3.4 charges
            // nothing for an aim that was never expressible.
            aimHeadLocal = aimNormal.sqrMagnitude < HeadingMechanicsConstants.SURFACE_NORMAL_EPSILON_SQ
                ? actualHeadLocal
                : ProjectToHeadLocal(aimNormal * magnitude, facingDir);
        }

        /// <summary>Normalised Heading attribute [0, 1] — §3.5.1's steer authority (ERR-010-002).</summary>
        private static float NormalisedHeading(in HeadingAgentAttributes attrs)
        {
            float clamped = Mathf.Clamp(
                attrs.Heading,
                HeadingMechanicsConstants.ATTR_MIN,
                HeadingMechanicsConstants.ATTR_MAX);
            return clamped / HeadingMechanicsConstants.ATTR_MAX;
        }

        private static bool IsFiniteVector(Vector3 v)
        {
            return float.IsFinite(v.x) && float.IsFinite(v.y) && float.IsFinite(v.z);
        }

        /// <summary>
        /// Projects a world-space head-surface offset into the 2-D head-local frame
        /// (origin = head centre, +x = agent.facing forward, +y = agent-left lateral; Appendix D).
        /// The vertical component is dropped BY DEFINITION of that frame — §3.4 and §3.6 are the only
        /// consumers and both are defined over it. The reflection uses the 3-D point instead.
        /// </summary>
        private static Vector2 ProjectToHeadLocal(Vector3 offset, Vector2 facingDir)
        {
            Vector3 fwd  = new Vector3(facingDir.x, facingDir.y, 0.0f);
            Vector3 left = new Vector3(-facingDir.y, facingDir.x, 0.0f);

            return new Vector2(Vector3.Dot(offset, fwd), Vector3.Dot(offset, left));
        }

        private Vector3 ClampToPitch(Vector3 pos, int agentId)
        {
            float pitchX = HeadingMechanicsConstants.PitchLengthM;
            float pitchY = HeadingMechanicsConstants.PitchWidthM;

            bool clamped = pos.x < 0.0f || pos.x > pitchX ||
                           pos.y < 0.0f || pos.y > pitchY;

            if (clamped)
            {
                _telemetry.WarnTargetIntentClamped(agentId);
            }

            return new Vector3(
                Mathf.Clamp(pos.x, 0.0f, pitchX),
                Mathf.Clamp(pos.y, 0.0f, pitchY),
                pos.z);
        }

        private static Vector2 ClampToHeadEnvelope(Vector2 contactPoint)
        {
            float radius = HeadingMechanicsConstants.HeadContactVolumeRadiusM;
            if (contactPoint.sqrMagnitude > radius * radius)
            {
                return contactPoint.normalized * radius;
            }

            return contactPoint;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                   |
// | 1.0     | 2026-05-28 | —      | Initial implementation.                                                         |
// | 1.1     | 2026-05-28 | —      | AR-1 H-1: EmitFailedAttempt gains AgentState[] agentStates parameter; all three  |
// |         |            |        | call sites updated so ComputeClosestApproach receives real agent positions.      |
// | 1.2     | 2026-05-28 | —      | AR-2 M: PrevFrameFacingDirection no longer overwritten on the contact frame;      |
// |         |            |        | fixes zero headAngularVelocity in spin finite-difference (§3.6 FR-HE-032).       |
// | 1.3     | 2026-05-28 | —      | AR-2 H-2: CollisionConsumer property + using CollisionSystem added.               |
// |         |            |        | AR-2 M-5: WarnBallStateStale telemetry call added on stale BallState snapshot.   |
// |         |            |        | AR-2 L-3: Redundant self-assignment _contactStates[agentId]=contactState removed. |
// | 1.4     | 2026-06-12 | —      | Build fix (dotnet CI gate): using UnityEngine.Profiling -> Unity.Profiling.       |
// |         |            |        | ProfilerMarker's actual namespace is Unity.Profiling; the old using was CS0246    |
// |         |            |        | under Unity and the Linux compile gate alike, so this assembly could not have     |
// |         |            |        | compiled in-engine. No functional change.                                         |
// | 1.5     | 2026-06-14 | —      | AR-3 M-1: Pass-2 head-local→world contact-point reconstruction mapped the         |
// |         |            |        | lateral (+y) head-local offset onto world Z, tilting the reflection normal        |
// |         |            |        | vertically for off-centre headers; now reconstructed on the (-facing.y,facing.x)  |
// |         |            |        | left axis, exactly inverting ComputeContactPointHeadLocal. Centred headers        |
// |         |            |        | unaffected (why unit tests passed).                                               |
// | 1.6     | 2026-07-23 | —      | GK/Heading engine-integration Phase 2: CaptureState() bundles the per-agent       |
// |         |            |        | cross-tick arrays into a HeadingTickState view; RestoreState(in) copies them      |
// |         |            |        | back into the live containers (the Match Engine v18 snapshot seam).               |
// | 1.7     | 2026-08-09 | —      | ERR-010-002: the header aim had no owner (delegated to Decision Tree #8, which    |
// |         |            |        | cannot emit a header at all). New ResolveContactGeometry is the single owner of   |
// |         |            |        | contact-point derivation, read by both Update passes (was two independent,       |
// |         |            |        | only-by-coincidence-agreeing derivations); the 3-D contact point is carried       |
// |         |            |        | directly instead of round-tripped through its 2-D head-local projection, which    |
// |         |            |        | had pinned contactPointActual.z to the head centre and made every reflection      |
// |         |            |        | normal horizontal. Calls the new §3.5.1 / HeadingAim.cs three-step aim solve.     |
// |         |            |        | Retroactive version-history row (adversarial review of the landing, Finding 4) —  |
// |         |            |        | no further logic change from this row itself.                                     |
// | 1.8     | 2026-09-22 | —      | W3: prepared Head geometry hook runs between #10 contact qualification and duel/application; host may suppress only already-prepared participants, preserving direct-call behavior when no arbiter is supplied. |
// | 1.9     | 2026-09-22 | —      | W3 provenance: a Head surviving mixed Hand/Head arbitration retains the cross-system duel id in HeaderExecutedEvent instead of being mislabeled uncontested after loser suppression. Frame-local only; no snapshot/RNG change. |
// | 1.10    | 2026-10-10 | —      | #441 counters: internal TestOnly_ReachabilityObserver (null in production) receives a copied HeadingReachabilitySample at commit, cancel, jump start, each Pass-1 evaluation, prepared contact, failure, landing drop and execution. Every call site is guarded by a null check; no state, snapshot, RNG, event or ball path reads it. |
// | 1.11    | 2026-12-04 | —      | #441 / ERR-010-006: early predictions and misses remain pending through the inclusive contact window, bounded by landing. |
// | 1.12    | 2026-12-04 | —      | PR #574 review: derive attempt expiry from the jump start frame. |
// | 1.13    | 2026-12-07 | —      | #441: a forecast apex can hold an attempt until takeoff within the tactical stride. |
// | 1.14    | 2026-12-07 | —      | ERR-010-007 review: expose the active attempt to the Stage 0 producer. |
#endregion
