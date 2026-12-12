// File:     src/client-app/tests/CareerStandingsOrderTests.cs
// Created:  2026-12-12
// Modified: 2026-12-12 (v1.1: every tie-break key must be exercised; page headings and boundaries checked — Codex review)
// Modified: 2026-12-12
// Author:   —
// Spec:     Season & Competition Loop #30 FR-SN-007 (table order), roadmap PM-2 exit criterion 3 and the
//           PM-2 acceptance checklist (visible tie-break ordering), Code Standards #20
// Purpose:  Locks the tie-break order of the Career Home standings as the screen renders them. The UGUI
//           table writes every visible row with CareerScreenText.WriteTableRow over CareerStandingsPage
//           pages, so this test walks every page after every round of a season and reads the order back
//           from the rendered cells: Points, then goal difference, then goals for (all descending), then
//           ClubId ascending. LeagueTableTests locks the ordering in season-save; this lock covers the path
//           from the view model to the cells. The test fails if the season never produces a points tie
//           settled by a later key, so a pass is not vacuous. The pinned-host acceptance run checks that
//           UGUI shows these cells.

using System;
using System.Collections.Generic;
using System.Globalization;

using NUnit.Framework;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class CareerStandingsOrderTests
    {
        private const int POSITION_COLUMN = 0;
        private const int CLUB_COLUMN = 1;
        private const int GOALS_FOR_COLUMN = 6;
        private const int GOAL_DIFFERENCE_COLUMN = 8;
        private const int POINTS_COLUMN = 9;

        /// <summary>Bound on progress steps in one season (38 matchdays plus the day steps between them).</summary>
        private const int MAX_SEASON_STEPS = 4000;

        [Test]
        public void RenderedStandings_FollowTheTieBreakOrder_OnEveryPageAfterEveryRound()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            holder.Set(session);
            var source = new CareerHomeSource(holder);
            var text = new CareerScreenText();
            Assert.AreEqual("GF", text.TableHeaders[GOALS_FOR_COLUMN]);
            Assert.AreEqual("GD", text.TableHeaders[GOAL_DIFFERENCE_COLUMN]);
            Assert.AreEqual("Pts", text.TableHeaders[POINTS_COLUMN]);

            var clubIdByRenderedName = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var club in session.League.Clubs)
            {
                string rendered = club.ClubId == session.ManagedClubId
                    ? string.Format(CultureInfo.InvariantCulture, "{0} (you)", club.Name)
                    : club.Name;
                clubIdByRenderedName.Add(rendered, club.ClubId);
            }

            int rounds = 0, steps = 0, pointsTies = 0, settledByGoalDifference = 0, settledByGoalsFor = 0, settledByClubId = 0;
            while (session.NextAction != CareerProgressAction.StartNextSeason)
            {
                Assert.AreNotEqual(CareerProgressAction.None, session.NextAction, "no progress action before the season ended.");
                Assert.Less(++steps, MAX_SEASON_STEPS, "the season never offered Start next season.");
                bool matchday = session.NextAction == CareerProgressAction.PlayMatchday;
                session.Progress();
                if (!matchday)
                {
                    continue;
                }

                rounds++;

                CareerHomeViewModel home = source.Project();
                List<RenderedRow> rows = RenderAllPages(in home, text, clubIdByRenderedName);
                Assert.AreEqual(clubIdByRenderedName.Count, rows.Count, $"round {rounds}: every club appears once.");
                var seen = new HashSet<int>();
                for (int i = 0; i < rows.Count; i++)
                {
                    Assert.AreEqual(i + 1, rows[i].Position, $"round {rounds}: the Pos cell must count down the pages.");
                    Assert.IsTrue(seen.Add(rows[i].ClubId), $"round {rounds}: club {rows[i].ClubId} rendered twice.");
                    if (i == 0)
                    {
                        continue;
                    }

                    RenderedRow above = rows[i - 1], below = rows[i];
                    string pair = $"round {rounds}, positions {i} and {i + 1}";
                    Assert.GreaterOrEqual(above.Points, below.Points, pair + ": points out of order.");
                    if (above.Points != below.Points)
                    {
                        continue;
                    }

                    pointsTies++;
                    Assert.GreaterOrEqual(above.GoalDifference, below.GoalDifference, pair + ": goal difference out of order.");
                    if (above.GoalDifference != below.GoalDifference)
                    {
                        settledByGoalDifference++;
                        continue;
                    }

                    Assert.GreaterOrEqual(above.GoalsFor, below.GoalsFor, pair + ": goals for out of order.");
                    if (above.GoalsFor != below.GoalsFor)
                    {
                        settledByGoalsFor++;
                        continue;
                    }

                    Assert.Less(above.ClubId, below.ClubId, pair + ": a full tie must list the lower ClubId first.");
                    settledByClubId++;
                }
            }

            Assert.AreEqual(38, rounds, "a 20-club season has 38 rounds.");
            Assert.Greater(pointsTies, 0, "the season must produce adjacent points ties, or this lock checks nothing.");
            Assert.Greater(settledByGoalDifference, 0, "at least one points tie must be settled by goal difference.");
            Assert.Greater(settledByGoalsFor, 0, "at least one points tie must be settled by goals for.");
            Assert.Greater(settledByClubId, 0, "at least one full tie must be settled by ClubId.");
            TestContext.WriteLine($"points ties {pointsTies}: goal difference {settledByGoalDifference}, " +
                                  $"goals for {settledByGoalsFor}, ClubId {settledByClubId}");
        }

        private static List<RenderedRow> RenderAllPages(
            in CareerHomeViewModel home, CareerScreenText text, Dictionary<string, int> clubIdByRenderedName)
        {
            var rows = new List<RenderedRow>();
            var cells = new string[text.TableHeaders.Count];
            CareerStandingsPage page = CareerStandingsPage.At(in home, 0);
            while (true)
            {
                // v1.1: the heading the screen shows must name exactly the rows on the page, and pages must
                // follow one another without a gap or an overlap.
                Assert.AreEqual(rows.Count, page.First, "each page must start where the previous one ended.");
                Assert.Greater(page.Count, 0, "a page must show at least one row.");
                Assert.AreEqual(
                    string.Format(CultureInfo.InvariantCulture, "Positions {0} to {1} of {2}",
                        page.First + 1, page.First + page.Count, home.Table.Count),
                    text.StandingsHeading(in home, in page));
                for (int i = page.First; i < page.First + page.Count; i++)
                {
                    text.WriteTableRow(in home, i, cells);
                    Assert.IsTrue(clubIdByRenderedName.TryGetValue(cells[CLUB_COLUMN], out int clubId),
                        $"unknown club cell '{cells[CLUB_COLUMN]}'.");
                    rows.Add(new RenderedRow(
                        Parse(cells[POSITION_COLUMN]), clubId, Parse(cells[POINTS_COLUMN]),
                        Parse(cells[GOAL_DIFFERENCE_COLUMN]), Parse(cells[GOALS_FOR_COLUMN])));
                }

                if (!page.HasNext)
                {
                    Assert.AreEqual(home.Table.Count, rows.Count, "the last page must end at the last position.");
                    return rows;
                }

                page = CareerStandingsPage.At(in home, page.NextFirst);
            }
        }

        private static int Parse(string cell) => int.Parse(cell, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);

        private readonly struct RenderedRow
        {
            public readonly int Position;
            public readonly int ClubId;
            public readonly int Points;
            public readonly int GoalDifference;
            public readonly int GoalsFor;

            public RenderedRow(int position, int clubId, int points, int goalDifference, int goalsFor)
            {
                Position = position;
                ClubId = clubId;
                Points = points;
                GoalDifference = goalDifference;
                GoalsFor = goalsFor;
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-12 | —      | Initial creation: FR-SN-007 order read back from the rendered  |
// |         |            |        | Career Home standings cells, every page, every round of a      |
// |         |            |        | QuickSimAll season; fails if no points tie is exercised.       |
// | 1.1     | 2026-12-12 | —      | Codex review of 4e736d8 (P2): requires ties settled by goals   |
// |         |            |        | for and by ClubId too; checks each page heading against its    |
// |         |            |        | rows and that pages are contiguous.                            |
#endregion
