// File:     src/season-save/SeasonCompetitionRoundRobin.cs
// Created:  2026-12-23
// Modified: 2026-12-24 (#43 T2 review, ERR-043-004/005)
// Prior-Modified: 2026-12-23
// Author:   —
// Spec:     Competition Structure #43 §§2–5 and Appendix B; Code Standards #20
// Purpose:  Maps additional division records to the season-owned league algorithms.


using System;
using System.Collections.Generic;

using TacticalDirector.Competition;

namespace TacticalDirector.SeasonSave
{
    /// <summary>
    /// The composition boundary for additional round-robin divisions. League rules remain in
    /// <see cref="FixtureScheduler"/> and <see cref="LeagueTable"/>.
    /// </summary>
    public static class SeasonCompetitionRoundRobin
    {
        /// <summary>
        /// The schedule seed of an additional division (#43 §3.1, FR-CP-006). A pure derivation with no
        /// RNG stream. Within one world, different (competition id, season) pairs always give different
        /// seeds. Small divisions have few possible schedules, so two seeds may still give the same one
        /// (ERR-043-004).
        /// </summary>
        public static ulong DeriveInstanceSeed(ulong worldSeed, int competitionId, int seasonNumber)
        {
            if (competitionId <= CompetitionConstants.LEAGUE_COMPETITION_ID)
            {
                throw new ArgumentOutOfRangeException(nameof(competitionId));
            }

            if (seasonNumber < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(seasonNumber));
            }

            ulong key = ((ulong)(uint)competitionId << 32) | (uint)seasonNumber;
            return RoundResolutionModel.Mix(
                worldSeed ^ key ^ CompetitionConstants.COMPETITION_INSTANCE_SEED_DOMAIN);
        }

        /// <summary>Builds the next saved schedule and empty standings from an entrant set.</summary>
        public static RoundRobinDivision Create(
            int competitionId, int[] entrantClubIds, ulong worldSeed, int seasonNumber)
        {
            if (entrantClubIds == null)
            {
                throw new ArgumentNullException(nameof(entrantClubIds));
            }

            var entrants = (int[])entrantClubIds.Clone();
            Array.Sort(entrants);
            ulong seed = DeriveInstanceSeed(worldSeed, competitionId, seasonNumber);
            Fixture[] schedule = FixtureScheduler.Generate(entrants, seed);
            var records = new RoundRobinFixtureRecord[schedule.Length];
            for (int i = 0; i < schedule.Length; i++)
            {
                Fixture fixture = schedule[i];
                records[i] = new RoundRobinFixtureRecord(
                    competitionId, fixture.RoundIndex, fixture.HomeClubId, fixture.AwayClubId, fixture.Played);
            }
            return new RoundRobinDivision(competitionId, entrants, records,
                CopyStandings(LeagueTable.Empty(entrants)));
        }

        /// <summary>Applies a score once and returns the updated fixture and standings together.</summary>
        public static RoundRobinDivision ApplyResult(
            RoundRobinDivision division, int fixtureIndex, int homeGoals, int awayGoals)
        {
            if (division == null)
            {
                throw new ArgumentNullException(nameof(division));
            }

            RoundRobinFixtureRecord fixture = division.Fixtures[fixtureIndex];
            if (fixture.Played)
            {
                throw new InvalidOperationException($"Fixture {fixtureIndex} has already been played.");
            }

            LeagueTable table = WorkingTable(division);
            table.ApplyResult(fixture.HomeClubId, fixture.AwayClubId, homeGoals, awayGoals);

            var fixtures = new RoundRobinFixtureRecord[division.Fixtures.Count];
            division.Fixtures.CopyTo(fixtures, 0);
            fixtures[fixtureIndex] = new RoundRobinFixtureRecord(
                fixture.CompetitionId, fixture.RoundIndex, fixture.HomeClubId, fixture.AwayClubId, played: true);
            var entrants = new int[division.EntrantClubIds.Count];
            division.EntrantClubIds.CopyTo(entrants, 0);
            return new RoundRobinDivision(division.CompetitionId, entrants, fixtures, CopyStandings(table));
        }

        /// <summary>Stages the (a') membership swap from the primary and additional division's final tables.</summary>
        public static (int[] Upper, int[] Lower) StageMembership(
            SeasonState primary, RoundRobinDivision lower, int promotionCount, int relegationCount)
        {
            if (primary == null)
            {
                throw new ArgumentNullException(nameof(primary));
            }
            if (!primary.Calendar.IsSeasonComplete)
            {
                throw new InvalidOperationException("Finish the primary league before staging promotion.");
            }

            for (int i = 0; i < primary.FixtureCount; i++)
            {
                if (!primary.FixtureAt(i).Played)
                {
                    throw new InvalidOperationException("The primary league has unplayed fixtures.");
                }
            }

            int[] upperOrder = ClubIdsInTableOrder(primary.TableOrdered());
            if (lower == null)
            {
                return PromotionRelegation.Apply(primary.ClubIds, Array.Empty<int>(),
                    upperOrder, Array.Empty<int>(), promotionCount, relegationCount);
            }

            foreach (RoundRobinFixtureRecord fixture in lower.Fixtures)
            {
                if (!fixture.Played)
                {
                    throw new InvalidOperationException("The additional division has unplayed fixtures.");
                }
            }

            return PromotionRelegation.Apply(primary.ClubIds, lower.EntrantClubIds,
                upperOrder, ClubIdsInTableOrder(WorkingTable(lower).OrderedView()), promotionCount, relegationCount);
        }

        // #30 owns the points rule, so stored points are checked here rather than in the #43 codec.
        // If the active values would change any club's total for results already played, continuation is
        // refused. A change that leaves every stored total correct, such as to an unused value, is accepted.
        private static LeagueTable WorkingTable(RoundRobinDivision division)
        {
            var rows = new LeagueTableRow[division.Standings.Count];
            for (int i = 0; i < rows.Length; i++)
            {
                RoundRobinStandingRecord row = division.Standings[i];
                long expectedPoints = (long)row.Won * SeasonLoopConstants.WinPoints
                    + (long)row.Drawn * SeasonLoopConstants.DrawPoints
                    + (long)row.Lost * SeasonLoopConstants.LossPoints;
                if (row.Points != expectedPoints)
                {
                    throw new InvalidOperationException(
                        $"Club {row.ClubId} has {row.Points} points but its results are worth {expectedPoints}.");
                }

                rows[i] = LeagueTableRow.Create(
                    row.ClubId, row.Played, row.Won, row.Drawn, row.Lost, row.GoalsFor, row.GoalsAgainst, row.Points);
            }
            return LeagueTable.FromRows(rows);
        }

        private static RoundRobinStandingRecord[] CopyStandings(LeagueTable table)
        {
            var rows = table.RowsInClubIdOrder();
            var result = new RoundRobinStandingRecord[rows.Count];
            for (int i = 0; i < result.Length; i++)
            {
                LeagueTableRow row = rows[i];
                result[i] = new RoundRobinStandingRecord(row.ClubId, row.Played, row.Won, row.Drawn, row.Lost,
                    row.GoalsFor, row.GoalsAgainst, row.GoalDifference, row.Points);
            }
            return result;
        }

        private static int[] ClubIdsInTableOrder(IReadOnlyList<LeagueTableRow> rows)
        {
            var ids = new int[rows.Count];
            for (int i = 0; i < ids.Length; i++)
            {
                ids[i] = rows[i].ClubId;
            }
            return ids;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial T2 implementation. |
// | 1.1     | 2026-12-24 | —      | Name and domain-separate the instance seed; check stored points (ERR-043-004/005). |
// | 1.2     | 2026-12-24 | —      | Correct the points-check comment; no behaviour change. |
#endregion
