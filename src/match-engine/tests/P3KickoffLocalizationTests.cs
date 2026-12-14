// File:     src/match-engine/tests/P3KickoffLocalizationTests.cs
// Created:  2026-12-12
// Author:   —
// Spec:     docs/tracking/p3-side-effect-preregistration.md §6.1 (P-3 localization step 1); Code Standards #20
// Purpose:  ENV-GATED, assertion-free localization instrument (TD_P3_LOC=1). Plays the P-3 squad-swap
//           matches with the first-half kick-off designated to slot 0 (K0, stock) or slot 1 (K1) and
//           prints the exact half-time and full-time scores. The only intervention is the boot
//           designation (_possessingAgentId = SelectRestartTaker(centre, team)), set by reflection
//           before the first tick, exactly as MatchEngine's boot leaves it for slot 0. Squads are the
//           pilot instrument's BuildSquad squads (PilotShotGkTraceTests), reproduced verbatim.
//           Inputs: TD_P3_SEEDS (comma-separated hex), TD_P3_SWAP (0/1), TD_P3_KICKOFF (0/1).

using System;
using System.Globalization;
using System.Reflection;
using System.Text;

using NUnit.Framework;
using UnityEngine;

using TacticalDirector.DeterministicSim;
using TacticalDirector.PlayerDatabase;

namespace TacticalDirector.MatchEngine
{
    [TestFixture]
    internal class P3KickoffLocalizationTests
    {
        [Test]
        [Category("Calibration")]
        public void P3KickoffLocalization_Report()
        {
            if (Environment.GetEnvironmentVariable("TD_P3_LOC") != "1")
            {
                Assert.Ignore("Set TD_P3_LOC=1 to run the P-3 kick-off localization instrument.");
            }
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            bool swap = Environment.GetEnvironmentVariable("TD_P3_SWAP") == "1";
            int kickoffTeam = Environment.GetEnvironmentVariable("TD_P3_KICKOFF") == "1" ? 1 : 0;
            string seedsEnv = Environment.GetEnvironmentVariable("TD_P3_SEEDS");
            if (string.IsNullOrEmpty(seedsEnv))
            {
                Assert.Fail("TD_P3_SEEDS is required.");
            }

            var report = new StringBuilder();
            foreach (string s in seedsEnv.Split(','))
            {
                ulong seed = ulong.Parse(s.Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                RunMatch(report, seed, swap, kickoffTeam);
            }
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = false;
            TestContext.WriteLine(report.ToString());
            Assert.Pass();
        }

        private static void RunMatch(StringBuilder r, ulong seed, bool swap, int kickoffTeam)
        {
            var engine = new MatchEngine(seed);
            Squad a = BuildSquad(seed, 1), b = BuildSquad(seed, 2);
            if (swap) engine.ConfigureSquads(b, a); else engine.ConfigureSquads(a, b);
            DesignateFirstHalfKickoff(engine, kickoffTeam);
            int designated = engine.PossessingAgentId;

            long half = MatchEngineConstants.HALF_TIME_BOUNDARY_TICK;
            long total = MatchEngineConstants.MATCH_TICKS_TOTAL;
            int htHome = -1, htAway = -1;
            for (long tick = 0; tick < total; tick++)
            {
                engine.RunTick();
                if ((long)engine.CurrentTick == half - 1)
                {
                    htHome = engine.HomeScore;
                    htAway = engine.AwayScore;
                }
            }
            // A missed half-time capture must never reach the analysis as a score (Codex review of
            // 99cf23c: a -1 was accepted and could flip the reading).
            if (htHome < 0 || htAway < 0)
            {
                Assert.Fail(Inv($"half-time score not captured for seed {seed:X16} swap={(swap ? 1 : 0)} kickoff={kickoffTeam}"));
            }
            int takerTeam = engine.AgentTeamId(designated);
            r.AppendLine(Inv($"  P3LOC seed={seed:X16} swap={(swap ? 1 : 0)} kickoff={kickoffTeam} taker={designated} takerTeam={takerTeam} htHome={htHome} htAway={htAway} ftHome={engine.HomeScore} ftAway={engine.AwayScore}"));
        }

        // Mirrors MatchEngine's boot: the opening kick-off is a DESIGNATION (a placed Stationary ball
        // and a possessor id), not a Controlled possession, so TestOnly_SetPossession is not used.
        private static void DesignateFirstHalfKickoff(MatchEngine engine, int team)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            MethodInfo select = typeof(MatchEngine).GetMethod(
                "SelectRestartTaker", flags, null, new[] { typeof(Vector2), typeof(int), typeof(int) }, null);
            FieldInfo possessor = typeof(MatchEngine).GetField("_possessingAgentId", flags);
            Assert.IsNotNull(select, "MatchEngine.SelectRestartTaker(Vector2, int, int) not found");
            Assert.IsNotNull(possessor, "MatchEngine._possessingAgentId not found");
            var centre = new Vector2(MatchEngineConstants.KickoffBallXM, MatchEngineConstants.KickoffBallYM);
            int taker = (int)select.Invoke(engine, new object[] { centre, team, MatchEngineConstants.NO_POSSESSION });
            Assert.GreaterOrEqual(taker, 0, "no kick-off taker designated");
            possessor.SetValue(engine, taker);
        }

        // Verbatim copy of PilotShotGkTraceTests.BuildSquad (P-3 look-1 squads).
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
// | Version | Date       | Author | Notes                                                                |
// | 1.0     | 2026-12-12 | —      | P-3 §6.1 step-1 instrument: K0/K1 first-half kick-off, exact HT/FT. |
// | 1.1     | 2026-12-14 | —      | Codex review: fail the test on a missed half-time capture instead of printing -1. |
#endregion
