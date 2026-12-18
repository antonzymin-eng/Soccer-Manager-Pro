// File:     src/match-engine/MatchEngine.CollisionTrace.cs
// Created:  2026-12-12
// Author:   —
// Spec:     Collision System #3 FR-07 (ERR-003-011); Agent Movement #2 §3.1.5; Code Standards #20.
//           docs/tracking/collision-grounded-review-preregistration.md §3 and §8.
// Purpose:  Collision trace seam on the engine side: the null-by-default recorder field, the
//           capture helpers the Resolve/Physics phases call when it is armed, and the TestOnly
//           accessors. Observation only: nothing here is serialized or read by simulation code.

using TacticalDirector.CollisionSystem;

namespace TacticalDirector.MatchEngine
{
    public sealed partial class MatchEngine
    {
        // Null by default. The phases test `_collisionTrace != null` (a field null check, no
        // virtual dispatch) before calling any helper below. Within-tick observation state only,
        // like _prevTickBallPosition: never serialized, never restored, never read by simulation.
        private CollisionTraceRecorder _collisionTrace;

        // Resolve, immediately before UpdateCollisions: ball context and kinematics at contact.
        private void TraceBeforeCollisions(long tick)
        {
            CollisionTraceRecorder t = _collisionTrace;
            t.ResolveTick = tick;
            t.PassStatus = CollisionPassStatus.NotRun;
            t.KnockdownMaskAfterPass = 0u;
            t.CancelledKnockdownMask = 0u;
            t.PossessingAgentIdAtCollision = _possessingAgentId;
            t.PassReceiverIdAtCollision = _passInFlightReceiverId;
            t.BallAtCollision = _ball;
            for (int i = 0; i < t.AgentPositionsAtCollision.Length; i++)
            {
                t.AgentPositionsAtCollision[i] = _agents[i].Position;
                t.AgentVelocitiesAtCollision[i] = _agents[i].Velocity;
            }
        }

        // Resolve, immediately after UpdateCollisions: pass status, examined pairs, flags set.
        private void TraceAfterCollisions()
        {
            CollisionTraceRecorder t = _collisionTrace;
            t.PassStatus = _collisionSystem.LastPassTruncated
                ? CollisionPassStatus.Truncated
                : CollisionPassStatus.Ran;
            _collisionSystem.CaptureExaminedPairs(
                out t.ExaminedPairs0, out t.ExaminedPairs1, out t.ExaminedPairs2, out t.ExaminedPairs3);
            t.KnockdownMaskAfterPass = CollisionTraceRecorder.MaskOf(_isCollisionKnockdown);
        }

        // Resolve returned before the collision step.
        private void TraceResolveSkipped(long tick, CollisionPassStatus reason)
        {
            _collisionTrace.ResolveTick = tick;
            _collisionTrace.PassStatus = reason;
            _collisionTrace.KnockdownMaskAfterPass = 0u;
            _collisionTrace.CancelledKnockdownMask = 0u;
        }

        // FinishKeeperWhistle, just before it clears the knockdown flags. Only a clear after an
        // executed pass in the same Resolve cancels a delivery; a clear before the pass removes
        // flags movement already read in this tick's Physics.
        private void TraceKeeperWhistleClear()
        {
            if (_collisionTrace.PassExecuted && _collisionTrace.ResolveTick == (long)_clock.CurrentTick)
            {
                _collisionTrace.CancelledKnockdownMask = CollisionTraceRecorder.MaskOf(_isCollisionKnockdown);
            }
        }

        // Physics entry: reset the movement-read record (stays MovementRan = false on full time).
        private void TracePhysicsBegin(long tick)
        {
            _collisionTrace.PhysicsTick = tick;
            _collisionTrace.MovementRan = false;
            _collisionTrace.DeliveredKnockdownMask = 0u;
        }

        // Physics, immediately before movement reads the flags.
        private void TraceMovementRead()
        {
            _collisionTrace.MovementRan = true;
            _collisionTrace.DeliveredKnockdownMask = CollisionTraceRecorder.MaskOf(_isCollisionKnockdown);
        }

        /// <summary>
        /// Test-only: arms the collision trace (engine recorder and Collision System contact records)
        /// and returns the recorder. Observation only; see the preregistration §8 acceptance criteria.
        /// </summary>
        internal CollisionTraceRecorder TestOnly_ArmCollisionTrace()
        {
            if (_collisionTrace == null)
            {
                _collisionTrace = new CollisionTraceRecorder(MatchEngineConstants.SQUAD_SIZE);
            }
            _collisionSystem.SetContactRecording(true);
            return _collisionTrace;
        }

        /// <summary>Test-only: agent-agent records from the latest executed collision pass.</summary>
        internal int TestOnly_CollisionContactRecordCount => _collisionSystem.ContactRecordCount;

        /// <summary>Test-only: one agent-agent record from the latest executed collision pass.</summary>
        internal AgentAgentContactRecord TestOnly_CollisionContactRecord(int index) =>
            _collisionSystem.GetContactRecord(index);
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                                    |
// | 1.0     | 2026-12-12 | —      | Collision trace seam: recorder field, phase capture helpers, accessors. |
#endregion
