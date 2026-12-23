// File:     src/season-save/tests/SeasonCompetitionRoundRobinTests.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Competition Structure #43 §§2–5 and Appendix B; Code Standards #20
// Purpose:  Verifies the T2 season composition seam and continuation of division snapshots.


using System;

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
#endregion
