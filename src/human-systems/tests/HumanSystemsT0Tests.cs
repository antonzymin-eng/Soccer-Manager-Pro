// File:     src/human-systems/tests/HumanSystemsT0Tests.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33 §5; Code Standards #20
// Purpose:  Exercises the minimal domain before save and world-loop composition.

using System;

using NUnit.Framework;

using TacticalDirector.PlayerDatabase;

namespace TacticalDirector.HumanSystems.Tests
{
    [TestFixture]
    public sealed class HumanSystemsT0Tests
    {
        [Test]
        public void NeutralSeedsStayNeutralOnWorldDayZero()
        {
            MoraleState morale = MoraleState.Create();
            PersonalityProfile traits = PersonalityProfile.Create();
            Assert.That(morale.LastAdvancedWorldDay, Is.EqualTo(uint.MaxValue));
            Assert.That(new[] { traits.Professionalism, traits.Ambition, traits.Loyalty, traits.Temperament, traits.Determination },
                Is.EqualTo(new byte[] { 10, 10, 10, 10, 10 }));

            HumanSystemsDay.AdvanceHumanSystemsDay(ref morale, 43, traits, HumanSystemsDayInput.Neutral, 0);
            Assert.That(morale.MoralePermille, Is.EqualTo(500));
            Assert.That(morale.LastAdvancedWorldDay, Is.Zero);

            PairwiseRelationshipStore relationships = CreateRelationships(103, 43);
            HumanSystemsDay.AdvanceRelationshipDay(relationships, 0);
            Assert.That(relationships.Count, Is.EqualTo(2));
            Assert.That(CliqueDeriver.DeriveChemistryPermille(relationships), Is.EqualTo(500));
            Assert.That(CliqueDeriver.DeriveCliques(relationships), Is.Empty);
            Assert.DoesNotThrow(() => default(HumanSystemsView).CopyEdges(Array.Empty<int>(), Array.Empty<int>(), Array.Empty<float>()));
        }

        [Test]
        public void MoraleUsesClubResultPlayingTimeAndProducerAgnosticDeltas()
        {
            var state = new HumanSystemsState();
            state.AddPlayer(43);
            state.AddPlayer(103);
            state.AddPlayer(301);
            state.AddPlayer(501);

            state.AdvanceDay(43, new HumanSystemsDayInput(MatchDayResult.Win, 90, 0, 0), 0);
            state.AdvanceDay(103, new HumanSystemsDayInput(MatchDayResult.Draw, 0, 0, 0), 0);
            state.AdvanceDay(301, new HumanSystemsDayInput(MatchDayResult.Loss, 90, 0, 0), 0);
            state.AdvanceDay(501, new HumanSystemsDayInput(MatchDayResult.None, 0, 18, -28), 0);

            Assert.That(state.MoraleOf(43), Is.EqualTo(520));
            Assert.That(state.MoraleOf(103), Is.EqualTo(483));
            Assert.That(state.MoraleOf(301), Is.EqualTo(480));
            Assert.That(state.MoraleOf(501), Is.EqualTo(492));

            state.AdvanceDay(43, HumanSystemsDayInput.Neutral, 1);
            Assert.That(state.MoraleOf(43), Is.EqualTo(500));
            Assert.That(state.PersonalityOf(43).Temperament, Is.EqualTo(10));
        }

        // T-HS-MOR-001. Identical inputs on consecutive days let morale reach the target. A single day only shows the
        // drift cap, which hides the size of every result delta above it.
        [TestCase(MatchDayResult.Win, 90, 1, 540)]
        [TestCase(MatchDayResult.Win, 90, 10, 534)]
        [TestCase(MatchDayResult.Win, 90, 20, 528)]
        [TestCase(MatchDayResult.Win, 0, 10, 517)]
        [TestCase(MatchDayResult.Draw, 90, 10, 500)]
        [TestCase(MatchDayResult.Draw, 0, 10, 483)]
        [TestCase(MatchDayResult.Loss, 90, 1, 460)]
        [TestCase(MatchDayResult.Loss, 90, 10, 466)]
        [TestCase(MatchDayResult.Loss, 90, 20, 472)]
        [TestCase(MatchDayResult.Loss, 0, 10, 449)]
        public void MoraleSettlesOnTheDampedTargetForEachResultAndAppearance(
            MatchDayResult result, int minutesPlayed, int temperament, int expectedTarget)
        {
            MoraleState morale = MoraleState.Create();
            var personality = new PersonalityProfile(10, 10, 10, (byte)temperament, 10);
            var day = new HumanSystemsDayInput(result, minutesPlayed, 0, 0);
            for (uint worldDay = 0; worldDay < 5; worldDay++)
            {
                HumanSystemsDay.AdvanceHumanSystemsDay(ref morale, 43, personality, day, worldDay);
            }

            Assert.That(morale.MoralePermille, Is.EqualTo(expectedTarget));
        }

        [Test]
        public void TemperamentDampensMoraleAndExtremeInputsStayInRange()
        {
            MoraleState low = MoraleState.Create();
            MoraleState high = MoraleState.Create();
            var reactive = new PersonalityProfile(10, 10, 10, 1, 10);
            var steady = new PersonalityProfile(10, 10, 10, 20, 10);
            var day = new HumanSystemsDayInput(MatchDayResult.None, 0, 0, 20);
            HumanSystemsDay.AdvanceHumanSystemsDay(ref low, 43, reactive, day, 0);
            HumanSystemsDay.AdvanceHumanSystemsDay(ref high, 103, steady, day, 0);
            Assert.That(low.MoralePermille, Is.EqualTo(520));
            Assert.That(high.MoralePermille, Is.EqualTo(514));

            var positive = new HumanSystemsDayInput(MatchDayResult.Win, 120, 1000, 1000);
            var negative = new HumanSystemsDayInput(MatchDayResult.Loss, 0, -1000, -1000);
            for (uint worldDay = 1; worldDay <= 30; worldDay++)
            {
                HumanSystemsDay.AdvanceHumanSystemsDay(ref low, 43, reactive, positive, worldDay);
                HumanSystemsDay.AdvanceHumanSystemsDay(ref high, 103, steady, negative, worldDay);
            }

            Assert.That(low.MoralePermille, Is.EqualTo(1000));
            Assert.That(high.MoralePermille, Is.Zero);
        }

        [Test]
        public void DayGuardMakesRetriesSafeAndRejectsSkippedBackwardsAndReservedDays()
        {
            MoraleState morale = MoraleState.Create();
            PersonalityProfile traits = PersonalityProfile.Create();
            var win = new HumanSystemsDayInput(MatchDayResult.Win, 90, 0, 0);
            var loss = new HumanSystemsDayInput(MatchDayResult.Loss, 90, 0, 0);

            HumanSystemsDay.AdvanceHumanSystemsDay(ref morale, 43, traits, win, 7);
            HumanSystemsDay.AdvanceHumanSystemsDay(ref morale, 43, traits, loss, 7);
            Assert.That(morale.MoralePermille, Is.EqualTo(520));
            Assert.Throws<ArgumentException>(() => HumanSystemsDay.AdvanceHumanSystemsDay(ref morale, 43, traits, loss, 9));
            Assert.Throws<ArgumentException>(() => HumanSystemsDay.AdvanceHumanSystemsDay(ref morale, 43, traits, loss, 6));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                HumanSystemsDay.AdvanceHumanSystemsDay(ref morale, 43, traits, loss, uint.MaxValue));
            Assert.That(morale.LastAdvancedWorldDay, Is.EqualTo(7u));

            HumanSystemsDay.AdvanceHumanSystemsDay(ref morale, 43, traits, loss, 8);
            Assert.That(morale.MoralePermille, Is.EqualTo(500));
        }

        [Test]
        public void RelationshipDaysHoldCommittedStrengthAndRejectGaps()
        {
            PairwiseRelationshipStore relationships = CreateRelationships(103, 43);
            relationships.SetStrength(43, 103, 601);
            HumanSystemsDay.AdvanceRelationshipDay(relationships, 0);
            HumanSystemsDay.AdvanceRelationshipDay(relationships, 0);
            Assert.Throws<ArgumentException>(() => HumanSystemsDay.AdvanceRelationshipDay(relationships, 2));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                HumanSystemsDay.AdvanceRelationshipDay(relationships, uint.MaxValue));
            HumanSystemsDay.AdvanceRelationshipDay(relationships, 1);

            Assert.That(relationships.TryGetStrength(43, 103, out int strength), Is.True);
            Assert.That(strength, Is.EqualTo(601));
            Assert.That(CliqueDeriver.DeriveCliques(relationships), Is.Empty);
        }

        [Test]
        public void InvalidProfilesAndInputsFailBeforeChangingState()
        {
            var state = new HumanSystemsState();
            MoraleState morale = MoraleState.Create();
            Assert.Throws<ArgumentOutOfRangeException>(() => state.AddPlayer(43, morale, default));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                HumanSystemsDay.AdvanceHumanSystemsDay(ref morale, 43, default, HumanSystemsDayInput.Neutral, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new PersonalityProfile(10, 10, 21, 10, 10));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HumanSystemsDayInput(MatchDayResult.Win, 121, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HumanSystemsDayInput(MatchDayResult.None, 1, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HumanSystemsDayInput(MatchDayResult.Win, -1, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HumanSystemsDayInput(MatchDayResult.Loss + 1, 0, 0, 0));
            foreach (int delta in new[] { -1001, 1001 })
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => new HumanSystemsDayInput(MatchDayResult.None, 0, delta, 0));
                Assert.Throws<ArgumentOutOfRangeException>(() => new HumanSystemsDayInput(MatchDayResult.None, 0, 0, delta));
            }

            Assert.DoesNotThrow(() => new HumanSystemsDayInput(MatchDayResult.None, 0, -1000, 1000));
            Assert.That(morale.LastAdvancedWorldDay, Is.EqualTo(uint.MaxValue));

            Assert.Throws<ArgumentOutOfRangeException>(() => state.AddPlayer(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => HumanSystemsDay.AdvanceHumanSystemsDay(
                ref morale, -1, PersonalityProfile.Create(), HumanSystemsDayInput.Neutral, 0));
            Assert.That(morale.LastAdvancedWorldDay, Is.EqualTo(uint.MaxValue));

            state.AddPlayer(43);
            Assert.Throws<ArgumentException>(() => state.AddPlayer(43));
            Assert.That(state.RemovePlayer(43), Is.True);
            state.AddPlayer(43);
            Assert.That(state.MoraleOf(43), Is.EqualTo(500));
        }

        [Test]
        public void CliquesUseMutualStrictThresholdAndFollowTransitiveConnections()
        {
            PairwiseRelationshipStore relationships = CreateRelationships(103, 7, 43, 301);
            relationships.SetStrength(7, 103, 601);
            relationships.SetStrength(103, 7, 600);
            Assert.That(CliqueDeriver.DeriveCliques(relationships), Is.Empty);

            relationships.SetStrength(103, 7, 601);
            relationships.SetStrength(103, 43, 740);
            relationships.SetStrength(43, 103, 730);
            int[][] cliques = CliqueDeriver.DeriveCliques(relationships);
            Assert.That(cliques.Length, Is.EqualTo(1));
            Assert.That(cliques[0], Is.EqualTo(new[] { 7, 43, 103 }));
            Assert.That(CliqueDeriver.DeriveChemistryPermille(relationships), Is.EqualTo(556));

            Assert.That(relationships.Remove(103, 7), Is.True);
            cliques = CliqueDeriver.DeriveCliques(relationships);
            Assert.That(cliques.Length, Is.EqualTo(1));
            Assert.That(cliques[0], Is.EqualTo(new[] { 43, 103 }));
            Assert.That(CliqueDeriver.DeriveChemistryPermille(CreateRelationships(43)), Is.EqualTo(500));
        }

        [Test]
        public void CommittedViewCopiesOrderedPairsAndStrengthsAtTheRouteBoundary()
        {
            PairwiseRelationshipStore relationships = CreateRelationships(103, 43);
            relationships.SetStrength(43, 103, 600);
            relationships.SetStrength(103, 43, 601);
            HumanSystemsView snapshot = HumanSystemsView.Capture(relationships);
            relationships.SetStrength(43, 103, 0);
            var from = new int[2];
            var to = new int[2];
            var strengths = new float[2];

            snapshot.CopyEdges(from, to, strengths);

            Assert.That(from, Is.EqualTo(new[] { 43, 103 }));
            Assert.That(to, Is.EqualTo(new[] { 103, 43 }));
            Assert.That(strengths[0], Is.EqualTo(0.6f));
            Assert.That(strengths[1], Is.GreaterThan(0.6f));

            var undersized = new[] { -1 };
            Assert.Throws<ArgumentException>(() => snapshot.CopyEdges(from, undersized, strengths));
            Assert.That(undersized[0], Is.EqualTo(-1));
        }

        [Test]
        public void RelationshipStoreRejectsIdsOutsideTheActualRosterAndInvalidStrengths()
        {
            PairwiseRelationshipStore relationships = CreateRelationships(103, 43);
            Assert.Throws<ArgumentOutOfRangeException>(() => relationships.SetStrength(7, 43, 600));
            Assert.Throws<ArgumentOutOfRangeException>(() => relationships.SetStrength(43, 43, 600));
            Assert.Throws<ArgumentOutOfRangeException>(() => relationships.SetStrength(43, 103, 1001));
            Assert.Throws<ArgumentException>(() => CreateRelationships(43, 43));
            Assert.That(relationships.Count, Is.EqualTo(2));
        }

        private static PairwiseRelationshipStore CreateRelationships(params int[] playerIds)
        {
            var players = new PlayerRecord[playerIds.Length];
            for (int i = 0; i < players.Length; i++)
            {
                players[i] = PlayerRecord.CreateDefault(playerIds[i]);
            }

            return new PairwiseRelationshipStore(new Squad(7, players));
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 coverage. |
// | 1.1     | 2026-12-23 | —      | Lock the damped morale target, both routed-delta bounds and the player ID guards. |
#endregion
