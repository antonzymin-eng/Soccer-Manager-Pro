// File:     src/match-engine/tests/PilotShotGkTraceTests.cs
// Created:  2026-12-09
// Author:   —
// Spec:     Shot Mechanics #6, Goalkeeper Mechanics #11 (review pilot instrument)
// Modified: 2026-12-09 (v1.2: goals/restarts resolved before sampling; only a free kick precedes a same-tick strike)
// Modified: 2026-12-09 (v1.1: restart boundary; keeper state captured before each strike)
// Purpose:  PILOT REVIEW INSTRUMENT — env-gated (TD_PILOT_TRACE=1). Report test is assertion-free;
//           the P-1 reproduction asserts the expected-correct behaviour and FAILS on the current
//           tree, so it is env-gated too and never runs in the ordinary gate.
//           Findings: docs/tracking/evidence/review-pilot-shot-gk-20261209/README.md
//           Traces every genuine #6 strike through the defending keeper's save chain
//           (SaveArmed -> SAVE committed -> Anticipate -> Diving -> Airborne) and records the
//           outcome, plus goal provenance. TD_PILOT_SWAP=1 swaps the two generated squads
//           between home and away so side effects can be separated from squad strength.
//           TD_PILOT_SEEDS = comma-separated hex seeds.

using System;
using System.Globalization;
using System.Text;

using NUnit.Framework;

using TacticalDirector.AgentMovement;
using TacticalDirector.DeterministicSim;
using TacticalDirector.GoalkeeperMechanics;
using TacticalDirector.PlayerDatabase;

namespace TacticalDirector.MatchEngine
{
    [TestFixture]
    internal class PilotShotGkTraceTests
    {
        private const int EpisodeTicks = 180; // 3 s

        [Test]
        [Category("Calibration")]
        public void PilotShotGkTrace_Report()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TD_PILOT_TRACE")))
            {
                Assert.Ignore("Set TD_PILOT_TRACE=1.");
            }
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            bool swap = Environment.GetEnvironmentVariable("TD_PILOT_SWAP") == "1";
            string seedsEnv = Environment.GetEnvironmentVariable("TD_PILOT_SEEDS") ?? "0F1E2D3C4B5A6978";
            var report = new StringBuilder();
            foreach (string s in seedsEnv.Split(','))
            {
                ulong seed = ulong.Parse(s.Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                RunMatch(report, seed, swap);
            }
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = false;
            TestContext.WriteLine(report.ToString());
            Assert.Pass();
        }

        private static void RunMatch(StringBuilder r, ulong seed, bool swap)
        {
            var engine = new MatchEngine(seed);
            Squad a = BuildSquad(seed, 1), b = BuildSquad(seed, 2);
            if (swap) engine.ConfigureSquads(b, a); else engine.ConfigureSquads(a, b);

            int ticks = (int)MatchEngineConstants.MATCH_TICKS_TOTAL;
            int prevContacts = 0, prevHome = 0, prevAway = 0;
            int[] shotsBy = new int[2], goalsBy = new int[2];

            // open shot episode
            bool epOpen = false; int epTick = 0, epDef = 0; float epDist = 0, epSpeed = 0;
            bool epRush = false, epRushPre = false; float epMinD = 99f;
            var prevGkState = new GoalkeeperState[2];
            bool epArmed = false, epCommitted = false, epAnt = false, epDive = false, epAir = false, epContact = false;
            int epFirstArmTick = -1;
            // aggregates over shot episodes
            int nEp = 0, nArmed = 0, nCommitted = 0, nAnt = 0, nDive = 0, nAir = 0, nContactEp = 0, nGoalEp = 0;
            int nRushPreEp = 0, nRushPreGoal = 0, nRushNewEp = 0, nRushNewGoal = 0, nNoRushEp = 0, nNoRushGoal = 0, nRestartClosed = 0;
            int nRushEp = 0, nRushGoal = 0, nNearEp = 0, nNearGoal = 0, nGoalRushOrNear = 0;
            int nGoalEpArmed = 0, nGoalEpCommitted = 0, nGoalEpDive = 0;
            float armDelaySum = 0; int armDelayN = 0;
            int goalsNoShot = 0;
            var lines = new StringBuilder();
            var epTrace = new StringBuilder();
            int dumped = 0;
            bool[] noExcl = new bool[MatchEngineConstants.SQUAD_SIZE];

            for (int tick = 0; tick < ticks; tick++)
            {
                engine.RunTick();

                int contacts = engine.TestOnly_ShotContacts;
                bool strikeThisTick = contacts != prevContacts;
                if (contacts != prevContacts)
                {
                    if (epOpen) CloseEpisode(false);
                    prevContacts = contacts;
                    UnityEngine.Vector3 v = engine.TestOnly_LastShotStrikeVelocity;
                    UnityEngine.Vector3 p = engine.TestOnly_LastShotStrikePosition;
                    epDef = v.x >= 0f ? 1 : 0;           // ball heading to x=105 => team 1 defends
                    int atk = 1 - epDef;
                    shotsBy[atk]++;
                    float goalX = epDef == 1 ? MatchEngineConstants.PITCH_LENGTH_M : 0f;
                    float gy = MatchEngineConstants.PITCH_WIDTH_M * 0.5f;
                    epDist = (float)Math.Sqrt((p.x - goalX) * (p.x - goalX) + (p.y - gy) * (p.y - gy));
                    epSpeed = v.magnitude;
                    epOpen = true; epTick = tick;
                    epArmed = epCommitted = epAnt = epDive = epAir = epContact = false;
                    epFirstArmTick = -1;
                    epRush = false; epMinD = 99f;
                    // v1.1: the keeper's state at the END of the previous tick, i.e. before this strike.
                    epRushPre = prevGkState[epDef] == GoalkeeperState.Rushing;
                    epTrace.Clear();
                }

                int scorer = -1;
                if (engine.HomeScore != prevHome) { scorer = 0; prevHome = engine.HomeScore; }
                if (engine.AwayScore != prevAway) { scorer = 1; prevAway = engine.AwayScore; }
                if (scorer >= 0)
                {
                    goalsBy[scorer]++;
                    var bp = engine.BallView.Position;
                    if (epOpen && tick - epTick <= EpisodeTicks && epDef == 1 - scorer)
                    {
                        lines.AppendLine(Inv($"    GOAL t={tick / 3600f:F1}' by={(scorer == 0 ? "H" : "A")} shotDist={epDist:F1} speed={epSpeed:F1} flight={(tick - epTick) / 60f:F2}s armed={B(epArmed)} armDelay={(epFirstArmTick >= 0 ? (epFirstArmTick - epTick) / 60f : -1f):F2}s committed={B(epCommitted)} anticipate={B(epAnt)} dive={B(epDive || epAir)} contact={B(epContact)} ballY={bp.y - 34f:F2} ballZ={bp.z:F2}"));
                        if (dumped < 3 && Environment.GetEnvironmentVariable("TD_PILOT_VERBOSE") == "1") { lines.Append(epTrace.ToString()); dumped++; }
                        CloseEpisode(true);
                    }
                    else
                    {
                        goalsNoShot++;
                        lines.AppendLine(Inv($"    GOAL t={tick / 3600f:F1}' by={(scorer == 0 ? "H" : "A")} NO-SHOT-IN-3s ballY={bp.y - 34f:F2} ballZ={bp.z:F2}"));
                    }
                }

                // Restart boundary (v1.1, ordered in v1.2): the first restart ends the episode, so
                // later keeper activity or goals are not credited to this shot; this includes the
                // kickoff after a goal by the OTHER team. A FOUL free kick on the tick of a new strike
                // was applied before the shot executors and belongs to the previous episode, which the
                // strike already closed; boundary restarts (throw-in, goal kick, corner, kickoff) are
                // adjudicated after the executors and so end the new shot.
                RestartCue cue = engine.RestartAppliedThisTick;
                if (epOpen && cue != RestartCue.None && !(strikeThisTick && cue == RestartCue.FreeKick))
                {
                    nRestartClosed++;
                    CloseEpisode(false);
                }

                // v1.2: sample only after goals and restarts are resolved, so a ball already placed
                // for a restart (or reset for kickoff) is never sampled as part of the shot.
                if (epOpen)
                {
                    bool loose = engine.PossessingAgentId == MatchEngineConstants.NO_POSSESSION;
                    var ball = engine.BallView;
                    if (GkHeadingIntentSource.SaveArmed(epDef, in ball.Position, in ball.Velocity, loose))
                    {
                        if (!epArmed) epFirstArmTick = tick;
                        epArmed = true;
                    }
                    if (engine.TestOnly_SaveCommittedForGk(epDef)) epCommitted = true;
                    GoalkeeperState st = engine.TestOnly_GkState(epDef);
                    if (st == GoalkeeperState.Anticipate) epAnt = true;
                    if (st == GoalkeeperState.Diving) epDive = true;
                    if (st == GoalkeeperState.Airborne) epAir = true;
                    if (st == GoalkeeperState.HandsOnBall || st == GoalkeeperState.Smothered) epContact = true;
                    if (st == GoalkeeperState.Rushing && tick - epTick <= 12) epRush = true;
                    {
                        int kid = engine.TestOnly_GoalkeeperAgentId(epDef);
                        if (kid >= 0)
                        {
                            var kp = engine.AgentView(kid).Position;
                            float dd = (float)Math.Sqrt((kp.x - ball.Position.x) * (kp.x - ball.Position.x) + (kp.y - ball.Position.y) * (kp.y - ball.Position.y));
                            if (ball.Position.z < 2.0f && dd < epMinD) epMinD = dd;
                        }
                    }
                    int keeperId = engine.TestOnly_GoalkeeperAgentId(epDef);
                    if (keeperId >= 0 && engine.PossessingAgentId == keeperId) epContact = true;
                    if (keeperId >= 0 && (tick - epTick) % 3 == 0)
                    {
                        var gk = engine.AgentView(keeperId);
                        var gk2 = new UnityEngine.Vector2(gk.Position.x, gk.Position.y);
                        bool pred = GoalkeeperDiveKinematics.TryPredictPlaneCrossing(gk2, in ball, out float tPlane, out float py);
                        float lead = GoalkeeperDiveKinematics.ComputeDiveCommitLeadS(Math.Abs(py - gk2.y));
                        bool should = GoalkeeperDiveKinematics.ShouldCommitDive(gk2, in ball);
                        var agents = new AgentState[MatchEngineConstants.SQUAD_SIZE];
                        for (int q = 0; q < agents.Length; q++) agents[q] = engine.AgentView(q);
                        bool vis = KeeperPerceptionGate.SaveAvailable(epDef, keeperId, gk2, ball.Position, ball.Velocity, loose, agents, noExcl);
                        epTrace.AppendLine(Inv($"      +{(tick - epTick) / 60f:F2}s st={st} commitLatch={B(engine.TestOnly_SaveCommittedForGk(epDef))} armed={B(GkHeadingIntentSource.SaveArmed(epDef, in ball.Position, in ball.Velocity, loose))} visible={B(vis)} loose={B(loose)} gk=({gk.Position.x:F1},{gk.Position.y:F1}) ball=({ball.Position.x:F1},{ball.Position.y:F1},{ball.Position.z:F2}) v=({ball.Velocity.x:F1},{ball.Velocity.y:F1},{ball.Velocity.z:F1}) pred={B(pred)} tPlane={tPlane:F2} predY={py:F1} lead={lead:F2} shouldDive={B(should)}"));
                    }
                }

                if (epOpen && tick - epTick > EpisodeTicks) CloseEpisode(false);

                prevGkState[0] = engine.TestOnly_GkState(0);
                prevGkState[1] = engine.TestOnly_GkState(1);
            }

            r.AppendLine(Inv($"seed 0x{seed:X16} swap={swap}  final {engine.HomeScore}-{engine.AwayScore}  shots H/A={shotsBy[0]}/{shotsBy[1]}"));
            r.AppendLine(Inv($"  shotEpisodes={nEp} armed={nArmed} committed={nCommitted} anticipate={nAnt} diving={nDive} airborne={nAir} keeperContact={nContactEp} goalWithin3s={nGoalEp}"));
            r.AppendLine(Inv($"  goals from shots: armed={nGoalEpArmed} committed={nGoalEpCommitted} dived={nGoalEpDive}  goalsWithoutShot={goalsNoShot}  meanArmDelay={(armDelayN > 0 ? armDelaySum / armDelayN : -1f):F2}s"));
            r.AppendLine(Inv($"  rushWithin0.2s: shots={nRushEp} goals={nRushGoal} | ballWithin1mOfKeeper: shots={nNearEp} goals={nNearGoal} | goalsWithRushOrNear={nGoalRushOrNear}/{nGoalEp}"));
            r.AppendLine(Inv($"  v1.1 rush split: rushingAtPrevTickEnd shots={nRushPreEp} goals={nRushPreGoal} | rushObservedFromStrikeTickTo0.2s shots={nRushNewEp} goals={nRushNewGoal} | neither shots={nNoRushEp} goals={nNoRushGoal} | episodesClosedByRestart={nRestartClosed}"));
            r.AppendLine(Inv($"  SUMMARY seed={seed:X16} swap={(swap ? 1 : 0)} home={engine.HomeScore} away={engine.AwayScore} shotsH={shotsBy[0]} shotsA={shotsBy[1]}"));
            if (Environment.GetEnvironmentVariable("TD_PILOT_VERBOSE") == "1") r.Append(lines.ToString());
            r.AppendLine();

            void CloseEpisode(bool goal)
            {
                nEp++;
                if (epArmed) { nArmed++; armDelaySum += (epFirstArmTick - epTick) / 60f; armDelayN++; }
                if (epCommitted) nCommitted++;
                if (epAnt) nAnt++;
                if (epDive) nDive++;
                if (epAir) nAir++;
                if (epContact) nContactEp++;
                if (epRush) { nRushEp++; if (goal) nRushGoal++; }
                if (epRushPre) { nRushPreEp++; if (goal) nRushPreGoal++; }
                else if (epRush) { nRushNewEp++; if (goal) nRushNewGoal++; }
                else { nNoRushEp++; if (goal) nNoRushGoal++; }
                if (epMinD < 1.0f) { nNearEp++; if (goal) nNearGoal++; }
                if (goal && (epRush || epMinD < 1.0f)) nGoalRushOrNear++;
                if (goal)
                {
                    nGoalEp++;
                    if (epArmed) nGoalEpArmed++;
                    if (epCommitted) nGoalEpCommitted++;
                    if (epDive || epAir) nGoalEpDive++;
                }
                epOpen = false;
            }
        }


        // REPRODUCTION (pilot finding P-1): a goal-bound shot struck from outside the 16.5 m save-arm
        // range arms a RUSH. Expected-correct behaviour asserted, so this FAILS on the current tree.
        [TestCase(1, 83.0f, 104.0f, 20.0f)]   // away keeper defends x = 105
        [TestCase(0, 22.0f, 1.0f, -20.0f)]    // home keeper defends x = 0 (mirror)
        public void Pilot_GoalBoundLongShot_DoesNotArmRush(int keeperTeam, float ballX, float gkX, float vx)
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TD_PILOT_TRACE")))
            {
                Assert.Ignore("Set TD_PILOT_TRACE=1 (pilot finding P-1 reproduction; fails on the current tree).");
            }
            var attrs = new GoalkeeperAgentAttributes
            {
                Reflexes = 10, Handling = 10, Composure = 10, Strength = 10, Aerial = 10, Balance = 10,
                OneVsOne = 10, Pace = 10, Throwing = 10, Kicking = 10, Fatigue = 0f,
            };
            var ballPos = new UnityEngine.Vector3(ballX, 34f, 0.3f);
            var ballVel = new UnityEngine.Vector3(vx, 0f, 2f);
            var gkPos = new UnityEngine.Vector3(gkX, 34f, 0f);
            bool save = GkHeadingIntentSource.SaveArmed(keeperTeam, in ballPos, in ballVel, true);
            bool rush = GkHeadingIntentSource.RushArmed(keeperTeam, in gkPos, in ballPos, in ballVel, true,
                ballHeldByKeeperTeam: false, hasGoalSideCover: false,
                rushCommitDistanceM: GoalkeeperRushDispatch.ComputeRushCommitDistanceM(attrs),
                rushSpeedMps: GoalkeeperRushDispatch.ComputeRushLaunchMps(attrs),
                out UnityEngine.Vector3 target);
            TestContext.WriteLine(Inv($"team={keeperTeam} SaveArmed={save} RushArmed={rush} rushTarget=({target.x:F1},{target.y:F1}) commitDist={GoalkeeperRushDispatch.ComputeRushCommitDistanceM(attrs):F1}m"));
            Assert.That(save || !rush, Is.True, "a goal-bound 20 m/s shot armed a rush and no save");
        }

        private static string B(bool v) => v ? "Y" : "n";

        private static Squad BuildSquad(ulong seed, int clubId)
        {
            var rng = new DeterministicRngService(seed ^ (ulong)clubId);
            int stream = rng.RegisterStream(
                "diagnostic.roster", SubsystemOrdinals.PlayerDatabase, entityId: clubId, streamVersion: 1);
            var template = new PlayerPosition[PlayerDatabaseConstants.CLUB_SQUAD_SIZE];
            int i = 0;
            for (int k = 0; k < 3; k++) template[i++] = PlayerPosition.Goalkeeper;
            for (int k = 0; k < 8; k++) template[i++] = PlayerPosition.Defender;
            for (int k = 0; k < 8; k++) template[i++] = PlayerPosition.Midfielder;
            while (i < template.Length) template[i++] = PlayerPosition.Forward;
            return RosterGenerator.Generate(rng, stream, clubId, template);
        }

        private static string Inv(FormattableString s) => s.ToString(CultureInfo.InvariantCulture);
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                                 |
// | 1.0     | 2026-12-09 | —      | Pilot review instrument: shot → save-chain trace, squad-swap side     |
// |         |            |        | split, and env-gated P-1 rush-on-shot reproduction (fails today).     |
// | 1.1     | 2026-12-09 | —      | Codex review of 31c58b2: the first restart closes a shot episode     |
// |         |            |        | (a same-tick restart before a strike belongs to the previous one);   |
// |         |            |        | the keeper's state before each strike is captured, and rushes are    |
// |         |            |        | split into already-rushing / started within 0.2 s / neither.          |
// | 1.2     | 2026-12-09 | —      | Codex review of e4d369e: goals and restarts are resolved BEFORE the  |
// |         |            |        | tick is sampled (no restart-placed ball counted as shot contact);    |
// |         |            |        | the kickoff after a goal by the other team closes the episode; only  |
// |         |            |        | a free kick precedes a same-tick strike. "alreadyRushingAtStrike" is |
// |         |            |        | the state at the end of the previous tick; a rush entered in the     |
// |         |            |        | strike tick's tactical phase cannot be ordered against contact here. |
// | 1.2a    | 2026-12-09 | —      | FROZEN (comment only). Known limits: an offside free kick on a strike |
// |         |            |        | tick is read as preceding the strike (it follows it), and sampling    |
// |         |            |        | runs one tick past the 3 s window. See the evidence README.           |
#endregion
