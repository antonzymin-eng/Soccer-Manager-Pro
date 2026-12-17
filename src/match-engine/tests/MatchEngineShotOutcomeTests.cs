// File:     src/match-engine/tests/MatchEngineShotOutcomeTests.cs
// Created:  2026-07-27
// Modified: 2026-12-17 (v1.6: comment reads owner-approved; the owner approved the exception as proposed)
// Modified: 2026-12-17 (v1.5: verdict cases scoped to the certified Unity configuration; the shim is never it)
// Modified: 2026-12-17 (v1.4: verdict cases for the Unity-only goal-rate exception)
// Modified: 2026-12-16 (ERR-008-030: mirrored Decision Tree shot placement)
// Modified: 2026-10-11 ([Timeout(7200000)] for Unity's 180 s default — v1.2)
// Modified: 2026-09-28 (remove blanket LogAssert.ignoreFailingMessages; unexpected Error logs fail the run again — v1.1)
// Modified: 2026-07-27
// Author:   —
// Spec:     Shot-outcome distribution design §5; Match Engine design note §5.Z.18;
//           Testing Strategy & Framework #19 §3.3.3; Code Standards #20
// Purpose:  Runs the shot-outcome acceptance scenario through the #19 ScenarioRunner.
//           Also verifies the canonical aim of mirrored Decision Tree shots.

using NUnit.Framework;
using UnityEngine;

using TacticalDirector.AgentMovement;
using TacticalDirector.DecisionTree;
using TacticalDirector.DeterministicSim;
using TacticalDirector.ShotMechanics;
using TacticalDirector.TestingStrategy;

namespace TacticalDirector.MatchEngine
{
    [TestFixture]
    public sealed class MatchEngineShotOutcomeTests
    {
        [TestCase(0, 82f, 29f)]
        [TestCase(1, 82f, 29f)]
        [TestCase(0, 87f, 40f)]
        [TestCase(1, 87f, 40f)]
        [TestCase(0, 87f, 34f)]
        [TestCase(1, 87f, 34f)]
        public void DecisionTreeShot_AimsAtSameCanonicalPostForMirroredAttackers(
            int team, float canonicalX, float canonicalY)
        {
            var engine = new MatchEngine(0x0123456789ABCDEFUL);
            engine.EnableGkHeading();
            engine.RunTick();

            const int shooterSlot = 9;
            int playersPerTeam = MatchEngineConstants.PLAYERS_PER_TEAM;
            var positions = new Vector2[MatchEngineConstants.SQUAD_SIZE];
            for (int i = 0; i < positions.Length; i++)
                positions[i] = engine.TestOnly_AgentSnapshot(i).Position;

            // Put the same carrier, passing options, and blocker in both attacking frames.
            var shooterPosition = new Vector2(canonicalX, canonicalY);
            positions[shooterSlot] = shooterPosition;
            positions[8] = shooterPosition + new Vector2(-6f, -9f);
            positions[10] = shooterPosition + new Vector2(8f, 9f);
            positions[15] = shooterPosition + new Vector2(5f, 4f);

            for (int slot = 0; slot < positions.Length; slot++)
            {
                int agent = (slot + team * playersPerTeam) % positions.Length;
                Vector2 position = positions[slot];
                if (team == 1)
                    position = new Vector2(PitchGeometry.PitchLengthM - position.x,
                        PitchGeometry.PitchWidthM - position.y);

                AgentState state = engine.TestOnly_AgentSnapshot(agent);
                state.Position = state.LastValidPosition = position;
                state.FacingDirection = agent < playersPerTeam ? Vector2.right : Vector2.left;
                state.Velocity = Vector2.zero;
                state.Speed = 0f;
                state.CurrentState = AgentMovementState.IDLE;
                engine.TestOnly_SetAgent(agent, in state);
                MovementCommand command = MovementCommand.Stop(position);
                engine.TestOnly_SetCommand(agent, in command);
            }

            int shooter = shooterSlot + team * playersPerTeam;
            engine.TestOnly_SetPossession(shooter);
            while (engine.CurrentTick < (ulong)DeterministicSimConstants.AI_PHASE_STRIDE)
                engine.RunTick();

            Assert.AreEqual(ActionType.SHOOT, engine.TestOnly_DtLastActionType(shooter));
            Assert.IsFalse(engine.TestOnly_ShotExecutorIdle(shooter), "The selected shot must reach #6.");
            ShotExecutorState shot = engine.TestOnly_ShotExecutorState(shooter);
            Assert.AreEqual(shooter, shot.Request.AgentId);
            Assert.AreEqual(team, shot.Request.TeamId);
            Assert.Greater(shot.IntendedAimDirection.x, 0f, "The canonical aim must travel goalward.");

            // Project #6's pre-error aim ray to the goal line. Exact centre uses the low
            // canonical post as a deterministic tie-break, for both attack directions.
            GoalGeometry goal = GoalGeometryProvider.Get();
            float goalCentreY = PitchGeometry.HomeOpponentGoalCentre.y;
            float expectedU = canonicalY < goalCentreY
                ? 1f - TacticalWeights.PlacementCornerOffset
                : TacticalWeights.PlacementCornerOffset;
            float expectedY = goal.LeftPostY + expectedU * goal.GoalWidth;
            float travelToGoal = (goal.GoalLineX - shot.CachedAgentPosition.x) / shot.IntendedAimDirection.x;
            float actualY = shot.CachedAgentPosition.y + travelToGoal * shot.IntendedAimDirection.y;
            Assert.AreEqual(expectedY, actualY, 0.0001f, "The executor must aim at the same canonical post.");
        }

        // The owner-approved goal-rate exception must stay exact: one total, the certified Unity
        // configuration only.
        [TestCase(9, false, true, false)]   // 2.25 per window: under the ceiling everywhere
        [TestCase(9, true, true, false)]
        [TestCase(11, false, false, false)] // 2.75 elsewhere (shim, other Unity builds): fails
        [TestCase(11, true, true, true)]    // 2.75 on the certified configuration: the exception
        [TestCase(10, true, false, false)]  // 2.50 certified: over the ceiling, not the exception
        [TestCase(12, true, false, false)]  // 3.00 certified: over the ceiling, not the exception
        public void GoalRateCeiling_ExceptionIsExactAndCertifiedUnityOnly(
            int totalGoals, bool certifiedUnity, bool expectWithin, bool expectException)
        {
            bool within = MatchEngineShotOutcomeScenarios.GoalRateWithinCeiling(
                totalGoals, 4, certifiedUnity, out bool exceptionApplied);
            Assert.AreEqual(expectWithin, within);
            Assert.AreEqual(expectException, exceptionApplied);
        }

        [Test]
        public void GoalRateCeiling_CertifiedConfigurationRequiresThePinnedUnityVersion()
        {
#if UNITY_5_3_OR_NEWER
            // On any Unity build, certification implies the pinned editor version and the Windows editor.
            if (MatchEngineShotOutcomeScenarios.IsCertifiedUnityConfiguration())
            {
                Assert.AreEqual(MatchEngineShotOutcomeScenarios.CertifiedUnityVersion, Application.unityVersion);
                Assert.AreEqual(RuntimePlatform.WindowsEditor, Application.platform);
            }
#else
            Assert.IsFalse(MatchEngineShotOutcomeScenarios.IsCertifiedUnityConfiguration());
            Assert.AreEqual("dotnet-shim", MatchEngineShotOutcomeScenarios.DescribeRuntimeConfiguration());
#endif
        }

        [Test]
        [Timeout(7200000)]
        public void sim_match_engine_shot_outcomes()
        {
            var runner = new ScenarioRunner(MatchEngineShotOutcomeScenarios.BuildIndex());

            ScenarioResult result = runner.Run(
                MatchEngineShotOutcomeScenarios.ShotOutcomesPath,
                MatchEngineShotOutcomeScenarios.ShotOutcomeSeed);

            Assert.AreEqual(ScenarioStatus.Passed, result.Status, result.Diagnostics);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                     |
// | 1.0     | 2026-07-27 | —      | Initial: runs the shot-outcome acceptance scenario.       |
// | 1.1     | 2026-09-28 | —      | Removed blanket ignoreFailingMessages (stale FM-08 rationale; FM-08 is Warning since W2); measured run emitted no Error log at all. |
// | 1.2     | 2026-10-11 | —      | [Timeout(7200000)]: 459 s in Unity on the pinned host, over Unity's 180 s default timeout. |
// | 1.3     | 2026-12-16 | —      | ERR-008-030: composed mirrored flank and centre-line shot placement. |
// | 1.4     | 2026-12-17 | —      | Verdict cases for the owner-approved Unity-only goal-rate exception (exact total 11). |
// | 1.5     | 2026-12-17 | —      | Exception PROPOSED (pending owner approval) and scoped to the certified Unity configuration; flag test replaced by a configuration test. |
// | 1.6     | 2026-12-17 | —      | The owner approved the exception as proposed; comment updated. No test change. |
#endregion
