// File:     src/season-save/tests/ReviewSn30BoardObjectiveTests.cs
// Created:  2026-12-11
// Modified: 2026-12-11
// Author:   —
// Spec:     Season & Competition Loop #30 FR-SN-014/015, §3.5 step (b), Appendix A
//           (DEFAULT_OBJECTIVE_POSITION); Code Standards #20
// Purpose:  Season Loop #30 spec audit (December 11, 2026) instrument. Measures what the shipped
//           default board objective ("finish at or above (N+1)/2", League.DefaultObjective) and the
//           season-end job-security update (BoardState.EvaluateAtSeasonEnd) produce for every club of a
//           generated league, so the audit's realism finding rests on a measurement, not on reading.
//
// Env-gated: a diagnostic, not a lock. It asserts only that the harness itself ran; pinning today's
// outcomes would turn a measured property into a contract.
//
//   TD_REVIEW_SN30=1 dotnet test --filter ReviewSn30BoardObjective
//   Optional: TD_REVIEW_SN30_SEEDS=comma-separated world seeds (default 1,2,3).

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

using NUnit.Framework;

using TacticalDirector.LivingWorld;
using TacticalDirector.PlayerDatabase;

namespace TacticalDirector.SeasonSave.Tests
{
    [TestFixture]
    internal class ReviewSn30BoardObjectiveTests
    {
        /// <summary>Seasons played per managed club; job security is read after each roll.</summary>
        private const int SeasonsPerClub = 3;

        /// <summary>Manager id for the throwaway world store (any value; no human-systems state is read).</summary>
        private const int ManagerId = 1;

        [Test]
        [Category("Calibration")]
        public void ReviewSn30BoardObjective_ReportsObjectiveOutcomesForEveryClub()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TD_REVIEW_SN30")))
            {
                Assert.Ignore("Set TD_REVIEW_SN30=1 to run the #30 audit board-objective measurement.");
            }

            ulong[] seeds = ParseSeeds(Environment.GetEnvironmentVariable("TD_REVIEW_SN30_SEEDS"));
            var report = new StringBuilder();
            report.AppendLine(
                "seed,club,strengthRank,rating,target,season,finalPos,met,jobSecurityAfterRoll");

            int rows = 0;
            foreach (ulong seed in seeds)
            {
                League league = LeagueBootstrap.Generate(seed);
                int[] clubIds = league.ClubIds();
                int[] rank = StrengthRanks(league, clubIds, out float[] ratings);

                for (int c = 0; c < clubIds.Length; c++)
                {
                    var world = new WorldStore(ManagerId, seed);
                    SeasonLoop loop = league.CreateLoop(world, clubIds[c], RoundResolutionMode.QuickSimAll);
                    int target = loop.View().ObjectiveTargetPosition;

                    for (int s = 1; s <= SeasonsPerClub; s++)
                    {
                        while (!loop.IsSeasonComplete)
                        {
                            loop.AdvanceToNextFixtureDay();
                            loop.AdvanceAndPlayNextRound(league);
                        }

                        loop.AdvanceDays(1); // ERR-030-053: complete the final fixture day before the roll
                        int finalPos = loop.State.PositionOf(clubIds[c]);
                        loop.RollToNextSeason();
                        int jobSecurity = loop.State.Board.JobSecurityPerMille;

                        report.Append(seed.ToString(CultureInfo.InvariantCulture)).Append(',')
                            .Append(clubIds[c].ToString(CultureInfo.InvariantCulture)).Append(',')
                            .Append(rank[c].ToString(CultureInfo.InvariantCulture)).Append(',')
                            .Append(ratings[c].ToString("F3", CultureInfo.InvariantCulture)).Append(',')
                            .Append(target.ToString(CultureInfo.InvariantCulture)).Append(',')
                            .Append(s.ToString(CultureInfo.InvariantCulture)).Append(',')
                            .Append(finalPos.ToString(CultureInfo.InvariantCulture)).Append(',')
                            .Append(finalPos <= target ? "1" : "0").Append(',')
                            .Append(jobSecurity.ToString(CultureInfo.InvariantCulture)).AppendLine();
                        rows++;
                    }
                }
            }

            TestContext.Out.WriteLine(report.ToString());
            Assert.That(rows, Is.GreaterThan(0), "the harness produced no rows");
        }

        /// <summary>1-based strength rank by starting-eleven mean rating (1 = strongest).</summary>
        private static int[] StrengthRanks(League league, int[] clubIds, out float[] ratings)
        {
            ratings = new float[clubIds.Length];
            var order = new List<int>(clubIds.Length);
            for (int i = 0; i < clubIds.Length; i++)
            {
                ratings[i] = TacticalDirector.MatchEngine.SquadRating.StartingElevenMean(
                    league.ResolveByClubId(clubIds[i]));
                order.Add(i);
            }

            float[] r = ratings;
            order.Sort((a, b) => r[b] != r[a] ? r[b].CompareTo(r[a]) : clubIds[a].CompareTo(clubIds[b]));
            var rank = new int[clubIds.Length];
            for (int pos = 0; pos < order.Count; pos++)
            {
                rank[order[pos]] = pos + 1;
            }

            return rank;
        }

        private static ulong[] ParseSeeds(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return new ulong[] { 1UL, 2UL, 3UL };
            }

            string[] parts = raw.Split(',');
            var seeds = new ulong[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                seeds[i] = ulong.Parse(parts[i].Trim(), CultureInfo.InvariantCulture);
            }

            return seeds;
        }
    }
}

// =================================================================================================
// VERSION HISTORY
// | Version | Date       | Author | Notes                                                              |
// |---------|------------|--------|--------------------------------------------------------------------|
// | 1.0     | 2026-12-11 | —      | Season Loop #30 audit instrument: default board objective outcomes |
// |         |            |        | for every club of a generated league (env-gated TD_REVIEW_SN30).   |
// =================================================================================================
