// File:     src/match-presentation/tests/PresentationRosterTests.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48 §5, Code Standards #20
// Purpose:  Ordinal-stability locks for the two append-only rosters, and the inline-storage
//           capacity locks.

using System;
using System.Linq;
using System.Reflection;

using NUnit.Framework;

using TacticalDirector.MatchEngine;

namespace TacticalDirector.MatchPresentation.Tests
{
    [TestFixture]
    internal sealed class PresentationRosterTests
    {
        // T-MP-LOC-002. Appending a member extends this list; changing an existing row is the defect.
        [Test]
        public void CommentaryIntent_OrdinalsAreStable()
        {
            CollectionAssert.AreEqual(
                new[]
                {
                    "None=0", "Goal=1", "Foul=2", "YellowCard=3", "SecondYellowCard=4", "RedCard=5",
                    "Offside=6", "Corner=7", "Substitution=8", "HalfTime=9", "FullTime=10",
                },
                Roster(typeof(CommentaryIntent)));
        }

        // T-MP-LOC-003. Separate from the test above: the two rosters fail for different reasons.
        [Test]
        public void CueId_OrdinalsAreStable()
        {
            CollectionAssert.AreEqual(
                new[]
                {
                    "None=0", "GoalScored=1", "FoulCalled=2", "OffsideCalled=3", "KeeperOffenceCalled=4",
                    "CardShown=5", "HalfTimeReached=6", "FullTimeReached=7",
                },
                Roster(typeof(CueId)));
        }

        // The gates are range tests, so a gap in either roster would let an undefined ordinal through.
        [Test]
        public void Rosters_AreContiguous_AsTheRangeGatesRequire()
        {
            for (int i = 0; i < MatchPresentationConstants.CommentaryIntentCount; i++)
            {
                Assert.IsTrue(Enum.IsDefined(typeof(CommentaryIntent), i), "CommentaryIntent gap at " + i);
            }

            for (int i = 0; i < MatchPresentationConstants.CueIdCount; i++)
            {
                Assert.IsTrue(Enum.IsDefined(typeof(CueId), i), "CueId gap at " + i);
            }
        }

        [Test]
        public void InlineStorage_MatchesTheDeclaredCapacities()
        {
            Assert.AreEqual(
                MatchPresentationConstants.COMMENTARY_WINDOW_LINES,
                InlineFieldCount(typeof(CommentaryFeedView), typeof(CommentaryLine)));
            Assert.AreEqual(
                MatchPresentationConstants.AnimAgentCapacity,
                InlineFieldCount(typeof(AnimationFrameView), typeof(AgentPose)));
            Assert.AreEqual(MatchEngineConstants.SQUAD_SIZE, MatchPresentationConstants.AnimAgentCapacity);
        }

        private static string[] Roster(Type roster) =>
            Enum.GetValues(roster).Cast<object>()
                .Select(value => value + "=" + (int)value)
                .ToArray();

        private static int InlineFieldCount(Type view, Type element) =>
            view.GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
                .Count(field => field.FieldType == element);
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
