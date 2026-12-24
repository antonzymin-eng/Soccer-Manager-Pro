// File:     src/human-systems/tests/MoraleReasonTests.cs
// Created:  2026-12-23
// Modified: 2026-12-24
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33 §3.1, §3.6, §5.3a; Code Standards #20
// Purpose:  Locks how morale remembers, fades, limits and reports its reasons.

using System;
using System.Collections.Generic;

using NUnit.Framework;

using static TacticalDirector.HumanSystems.HumanSystemsConstants;

namespace TacticalDirector.HumanSystems.Tests
{
    [TestFixture]
    public sealed class MoraleReasonTests
    {
        private const int PLAYER = 43;
        private const int TEAM_MATE = 103;

        // T-HS-REA-001. The §3.6 worked example, day by day.
        [TestCase(10, new[] { 480, 460, 449, 452, 455, 458, 461, 481, 500 })]
        [TestCase(20, new[] { 480, 463, 465, 467, 469, 471, 473, 493, 500 })]
        public void DefeatThenWinFollowsTheWorkedExample(int temperament, int[] expectedMorale)
        {
            int[] expectedStrength = { -57, -54, -51, -48, -45, -42, -39, 0, 0 };
            HumanSystemsState state = CreateState((byte)temperament);
            state.AdvanceDay(PLAYER, HumanSystemsDayInput.Neutral, 0);
            state.RecordClubResult(new[] { PLAYER }, MatchDayResult.Loss, ResultExpectation.Favourite);
            Assert.That(state.MoraleOf(PLAYER), Is.EqualTo(500), "Recording must not move morale.");

            for (int i = 0; i < expectedMorale.Length; i++)
            {
                int day = i + 1;
                state.AdvanceDay(PLAYER, HumanSystemsDayInput.Neutral, (uint)day);
                Assert.That(StrengthOf(state, MoraleCause.RecentResults), Is.EqualTo(expectedStrength[i]), $"day {day}");
                Assert.That(state.MoraleOf(PLAYER), Is.EqualTo(expectedMorale[i]), $"day {day}");
                if (day == 7)
                {
                    state.RecordClubResult(new[] { PLAYER }, MatchDayResult.Win, ResultExpectation.Even);
                    Assert.That(StrengthOf(state, MoraleCause.RecentResults), Is.EqualTo(1));
                }
            }
        }

        // T-HS-REA-002 / -003.
        [TestCase(MoraleCause.RecentResults, 150, 52)]
        [TestCase(MoraleCause.SettlingIn, 100, 83)]
        public void EventReasonsStopAtTheirCapAndFadeToExactlyZeroOnBothSides(MoraleCause cause, int cap, int daysToFade)
        {
            HumanSystemsState happy = CreateState();
            HumanSystemsState unhappy = CreateState();
            for (int i = 0; i < 2; i++)
            {
                happy.RecordReason(PLAYER, cause, 1000);
                unhappy.RecordReason(PLAYER, cause, -1000);
            }

            Assert.That(StrengthOf(happy, cause), Is.EqualTo(cap));
            Assert.That(StrengthOf(unhappy, cause), Is.EqualTo(-cap));

            for (int day = 1; day <= daysToFade + 5; day++)
            {
                happy.AdvanceDay(PLAYER, HumanSystemsDayInput.Neutral, (uint)day);
                unhappy.AdvanceDay(PLAYER, HumanSystemsDayInput.Neutral, (uint)day);
                int strength = StrengthOf(happy, cause);
                Assert.That(StrengthOf(unhappy, cause), Is.EqualTo(-strength), $"day {day}");
                Assert.That(strength > 0, Is.EqualTo(day < daysToFade), $"day {day}");
            }
        }

        // T-HS-REA-003. A save made before a cap was lowered can hold a stronger value.
        [Test]
        public void StrengthAboveItsCapIsAcceptedAndClampedByTheNextStep()
        {
            MoraleState morale = MoraleState.Create();
            int[] strengths = Slots(MoraleCause.RecentResults, 1000);
            HumanSystemsDay.AdvanceHumanSystemsDay(
                ref morale, strengths, PLAYER, PersonalityProfile.Create(), HumanSystemsDayInput.Neutral, 0);
            Assert.That(strengths, Is.EqualTo(Slots(MoraleCause.RecentResults, 150)));
            Assert.That(morale.MoralePermille, Is.EqualTo(520));
        }

        // T-HS-REA-004.
        [TestCase(MatchDayResult.Win, ResultExpectation.Favourite, 20)]
        [TestCase(MatchDayResult.Win, ResultExpectation.Even, 40)]
        [TestCase(MatchDayResult.Win, ResultExpectation.Underdog, 60)]
        [TestCase(MatchDayResult.Draw, ResultExpectation.Favourite, -20)]
        [TestCase(MatchDayResult.Draw, ResultExpectation.Even, 0)]
        [TestCase(MatchDayResult.Draw, ResultExpectation.Underdog, 20)]
        [TestCase(MatchDayResult.Loss, ResultExpectation.Favourite, -60)]
        [TestCase(MatchDayResult.Loss, ResultExpectation.Even, -40)]
        [TestCase(MatchDayResult.Loss, ResultExpectation.Underdog, -20)]
        public void EachResultIsRecordedOnceForEveryListedPlayer(
            MatchDayResult result, ResultExpectation expectation, int expected)
        {
            HumanSystemsState state = CreateState();
            state.AddPlayer(TEAM_MATE);
            state.AddPlayer(301);
            state.RecordClubResult(new[] { TEAM_MATE, PLAYER }, result, expectation);

            Assert.That(StrengthOf(state, MoraleCause.RecentResults), Is.EqualTo(expected));
            Assert.That(StrengthOf(state, MoraleCause.RecentResults, TEAM_MATE), Is.EqualTo(expected));
            Assert.That(StrengthOf(state, MoraleCause.RecentResults, 301), Is.Zero);
        }

        // T-HS-REA-005 / F8.
        [Test]
        public void InvalidRecordsFailBeforeChangingAnyPlayer()
        {
            HumanSystemsState state = CreateState();
            Assert.Throws<KeyNotFoundException>(() =>
                state.RecordClubResult(new[] { PLAYER, 999 }, MatchDayResult.Win, ResultExpectation.Even));
            foreach (MatchDayResult result in new[] { MatchDayResult.None, MatchDayResult.Loss + 1 })
            {
                Assert.Throws<ArgumentOutOfRangeException>(() =>
                    state.RecordClubResult(new[] { PLAYER }, result, ResultExpectation.Even));
            }

            foreach (ResultExpectation expectation in new[] { ResultExpectation.None, ResultExpectation.Favourite + 1 })
            {
                Assert.Throws<ArgumentOutOfRangeException>(() =>
                    state.RecordClubResult(new[] { PLAYER }, MatchDayResult.Win, expectation));
            }

            foreach (MoraleCause cause in new[] { MoraleCause.None, MoraleCause.LongInjury + 1 })
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => state.RecordReason(PLAYER, cause, 1));
            }

            Assert.Throws<ArgumentException>(() => state.RecordReason(PLAYER, MoraleCause.LongInjury, -60));
            Assert.Throws<ArgumentOutOfRangeException>(() => state.RecordReason(PLAYER, MoraleCause.RecentResults, 1001));
            Assert.Throws<ArgumentOutOfRangeException>(() => state.RecordReason(PLAYER, MoraleCause.RecentResults, -1001));
            Assert.Throws<KeyNotFoundException>(() => state.RecordReason(999, MoraleCause.RecentResults, 1));
            Assert.Throws<KeyNotFoundException>(() => state.OnClubChanged(999));
            Assert.That(state.ReasonsOf(PLAYER, Span<MoraleReason>.Empty), Is.Zero);
        }

        // T-HS-REA-005 / F8. The repeated ID need not be next to the first one.
        [TestCase(new[] { PLAYER, PLAYER })]
        [TestCase(new[] { PLAYER, TEAM_MATE, PLAYER })]
        public void RepeatedPlayerFailsBeforeChangingAnyPlayer(int[] playerIds)
        {
            HumanSystemsState state = CreateState();
            state.AddPlayer(TEAM_MATE);
            Assert.Throws<ArgumentException>(() =>
                state.RecordClubResult(playerIds, MatchDayResult.Win, ResultExpectation.Even));
            Assert.That(state.ReasonsOf(PLAYER, Span<MoraleReason>.Empty), Is.Zero);
            Assert.That(state.ReasonsOf(TEAM_MATE, Span<MoraleReason>.Empty), Is.Zero);
        }

        // F8. The day input refuses anything but in-range standing values.
        [Test]
        public void DayInputAcceptsOnlyInRangeStandingValues()
        {
            Assert.Throws<ArgumentException>(() => new HumanSystemsDayInput(new int[MORALE_CAUSE_SLOT_COUNT - 1]));
            Assert.Throws<ArgumentException>(() => new HumanSystemsDayInput(new int[MORALE_CAUSE_SLOT_COUNT + 1]));
            foreach (MoraleCause cause in new[] { MoraleCause.None, MoraleCause.RecentResults, MoraleCause.SettlingIn })
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => new HumanSystemsDayInput(Slots(cause, 1)));
            }

            Assert.Throws<ArgumentOutOfRangeException>(() => new HumanSystemsDayInput(Slots(MoraleCause.LongInjury, 1001)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HumanSystemsDayInput(Slots(MoraleCause.LongInjury, -1001)));
            Assert.DoesNotThrow(() => new HumanSystemsDayInput(Slots(MoraleCause.LongInjury, 1000)));
        }

        // F1. Corrupt strengths are refused before the day is applied.
        [Test]
        public void DayStepRejectsCorruptStrengthsBeforeChangingState()
        {
            foreach (int[] strengths in new[]
            {
                new int[MORALE_CAUSE_SLOT_COUNT - 1], new int[MORALE_CAUSE_SLOT_COUNT + 1], Slots(MoraleCause.None, 1)
            })
            {
                MoraleState morale = MoraleState.Create();
                Assert.Throws<ArgumentException>(() => HumanSystemsDay.AdvanceHumanSystemsDay(
                    ref morale, strengths, PLAYER, PersonalityProfile.Create(), HumanSystemsDayInput.Neutral, 0));
                Assert.That(morale.LastAdvancedWorldDay, Is.EqualTo(HS_NOT_ADVANCED_SENTINEL));
            }

            foreach (int strength in new[] { -1001, 1001 })
            {
                MoraleState morale = MoraleState.Create();
                int[] strengths = Slots(MoraleCause.LongInjury, strength);
                Assert.Throws<ArgumentOutOfRangeException>(() => HumanSystemsDay.AdvanceHumanSystemsDay(
                    ref morale, strengths, PLAYER, PersonalityProfile.Create(), HumanSystemsDayInput.Neutral, 0));
                Assert.That(strengths[(int)MoraleCause.LongInjury], Is.EqualTo(strength));
                Assert.That(morale.LastAdvancedWorldDay, Is.EqualTo(HS_NOT_ADVANCED_SENTINEL));
            }
        }

        // T-HS-REA-006.
        [Test]
        public void LongInjuryIsReplacedDailyAndEndsWithItsCondition()
        {
            Assert.That(MoraleReasonRules.LongInjuryStandingPermille(0), Is.Zero);
            Assert.That(MoraleReasonRules.LongInjuryStandingPermille(27), Is.Zero);
            Assert.That(MoraleReasonRules.LongInjuryStandingPermille(28), Is.EqualTo(-60));
            Assert.That(MoraleReasonRules.LongInjuryStandingPermille(60), Is.EqualTo(-60));
            Assert.Throws<ArgumentOutOfRangeException>(() => MoraleReasonRules.LongInjuryStandingPermille(-1));

            HumanSystemsState state = CreateState();
            for (int recovery = 30; recovery >= 28; recovery--)
            {
                AdvanceInjured(state, recovery, (uint)(30 - recovery));
                Assert.That(StrengthOf(state, MoraleCause.LongInjury), Is.EqualTo(-60));
            }

            Assert.That(state.MoraleOf(PLAYER), Is.EqualTo(440));
            AdvanceInjured(state, 27, 3);
            Assert.That(StrengthOf(state, MoraleCause.LongInjury), Is.Zero);
            Assert.That(state.MoraleOf(PLAYER), Is.EqualTo(460));

            state.AdvanceDay(PLAYER, new HumanSystemsDayInput(Slots(MoraleCause.LongInjury, -1000)), 4);
            Assert.That(StrengthOf(state, MoraleCause.LongInjury), Is.EqualTo(-100), "The cap applies to standing values.");
        }

        // T-HS-REA-007.
        [Test]
        public void ChangeOfClubKeepsOnlyTheLongInjuryAndStartsSettlingIn()
        {
            HumanSystemsState state = CreateState(temperament: 20);
            state.RecordReason(PLAYER, MoraleCause.RecentResults, 100);
            state.RecordReason(PLAYER, MoraleCause.SettlingIn, -90);
            AdvanceInjured(state, 60, 0);
            int morale = state.MoraleOf(PLAYER);

            state.OnClubChanged(PLAYER);
            Assert.That(StrengthOf(state, MoraleCause.RecentResults), Is.Zero);
            Assert.That(StrengthOf(state, MoraleCause.SettlingIn), Is.EqualTo(-60), "A second move starts again.");
            Assert.That(StrengthOf(state, MoraleCause.LongInjury), Is.EqualTo(-60));
            Assert.That(state.MoraleOf(PLAYER), Is.EqualTo(morale));
            Assert.That(state.PersonalityOf(PLAYER).Temperament, Is.EqualTo(20));

            for (uint day = 1; day <= 60; day++)
            {
                state.AdvanceDay(PLAYER, HumanSystemsDayInput.Neutral, day);
                Assert.That(StrengthOf(state, MoraleCause.SettlingIn) < 0, Is.EqualTo(day < 60), $"day {day}");
            }
        }

        // T-HS-REA-008.
        [Test]
        public void EventRecordedAfterTheDaysStepActsOnTheNextDay()
        {
            HumanSystemsState state = CreateState();
            state.AdvanceDay(PLAYER, HumanSystemsDayInput.Neutral, 3);
            state.RecordClubResult(new[] { PLAYER }, MatchDayResult.Win, ResultExpectation.Underdog);
            state.AdvanceDay(PLAYER, HumanSystemsDayInput.Neutral, 3);
            Assert.That(StrengthOf(state, MoraleCause.RecentResults), Is.EqualTo(60));
            Assert.That(state.MoraleOf(PLAYER), Is.EqualTo(500));

            state.AdvanceDay(PLAYER, HumanSystemsDayInput.Neutral, 4);
            Assert.That(StrengthOf(state, MoraleCause.RecentResults), Is.EqualTo(57));
            Assert.That(state.MoraleOf(PLAYER), Is.EqualTo(520));
        }

        // T-HS-REA-009 / -010.
        [TestCase(1, 127)]
        [TestCase(10, 100)]
        [TestCase(20, 70)]
        public void ReasonsReportStrengthAndEffectInCauseOrder(int temperament, int expectedResultEffect)
        {
            HumanSystemsState state = CreateState((byte)temperament);
            state.RecordReason(PLAYER, MoraleCause.SettlingIn, -60);
            state.RecordReason(PLAYER, MoraleCause.RecentResults, 106);
            AdvanceInjured(state, 60, 0);

            var reasons = new MoraleReason[MORALE_CAUSE_SLOT_COUNT];
            Assert.That(state.ReasonsOf(PLAYER, reasons), Is.EqualTo(3));
            AssertReason(reasons[0], MoraleCause.RecentResults, 100, expectedResultEffect);
            AssertReason(reasons[1], MoraleCause.SettlingIn, -59, -59);
            AssertReason(reasons[2], MoraleCause.LongInjury, -60, -60);

            // The reported effects are the ones morale follows: hold the same strengths until morale settles.
            int target = 500 + expectedResultEffect - 119;
            MoraleState morale = MoraleState.Create();
            var personality = new PersonalityProfile(10, 10, 10, (byte)temperament, 10);
            for (uint day = 0; day < 10; day++)
            {
                int[] strengths = Slots(MoraleCause.RecentResults, 106);
                strengths[(int)MoraleCause.SettlingIn] = -60;
                HumanSystemsDay.AdvanceHumanSystemsDay(ref morale, strengths, PLAYER, personality,
                    new HumanSystemsDayInput(Slots(MoraleCause.LongInjury, -60)), day);
            }

            Assert.That(morale.MoralePermille, Is.EqualTo(target));

            reasons[0] = default;
            Assert.That(StrengthOf(state, MoraleCause.RecentResults), Is.EqualTo(100));
            var tooSmall = new MoraleReason[2];
            Assert.Throws<ArgumentException>(() => state.ReasonsOf(PLAYER, tooSmall));
            Assert.That(tooSmall[0].Cause, Is.EqualTo(MoraleCause.None));
        }

        // T-HS-REA-013. A player who never plays and an injured one share their team-mates’ results reason.
        [Test]
        public void AvailabilityDoesNotChangeTheResultsReason()
        {
            HumanSystemsState state = CreateState();
            state.AddPlayer(TEAM_MATE);
            for (uint day = 0; day < 10; day++)
            {
                AdvanceInjured(state, 60, day);
                state.AdvanceDay(TEAM_MATE, HumanSystemsDayInput.Neutral, day);
                state.RecordClubResult(new[] { PLAYER, TEAM_MATE }, MatchDayResult.Loss, ResultExpectation.Even);
                Assert.That(StrengthOf(state, MoraleCause.RecentResults),
                    Is.EqualTo(StrengthOf(state, MoraleCause.RecentResults, TEAM_MATE)));
            }
        }

        [Test]
        public void MoraleStaysInRangeWhenReasonsReachPastItsEnds()
        {
            foreach (int end in new[] { 0, 1000 })
            {
                MoraleState morale = MoraleState.Create();
                morale.EquilibriumPermille = end;
                for (uint day = 0; day < 40; day++)
                {
                    int[] strengths = Slots(MoraleCause.RecentResults, end == 0 ? -1000 : 1000);
                    HumanSystemsDay.AdvanceHumanSystemsDay(
                        ref morale, strengths, PLAYER, PersonalityProfile.Create(), HumanSystemsDayInput.Neutral, day);
                }

                Assert.That(morale.MoralePermille, Is.EqualTo(end));
            }
        }

        [Test]
        public void RemovedPlayerLeavesNoReasonsBehind()
        {
            HumanSystemsState state = CreateState();
            state.OnClubChanged(PLAYER);
            Assert.That(state.RemovePlayer(PLAYER), Is.True);
            state.AddPlayer(PLAYER);
            Assert.That(state.ReasonsOf(PLAYER, Span<MoraleReason>.Empty), Is.Zero);
        }

        // FR-HS-030. These values are saved, so changing one breaks saves.
        [Test]
        public void EveryCauseKeepsItsSavedValueAndHasRules()
        {
            Assert.That((byte)MoraleCause.RecentResults, Is.EqualTo(1));
            Assert.That((byte)MoraleCause.SettlingIn, Is.EqualTo(2));
            Assert.That((byte)MoraleCause.LongInjury, Is.EqualTo(3));
            Assert.That(Enum.GetValues(typeof(MoraleCause)).Length, Is.EqualTo(MORALE_CAUSE_SLOT_COUNT));
            Assert.That(MoraleReasonRules.IsStanding(MoraleCause.RecentResults), Is.False);
            Assert.That(MoraleReasonRules.IsStanding(MoraleCause.SettlingIn), Is.False);
            Assert.That(MoraleReasonRules.IsStanding(MoraleCause.LongInjury), Is.True);
        }

        private static HumanSystemsState CreateState(byte temperament = 10)
        {
            var state = new HumanSystemsState();
            state.AddPlayer(PLAYER, MoraleState.Create(), new PersonalityProfile(10, 10, 10, temperament, 10));
            return state;
        }

        private static int[] Slots(MoraleCause cause, int value)
        {
            var slots = new int[MORALE_CAUSE_SLOT_COUNT];
            slots[(int)cause] = value;
            return slots;
        }

        private static void AdvanceInjured(HumanSystemsState state, int recoveryDaysRemaining, uint worldDay)
        {
            int standing = MoraleReasonRules.LongInjuryStandingPermille(recoveryDaysRemaining);
            state.AdvanceDay(PLAYER, new HumanSystemsDayInput(Slots(MoraleCause.LongInjury, standing)), worldDay);
        }

        private static int StrengthOf(HumanSystemsState state, MoraleCause cause, int playerId = PLAYER)
        {
            var reasons = new MoraleReason[MORALE_CAUSE_SLOT_COUNT];
            int count = state.ReasonsOf(playerId, reasons);
            for (int i = 0; i < count; i++)
            {
                if (reasons[i].Cause == cause)
                {
                    return reasons[i].StrengthPermille;
                }
            }

            return 0;
        }

        private static void AssertReason(MoraleReason reason, MoraleCause cause, int strength, int effect)
        {
            Assert.That(reason.Cause, Is.EqualTo(cause));
            Assert.That(reason.StrengthPermille, Is.EqualTo(strength));
            Assert.That(reason.EffectPermille, Is.EqualTo(effect));
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0b coverage (ERR-033-006). |
// | 1.1     | 2026-12-24 | —      | Lock the refusal of a repeated player ID (F8). |
#endregion
