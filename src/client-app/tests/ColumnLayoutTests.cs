// File:     src/client-app/tests/ColumnLayoutTests.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client §5-P7, Code Standards #20
// Purpose:  Showing, moving and sizing table columns, how widths fill a table, the saved form, and the offered columns.

using System;
using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;

using TacticalDirector.PlayerDatabase;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class ColumnLayoutTests
    {
        private const int A = 0, NAME = 1, B = 2, EXTRA = 3;

        private static ColumnLayout Layout() => new ColumnLayout(new[]
        {
            new TableColumn("a", "", "", "", 100, 50),
            new TableColumn("name", "", "", "", 200, 100, isRequired: true),
            new TableColumn("b", "", "", "", 100, 50),
            new TableColumn("extra", "", "", "", 40, 40, false)
        });

        private static string Fitted(ColumnLayout layout, float available)
        {
            var widths = new List<float> { 1f };
            layout.Fit(available, widths);
            return string.Join(" ", widths.Select(width => Math.Round(width, 1)));
        }

        [Test]
        public void ColumnsCanBeAddedRemovedAndMoved()
        {
            ColumnLayout layout = Layout();
            CollectionAssert.AreEqual(new[] { A, NAME, B }, layout.Shown);
            layout.Show(EXTRA);
            layout.Show(EXTRA);
            CollectionAssert.AreEqual(new[] { A, NAME, B, EXTRA }, layout.Shown);
            layout.MoveTo(EXTRA, 0);
            CollectionAssert.AreEqual(new[] { EXTRA, A, NAME, B }, layout.Shown);
            layout.MoveTo(EXTRA, 2);
            CollectionAssert.AreEqual(new[] { A, NAME, EXTRA, B }, layout.Shown);
            layout.MoveTo(A, 99);
            layout.MoveTo(B, -5);
            CollectionAssert.AreEqual(new[] { B, NAME, EXTRA, A }, layout.Shown);
            layout.Hide(NAME);
            layout.Hide(A);
            CollectionAssert.AreEqual(new[] { B, NAME, EXTRA }, layout.Shown, "The column that names the row stays.");
            layout.MoveTo(A, 0);
            Assert.IsFalse(layout.IsShown(A), "A hidden column cannot be moved.");
            layout.Reset();
            CollectionAssert.AreEqual(new[] { A, NAME, B }, layout.Shown);
        }

        [Test]
        public void TheRevisionGoesUpOnlyWithAChange()
        {
            ColumnLayout layout = Layout();
            int before = layout.Revision;
            layout.Show(A);
            layout.Hide(NAME);
            layout.MoveTo(A, 0);
            layout.ClearWidth(A);
            Assert.AreEqual(before, layout.Revision);
            layout.SetWidth(A, 80);
            int sized = layout.Revision;
            Assert.AreNotEqual(before, sized);
            layout.SetWidth(A, 80.2f);
            Assert.AreEqual(sized, layout.Revision);
            layout.ClearWidth(A);
            Assert.AreNotEqual(sized, layout.Revision);
        }

        [TestCase(400f, "100 200 100")]
        [TestCase(800f, "200 400 200")]
        [TestCase(300f, "75 150 75")]
        [TestCase(200f, "50 100 50")]
        [TestCase(10f, "50 100 50")]
        public void WidthsShareTheRoomDownToTheirSmallest(float available, string expected) =>
            Assert.AreEqual(expected, Fitted(Layout(), available));

        [Test]
        public void AChosenWidthStaysWhileTheOthersGiveWay()
        {
            ColumnLayout layout = Layout();
            layout.SetWidth(NAME, 300);
            Assert.IsTrue(layout.HasOwnWidth(NAME));
            Assert.AreEqual("150 300 150", Fitted(layout, 600));
            Assert.AreEqual("75 300 75", Fitted(layout, 450));
            Assert.AreEqual("50 300 50", Fitted(layout, 100));
            layout.SetWidth(A, 1);
            Assert.AreEqual(50, layout.WidthOf(A));
            layout.SetWidth(A, 99999);
            Assert.AreEqual(ClientAppConstants.COLUMN_MAX_WIDTH, layout.WidthOf(A));
            layout.SetWidth(A, 60);
            layout.SetWidth(B, 60);
            Assert.AreEqual("60 300 60", Fitted(layout, 1000), "With every width chosen, spare room stays empty.");
            layout.Hide(A);
            layout.Show(A);
            Assert.IsFalse(layout.HasOwnWidth(A), "A column that comes back has its usual width.");
        }

        [Test]
        public void HoldingTheColumnsOnTheLeftKeepsTheDraggedEdgeInPlace()
        {
            ColumnLayout layout = Layout();
            var widths = new List<float>();
            layout.Fit(800, widths);
            layout.HoldThrough(NAME, widths);
            Assert.AreEqual("200 400 200", Fitted(layout, 800), "Holding alone changes nothing on show.");
            layout.SetWidth(NAME, 350);
            Assert.AreEqual("200 350 250", Fitted(layout, 800));
        }

        [Test]
        public void TheArrangementSurvivesSaving()
        {
            ColumnLayout layout = Layout(), copy = Layout();
            layout.Show(EXTRA);
            layout.MoveTo(EXTRA, 0);
            layout.Hide(A);
            layout.SetWidth(B, 77);
            Assert.AreEqual("1|extra,name,b:77", layout.Save());
            Assert.IsTrue(copy.TryLoad(layout.Save()));
            Assert.AreEqual(layout.Save(), copy.Save());
            CollectionAssert.AreEqual(layout.Shown, copy.Shown);
            Assert.IsTrue(copy.TryLoad("1|name,gone:50,a:9999"), "A column of another version is left out.");
            Assert.AreEqual("1|name,a:" + ClientAppConstants.COLUMN_MAX_WIDTH, copy.Save());
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("1")]
        [TestCase("1|")]
        [TestCase("2|name")]
        [TestCase("1|a,b")]
        [TestCase("1|name,a,a")]
        [TestCase("1|name:x")]
        [TestCase("1|name:-5")]
        [TestCase("1|name:1:2")]
        [TestCase("1|name|a")]
        public void UnreadableTextChangesNothing(string saved)
        {
            ColumnLayout layout = Layout();
            layout.SetWidth(A, 80);
            string before = layout.Save();
            int revision = layout.Revision;
            Assert.IsFalse(layout.TryLoad(saved));
            Assert.AreEqual(before, layout.Save());
            Assert.AreEqual(revision, layout.Revision);
        }

        [Test]
        public void EveryTableOffersNamedColumnsWithSafeKeys()
        {
            var text = new CareerScreenText();
            foreach (IReadOnlyList<TableColumn> table in new[] { CareerTables.Squad, CareerTables.League, CareerTables.Fixtures })
            {
                Assert.AreEqual(table.Count, table.Select(column => column.Key).Distinct().Count());
                Assert.AreEqual(1, table.Count(column => column.IsRequired));
                foreach (TableColumn column in table)
                {
                    Assert.IsNotEmpty(text.Label(column.HeadingRole));
                    Assert.IsNotEmpty(text.Label(column.NameRole));
                    Assert.IsNotEmpty(text.Label(column.GroupRole));
                    Assert.AreEqual(-1, column.Key.IndexOfAny(new[] { '|', ',', ':' }), column.Key);
                }

                var layout = new ColumnLayout(table);
                for (int i = 0; i < table.Count; i++) layout.Show(i);
                var copy = new ColumnLayout(table);
                Assert.IsTrue(copy.TryLoad(layout.Save()));
                CollectionAssert.AreEqual(layout.Shown, copy.Shown);
            }
        }

        [Test]
        public void TheSquadStartsWithThePlaceInTheTactic()
        {
            var layout = new ColumnLayout(CareerTables.Squad);
            CollectionAssert.AreEqual(Enumerable.Range(0, (int)CareerSquadList.Column.Status + 1), layout.Shown);
            Assert.AreEqual((int)CareerSquadList.Column.FirstAttribute + AttrIdx.Count, CareerTables.Squad.Count);
            for (int i = 0; i < (int)CareerSquadList.Column.FirstAttribute; i++)
                Assert.AreEqual(((CareerSquadList.Column)i).ToString(), CareerTables.Squad[i].Key);
            Assert.AreEqual("attribute.pace", CareerTables.Squad[(int)CareerSquadList.Column.FirstAttribute + AttrIdx.Pace].Key);
            Assert.AreEqual((int)CareerTables.LeagueColumn.Form + 1, CareerTables.League.Count);
            Assert.AreEqual((int)CareerTables.FixtureColumn.OpponentPlace + 1, CareerTables.Fixtures.Count);
        }
    }
}

#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-12-31 | — | Arranging, fitting and saving columns, and the columns each table offers. |
#endregion
