// File:     src/client-app/tests/RatingMatchBaselineDiagnosticTests.cs
// Created:  2026-12-28
// Modified: 2026-12-28
// Author:   —
// Spec:     Rating and positions amendment (docs/tracking/position-rating-amendment-draft.md) §9, the
//           match check; Match Engine wiring backlog KD-W1; Code Standards #20
// Purpose:  Plays 40 full matches between clubs of one generated league on fixed seeds, and records
//           goals, shots, cards and keepers' passing per match. Run before part 1 of the rating and
//           positions work, and again after each part, so the two runs can be compared match by match.
//
//           It reads only public match and league surfaces, so the same file runs before and after the
//           change. Env-gated and assertion-free on football numbers: it measures, it does not lock.
//
//             TD_RATING_BASELINE_OUT=/abs/dir TD_RATING_BASELINE_SHARD=0/4 \
//               dotnet test -c Release --filter RatingMatchBaseline
//
//           One process per shard: the match event bus is static, so two matches cannot run at once in
//           one process. Results compare only between runs on the same platform.

using System;
using System.Globalization;
using System.IO;
using System.Text;

using NUnit.Framework;

using TacticalDirector.EventSystem;
using TacticalDirector.MatchEngine;
using TacticalDirector.PassMechanics;
using TacticalDirector.SeasonSave;
using TacticalDirector.ShotMechanics;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    internal sealed class RatingMatchBaselineDiagnosticTests
    {
        private const string OutVariable = "TD_RATING_BASELINE_OUT";
        private const string ShardVariable = "TD_RATING_BASELINE_SHARD";

        /// <summary>The league every match is drawn from. Its club strengths run from weakest to strongest.</summary>
        private const ulong WorldSeed = 0x52415449AB1E0001UL;

        private const int MatchCount = 40;

        /// <summary>
        /// Away club is this many ids after the home club. With 20 clubs the second offset is the first
        /// one's complement, so every pairing is played once at each ground and strength cancels out.
        /// </summary>
        private static readonly int[] AwayOffsets = { 7, 13 };

        private const string Header =
            "match,seed,home,away,homeStrength,awayStrength,homeGoals,awayGoals,homeShots,awayShots,yellows,reds," +
            "homeKeeperPasses,homeKeeperCompleted,awayKeeperPasses,awayKeeperCompleted," +
            "outfieldPasses,outfieldCompleted,ballPathHash";

        [Test]
        [Category("Diagnostic")]
        public void RatingMatchBaseline_RecordsFortyMatches()
        {
            string directory = Environment.GetEnvironmentVariable(OutVariable);
            if (string.IsNullOrEmpty(directory))
            {
                Assert.Ignore("Set " + OutVariable + " to a folder to record the 40 rating baseline matches.");
            }

            string[] shard = (Environment.GetEnvironmentVariable(ShardVariable) ?? "0/1").Split('/');
            int index = int.Parse(shard[0], CultureInfo.InvariantCulture);
            int count = int.Parse(shard[1], CultureInfo.InvariantCulture);
            Assert.That(count, Is.GreaterThan(0));
            Assert.That(index, Is.InRange(0, count - 1));

            League league = LeagueBootstrap.Generate(WorldSeed);
            int clubs = league.ClubCount;
            Assert.That(clubs * AwayOffsets.Length, Is.EqualTo(MatchCount), "The pairing plan needs 20 clubs.");
            Assert.That((AwayOffsets[0] + AwayOffsets[1]) % clubs, Is.Zero, "Every pairing must be played both ways.");

            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            TextWriter console = Console.Out;
            Console.SetOut(TextWriter.Null); // the engine logs too much to keep
            var rows = new StringBuilder(Header).Append('\n');
            try
            {
                for (int match = index; match < MatchCount; match += count)
                {
                    int home = match % clubs;
                    int away = (home + AwayOffsets[match / clubs]) % clubs;
                    rows.Append(Play(match, league, home, away)).Append('\n');
                }
            }
            finally
            {
                Console.SetOut(console);
                UnityEngine.TestTools.LogAssert.ignoreFailingMessages = false;
            }

            Directory.CreateDirectory(directory);
            File.WriteAllText(
                Path.Combine(directory, string.Format(CultureInfo.InvariantCulture, "matches-{0}-of-{1}.csv", index, count)),
                rows.ToString());
        }

        private static string Play(int match, League league, int home, int away)
        {
            ulong seed = SeedFor(match);
            var engine = new MatchEngine.MatchEngine(seed);
            engine.ConfigureSquads(league.ResolveByClubId(home), league.ResolveByClubId(away));

            byte passOrdinal = EventRegistry.GetOrdinal<PassAttemptEvent>();
            byte shotOrdinal = EventRegistry.GetOrdinal<ShotExecutedEvent>();
            byte cardOrdinal = EventRegistry.GetOrdinal<CardIssuedEvent>();

            var shots = new int[2];
            var keeperPasses = new int[2];
            var keeperCompleted = new int[2];
            int outfieldPasses = 0, outfieldCompleted = 0, yellows = 0, reds = 0;
            int passer = -1, passerTeam = -1;
            bool passerIsKeeper = false;
            ulong hash = 14695981039346656037UL;

            while (!engine.MatchEnded)
            {
                engine.RunTick();
                hash = Mix(hash, engine.BallView.Position.x);
                hash = Mix(hash, engine.BallView.Position.y);
                hash = Mix(hash, engine.BallView.Position.z);

                // A pass is completed when the next player in control is a team-mate. An opponent, a
                // restart, another kick or the passer himself ends it as not completed.
                int holder = engine.PossessingAgentId;
                if (passer >= 0)
                {
                    if (engine.RestartAppliedThisTick != RestartCue.None)
                    {
                        passer = -1;
                    }
                    else if (holder >= 0)
                    {
                        if (holder != passer && engine.AgentTeamId(holder) == passerTeam)
                        {
                            if (passerIsKeeper) keeperCompleted[passerTeam]++; else outfieldCompleted++;
                        }

                        passer = -1;
                    }
                }

                for (int i = 0; i < engine.TickLedgerCount; i++)
                {
                    byte ordinal = engine.TickLedgerOrdinal(i);
                    if (ordinal == passOrdinal)
                    {
                        PassAttemptEvent pass = engine.TickLedgerRecord<PassAttemptEvent>(i);
                        passer = pass.AgentId;
                        passerTeam = pass.TeamId;
                        passerIsKeeper = engine.AgentIsGoalkeeper(passer);
                        if (passerIsKeeper) keeperPasses[passerTeam]++; else outfieldPasses++;
                    }
                    else if (ordinal == shotOrdinal)
                    {
                        shots[engine.TickLedgerRecord<ShotExecutedEvent>(i).TeamId]++;
                        passer = -1;
                    }
                    else if (ordinal == cardOrdinal)
                    {
                        byte kind = engine.TickLedgerRecord<CardIssuedEvent>(i).CardKind;
                        if (kind != MatchEngineConstants.CardKindRed) yellows++;
                        if (kind != MatchEngineConstants.CardKindYellow) reds++;
                    }
                }
            }

            return string.Join(",", new object[]
            {
                match, "0x" + seed.ToString("X16", CultureInfo.InvariantCulture), home, away,
                league.ClubAt(home).StrengthDelta, league.ClubAt(away).StrengthDelta,
                engine.HomeScore, engine.AwayScore, shots[0], shots[1], yellows, reds,
                keeperPasses[0], keeperCompleted[0], keeperPasses[1], keeperCompleted[1],
                outfieldPasses, outfieldCompleted, "0x" + hash.ToString("X16", CultureInfo.InvariantCulture),
            });
        }

        private static ulong Mix(ulong hash, float value)
        {
            unchecked // Spec #16 §3.4.4: deliberate 64-bit wrap-around; not an overflow bug
            {
                return (hash ^ (uint)BitConverter.SingleToInt32Bits(value)) * 1099511628211UL;
            }
        }

        private static ulong SeedFor(int match)
        {
            unchecked // Spec #16 §3.4.4: deliberate 64-bit wrap-around; not an overflow bug
            {
                ulong z = WorldSeed + ((ulong)(match + 1) * 0x9E3779B97F4A7C15UL);
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-28 | —      | Initial creation: the 40-match record taken before and after    |
// |         |            |        | each part of the rating and positions work.                     |
#endregion
