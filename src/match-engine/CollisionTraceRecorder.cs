// File:     src/match-engine/CollisionTraceRecorder.cs
// Created:  2026-12-12
// Author:   —
// Spec:     Collision System #3 FR-07 (ERR-003-011); Agent Movement #2 §3.1.5; Code Standards #20.
//           docs/tracking/collision-grounded-review-preregistration.md §3 and §8.
// Purpose:  Test-only, tick-stamped observation of one tick's collision step and the knockdown
//           hand-off to movement. Null by default on the engine; never serialized; never read by
//           simulation code, so arming it changes no outcome, RNG draw or digest.

using UnityEngine;

using TacticalDirector.BallPhysics;

namespace TacticalDirector.MatchEngine
{
    /// <summary>What happened to the Resolve phase's collision pass on one tick.</summary>
    internal enum CollisionPassStatus : byte
    {
        /// <summary>Resolve has not reached the collision step yet (or this tick has no Resolve record).</summary>
        NotRun = 0,

        /// <summary>UpdateCollisions ran and examined every candidate pair.</summary>
        Ran = 1,

        /// <summary>UpdateCollisions ran but stopped at the MaxCollisionPairs ceiling.</summary>
        Truncated = 2,

        /// <summary>Resolve returned before the collision step because the match had ended.</summary>
        SkippedMatchEnded = 3,

        /// <summary>Resolve returned before the collision step on a pending keeper-handling whistle.</summary>
        SkippedPendingWhistle = 4
    }

    /// <summary>
    /// Ball context at the collision step, applied in this order (preregistration §4): Dead, then
    /// Held, then PassInFlight, then Loose. Whether a Held ball is held by a participant (C) or by a
    /// third player (T) is decided per pair by the analyzer from <see cref="CollisionTraceRecorder.PossessingAgentIdAtCollision"/>.
    /// </summary>
    internal enum CollisionBallContext : byte
    {
        /// <summary>Ball out of play, or a placed restart ball whose taker is only designated:
        /// a possessor with a ball that is not Controlled (MatchEngine W6 rule, MatchEngine.cs
        /// "Only BallState.Controlled denotes a physical carrier").</summary>
        Dead = 0,

        /// <summary>A physical carrier: a possessor with a Controlled ball.</summary>
        Held = 1,

        /// <summary>No carrier and a pass-in-flight receiver is set.</summary>
        PassInFlight = 2,

        /// <summary>Live ball, no carrier, no pass in flight.</summary>
        Loose = 3
    }

    /// <summary>
    /// Per-tick record of the collision step (Resolve) and of the next movement step (Physics).
    /// Fields are overwritten every tick; a test fixture reads them after each RunTick.
    /// </summary>
    internal sealed class CollisionTraceRecorder
    {
        // ── Resolve: collision pass ──────────────────────────────────────────

        /// <summary>Tick of the most recent Resolve phase.</summary>
        public long ResolveTick = -1;

        /// <summary>Status of that Resolve phase's collision pass.</summary>
        public CollisionPassStatus PassStatus;

        /// <summary>Possessor captured immediately before UpdateCollisions (NO_POSSESSION if none).</summary>
        public int PossessingAgentIdAtCollision;

        /// <summary>Pass-in-flight receiver captured immediately before UpdateCollisions.</summary>
        public int PassReceiverIdAtCollision;

        /// <summary>Ball captured immediately before UpdateCollisions (position, velocity, state).</summary>
        public BallState BallAtCollision;

        /// <summary>Agent positions captured immediately before UpdateCollisions (m, corner origin).</summary>
        public readonly Vector2[] AgentPositionsAtCollision;

        /// <summary>Agent velocities captured immediately before UpdateCollisions (m/s).</summary>
        public readonly Vector2[] AgentVelocitiesAtCollision;

        /// <summary>Pairs the pass examined (dedupe bitfield words) — valid when the pass ran.</summary>
        public ulong ExaminedPairs0, ExaminedPairs1, ExaminedPairs2, ExaminedPairs3;

        /// <summary>Agents whose knockdown flag the pass set (bit i = agent i).</summary>
        public uint KnockdownMaskAfterPass;

        /// <summary>Agents whose flag a keeper-handling whistle cleared later in the same Resolve,
        /// after the pass ran (bit i = agent i). Expected non-delivery.</summary>
        public uint CancelledKnockdownMask;

        // ── Physics: movement read of the knockdown flags ────────────────────

        /// <summary>Tick of the most recent Physics phase.</summary>
        public long PhysicsTick = -1;

        /// <summary>True when that Physics phase ran movement (false when the match had ended).</summary>
        public bool MovementRan;

        /// <summary>Agents whose set knockdown flag movement read in that Physics phase.</summary>
        public uint DeliveredKnockdownMask;

        /// <summary>Allocates the per-agent capture arrays once, when the trace is armed.</summary>
        public CollisionTraceRecorder(int agentCount)
        {
            AgentPositionsAtCollision = new Vector2[agentCount];
            AgentVelocitiesAtCollision = new Vector2[agentCount];
        }

        /// <summary>
        /// Ball context at the collision step. Dead comes first, so a designated restart taker
        /// standing over a placed ball is never classified as a live carrier.
        /// </summary>
        public CollisionBallContext BallContextAtCollision()
        {
            if (BallAtCollision.State == BallStateType.OutOfPlay) return CollisionBallContext.Dead;
            if (PossessingAgentIdAtCollision >= 0)
            {
                return BallAtCollision.State == BallStateType.Controlled
                    ? CollisionBallContext.Held
                    : CollisionBallContext.Dead;
            }
            return PassReceiverIdAtCollision >= 0
                ? CollisionBallContext.PassInFlight
                : CollisionBallContext.Loose;
        }

        /// <summary>True when the latest Resolve executed a collision pass (Ran or Truncated).</summary>
        public bool PassExecuted =>
            PassStatus == CollisionPassStatus.Ran || PassStatus == CollisionPassStatus.Truncated;

        /// <summary>Bit mask of the set entries of a per-agent flag array (bit i = agent i).</summary>
        public static uint MaskOf(bool[] flags)
        {
            uint mask = 0u;
            for (int i = 0; i < flags.Length && i < 32; i++)
            {
                if (flags[i]) mask |= 1u << i;
            }
            return mask;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                                                   |
// | 1.0     | 2026-12-12 | —      | Collision trace seam: pass status, pre-collision capture, whistle cancellation, delivery. |
// | 1.1     | 2026-12-12 | —      | Codex review: CollisionBallContext and BallContextAtCollision. Dead first: a possessor with a non-Controlled ball is a designated restart taker, not a carrier. |
#endregion
