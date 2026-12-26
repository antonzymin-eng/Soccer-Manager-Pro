// File:     src/competition/RoundRobinDivision.cs
// Created:  2026-12-23
// Modified: 2026-12-24 (#43 T2 review, ERR-043-005)
// Prior-Modified: 2026-12-23
// Author:   —
// Spec:     Competition Structure #43 §§2–5 and Appendix B; Code Standards #20
// Purpose:  Owns an immutable, coherent additional round-robin snapshot.


using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace TacticalDirector.Competition
{
    /// <summary>The saved state of a round-robin division other than the instance-0 binding.</summary>
    public sealed class RoundRobinDivision
    {
        /// <summary>Stable id of the enclosing competition.</summary>
        public int CompetitionId { get; }
        /// <summary>Entrant club ids in strictly ascending order.</summary>
        public ReadOnlyCollection<int> EntrantClubIds { get; }
        /// <summary>Fixtures in their original scheduler order.</summary>
        public ReadOnlyCollection<RoundRobinFixtureRecord> Fixtures { get; }
        /// <summary>Standings in ascending club id order.</summary>
        public ReadOnlyCollection<RoundRobinStandingRecord> Standings { get; }

        /// <summary>Copies and validates a complete snapshot of an additional division.</summary>
        public RoundRobinDivision(
            int competitionId,
            int[] entrantClubIds,
            RoundRobinFixtureRecord[] fixtures,
            RoundRobinStandingRecord[] standings)
        {
            if (competitionId <= CompetitionConstants.LEAGUE_COMPETITION_ID)
            {
                throw new ArgumentOutOfRangeException(nameof(competitionId), competitionId,
                    "An additional division needs a positive competition id.");
            }

            if (entrantClubIds == null)
            {
                throw new ArgumentNullException(nameof(entrantClubIds));
            }

            if (fixtures == null)
            {
                throw new ArgumentNullException(nameof(fixtures));
            }

            if (standings == null)
            {
                throw new ArgumentNullException(nameof(standings));
            }

            int[] entrants = (int[])entrantClubIds.Clone();
            var fixtureCopy = (RoundRobinFixtureRecord[])fixtures.Clone();
            var rowCopy = (RoundRobinStandingRecord[])standings.Clone();
            RequireCanonicalEntrants(entrants);
            int[] playedByClub = CountPlayedFixtures(competitionId, entrants, fixtureCopy);
            RequireCoherentStandings(entrants, rowCopy, playedByClub);
            RequireAgreementOnOnlyMatches(entrants, fixtureCopy, rowCopy);

            CompetitionId = competitionId;
            EntrantClubIds = Array.AsReadOnly(entrants);
            Fixtures = Array.AsReadOnly(fixtureCopy);
            Standings = Array.AsReadOnly(rowCopy);
        }

        private static void RequireCanonicalEntrants(int[] entrants)
        {
            if (entrants.Length < 2)
            {
                throw new ArgumentException("A round-robin division needs at least two entrants.", nameof(entrants));
            }

            int previous = -1;
            foreach (int clubId in entrants)
            {
                if (clubId <= previous)
                {
                    throw new ArgumentException($"Non-canonical entrant club id {clubId} after {previous}.",
                        nameof(entrants));
                }
                previous = clubId;
            }
        }

        private static int[] CountPlayedFixtures(int competitionId, int[] entrants, RoundRobinFixtureRecord[] fixtures)
        {
            int clubCount = entrants.Length;
            long expected = (long)clubCount * (clubCount - 1);
            if (fixtures.Length != expected)
            {
                throw new ArgumentException($"Expected {expected} fixtures, found {fixtures.Length}.", nameof(fixtures));
            }

            int roundCount = 2 * (clubCount + clubCount % 2 - 1);
            int[] lastRoundOfClub = new int[clubCount];
            for (int club = 0; club < clubCount; club++)
            {
                lastRoundOfClub[club] = -1;
            }

            int[] played = new int[clubCount];
            var pairs = new HashSet<(int Home, int Away)>();
            int previousRound = -1;
            foreach (RoundRobinFixtureRecord fixture in fixtures)
            {
                int home = Array.BinarySearch(entrants, fixture.HomeClubId);
                int away = Array.BinarySearch(entrants, fixture.AwayClubId);
                int round = fixture.RoundIndex;
                if (fixture.CompetitionId != competitionId || home < 0 || away < 0 || home == away
                    || round < 0 || round >= roundCount || round < previousRound
                    || lastRoundOfClub[home] == round || lastRoundOfClub[away] == round || !pairs.Add((home, away)))
                {
                    throw new ArgumentException(
                        $"Incoherent fixture {fixture.HomeClubId} v {fixture.AwayClubId} in round {round} " +
                        $"for competition {fixture.CompetitionId}, division {competitionId}.",
                        nameof(fixtures));
                }

                previousRound = round;
                lastRoundOfClub[home] = round;
                lastRoundOfClub[away] = round;
                if (fixture.Played)
                {
                    played[home]++;
                    played[away]++;
                }
            }

            RequireMirroredLegs(fixtures, roundCount / 2);
            return played;
        }

        // #43 Appendix B (ERR-043-005): the list is the #30 scheduler's output, whose second leg repeats
        // the first in the same order with venues reversed. The per-round checks above cannot see a
        // round moved from one leg to the other.
        private static void RequireMirroredLegs(RoundRobinFixtureRecord[] fixtures, int roundsPerLeg)
        {
            int fixturesPerLeg = fixtures.Length / 2;
            for (int i = 0; i < fixturesPerLeg; i++)
            {
                RoundRobinFixtureRecord first = fixtures[i];
                RoundRobinFixtureRecord second = fixtures[fixturesPerLeg + i];
                if (second.RoundIndex != first.RoundIndex + roundsPerLeg
                    || second.HomeClubId != first.AwayClubId || second.AwayClubId != first.HomeClubId)
                {
                    throw new ArgumentException(
                        $"Second-leg fixture {second.HomeClubId} v {second.AwayClubId} in round {second.RoundIndex} " +
                        $"does not reverse {first.HomeClubId} v {first.AwayClubId} in round {first.RoundIndex}.",
                        nameof(fixtures));
                }
            }
        }

        private static void RequireCoherentStandings(
            int[] entrants, RoundRobinStandingRecord[] standings, int[] playedByClub)
        {
            if (standings.Length != entrants.Length)
            {
                throw new ArgumentException("The division needs one standings row per club.", nameof(standings));
            }

            long wins = 0, losses = 0, draws = 0, goalsFor = 0, goalsAgainst = 0;
            for (int i = 0; i < standings.Length; i++)
            {
                RoundRobinStandingRecord row = standings[i];
                if (row.ClubId != entrants[i] || row.Played != playedByClub[i]
                    || row.Won < 0 || row.Drawn < 0 || row.Lost < 0
                    || (long)row.Won + row.Drawn + row.Lost != row.Played
                    || row.GoalsFor < 0 || row.GoalsAgainst < 0 || row.Points < 0
                    || row.GoalDifference != row.GoalsFor - row.GoalsAgainst)
                {
                    throw new ArgumentException(
                        $"The standings row for club {row.ClubId} disagrees with the division fixtures or totals.",
                        nameof(standings));
                }

                if (row.Played == 0 && (row.GoalsFor != 0 || row.GoalsAgainst != 0 || row.Points != 0))
                {
                    throw new ArgumentException($"Club {row.ClubId} has totals without a played fixture.", nameof(standings));
                }

                if (!HasPossibleGoalTotals(in row))
                {
                    throw new ArgumentException(
                        $"Club {row.ClubId} cannot have {row.Won} wins and {row.Lost} losses with " +
                        $"{row.GoalsFor} goals for and {row.GoalsAgainst} against.", nameof(standings));
                }

                wins += row.Won;
                losses += row.Lost;
                draws += row.Drawn;
                goalsFor += row.GoalsFor;
                goalsAgainst += row.GoalsAgainst;
            }

            if (wins != losses || draws % 2 != 0 || goalsFor != goalsAgainst)
            {
                throw new ArgumentException("Division standings totals do not balance.", nameof(standings));
            }
        }

        // ERR-043-005: when a completed fixture is the only match for both clubs, each row is that match's
        // score seen from one side. Longer histories cannot be separated, because scores are not saved.
        private static void RequireAgreementOnOnlyMatches(
            int[] entrants, RoundRobinFixtureRecord[] fixtures, RoundRobinStandingRecord[] standings)
        {
            foreach (RoundRobinFixtureRecord fixture in fixtures)
            {
                if (!fixture.Played)
                {
                    continue;
                }

                RoundRobinStandingRecord home = standings[Array.BinarySearch(entrants, fixture.HomeClubId)];
                RoundRobinStandingRecord away = standings[Array.BinarySearch(entrants, fixture.AwayClubId)];
                if (home.Played == 1 && away.Played == 1
                    && (home.Won != away.Lost || home.Lost != away.Won
                        || home.GoalsFor != away.GoalsAgainst || home.GoalsAgainst != away.GoalsFor))
                {
                    throw new ArgumentException(
                        $"Clubs {home.ClubId} and {away.ClubId} disagree about their only match.", nameof(standings));
                }
            }
        }

        // ERR-043-005: every win is by at least one goal, every loss is by at least one goal, and a draw
        // leaves the difference unchanged. For a club that has played, these bounds hold exactly when some
        // set of scores produces the row.
        private static bool HasPossibleGoalTotals(in RoundRobinStandingRecord row)
        {
            return row.GoalsFor >= row.Won && row.GoalsAgainst >= row.Lost
                && (row.Lost > 0 || row.GoalDifference >= row.Won)
                && (row.Won > 0 || row.GoalDifference <= -row.Lost);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial T2 implementation. |
// | 1.1     | 2026-12-24 | —      | Refuse impossible goal totals and unmirrored legs (ERR-043-005). |
// | 1.2     | 2026-12-24 | —      | Compare the two rows of a fixture that is both clubs' only match (ERR-043-005). |
#endregion
