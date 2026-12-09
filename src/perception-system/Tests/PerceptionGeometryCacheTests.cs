// File:     src/perception-system/Tests/PerceptionGeometryCacheTests.cs
// Created:  2026-12-09
// Modified: 2026-12-09
// Author:   —
// Spec:     Perception System #7 §3.1.2, §3.2.3–§3.2.4; docs/tracking/perception-shared-pass-design.md §3.1 (P1c)
// Purpose:  Locks the P1c per-observer geometry cache to the per-pair functions it replaces in
//           PerceptionSystem.RunAgentPipeline. Over seeded random layouts (open and congested), the
//           cached separation must equal ComputeAngularSeparationDeg bit for bit, and
//           IsOccludedPrecomputed must return IsOccluded's answer for every (observer, target) pair.
//           The full-match digest identity measured at landing is evidence, not a lock; this is the lock.

using NUnit.Framework;
using UnityEngine;

using TacticalDirector.AgentMovement;

namespace TacticalDirector.PerceptionSystem.Tests
{
    [TestFixture]
    internal sealed class PerceptionGeometryCacheTests
    {
        private const int AgentCount = 22;
        private const int TeamSize   = 11;
        private const int Layouts    = 400;
        private const ulong Seed     = 0x5EED_7C1C_0000_0001UL;

        // SplitMix64 (Spec #16 §3.4.4): deterministic layout generator; the test must not depend on
        // System.Random's implementation.
        private static ulong NextU64(ref ulong state)
        {
            unchecked // Spec #16 §3.4.4
            {
                state += 0x9E3779B97F4A7C15UL;
                ulong z = state;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }

        private static float NextFloat(ref ulong state, float min, float max)
        {
            float unit = (NextU64(ref state) >> 40) / (float)(1UL << 24);
            return min + unit * (max - min);
        }

        private static void FillLayout(ref ulong rng, int layout, AgentState[] agents, out Vector2[] facing)
        {
            // Alternate full-pitch layouts with a congested 15 m × 12 m box, where shadows overlap often.
            bool congested = (layout & 1) == 1;
            float x0 = congested ? NextFloat(ref rng, 0f, 90f) : 0f;
            float y0 = congested ? NextFloat(ref rng, 0f, 56f) : 0f;
            float w  = congested ? 15f : 105f;
            float h  = congested ? 12f : 68f;

            facing = new Vector2[AgentCount];
            for (int i = 0; i < AgentCount; i++)
            {
                agents[i].Position = new Vector2(x0 + NextFloat(ref rng, 0f, w), y0 + NextFloat(ref rng, 0f, h));
                float a = NextFloat(ref rng, -Mathf.PI, Mathf.PI);
                facing[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            }
        }

        private static PerceptionAgentAttributes[] MakeAttributes()
        {
            var attrs = new PerceptionAgentAttributes[AgentCount];
            for (int i = 0; i < AgentCount; i++)
            {
                attrs[i] = PerceptionAgentAttributes.CreateDefault();
                attrs[i].TeamId = i < TeamSize ? 0 : 1;
            }
            return attrs;
        }

        [Test]
        public void P1c_CachedGeometry_MatchesPerPairFunctions_OnSeededLayouts()
        {
            var agents   = new AgentState[AgentCount];
            var attrs    = MakeAttributes();
            var bearing  = new float[AgentCount];
            var distSq   = new float[AgentCount];
            var shadow   = new float[AgentCount];

            // Spatial-query shape: every agent in index order plus the ball sentinel (-1).
            var candidates = new int[AgentCount + 1];
            for (int i = 0; i < AgentCount; i++) candidates[i] = i;
            candidates[AgentCount] = -1;

            ulong rng = Seed;
            int occludedPairs = 0;
            int visiblePairs  = 0;

            for (int layout = 0; layout < Layouts; layout++)
            {
                FillLayout(ref rng, layout, agents, out Vector2[] facing);

                for (int obs = 0; obs < AgentCount; obs++)
                {
                    Vector2 observerPos = agents[obs].Position;
                    float facingAngle   = FovCalculator.ComputeFacingAngleDeg(facing[obs]);

                    // The cache exactly as PerceptionSystem.RunAgentPipeline builds it.
                    for (int j = 0; j < AgentCount; j++)
                    {
                        Vector2 p  = agents[j].Position;
                        bearing[j] = FovCalculator.ComputeBearingDeg(observerPos, p);
                        distSq[j]  = (p - observerPos).sqrMagnitude;
                        shadow[j]  = OcclusionFilter.ComputeShadowHalfAngleDeg(observerPos, p);
                    }

                    for (int target = 0; target < AgentCount; target++)
                    {
                        if (target == obs) continue;
                        Vector2 targetPos = agents[target].Position;

                        float expectedSep = FovCalculator.ComputeAngularSeparationDeg(observerPos, facing[obs], targetPos);
                        float cachedSep   = FovCalculator.SeparationFromBearingDeg(bearing[target], facingAngle);
                        Assert.AreEqual(
                            System.BitConverter.SingleToInt32Bits(expectedSep),
                            System.BitConverter.SingleToInt32Bits(cachedSep),
                            $"layout {layout} observer {obs} target {target}: cached separation {cachedSep} != {expectedSep}");

                        bool expected = OcclusionFilter.IsOccluded(
                            observerPos, targetPos, target, agents, candidates, candidates.Length,
                            attrs[obs].TeamId, attrs);
                        bool cached = OcclusionFilter.IsOccludedPrecomputed(
                            target, candidates, candidates.Length, attrs[obs].TeamId, attrs,
                            bearing, distSq, shadow);
                        Assert.AreEqual(expected, cached,
                            $"layout {layout} observer {obs} target {target}: IsOccludedPrecomputed disagrees with IsOccluded");

                        if (expected) occludedPairs++; else visiblePairs++;
                    }
                }
            }

            // The comparison is only meaningful if both outcomes occur in volume.
            Assert.Greater(occludedPairs, 10_000, "layouts must produce many occluded pairs");
            Assert.Greater(visiblePairs, 10_000, "layouts must produce many visible pairs");
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                                                     |
// | 1.0     | 2026-12-09 | —      | Initial: P1c cache equivalence over 400 SplitMix64 layouts (half congested), both teams. |
#endregion
