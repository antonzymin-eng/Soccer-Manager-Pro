// File:     src/client-app/tests/MatchWindowLayoutTests.cs
// Created:  2026-12-28
// Modified: 2026-12-29 (undefined window numbers)
// Modified (prior): 2026-12-28
// Author:   —
// Spec:     Interactive Unity client design §5-P5b, Code Standards #20
// Purpose:  Default, movement and saved form of the simulated-match windows.

using System;

using NUnit.Framework;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class MatchWindowLayoutTests
    {
        private MatchWindowLayout _layout;

        [SetUp]
        public void SetUp() => _layout = new MatchWindowLayout();

        [Test]
        public void DefaultPutsHomeLeftMatchStatisticsMiddleAndAwayRight()
        {
            CollectionAssert.AreEqual(new[] { MatchWindow.HomeFormation, MatchWindow.HomeLineup, MatchWindow.HomeStatistics }, _layout.In(MatchWindowArea.Left));
            Assert.AreEqual(MatchWindow.MatchStatistics, _layout.In(MatchWindowArea.Middle)[0]);
            CollectionAssert.AreEqual(new[] { MatchWindow.AwayFormation, MatchWindow.AwayLineup, MatchWindow.AwayStatistics }, _layout.In(MatchWindowArea.Right));
            AssertEveryWindowOnce();
        }

        [Test]
        public void AWindowMovesBetweenAreasAndHides()
        {
            _layout.MoveTo(MatchWindow.HomeLineup, MatchWindowArea.Middle);
            Assert.AreEqual(MatchWindowArea.Middle, _layout.AreaOf(MatchWindow.HomeLineup));
            Assert.AreEqual(MatchWindow.HomeLineup, _layout.In(MatchWindowArea.Middle)[3]);
            _layout.MoveTo(MatchWindow.HomeLineup, MatchWindowArea.Hidden);
            CollectionAssert.Contains(_layout.In(MatchWindowArea.Hidden), MatchWindow.HomeLineup);
            _layout.MoveTo(MatchWindow.HomeFormation, MatchWindowArea.Left);
            Assert.AreEqual(MatchWindow.HomeFormation, _layout.In(MatchWindowArea.Left)[0], "moving to its own area keeps its place");
            AssertEveryWindowOnce();
        }

        [Test]
        public void AWindowMovesUpAndDownWithinItsAreaOnly()
        {
            Assert.IsFalse(_layout.CanShift(MatchWindow.HomeFormation, -1));
            Assert.IsFalse(_layout.CanShift(MatchWindow.HomeStatistics, 1));
            _layout.Shift(MatchWindow.HomeFormation, -1);
            _layout.Shift(MatchWindow.HomeFormation, 1);
            CollectionAssert.AreEqual(new[] { MatchWindow.HomeLineup, MatchWindow.HomeFormation, MatchWindow.HomeStatistics }, _layout.In(MatchWindowArea.Left));
            AssertEveryWindowOnce();
        }

        [Test]
        public void SavedTextRestoresTheSameLayout()
        {
            _layout.MoveTo(MatchWindow.AwayBench, MatchWindowArea.Right);
            _layout.Shift(MatchWindow.AwayBench, -1);
            foreach (MatchWindow window in new[] { MatchWindow.HomeFormation, MatchWindow.HomeLineup, MatchWindow.HomeStatistics })
                _layout.MoveTo(window, MatchWindowArea.Hidden);
            var loaded = new MatchWindowLayout();
            Assert.IsTrue(loaded.TryLoad(_layout.Save()));
            Assert.AreEqual(_layout.Save(), loaded.Save());
            Assert.AreEqual(0, loaded.In(MatchWindowArea.Left).Count);
            _layout = loaded;
            AssertEveryWindowOnce();
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("2|HomeLineup||")]
        [TestCase("1|HomeLineup|")]
        [TestCase("1|HomeLineup|HomeLineup|")]
        [TestCase("1|Nonsense||")]
        [TestCase("1|3||")]
        [TestCase("1|999||")]
        [TestCase("1||-1|")]
        [TestCase("1|||HomeLineup, 999")]
        public void UnreadableTextChangesNothing(string saved)
        {
            string before = _layout.Save();
            Assert.IsFalse(_layout.TryLoad(saved));
            Assert.AreEqual(before, _layout.Save());
        }

        [Test]
        public void WindowsMissingFromSavedTextAreHiddenAndResetRestoresTheDefault()
        {
            string before = _layout.Save();
            Assert.IsTrue(_layout.TryLoad("1|AwayLineup|MatchStatistics|"));
            CollectionAssert.Contains(_layout.In(MatchWindowArea.Hidden), MatchWindow.TeamChanges);
            AssertEveryWindowOnce();
            _layout.Reset();
            Assert.AreEqual(before, _layout.Save());
        }

        [Test]
        public void EveryWindowHasAShownHomeArea()
        {
            foreach (MatchWindow window in (MatchWindow[])Enum.GetValues(typeof(MatchWindow)))
                Assert.AreNotEqual(MatchWindowArea.Hidden, MatchWindowLayout.HomeAreaOf(window), window.ToString());
        }

        private void AssertEveryWindowOnce()
        {
            foreach (MatchWindow window in (MatchWindow[])Enum.GetValues(typeof(MatchWindow)))
            {
                int found = 0;
                foreach (MatchWindowArea area in (MatchWindowArea[])Enum.GetValues(typeof(MatchWindowArea)))
                    foreach (MatchWindow held in _layout.In(area))
                        if (held == window)
                            found++;
                Assert.AreEqual(1, found, window.ToString());
            }
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-28 | —      | Default, movement, saved form and refusal of unreadable text. |
// | 1.1     | 2026-12-29 | —      | PR #607 review: numbers outside the enum are unreadable text. |
#endregion
