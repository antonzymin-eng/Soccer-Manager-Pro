// File:     src/perception-system/Tests/PerceptionGeometryCacheTests.cs
// Created:  2026-12-09
// Modified: 2026-12-10 (v1.3: tolerance measured as the shortest angular distance, so +180° and −180° agree)
// Modified (prior): 2026-12-10 (v1.2: separation lock is bit-exact on .NET 8, within 0.001° under Unity's Mono)
// Modified (prior): 2026-12-10 (v1.1: forced refresh must rebuild the geometry cache from current positions)
// Modified (prior): 2026-12-09
// Author:   —
// Spec:     Perception System #7 §3.1.2, §3.2.3–§3.2.4; docs/tracking/perception-shared-pass-design.md §3.1 (P1c)
// Purpose:  Locks the P1c per-observer geometry cache to the per-pair functions it replaces in
//           PerceptionSystem.RunAgentPipeline. Over seeded random layouts (open and congested), the
//           cached separation must equal ComputeAngularSeparationDeg (bit for bit on .NET 8; within
//           0.001° under Unity's Mono, whose inline evaluation keeps more precision than the stored
//           floats), and IsOccludedPrecomputed must return IsOccluded's answer for every pair.
//           The full-match digest identity measured at landing is evidence, not a lock; this is the lock.
//           v1.1 drives the real PerceptionSystem: an agent moves between a heartbeat and
//           HandleForcedRefresh, and the refreshed view must reflect the new position (FoV and occlusion).
//           It boots the perception event registrar once (OneTimeSetUp) because the refresh publishes.

using NUnit.Framework;
using UnityEngine;

using TacticalDirector.AgentMovement;
using TacticalDirector.BallPhysics;
using TacticalDirector.CollisionSystem;

using PerceptionSubsystem = TacticalDirector.PerceptionSystem.PerceptionSystem;

namespace TacticalDirector.PerceptionSystem.Tests
{
    [TestFixture]
    internal sealed class PerceptionGeometryCacheTests
    {
        private const int AgentCount = 22;
        private const int TeamSize   = 11;
        private const int Layouts    = 400;
        private const ulong Seed     = 0x5EED_7C1C_0000_0001UL;

        // Largest allowed |cached − inline| separation under Unity's Mono. Rounding the stored bearing
        // and facing angle to float moves the result by a few ulps of a value ≤ 360° (ulp ≈ 3e-5°);
        // 0.001° is far above that and far below any perception threshold's meaning.
        private const float SeparationToleranceDeg = 1e-3f;

        // Shortest angular distance between two separations in [−180°, +180°]. Near the wrap a
        // rounding difference can give +180° on one path and −180° on the other; those are the same
        // direction, 0° apart, not 360°.
        private static float AngularDistanceDeg(float a, float b)
        {
            float d = Mathf.Abs(a - b);
            return d > PerceptionConstants.HALF_CIRCLE_DEG ? PerceptionConstants.FULL_CIRCLE_DEG - d : d;
        }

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
            int bitDifferingSeparations = 0;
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
                        Assert.LessOrEqual(AngularDistanceDeg(cachedSep, expectedSep), SeparationToleranceDeg,
                            $"layout {layout} observer {obs} target {target}: cached separation {cachedSep} vs {expectedSep}");
                        if (System.BitConverter.SingleToInt32Bits(expectedSep) != System.BitConverter.SingleToInt32Bits(cachedSep))
                        {
                            bitDifferingSeparations++;
                        }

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
#if !UNITY_EDITOR
            // .NET 8 rounds float arithmetic at every step, so the cache must match the inline
            // evaluation exactly (the Linux digest identity rests on this). Unity's Mono may not
            // (P1c host evidence, docs/tracking/evidence/host-p1c-20261210/).
            Assert.AreEqual(0, bitDifferingSeparations,
                "on .NET 8 the cached separation must equal ComputeAngularSeparationDeg bit for bit");
#endif
        }

        // ── Forced refresh reads current positions ──────────────────────────────────────────
        //
        // RunAgentPipeline rebuilds the per-observer geometry cache on every call. If a forced
        // refresh reused the previous heartbeat's cache, it would judge FoV and occlusion from
        // stale positions. Observer 21 is the last agent the heartbeat processes, so a stale cache
        // would hold exactly that observer's pre-move geometry. Observer 0 (the other team, facing
        // the other way) mirrors the case; its stale cache would be observer 21's view from the
        // touchline. Both cases fail if the cache is not rebuilt on a forced refresh (checked by
        // mutation when v1.1 landed). The moved target is the triggering entity, so the
        // refresh confirms it at once (L_rec = 0, §4.6.2).

        // HandleForcedRefresh publishes PerceptionRefreshEvent (Tier C), and CosmeticChannel throws
        // for an unbooted registry. Initialize() is idempotent (v1.2 guard).
        [OneTimeSetUp]
        public void BootEventRegistry()
        {
            EventBusRegistrar.Initialize();
        }

        private const float ObserverX = 52.5f;
        private const float LaneY     = 34.0f;

        private static void BuildRefreshWorld(int observer, out AgentState[] agents,
            out PerceptionAgentAttributes[] attrs, out Vector2 ahead)
        {
            int n = PerceptionConstants.MaxAgents;
            agents = new AgentState[n];
            attrs  = new PerceptionAgentAttributes[n];
            Vector2 facing = observer >= TeamSize ? Vector2.left : Vector2.right;
            ahead = facing;
            for (int i = 0; i < n; i++)
            {
                // Everyone else stands on the touchlines, well off the observer's lane.
                float y = (i & 1) == 0 ? 2.0f : 66.0f;
                agents[i] = AgentState.CreateAtPosition(new Vector2(5.0f + i * 4.5f, y), facing);
                attrs[i]  = PerceptionAgentAttributes.CreateDefault();
                attrs[i].TeamId = i < TeamSize ? 0 : 1;
            }
            agents[observer] = AgentState.CreateAtPosition(new Vector2(ObserverX, LaneY), facing);
        }

        private static void PopulateGrid(SpatialHashGrid grid, AgentState[] agents)
        {
            grid.Clear();
            for (int i = 0; i < agents.Length; i++)
            {
                Vector2 p = agents[i].Position;
                grid.Insert(i, new Vector3(p.x, p.y, 0.0f), 0.0f);
            }
        }

        private static bool SeesOpponent(PerceptionSubsystem sys, int observer, int target, out Vector2 position)
        {
            FilteredView v = sys.GetFilteredView(observer);
            for (int i = 0; i < v.VisibleOpponentsCount; i++)
            {
                if (v.VisibleOpponents[i].AgentId == target)
                {
                    position = v.VisibleOpponents[i].PerceivedPosition;
                    return true;
                }
            }
            position = default;
            return false;
        }

        private static void Refresh(PerceptionSubsystem sys, int observer, int target, int frame,
            AgentState[] agents, BallState ball, PerceptionAgentAttributes[] attrs, bool[] possession)
        {
            var evt = new PerceptionRefreshEvent
            {
                Trigger            = RefreshTrigger.BallContact,
                PrimaryAgentId     = observer,
                SecondaryAgentId   = PerceptionConstants.AGENT_ID_NONE,
                TriggeringEntityId = target,
                SimulationFrame    = frame,
            };
            sys.HandleForcedRefresh(in evt, agents, ball, attrs, possession);
        }

        [TestCase(21, 0)]
        [TestCase(0, 11)]
        public void P1c_ForcedRefresh_SeesTargetMovedIntoFieldOfView(int observer, int target)
        {
            BuildRefreshWorld(observer, out AgentState[] agents, out PerceptionAgentAttributes[] attrs, out Vector2 ahead);
            var possession = new bool[PerceptionConstants.MaxAgents];
            BallState ball = BallState.CreateAtPosition(new Vector3(ObserverX, 10.0f, 0.11f));
            Vector2 observerPos = agents[observer].Position;

            // Directly behind the observer: outside any field of view.
            agents[target].Position = observerPos - ahead * 10.0f;

            var grid = new SpatialHashGrid();
            var sys  = new PerceptionSubsystem(grid);
            const int Heartbeats = 8;
            for (int h = 0; h < Heartbeats; h++)
            {
                PopulateGrid(grid, agents);
                sys.OnHeartbeat(h, agents, ball, attrs, possession);
            }
            Assert.IsFalse(SeesOpponent(sys, observer, target, out _),
                "precondition: a target directly behind the observer is not in its view");

            Vector2 moved = observerPos + ahead * 10.0f;
            agents[target].Position = moved;
            PopulateGrid(grid, agents);
            Refresh(sys, observer, target, Heartbeats, agents, ball, attrs, possession);

            Assert.IsTrue(SeesOpponent(sys, observer, target, out Vector2 perceived),
                $"observer {observer}: after the forced refresh, target {target} moved directly ahead must be visible");
            Assert.AreEqual(moved, perceived, "the refreshed view must report the target's new position");
        }

        [TestCase(21, 0, 1)]
        [TestCase(0, 11, 12)]
        public void P1c_ForcedRefresh_SeesTargetOnceOccluderMovesAway(int observer, int target, int occluder)
        {
            BuildRefreshWorld(observer, out AgentState[] agents, out PerceptionAgentAttributes[] attrs, out Vector2 ahead);
            var possession = new bool[PerceptionConstants.MaxAgents];
            BallState ball = BallState.CreateAtPosition(new Vector3(ObserverX, 10.0f, 0.11f));
            Vector2 observerPos = agents[observer].Position;

            // Target 12 m ahead, an opponent of the observer 6 m ahead on the same line.
            agents[target].Position   = observerPos + ahead * 12.0f;
            agents[occluder].Position = observerPos + ahead * 6.0f;
            Assume.That(attrs[occluder].TeamId, Is.Not.EqualTo(attrs[observer].TeamId),
                "the occluder must be an opponent of the observer (only opponents occlude, OQ-1)");

            var grid = new SpatialHashGrid();
            var sys  = new PerceptionSubsystem(grid);
            const int Heartbeats = 8;
            for (int h = 0; h < Heartbeats; h++)
            {
                PopulateGrid(grid, agents);
                sys.OnHeartbeat(h, agents, ball, attrs, possession);
            }
            Assert.IsFalse(SeesOpponent(sys, observer, target, out _),
                "precondition: the occluder hides the target");

            // Step the occluder 8 m sideways, clear of the line of sight.
            agents[occluder].Position = observerPos + ahead * 6.0f + new Vector2(0.0f, 8.0f);
            PopulateGrid(grid, agents);
            Refresh(sys, observer, target, Heartbeats, agents, ball, attrs, possession);

            Assert.IsTrue(SeesOpponent(sys, observer, target, out _),
                $"observer {observer}: after the forced refresh, target {target} must be visible once occluder {occluder} has moved away");
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                                                     |
// | 1.0     | 2026-12-09 | —      | Initial: P1c cache equivalence over 400 SplitMix64 layouts (half congested), both teams. |
// | 1.1     | 2026-12-10 | —      | Forced-refresh tests (Codex review of PR #580): a target moved into the FoV, and a target whose occluder moved away, between a heartbeat and HandleForcedRefresh must appear in the refreshed view; home and away observers. |
// | 1.2     | 2026-12-10 | —      | Separation lock: within 0.001° everywhere, bit-exact only outside the Unity editor. With ComputeAngularSeparationDeg back on its pre-P1c inline body, Unity's Mono differs from the cached value by 1 ulp on some pairs (pinned-host run at f0aa983f); .NET 8 stays exact. Occlusion answers stay exactly equal. |
// | 1.3     | 2026-12-10 | —      | Tolerance uses the shortest angular distance (AngularDistanceDeg), so equivalent +180°/−180° results at the wrap agree; the .NET exact-bits assertion is unchanged (Codex review of PR #580). |
#endregion
