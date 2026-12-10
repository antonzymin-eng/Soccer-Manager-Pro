// File:     src/perception-system/OcclusionFilter.cs
// Created:  2026-05-28
// Modified: 2026-12-10 (v1.3: IsOccludedCore back to its pre-P1c inline arithmetic for ball and keeper occlusion)
// Modified (prior): 2026-12-09 (P1c: IsOccludedPrecomputed reads per-observer geometry computed once per run)
// Modified (prior): 2026-09-11 (W4: keeper-specific all-body occlusion; harden participation-mask contract)
// Author:   —
// Spec:     Perception System #7 §3.2, Code Standards #20
// Purpose:  Computes shadow cone geometry for opponent occluders (§3.2.3) and tests
//           whether a candidate entity falls inside any shadow cone (§3.2.4).
//           Opponents only at Stage 0 — teammate shadow cones deferred (OQ-1).
//           W4 exposes a separate all-body query for goalkeeper line-of-sight so a friendly
//           screen can unsight the keeper without changing ordinary agent perception semantics.
//           Static class. All methods are deterministic. No side effects.

using System;

using UnityEngine;

using TacticalDirector.AgentMovement;

namespace TacticalDirector.PerceptionSystem
{
    /// <summary>
    /// Computes shadow cone occlusion geometry per §3.2. Tests candidate entities against
    /// opponent shadow cones. Conservative approximation: slightly over-occludes at very close
    /// range — agents err toward caution, never false confidence (KD-3).
    /// Opponents only at Stage 0 (OQ-1). Perception System #7 §3.2.
    /// </summary>
    public static class OcclusionFilter
    {
        /// <summary>
        /// Computes the shadow cone half-angle (degrees) that an occluder casts from the observer's
        /// perspective. Clamped to MIN_SHADOW_HALF_ANGLE floor.
        /// Perception System #7 §3.2.3.
        /// </summary>
        /// <param name="observerPos">Observer's 2D world position.</param>
        /// <param name="occluderPos">Occluder's 2D world position.</param>
        public static float ComputeShadowHalfAngleDeg(Vector2 observerPos, Vector2 occluderPos)
        {
            float distance = (occluderPos - observerPos).magnitude;
            float safeDist = Mathf.Max(distance, PerceptionConstants.AGENT_BODY_RADIUS + PerceptionConstants.OCCLUDER_DIST_GUARD);
            float sinHalf  = Mathf.Min(PerceptionConstants.AGENT_BODY_RADIUS / safeDist, 1.0f);
            float halfAngleDeg = Mathf.Asin(sinHalf) * PerceptionConstants.RAD_TO_DEG;
            return Mathf.Max(halfAngleDeg, PerceptionConstants.MIN_SHADOW_HALF_ANGLE);
        }

        /// <summary>
        /// Returns true if the target entity at targetPos is occluded from the observer by any
        /// opponent in the supplied candidate list. Depth ordering is enforced: occluder must be
        /// closer to the observer than the target (§3.2.4).
        /// Perception System #7 §3.2.4.
        /// </summary>
        /// <param name="observerPos">Observer's 2D world position.</param>
        /// <param name="targetPos">Target entity's 2D world position.</param>
        /// <param name="targetId">Agent ID of the target (to skip self-occlusion). Use -1 for ball.</param>
        /// <param name="agentStates">Full agent state array indexed 0–21.</param>
        /// <param name="candidateIds">Entity IDs returned by the spatial hash query (may include ball as -1).</param>
        /// <param name="candidateCount">Number of valid entries in candidateIds.</param>
        /// <param name="observerTeamId">Observer's team ID. Only opposite-team agents cast shadow cones (Stage 0).</param>
        public static bool IsOccluded(
            Vector2 observerPos,
            Vector2 targetPos,
            int targetId,
            AgentState[] agentStates,
            int[] candidateIds,
            int candidateCount,
            int observerTeamId,
            PerceptionAgentAttributes[] agentAttrs)
        {
            return IsOccludedCore(
                observerPos,
                targetPos,
                targetId,
                observerId: -1,
                agentStates,
                candidateIds,
                candidateCount,
                observerTeamId,
                agentAttrs,
                opponentsOnly: true,
                excludedAgents: null);
        }

        /// <summary>
        /// W4 allocation-free goalkeeper line-of-sight query across the complete agent array.
        /// This is intentionally separate from ordinary Stage-0 perception: OQ-1 remains intact,
        /// while the goalkeeper save gate can treat either team as a physical screen. Callers may
        /// provide an exclusion mask for agents that no longer participate (for example, sent-off
        /// players whose last world position is retained for deterministic bookkeeping).
        /// </summary>
        public static bool IsOccludedByAnyAgent(
            Vector2 observerPos,
            Vector2 targetPos,
            int observerId,
            AgentState[] agentStates,
            bool[] excludedAgents = null)
        {
            if (excludedAgents != null && excludedAgents.Length < agentStates.Length)
            {
                throw new ArgumentException(
                    $"excludedAgents length ({excludedAgents.Length}) must cover agentStates ({agentStates.Length}).",
                    nameof(excludedAgents));
            }

            return IsOccludedCore(
                observerPos,
                targetPos,
                targetId: -1,
                observerId,
                agentStates,
                candidateIds: null,
                candidateCount: agentStates.Length,
                observerTeamId: 0,
                agentAttrs: null,
                opponentsOnly: false,
                excludedAgents);
        }

        private static bool IsOccludedCore(
            Vector2 observerPos,
            Vector2 targetPos,
            int targetId,
            int observerId,
            AgentState[] agentStates,
            int[] candidateIds,
            int candidateCount,
            int observerTeamId,
            PerceptionAgentAttributes[] agentAttrs,
            bool opponentsOnly,
            bool[] excludedAgents)
        {
            float targetDistSq = (targetPos - observerPos).sqrMagnitude;
            float targetBearing = Mathf.Atan2(
                targetPos.y - observerPos.y,
                targetPos.x - observerPos.x) * PerceptionConstants.RAD_TO_DEG;

            int sourceCount = candidateIds == null ? agentStates.Length : candidateCount;
            for (int i = 0; i < sourceCount; i++)
            {
                int occluderId = candidateIds == null ? i : candidateIds[i];

                // Skip: ball entities, the target itself, the observer itself, and bodies that are
                // no longer participating in the match (for example a sent-off player).
                if (occluderId < 0
                    || occluderId == targetId
                    || occluderId == observerId
                    || (excludedAgents != null && excludedAgents[occluderId]))
                {
                    continue;
                }

                // The canonical Stage-0 query remains opponent-only (OQ-1). The W4 goalkeeper query
                // opts out of this one filter while sharing exactly the same shadow/depth geometry.
                if (opponentsOnly && agentAttrs[occluderId].TeamId == observerTeamId)
                {
                    continue;
                }

                Vector2 occluderPos  = agentStates[occluderId].Position;
                float occluderDistSq = (occluderPos - observerPos).sqrMagnitude;

                // Depth ordering: occluder must be closer than target.
                if (occluderDistSq >= targetDistSq)
                {
                    continue;
                }

                float shadowHalfAngle = ComputeShadowHalfAngleDeg(observerPos, occluderPos);
                float occluderBearing = Mathf.Atan2(
                    occluderPos.y - observerPos.y,
                    occluderPos.x - observerPos.x) * PerceptionConstants.RAD_TO_DEG;

                float bearingDiff = Mathf.Abs(targetBearing - occluderBearing);
                if (bearingDiff > PerceptionConstants.HALF_CIRCLE_DEG)
                {
                    bearingDiff = PerceptionConstants.FULL_CIRCLE_DEG - bearingDiff;
                }

                if (bearingDiff <= shadowHalfAngle)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The canonical opponent-only test of <see cref="IsOccluded"/>, reading per-observer geometry
        /// that the caller computed once for the whole pipeline run instead of recomputing it for every
        /// (target, occluder) pair (perception-shared-pass-design P1c). Each array is indexed by agent ID
        /// and must hold, for the current observer: <c>bearingDeg[j]</c> =
        /// <see cref="FovCalculator.ComputeBearingDeg"/>, <c>distSq[j]</c> = squared distance, and
        /// <c>shadowHalfAngleDeg[j]</c> = <see cref="ComputeShadowHalfAngleDeg"/>. Given those, the result
        /// equals <see cref="IsOccluded"/> for the same inputs on .NET 8: the filters, depth ordering and
        /// cone test are the same expressions. Stored float bearings are rounded, so under Unity's Mono a
        /// boundary case can differ in the last bits from the inline evaluation (P1c host evidence,
        /// docs/tracking/evidence/host-p1c-20261210/). Perception System #7 §3.2.3–§3.2.4.
        /// </summary>
        /// <param name="targetId">Agent ID of the entity being tested.</param>
        /// <param name="candidateIds">Candidate IDs from the spatial query (ball = negative, skipped).</param>
        /// <param name="candidateCount">Number of valid entries in candidateIds.</param>
        /// <param name="observerTeamId">Observer's team; same-team bodies never occlude (OQ-1).</param>
        /// <param name="agentAttrs">Per-agent attributes (TeamId).</param>
        /// <param name="bearingDeg">Observer-to-agent bearings, degrees.</param>
        /// <param name="distSq">Observer-to-agent squared distances, m².</param>
        /// <param name="shadowHalfAngleDeg">Shadow half-angle each agent casts on the observer, degrees.</param>
        public static bool IsOccludedPrecomputed(
            int targetId,
            int[] candidateIds,
            int candidateCount,
            int observerTeamId,
            PerceptionAgentAttributes[] agentAttrs,
            float[] bearingDeg,
            float[] distSq,
            float[] shadowHalfAngleDeg)
        {
            float targetDistSq  = distSq[targetId];
            float targetBearing = bearingDeg[targetId];

            for (int i = 0; i < candidateCount; i++)
            {
                int occluderId = candidateIds[i];

                if (occluderId < 0 || occluderId == targetId)
                {
                    continue;
                }

                if (agentAttrs[occluderId].TeamId == observerTeamId)
                {
                    continue;
                }

                if (distSq[occluderId] >= targetDistSq)
                {
                    continue;
                }

                if (ShadowCovers(targetBearing, bearingDeg[occluderId], shadowHalfAngleDeg[occluderId]))
                {
                    return true;
                }
            }

            return false;
        }

        // §3.2.4 cone test over precomputed bearings: the target lies inside the occluder's shadow when the
        // wrapped bearing difference is within the shadow half-angle. IsOccludedCore keeps its own inline
        // copy so the ball and keeper queries evaluate exactly as before P1c on Unity's Mono.
        private static bool ShadowCovers(float targetBearing, float occluderBearing, float shadowHalfAngle)
        {
            float bearingDiff = Mathf.Abs(targetBearing - occluderBearing);
            if (bearingDiff > PerceptionConstants.HALF_CIRCLE_DEG)
            {
                bearingDiff = PerceptionConstants.FULL_CIRCLE_DEG - bearingDiff;
            }

            return bearingDiff <= shadowHalfAngle;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                                    |
// | 1.3     | 2026-12-10 | —      | IsOccludedCore restored to its pre-P1c inline body (byte-identical to main 9f4207c8), so ball occlusion and KeeperPerceptionGate keep base's Unity Mono arithmetic; only IsOccludedPrecomputed uses ShadowCovers (Codex review of PR #580). |
// | 1.2     | 2026-12-09 | —      | P1c: IsOccludedPrecomputed (same test over per-observer bearings, squared distances and shadow half-angles); ShadowCovers shared by all queries; bearings via FovCalculator.ComputeBearingDeg. |
// | 1.1     | 2026-09-11 | —      | W4: add hardened keeper all-body LOS while Stage-0 semantics stay fixed. |
// | 1.0     | 2026-05-28 | —      | Initial implementation.                                                  |
#endregion
