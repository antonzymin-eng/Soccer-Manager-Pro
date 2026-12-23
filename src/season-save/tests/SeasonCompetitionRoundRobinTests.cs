// File:     src/season-save/tests/SeasonCompetitionRoundRobinTests.cs
// Created:  2026-12-23
// Modified: 2026-12-23 (ERR-043-004 season number, T-CP-DET-007)
// Prior-Modified: 2026-12-23
// Author:   —
// Spec:     Competition Structure #43 §§2–5 and Appendix B; Code Standards #20
// Purpose:  Verifies the T2 season composition seam and continuation of division snapshots.


using System;
using System.Collections.Generic;

using NUnit.Framework;

using TacticalDirector.Competition;
using TacticalDirector.LivingWorld;

namespace TacticalDirector.SeasonSave
{
    [TestFixture]
    public sealed class SeasonCompetitionRoundRobinTests
    {
        [Test]
        public void PartlyPlayedDivisionContinuesIdenticallyAfterCodecRoundTrip()
        {
            int[] entrants = { 30, 10, 20 };
            RoundRobinDivision initial = SeasonCompetitionRoundRobin.Create(7, entrants, 19, 1);
            RoundRobinDivision sorted = SeasonCompetitionRoundRobin.Create(7, new[] { 10, 20, 30 }, 19, 1);
            CollectionAssert.AreEqual(CompetitionSaveCodec.Encode(new CompetitionSet(sorted)),
                CompetitionSaveCodec.Encode(new CompetitionSet(initial)));
            RoundRobinDivision afterFirst = SeasonCompetitionRoundRobin.ApplyResult(initial, 0, 2, 1);
            byte[] bytes = CompetitionSaveCodec.Encode(new CompetitionSet(afterFirst));
            RoundRobinDivision restored = CompetitionSaveCodec.Decode(bytes).SecondDivision;

            CollectionAssert.AreEqual(new[] { 10, 20, 30 }, restored.EntrantClubIds);
            Assert.AreEqual(7, restored.CompetitionId);
            Assert.AreEqual(1, afterFirst.SeasonNumber, "Applying a result keeps the division in its season.");
            Assert.AreEqual(1, restored.SeasonNumber);
            Assert.AreEqual(restored.CompetitionId, restored.Fixtures[0].CompetitionId);
            Assert.IsTrue(restored.Fixtures[0].Played);
            Assert.IsFalse(initial.Fixtures[0].Played);
            Assert.Throws<InvalidOperationException>(() =>
                SeasonCompetitionRoundRobin.ApplyResult(restored, 0, 0, 0));

            RoundRobinFixtureRecord fixture = restored.Fixtures[0];
            foreach (RoundRobinStandingRecord row in restored.Standings)
            {
                if (row.ClubId == fixture.HomeClubId)
                {
                    Assert.AreEqual(1, row.Won);
                    Assert.AreEqual(2, row.GoalsFor);
                    Assert.AreEqual(1, row.GoalDifference);
                }
                else if (row.ClubId == fixture.AwayClubId)
                {
                    Assert.AreEqual(1, row.Lost);
                    Assert.AreEqual(2, row.GoalsAgainst);
                }
                else
                {
                    Assert.AreEqual(0, row.Played);
                }
            }

            RoundRobinDivision uninterrupted = SeasonCompetitionRoundRobin.ApplyResult(afterFirst, 1, 1, 1);
            RoundRobinDivision resumed = SeasonCompetitionRoundRobin.ApplyResult(restored, 1, 1, 1);
            CollectionAssert.AreEqual(CompetitionSaveCodec.Encode(new CompetitionSet(uninterrupted)),
                CompetitionSaveCodec.Encode(new CompetitionSet(resumed)));
        }

        [Test]
        public void StagedSwapUsesFinalTablesAndCanGenerateTheNextDivision()
        {
            var primary = SeasonState.CreateNew(new[] { 1, 2 }, 2, 0, new BoardObjective(1), 5, 7);
            RoundRobinDivision lower = SeasonCompetitionRoundRobin.Create(8, new[] { 9, 5 }, 19, 0);
            Assert.Throws<InvalidOperationException>(() =>
                SeasonCompetitionRoundRobin.StageMembership(primary, lower, 1, 1));

            for (int index = 0; index < primary.FixtureCount; index++)
            {
                Fixture fixture = primary.FixtureAt(index);
                primary.ApplyResult(new MatchResult(fixture.HomeClubId, fixture.AwayClubId, 0, 0,
                    fixture.RoundIndex, primary.Calendar.DayOfRound(fixture.RoundIndex)));
                primary.MarkFixturePlayed(index);
                primary.AdvanceCursorOneRound();
            }
            Assert.Throws<InvalidOperationException>(() =>
                SeasonCompetitionRoundRobin.StageMembership(primary, lower, 1, 1));
            for (int index = 0; index < lower.Fixtures.Count; index++)
            {
                RoundRobinFixtureRecord fixture = lower.Fixtures[index];
                lower = SeasonCompetitionRoundRobin.ApplyResult(lower, index,
                    fixture.HomeClubId == 9 ? 1 : 0, fixture.AwayClubId == 9 ? 1 : 0);
            }

            var updated = SeasonCompetitionRoundRobin.StageMembership(primary, lower, 1, 1);
            CollectionAssert.AreEqual(new[] { 1, 9 }, updated.Upper);
            CollectionAssert.AreEqual(new[] { 2, 5 }, updated.Lower);
            CollectionAssert.AreEqual(new[] { 1, 2 }, primary.ClubIds);
            Assert.AreEqual(2, primary.ManagedClubId, "Staging the swap leaves the managed club identity intact.");
            CollectionAssert.AreEqual(new[] { 5, 9 }, lower.EntrantClubIds);

            RoundRobinDivision next = SeasonCompetitionRoundRobin.Create(
                lower.CompetitionId, updated.Lower, 19, 1);
            foreach (RoundRobinFixtureRecord fixture in next.Fixtures)
            {
                CollectionAssert.AreEquivalent(updated.Lower, new[] { fixture.HomeClubId, fixture.AwayClubId });
                Assert.IsFalse(fixture.Played);
            }
        }

        /// <summary>T-CP-PRO-005: finished tables from different seasons cannot be paired, in either direction.</summary>
        [TestCase(0, 6)]
        [TestCase(6, 0)]
        public void StagedSwapRefusesADivisionFromAnotherSeason(int primarySeason, int lowerSeason)
        {
            SeasonState primary = FinishedPrimary(primarySeason);

            var error = Assert.Throws<InvalidOperationException>(() =>
                SeasonCompetitionRoundRobin.StageMembership(primary, FinishedLower(lowerSeason), 1, 1));
            StringAssert.Contains("same season", error.Message);
            Assert.DoesNotThrow(() =>
                SeasonCompetitionRoundRobin.StageMembership(primary, FinishedLower(primarySeason), 1, 1),
                "The season must be the only reason for the refusal.");
        }

        /// <summary>
        /// T-CP-DET-007: every competition and season gets its own fixture sequence from one club set.
        /// The fixtures are compared rather than the encoded bytes, which also differ by id and season.
        /// </summary>
        [Test]
        public void EachCompetitionAndSeasonGetsADistinctRepeatableFixtureSequence()
        {
            var entrants = new int[12];
            for (int i = 0; i < entrants.Length; i++)
            {
                entrants[i] = i;
            }

            var owners = new Dictionary<string, string>();
            for (int competitionId = 1; competitionId <= 4; competitionId++)
            {
                for (int season = 0; season <= 4; season++)
                {
                    string sequence = FixtureSequence(competitionId, entrants, 19, season);
                    string owner = $"competition {competitionId}, season {season}";
                    Assert.IsFalse(owners.TryGetValue(sequence, out string other),
                        $"{owner} repeats the fixtures of {other}.");
                    owners.Add(sequence, owner);
                    Assert.AreEqual(sequence, FixtureSequence(competitionId, entrants, 19, season));
                }
            }

            Assert.IsFalse(owners.ContainsKey(FixtureSequence(1, entrants, 20, 0)),
                "The world seed must reach the fixture sequence.");
        }

        [Test]
        public void LiveLoopRejectsTheAdditionalDivisionInsteadOfIgnoringIt()
        {
            var primary = SeasonState.CreateNew(new[] { 1, 2 }, 1, 0, new BoardObjective(1), 5, 7);
            var registry = new CompetitionSet(
                SeasonCompetitionRoundRobin.Create(8, new[] { 3, 4 }, 19, 0));
            var world = new WorldStore(1);
            Assert.Throws<InvalidOperationException>(() => SeasonLoop.Restore(
                world, SeasonStateCodec.Encode(primary), registry));
        }

        private static string FixtureSequence(int competitionId, int[] entrants, ulong worldSeed, int season)
        {
            RoundRobinDivision division =
                SeasonCompetitionRoundRobin.Create(competitionId, entrants, worldSeed, season);
            var parts = new string[division.Fixtures.Count];
            for (int i = 0; i < parts.Length; i++)
            {
                RoundRobinFixtureRecord fixture = division.Fixtures[i];
                parts[i] = $"{fixture.RoundIndex}:{fixture.HomeClubId}v{fixture.AwayClubId}";
            }
            return string.Join(",", parts);
        }

        private static SeasonState FinishedPrimary(int seasonNumber)
        {
            var primary = SeasonState.CreateNew(
                new[] { 1, 2 }, 2, 0, new BoardObjective(1), 5, 7, seasonNumber: seasonNumber);
            for (int index = 0; index < primary.FixtureCount; index++)
            {
                Fixture fixture = primary.FixtureAt(index);
                primary.ApplyResult(new MatchResult(fixture.HomeClubId, fixture.AwayClubId, 0, 0,
                    fixture.RoundIndex, primary.Calendar.DayOfRound(fixture.RoundIndex)));
                primary.MarkFixturePlayed(index);
                primary.AdvanceCursorOneRound();
            }
            return primary;
        }

        private static RoundRobinDivision FinishedLower(int seasonNumber)
        {
            RoundRobinDivision lower = SeasonCompetitionRoundRobin.Create(8, new[] { 5, 9 }, 19, seasonNumber);
            for (int index = 0; index < lower.Fixtures.Count; index++)
            {
                lower = SeasonCompetitionRoundRobin.ApplyResult(lower, index, 0, 0);
            }
            return lower;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial T2 implementation. |
// | 1.1     | 2026-12-23 | —      | Lock the promotion season check and T-CP-DET-007. |
#endregion
