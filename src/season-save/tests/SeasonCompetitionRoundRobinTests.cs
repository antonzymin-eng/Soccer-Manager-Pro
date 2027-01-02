// File:     src/season-save/tests/SeasonCompetitionRoundRobinTests.cs
// Created:  2026-12-23
// Modified: 2026-12-24 (#43 T2 review, ERR-043-004/005)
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
                primary.MarkFixturePlayed(index, 0, 0);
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

        /// <summary>T-CP-DET-007: same inputs give the same seed and no two instances share one.</summary>
        [Test]
        public void InstanceSeedsArePureAndDistinct()
        {
            // The #43 §3.1 worked example.
            Assert.AreEqual(0x844D961346E0A85DUL, SeasonCompetitionRoundRobin.DeriveInstanceSeed(19, 1, 0));

            var seeds = new HashSet<ulong>();
            for (int competitionId = 1; competitionId <= 64; competitionId++)
            {
                for (int season = 0; season < 64; season++)
                {
                    ulong seed = SeasonCompetitionRoundRobin.DeriveInstanceSeed(19, competitionId, season);
                    Assert.AreEqual(seed, SeasonCompetitionRoundRobin.DeriveInstanceSeed(19, competitionId, season));
                    Assert.IsTrue(seeds.Add(seed), $"competition {competitionId}, season {season}");
                }
            }

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                SeasonCompetitionRoundRobin.DeriveInstanceSeed(19, CompetitionConstants.LEAGUE_COMPETITION_ID, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                SeasonCompetitionRoundRobin.DeriveInstanceSeed(19, 1, -1));
        }

        /// <summary>The snapshot checks accept every state a real season passes through.</summary>
        [Test]
        public void EveryStateOfAPlayedSeasonSurvivesTheCodec([Values(2, 3, 4, 5, 8, 11)] int clubCount)
        {
            var entrants = new int[clubCount];
            for (int i = 0; i < clubCount; i++)
            {
                entrants[i] = i * 3 + 1;
            }

            RoundRobinDivision division = SeasonCompetitionRoundRobin.Create(4, entrants, 19, 2);
            for (int index = 0; index < division.Fixtures.Count; index++)
            {
                ulong score = RoundResolutionModel.Mix((ulong)index);
                division = SeasonCompetitionRoundRobin.ApplyResult(
                    division, index, (int)(score % 5), (int)((score >> 32) % 5));
                byte[] bytes = CompetitionSaveCodec.Encode(new CompetitionSet(division));
                CollectionAssert.AreEqual(bytes, CompetitionSaveCodec.Encode(CompetitionSaveCodec.Decode(bytes)));
            }
        }

        /// <summary>Moving a round between legs keeps every pairing but breaks the first leg.</summary>
        [Test]
        public void DivisionRejectsARoundSwappedBetweenLegs()
        {
            const int FIRST_LEG_ROUND = 0;
            const int SECOND_LEG_ROUND = 4;
            RoundRobinDivision division = SeasonCompetitionRoundRobin.Create(1, new[] { 1, 2, 3, 4 }, 19, 0);
            var fixtures = new List<RoundRobinFixtureRecord>();
            for (int round = 0; round < FixtureScheduler.RoundCount(4); round++)
            {
                int source = round == FIRST_LEG_ROUND ? SECOND_LEG_ROUND
                    : round == SECOND_LEG_ROUND ? FIRST_LEG_ROUND : round;
                foreach (RoundRobinFixtureRecord fixture in division.Fixtures)
                {
                    if (fixture.RoundIndex == source)
                    {
                        fixtures.Add(new RoundRobinFixtureRecord(
                            1, round, fixture.HomeClubId, fixture.AwayClubId, false));
                    }
                }
            }

            var standings = new RoundRobinStandingRecord[division.Standings.Count];
            division.Standings.CopyTo(standings, 0);
            var error = Assert.Throws<ArgumentException>(() =>
                new RoundRobinDivision(1, new[] { 1, 2, 3, 4 }, fixtures.ToArray(), standings));
            StringAssert.Contains("does not reverse", error.Message);
        }

        /// <summary>#30's points rule is applied to stored rows before they are updated or ranked.</summary>
        [Test]
        public void StoredPointsMustMatchTheLeagueRule()
        {
            RoundRobinDivision played = SeasonCompetitionRoundRobin.ApplyResult(
                SeasonCompetitionRoundRobin.Create(1, new[] { 1, 2 }, 19, 0), 0, 1, 0);
            var fixtures = new RoundRobinFixtureRecord[played.Fixtures.Count];
            played.Fixtures.CopyTo(fixtures, 0);
            var rows = new RoundRobinStandingRecord[played.Standings.Count];
            for (int i = 0; i < rows.Length; i++)
            {
                RoundRobinStandingRecord row = played.Standings[i];
                rows[i] = new RoundRobinStandingRecord(row.ClubId, row.Played, row.Won, row.Drawn, row.Lost,
                    row.GoalsFor, row.GoalsAgainst, row.GoalDifference, row.Points + 1);
            }

            var altered = new RoundRobinDivision(1, new[] { 1, 2 }, fixtures, rows);
            Assert.DoesNotThrow(() => SeasonCompetitionRoundRobin.ApplyResult(played, 1, 0, 0));
            Assert.Throws<InvalidOperationException>(() =>
                SeasonCompetitionRoundRobin.ApplyResult(altered, 1, 0, 0));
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
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial T2 implementation. |
// | 1.1     | 2026-12-24 | —      | Lock instance seeds, whole-season round trips, leg order and points (ERR-043-004/005). |
// | 1.2     | 2026-12-30 | —      | ERR-030-062: played fixtures carry their score. |
#endregion
