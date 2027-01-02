// File:     src/client-app/tests/CareerScreensTests.cs
// Created:  2026-10-18
// Modified: 2026-12-31 (month calendar; places after a match)
// Modified (prior): 2026-12-31 (finished seasons)
// Modified (prior): 2026-12-30 (scores after a load; form latest first)
// Modified (prior): 2026-12-30 (recent form; coloured table places)
// Modified (prior): 2026-12-29 (New Career starting finances)
// Modified (prior): 2026-12-29 (New Career club details)
// Modified (prior): 2026-12-27 (club positions and the last managed match; paging tests removed with the paging)
// Modified (prior): 2026-11-20
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P7, UI / Client Framework #38 §3.1
//           (FR-UI-006) and Appendix C (season dispatcher, F3), Code Standards #20
// Purpose:  Locks the career screens' sources and the season dispatcher: Career Home answers its
//           questions from #30's own state and caches between operations; the dispatcher routes the
//           three season kinds and refuses everything else; New Career previews the league it starts;
//           Load Career keeps a failure visible, leaves the active career untouched, and stops a
//           corrupt newest slot from blocking Continue.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using NUnit.Framework;

using TacticalDirector.LivingWorld;
using TacticalDirector.MatchEngine;
using TacticalDirector.PlayerDatabase;
using TacticalDirector.SeasonSave;
using TacticalDirector.TacticalInstructions;
using TacticalDirector.UiFramework;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class CareerScreensTests
    {
        [Test]
        public void CareerHome_WithNoCareer_ProjectsTheDefault()
        {
            var source = new CareerHomeSource(new CareerSessionHolder());
            CareerHomeViewModel vm = source.Project();

            Assert.IsFalse(vm.HasCareer);
            Assert.AreEqual(CareerProgressAction.None, vm.NextAction);
        }

        /// <summary>Verifies the club's fixtures against the stored schedule and its round dates.</summary>
        [Test]
        public void CareerHome_ProjectsOnlyManagedFixturesWithTheirCalendarDays()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            CareerHomeViewModel vm = new CareerHomeSource(holder).Project();

            SeasonState state = session.Loop.State;
            Assert.AreEqual(session.Loop.CurrentWorldDay, vm.WorldDay);
            Assert.IsTrue(vm.Calendar.FieldsEqual(state.Calendar));

            int found = 0;
            foreach (Fixture fixture in state.Fixtures.OrderBy(fixture => fixture.RoundIndex))
            {
                if (!fixture.Involves(session.ManagedClubId))
                {
                    continue;
                }

                CareerFixtureView row = vm.Fixtures[found];
                bool isHome = fixture.HomeClubId == session.ManagedClubId;
                int opponent = isHome ? fixture.AwayClubId : fixture.HomeClubId;
                Assert.AreEqual(fixture.RoundIndex, row.RoundIndex);
                Assert.AreEqual(state.Calendar.DayOfRound(fixture.RoundIndex), row.WorldDay);
                Assert.AreEqual(opponent, row.OpponentId);
                Assert.AreEqual(session.ClubName(opponent), row.OpponentName);
                Assert.AreEqual(isHome, row.IsHome);
                Assert.IsFalse(row.IsPlayed);
                if (found > 0)
                {
                    Assert.Greater(row.WorldDay, vm.Fixtures[found - 1].WorldDay);
                }

                found++;
            }

            Assert.Greater(found, 0);
            Assert.AreEqual(found, vm.Fixtures.Count);
        }

        /// <summary>The calendar pages month by month from the first round to the last, and every match has a cell.</summary>
        [Test]
        public void CareerCalendar_PagesThroughEveryMonthOfTheSeason()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            holder.Set(CareerTestSupport.StartQuick(temp.Slots));
            CareerHomeViewModel home = new CareerHomeSource(holder).Project();
            CareerCalendarMonth month = CareerCalendarMonth.At(in home, home.WorldDay);
            Assert.AreEqual((2026, 7, 0U, 30U), (month.Year, month.Month, month.FirstDay, month.LastDay));
            Assert.AreEqual(3, month.FirstCell, "July 1, 2026 is a Wednesday.");
            Assert.AreEqual(5, month.WeekCount);
            Assert.IsFalse(month.HasPrevious);
            Assert.AreEqual(month.FirstDay, month.PreviousMonth);

            int shown = 0, months = 1;
            for (; ; months++)
            {
                foreach (CareerFixtureView fixture in home.Fixtures)
                {
                    int cell = month.CellOf(fixture.WorldDay);
                    if (cell < 0) continue;
                    shown++;
                    Assert.AreEqual(CareerDate.FromWorldDay(fixture.WorldDay).DayOfMonth, month.DayOfMonthAt(cell));
                }

                if (!month.HasNext) break;
                CareerCalendarMonth next = CareerCalendarMonth.At(in home, month.NextMonth);
                Assert.AreEqual(month.LastDay + 1, next.FirstDay);
                Assert.AreEqual(month.FirstDay, CareerCalendarMonth.At(in home, next.PreviousMonth).FirstDay);
                month = next;
            }

            Assert.AreEqual(home.Fixtures.Count, shown);
            Assert.AreEqual((2027, 3, 9), (month.Year, month.Month, months));
            Assert.AreEqual(month.FirstDay, month.NextMonth);
            Assert.AreEqual(month.FirstDay, CareerCalendarMonth.At(in home, uint.MaxValue).FirstDay, "a later day shows the last month.");
        }

        /// <summary>Cells outside the month are empty, and a month can touch four, five or six weeks.</summary>
        [TestCase(2026, 8, 6, 6)]   // August 2026 starts on a Saturday
        [TestCase(2026, 11, 0, 5)]  // November 2026 starts on a Sunday
        [TestCase(2027, 2, 1, 5)]
        public void CareerCalendar_PlacesTheDaysUnderTheirWeekdays(int year, int monthOfYear, int firstCell, int weeks)
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            holder.Set(CareerTestSupport.StartQuick(temp.Slots));
            CareerHomeViewModel home = new CareerHomeSource(holder).Project();
            uint day = (uint)(new DateTime(year, monthOfYear, 15) - new DateTime(2026, 7, 1)).Days;
            CareerCalendarMonth month = CareerCalendarMonth.At(in home, day);
            Assert.AreEqual((year, monthOfYear, firstCell, weeks), (month.Year, month.Month, month.FirstCell, month.WeekCount));
            Assert.AreEqual(1, month.DayOfMonthAt(firstCell));
            Assert.AreEqual(month.DayCount, month.DayOfMonthAt(firstCell + month.DayCount - 1));
            Assert.AreEqual(0, month.DayOfMonthAt(firstCell + month.DayCount));
            Assert.AreEqual(0, month.DayOfMonthAt(firstCell - 1));
            Assert.AreEqual(-1, month.CellOf(month.LastDay + 1));
        }

        /// <summary>Going back past the season's start reaches the finished seasons.</summary>
        [Test]
        public void CareerCalendar_ReachesFinishedSeasons()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            holder.Set(session);
            CareerTestSupport.ProgressUntil(session, CareerProgressAction.StartNextSeason);
            session.Progress();
            CareerHomeViewModel home = new CareerHomeSource(holder).Project();
            CareerPastSeason past = home.PastSeasons[0];
            Assert.AreEqual(past.Fixtures[0].WorldDay, past.FirstDay);
            Assert.AreEqual(past.Fixtures[past.Fixtures.Count - 1].WorldDay, past.LastDay);

            CareerCalendarMonth month = CareerCalendarMonth.At(in home, home.Calendar.DayOfRound(0));
            while (month.HasPrevious) month = CareerCalendarMonth.At(in home, month.PreviousMonth);
            Assert.GreaterOrEqual(month.CellOf(past.FirstDay), 0);
        }

        /// <summary>Verifies that a calendar month cannot be requested before a career is published.</summary>
        [Test]
        public void CareerCalendar_RequiresAnActiveCareer()
        {
            Assert.Throws<ArgumentException>(() => CareerCalendarMonth.At(default, 0));
        }

        /// <summary>Positions follow the table order; an unlisted club has none, and neither does an empty model.</summary>
        [Test]
        public void CareerHome_PositionOfFollowsTheTable()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            holder.Set(CareerTestSupport.StartQuick(temp.Slots));
            CareerHomeViewModel home = new CareerHomeSource(holder).Project();

            for (int i = 0; i < home.Table.Count; i++)
            {
                Assert.AreEqual(i + 1, home.PositionOf(home.Table[i].ClubId));
            }

            Assert.AreEqual(home.LeaguePosition, home.PositionOf(home.ManagedClubId));
            Assert.AreEqual(0, home.PositionOf(-1));
            Assert.AreEqual(0, default(CareerHomeViewModel).PositionOf(0));
        }

        /// <summary>Four places lead to Europe, two to a play-off and two down, each once and counted from its own end.</summary>
        [Test]
        public void CareerHome_ZonesCoverBothEndsOfTheTable()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            holder.Set(CareerTestSupport.StartQuick(temp.Slots));
            CareerHomeViewModel home = new CareerHomeSource(holder).Project();
            int clubs = home.Table.Count;

            CareerTableZone[] zones = Enumerable.Range(1, clubs).Select(place => home.ZoneOf(place)).ToArray();
            CollectionAssert.AreEqual(new[]
            {
                CareerTableZone.TopEuropeanCup, CareerTableZone.OtherEuropeanCups, CareerTableZone.OtherEuropeanCups,
                CareerTableZone.OtherEuropeanCups, CareerTableZone.None
            }, zones.Take(5));
            CollectionAssert.AreEqual(new[]
            {
                CareerTableZone.None, CareerTableZone.RelegationPlayOff, CareerTableZone.RelegationPlayOff,
                CareerTableZone.Relegation, CareerTableZone.Relegation
            }, zones.Skip(clubs - 5));
            Assert.AreEqual(clubs - 8, zones.Count(zone => zone == CareerTableZone.None));
            Assert.AreEqual(CareerTableZone.None, home.ZoneOf(0));
            Assert.AreEqual(CareerTableZone.None, home.ZoneOf(clubs + 1));
            Assert.IsTrue(home.TryGetZone(CareerTableZone.RelegationPlayOff, out int first, out int last));
            Assert.AreEqual(clubs - 3, first);
            Assert.AreEqual(clubs - 2, last);
            Assert.IsFalse(home.TryGetZone(CareerTableZone.None, out _, out _));
            Assert.IsFalse(default(CareerHomeViewModel).TryGetZone(CareerTableZone.Relegation, out _, out _));
        }

        /// <summary>The last match is the managed club's own score from the latest round, and absent before one.</summary>
        [Test]
        public void CareerHome_LastMatchIsTheManagedClubsLatestScore()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            holder.Set(session);
            var source = new CareerHomeSource(holder);
            CareerHomeViewModel home = source.Project();
            Assert.IsFalse(home.TryGetLastMatch(out _), "No round is played yet.");
            Assert.IsFalse(default(CareerHomeViewModel).TryGetLastMatch(out _));

            Assert.AreEqual(0, home.NextFixtureIndex);
            Assert.AreEqual(-1, default(CareerHomeViewModel).NextFixtureIndex);

            // Two rounds, so the managed club is seen once at home and once away.
            for (int round = 0; round < 2; round++)
            {
                CareerTestSupport.ProgressUntil(session, CareerProgressAction.PlayMatchday);
                session.Progress();
                home = source.Project();
                CareerFixtureView fixture = home.Fixtures[round];
                Assert.AreEqual(round + 1, home.NextFixtureIndex);
                Assert.IsTrue(home.TryGetLastMatch(out CareerFixtureResult match));
                Assert.AreEqual(home.LastChange.ManagedResult.HomeGoals, match.Result.HomeGoals);
                Assert.AreEqual(home.LastChange.ManagedResult.AwayGoals, match.Result.AwayGoals);
                Assert.AreEqual(fixture.IsHome ? home.ManagedClubName : fixture.OpponentName, match.HomeClubName);
                Assert.AreEqual(fixture.IsHome ? fixture.OpponentName : home.ManagedClubName, match.AwayClubName);
            }
        }

        [Test]
        public void CareerHome_ProjectsTheSeasonFromSeasonLoopsOwnState()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            holder.Set(CareerTestSupport.StartQuick(temp.Slots));
            CareerSession session = holder.Current;
            var source = new CareerHomeSource(holder);

            CareerHomeViewModel vm = source.Project();
            SeasonState state = session.Loop.State;

            Assert.IsTrue(vm.HasCareer);
            Assert.AreEqual(session.ManagedClubName, vm.ManagedClubName);
            Assert.AreEqual(0, vm.SeasonNumber, "#30's first season is 0.");
            Assert.AreEqual(state.ClubCount, vm.Table.Count);
            Assert.AreEqual(vm.Table.Count, vm.TableClubNames.Count);
            Assert.AreEqual(session.ClubName(vm.Table[0].ClubId), vm.TableClubNames[0]);
            Assert.AreEqual(state.PositionOf(session.ManagedClubId), vm.LeaguePosition);
            Assert.AreEqual(state.Board.Objective.TargetPositionOrBetter, vm.ObjectiveTargetPosition);
            Assert.AreEqual(CareerProgressAction.AdvanceDay, vm.NextAction);
            Assert.AreEqual(CareerChangeKind.Started, vm.LastChange.Kind);

            // The next fixture is the managed club's round-0 fixture in #30's own list.
            Assert.IsTrue(vm.HasNextFixture);
            Fixture expected = default;
            foreach (Fixture f in state.Fixtures)
            {
                if (f.RoundIndex == 0 && f.Involves(session.ManagedClubId))
                {
                    expected = f;
                    break;
                }
            }

            Assert.AreEqual(expected.HomeClubId == session.ManagedClubId, vm.NextFixtureIsHome);
            Assert.AreEqual(vm.NextFixtureIsHome ? expected.AwayClubId : expected.HomeClubId, vm.NextOpponentId);
            Assert.AreEqual(session.ClubName(vm.NextOpponentId), vm.NextOpponentName);
            Assert.AreEqual(state.Calendar.DayOfRound(0), vm.NextFixtureDay);
            Assert.AreEqual((int)(vm.NextFixtureDay - vm.WorldDay), vm.DaysUntilNextMatchday);
        }

        [Test]
        public void CareerHome_CachesBetweenOperations_AndRefreshesAfterOne()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            holder.Set(CareerTestSupport.StartQuick(temp.Slots));
            var source = new CareerHomeSource(holder);

            CareerHomeViewModel first = source.Project();
            CareerHomeViewModel again = source.Project();
            Assert.AreSame(first.Table, again.Table, "no rebuild without an operation.");
            Assert.AreSame(first.Fixtures, again.Fixtures);
            Assert.IsEmpty(first.LatestRoundResults);

            CareerTestSupport.ProgressUntil(holder.Current, CareerProgressAction.PlayMatchday);
            holder.Current.Progress();
            CareerHomeViewModel after = source.Project();

            Assert.AreNotSame(first.Table, after.Table);
            Assert.AreEqual(1, after.RoundsPlayed);
            Assert.AreEqual(CareerChangeKind.RoundPlayed, after.LastChange.Kind);
            Assert.IsTrue(after.LastChange.HasManagedResult);
            Assert.AreEqual(first.NextOpponentName, OpponentOf(in after),
                "the result reported is against the opponent the previous projection announced.");
            Assert.AreEqual(1, after.ManagedRow.Played);
            Assert.IsFalse(first.Fixtures[0].IsPlayed, "previously returned fixtures remain snapshots.");
            Assert.IsTrue(after.Fixtures[0].IsPlayed);
            Assert.IsFalse(after.Fixtures[1].IsPlayed);
            Assert.AreEqual(after.Fixtures[1].OpponentId, after.NextOpponentId);
            Assert.AreEqual(after.Fixtures[1].WorldDay, after.NextFixtureDay);
            AssertRoundResults(after, holder.Current);
            Assert.AreSame(after.LatestRoundResults, source.Project().LatestRoundResults);
            Assert.IsEmpty(first.LatestRoundResults);
        }

        /// <summary>Verifies that switching to a resumed career refreshes a previously cached schedule.</summary>
        [Test]
        public void CareerHome_ProjectsSavedCalendarAndPlayedFixturesAfterResume()
        {
            using var temp = new TempSlots();
            CareerSession original = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(original);
            var source = new CareerHomeSource(holder);
            CareerTestSupport.ProgressUntil(original, CareerProgressAction.PlayMatchday);
            original.Progress();
            CareerHomeViewModel saved = source.Project();
            original.Progress();
            CareerHomeViewModel later = source.Project();
            Assert.Greater(later.WorldDay, saved.WorldDay);

            holder.Set(CareerSession.Resume(temp.Slots, CareerSaveSlot.Autosave, RoundResolutionMode.QuickSimAll));
            CareerHomeViewModel resumed = source.Project();

            Assert.AreEqual(saved.WorldDay, resumed.WorldDay);
            Assert.IsTrue(resumed.Calendar.FieldsEqual(saved.Calendar));
            CollectionAssert.AreEqual(saved.Fixtures, resumed.Fixtures);
            Assert.IsTrue(resumed.Fixtures[0].IsPlayed);
            CollectionAssert.AreEqual(saved.Table, resumed.Table);
            CollectionAssert.AreEqual(saved.LatestRoundResults, resumed.LatestRoundResults, "A load keeps the scores.");
            AssertRoundResults(in resumed, original);
            CollectionAssert.AreEqual(saved.LatestRoundResults.Select(row => row.Result),
                later.LatestRoundResults.Select(row => row.Result), "Advancing a day leaves the latest scores visible.");

            CareerTestSupport.ProgressUntil(holder.Current, CareerProgressAction.PlayMatchday);
            holder.Current.Progress();
            AssertRoundResults(source.Project(), holder.Current);
        }

        /// <summary>Form is each club's last five results, latest first, whichever side it played on.</summary>
        [Test]
        public void CareerHome_FormIsTheLastFiveResultsLatestFirst()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            var source = new CareerHomeSource(holder);
            Assert.IsTrue(source.Project().TableForm.All(form => form.Count == 0), "No match is played yet.");
            while (session.Loop.State.Calendar.NextRoundIndex < 7)
            {
                session.Progress();
                AssertForm(source.Project(), session.Loop.MatchOutcomes);
            }

            Assert.AreEqual(5, source.Project().TableForm[0].Count);
            // The new season starts without the old one's form.
            CareerTestSupport.ProgressUntil(session, CareerProgressAction.StartNextSeason);
            session.Progress();
            Assert.IsTrue(source.Project().TableForm.All(form => form.Count == 0));
            CareerTestSupport.ProgressUntil(session, CareerProgressAction.PlayMatchday);
            session.Progress();
            Assert.IsTrue(source.Project().TableForm.All(form => form.Count == 1 && form[0] != CareerFormMark.Unknown));
        }

        /// <summary>
        /// A load changes no score on the screen: form, the latest round, the last match and every played
        /// fixture are the same, and the next round is added to them.
        /// </summary>
        [Test]
        public void CareerHome_KeepsEveryScoreAfterALoad()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            while (session.Loop.State.Calendar.NextRoundIndex < 6) session.Progress();
            MatchResult[] before = session.Loop.MatchOutcomes.ToArray();
            var holder = new CareerSessionHolder();
            var source = new CareerHomeSource(holder);
            holder.Set(session);
            CareerHomeViewModel saved = source.Project();
            holder.Set(CareerSession.Resume(temp.Slots, CareerSaveSlot.Autosave, RoundResolutionMode.QuickSimAll));
            CareerHomeViewModel resumed = source.Project();

            Assert.AreEqual(0, holder.Current.Loop.MatchOutcomes.Count, "A load must not emit old results again.");
            AssertForm(in resumed, before);
            CollectionAssert.AreEqual(saved.LatestRoundResults, resumed.LatestRoundResults);
            Assert.AreEqual(OpponentOf(in saved), OpponentOf(in resumed));
            for (int i = 0; i < 6; i++)
            {
                CareerFixtureView fixture = resumed.Fixtures[i];
                Assert.AreEqual(before.Single(result => result.RoundIndex == i &&
                    (result.HomeClubId == resumed.ManagedClubId || result.AwayClubId == resumed.ManagedClubId)), fixture.Result);
            }

            while (holder.Current.Loop.State.Calendar.NextRoundIndex < 7) holder.Current.Progress();
            AssertForm(source.Project(), before.Concat(holder.Current.Loop.MatchOutcomes));
        }

        [Test]
        public void CareerHome_KeepsFinishedSeasonsWithTheirPlaces()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            holder.Set(session);
            var source = new CareerHomeSource(holder);
            Assert.AreEqual(0, source.Project().PastSeasons.Count);

            CareerTestSupport.ProgressUntil(session, CareerProgressAction.StartNextSeason);
            CareerHomeViewModel finished = source.Project();
            for (int i = 0; i < finished.Fixtures.Count; i++)
                Assert.That(finished.Fixtures[i].PlaceAfter, Is.InRange(1, finished.Table.Count));
            Assert.AreEqual(finished.LeaguePosition, finished.Fixtures[finished.Fixtures.Count - 1].PlaceAfter,
                "the last match leaves the club where the table has it.");

            session.Progress();
            CareerHomeViewModel home = source.Project();
            Assert.AreEqual(1, home.PastSeasons.Count);
            CareerPastSeason past = home.PastSeasons[0];
            Assert.AreEqual(finished.SeasonNumber, past.SeasonNumber);
            for (int place = 1; place <= finished.Table.Count; place++)
                Assert.AreEqual(place, past.FinalPlaceOf(finished.Table[place - 1].ClubId));
            Assert.AreEqual(0, past.FinalPlaceOf(-1), "an unknown club has no place.");
            Assert.AreEqual(finished.Fixtures.Count, past.Fixtures.Count);
            for (int i = 0; i < past.Fixtures.Count; i++)
                Assert.AreEqual(finished.Fixtures[i], past.Fixtures[i]);
            Assert.AreEqual(0, home.Fixtures[0].PlaceAfter, "no place before the match is played.");
            Assert.AreEqual(0, home.Fixtures[0].OpponentPlaceAfter);
            AssertPlacesAfterEveryRound(session.Loop.State.PastSeasons[0], past);

            session.Progress();
            Assert.AreSame(home.PastSeasons, source.Project().PastSeasons, "an ordinary day does not project them again.");
        }

        // Both clubs' places come from a table of the rounds up to the match, not from the final one.
        private static void AssertPlacesAfterEveryRound(SeasonRecord record, CareerPastSeason past)
        {
            int[] clubs = record.Fixtures.SelectMany(fixture => new[] { fixture.HomeClubId, fixture.AwayClubId }).Distinct().ToArray();
            int managed = CareerTestSupport.MANAGED_CLUB, differences = 0;
            foreach (CareerFixtureView match in past.Fixtures)
            {
                LeagueTable table = LeagueTable.Empty(clubs);
                foreach (Fixture fixture in record.Fixtures.Where(fixture => fixture.RoundIndex <= match.RoundIndex))
                    table.ApplyResult(fixture.HomeClubId, fixture.AwayClubId, fixture.HomeGoals, fixture.AwayGoals);
                Assert.AreEqual(table.PositionOf(managed), match.PlaceAfter);
                Assert.AreEqual(table.PositionOf(match.OpponentId), match.OpponentPlaceAfter);
                if (match.OpponentPlaceAfter != past.FinalPlaceOf(match.OpponentId)) differences++;
            }

            Assert.Greater(differences, 0, "precondition: some opponent moved after the match.");
        }

        private static void AssertForm(in CareerHomeViewModel view, IEnumerable<MatchResult> outcomes)
        {
            MatchResult[] played = outcomes.ToArray();
            for (int i = 0; i < view.Table.Count; i++)
            {
                int club = view.Table[i].ClubId;
                CareerFormMark[] expected = played.Where(result => result.HomeClubId == club || result.AwayClubId == club)
                    .OrderByDescending(result => result.RoundIndex)
                    .Select(result => result.HomeGoals == result.AwayGoals ? CareerFormMark.Drawn :
                        result.HomeGoals > result.AwayGoals == (result.HomeClubId == club) ? CareerFormMark.Won : CareerFormMark.Lost)
                    .ToArray();
                CollectionAssert.AreEqual(expected.Take(5), view.TableForm[i]);
            }
        }

        [Test]
        public void CareerHome_UsesTheNewSeasonAfterRoundIndicesRestart()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var holder = new CareerSessionHolder();
            holder.Set(session);
            var source = new CareerHomeSource(holder);

            CareerTestSupport.ProgressUntil(session, CareerProgressAction.StartNextSeason);
            int previousSeasonOutcomes = session.Loop.MatchOutcomes.Count;
            Assert.Greater(previousSeasonOutcomes, 0);
            MatchResult oldFirstRound = session.Loop.MatchOutcomes[0];
            Assert.AreEqual(0, oldFirstRound.RoundIndex);
            session.Progress();
            CareerHomeViewModel newSeason = source.Project();
            Assert.AreEqual(1, newSeason.SeasonNumber);
            Assert.AreEqual(previousSeasonOutcomes, session.Loop.MatchOutcomes.Count);
            Assert.IsEmpty(newSeason.LatestRoundResults);

            CareerTestSupport.ProgressUntil(session, CareerProgressAction.PlayMatchday);
            session.Progress();
            CareerHomeViewModel newFirstRound = source.Project();
            AssertRoundResults(newFirstRound, session);
            Assert.Greater(newFirstRound.LatestRoundResults[0].Result.WorldDay, oldFirstRound.WorldDay);
            Assert.AreEqual(previousSeasonOutcomes + newFirstRound.LatestRoundResults.Count, session.Loop.MatchOutcomes.Count);
        }

        [Test]
        public void CareerHome_SkipsAnInterruptedRoundUntilItCompletes()
        {
            const ulong seed = CareerTestSupport.WORLD_SEED;
            League league = LeagueBootstrap.Generate(seed, 4);
            var loop = new SeasonLoop(new WorldStore(1, seed), league.CreateSeason(0), RoundResolutionMode.QuickSimAll);
            loop.AdvanceToNextFixtureDay();
            MatchResult[] first = loop.AdvanceAndPlayNextRound(league);
            loop.AdvanceToNextFixtureDay();

            Fixture blocked = loop.State.Fixtures.Where(fixture => fixture.RoundIndex == 1).ElementAt(1);
            Assert.Throws<ArgumentException>(() => loop.AdvanceAndPlayNextRound(new MissingRoster(league, blocked.HomeClubId)));
            Assert.AreEqual(1, loop.NextRoundIndex);
            Assert.AreEqual(first.Length + 1, loop.MatchOutcomes.Count, "One fixture in the unfinished round emitted a result.");
            MatchResult partial = loop.MatchOutcomes[first.Length];
            Assert.AreEqual(1, partial.RoundIndex);
            CollectionAssert.AreEqual(first, CareerHomeSource.ProjectRoundResults(league, loop.State).Select(row => row.Result));

            MatchResult[] remaining = loop.AdvanceAndPlayNextRound(league);
            Assert.AreEqual(2, loop.NextRoundIndex);
            CollectionAssert.AreEqual(new[] { partial, remaining.Single() },
                CareerHomeSource.ProjectRoundResults(league, loop.State).Select(row => row.Result));
        }

        private static string OpponentOf(in CareerHomeViewModel home)
        {
            Assert.IsTrue(home.TryGetLastMatch(out CareerFixtureResult match));
            return match.Result.HomeClubId == home.ManagedClubId ? match.AwayClubName : match.HomeClubName;
        }

        private static void AssertRoundResults(in CareerHomeViewModel view, CareerSession session)
        {
            int index = view.RoundsPlayed - 1;
            uint day = view.Calendar.DayOfRound(index);
            MatchResult[] expected = session.Loop.MatchOutcomes.Where(result => result.WorldDay == day).ToArray();
            Assert.AreEqual(session.Loop.State.ClubCount / 2, expected.Length);
            CollectionAssert.AreEqual(expected, view.LatestRoundResults.Select(row => row.Result));
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(index, view.LatestRoundResults[i].Result.RoundIndex);
                Assert.AreEqual(session.ClubName(expected[i].HomeClubId), view.LatestRoundResults[i].HomeClubName);
                Assert.AreEqual(session.ClubName(expected[i].AwayClubId), view.LatestRoundResults[i].AwayClubName);
            }
        }

        private sealed class MissingRoster : ISquadProvider
        {
            private readonly League _league;
            private readonly int _club;

            internal MissingRoster(League league, int club)
            {
                _league = league;
                _club = club;
            }

            public Squad ResolveByClubId(int clubId) => clubId == _club ? null : _league.ResolveByClubId(clubId);
        }

        [Test]
        public void SeasonDispatcher_RoutesSeasonIntentsThroughTheSession()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            holder.Set(CareerTestSupport.StartQuick(temp.Slots));
            var dispatcher = new SeasonCommandDispatcher(holder);
            uint day = holder.Current.Loop.CurrentWorldDay;

            dispatcher.Dispatch(ManagerIntent.AdvanceDay());
            Assert.AreEqual(day + 1, holder.Current.Loop.CurrentWorldDay);

            Assert.Throws<InvalidOperationException>(() => dispatcher.Dispatch(ManagerIntent.AdvanceRound()),
                "an intent for an action that is not legal now is refused, not forced.");

            CareerTestSupport.ProgressUntil(holder.Current, CareerProgressAction.PlayMatchday);
            dispatcher.Dispatch(ManagerIntent.AdvanceRound());
            Assert.AreEqual(1, holder.Current.Loop.NextRoundIndex);
        }

        [Test]
        public void SeasonDispatcher_RefusesNonSeasonIntents_AndAMissingCareer()
        {
            var holder = new CareerSessionHolder();
            var dispatcher = new SeasonCommandDispatcher(holder);

            Assert.Throws<InvalidOperationException>(() => dispatcher.Dispatch(default(ManagerIntent)));
            Assert.Throws<InvalidOperationException>(() =>
                dispatcher.Dispatch(ManagerIntent.SetTeamTactic(0, TeamTactic.Balanced)));
            Assert.Throws<InvalidOperationException>(() =>
                dispatcher.Dispatch(ManagerIntent.Substitute(0, 0, 0, SubstitutionReason.Tactical)));
            Assert.Throws<InvalidOperationException>(() => dispatcher.Dispatch(ManagerIntent.AdvanceDay()),
                "no career is active.");
        }

        [Test]
        public void NewCareer_PreviewsTheLeagueItStarts()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            var setup = new NewCareerSetup(holder, temp.Slots, RoundResolutionMode.QuickSimAll);

            Assert.Throws<InvalidOperationException>(() => setup.Select(0));
            setup.Prepare(CareerTestSupport.WORLD_SEED);
            NewCareerViewModel vm = setup.Project();
            Assert.IsFalse(vm.HasSelection);
            Assert.Throws<InvalidOperationException>(() => setup.Start(), "no club selected.");
            Assert.Throws<ArgumentException>(() => setup.Select(999));

            Club chosen = vm.Clubs[CareerTestSupport.MANAGED_CLUB];
            for (int i = 0; i < vm.Clubs.Count; i++)
            {
                Assert.AreEqual(1 + vm.Clubs.Count(club => club.StrengthDelta > vm.Clubs[i].StrengthDelta), vm.StrengthRank(i));
            }
            setup.Select(chosen.ClubId);
            CareerSession session = setup.Start();

            Assert.AreSame(session, holder.Current);
            Assert.AreEqual(chosen.ClubId, session.ManagedClubId);
            Assert.AreEqual(chosen.Name, session.ManagedClubName, "the previewed club is the started club.");
            Assert.AreEqual(vm.DefaultObjectivePosition, session.Loop.State.Board.Objective.TargetPositionOrBetter);
            Assert.AreEqual(CareerSlotState.Ready, temp.Slots.Describe(CareerSaveSlot.Autosave).State);
        }

        [Test]
        public void NewCareer_SelectedClubShowsTheElevenThatWouldStart()
        {
            using var temp = new TempSlots();
            var setup = new NewCareerSetup(new CareerSessionHolder(), temp.Slots, RoundResolutionMode.QuickSimAll);
            setup.Prepare(CareerTestSupport.WORLD_SEED);
            Assert.IsNull(setup.Project().SelectedClub, "nothing is selected yet.");
            League league = LeagueBootstrap.Generate(CareerTestSupport.WORLD_SEED);
            foreach (Club club in setup.Project().Clubs)
            {
                setup.Select(club.ClubId);
                NewCareerClubDetail detail = setup.Project().SelectedClub;
                Squad squad = league.ResolveByClubId(club.ClubId);
                var players = new List<PlayerRecord>();
                for (int i = 0; i < squad.Count; i++) players.Add(squad.GetPlayer(i));
                int[] starters = SquadRating.StartingElevenPlayerIds(squad);
                PlayerRecord[] expected = players.Where(player => starters.Contains(player.PlayerId))
                    .OrderByDescending(player => SquadRating.PlayerRating(in player.Attributes)).ThenBy(player => player.PlayerId).ToArray();
                Assert.AreEqual(11, detail.StartingEleven.Count);
                for (int i = 0; i < expected.Length; i++)
                {
                    Assert.AreEqual(expected[i].LastName, detail.StartingEleven[i].LastName);
                    Assert.AreEqual(expected[i].FirstName, detail.StartingEleven[i].FirstName);
                    Assert.AreEqual(expected[i].Position, detail.StartingEleven[i].Position);
                    Assert.AreEqual(expected[i].Age, detail.StartingEleven[i].Age);
                }

                Assert.AreEqual(players.Average(player => player.Age) * 10, detail.AverageAgeTenths, 0.5001);
            }

            setup.Prepare(CareerTestSupport.WORLD_SEED + 1);
            Assert.IsNull(setup.Project().SelectedClub, "a new league drops the old club's details.");
        }

        [Test]
        public void NewCareer_SelectedClubShowsTheMoneyTheCareerStartsWith()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            var setup = new NewCareerSetup(holder, temp.Slots, RoundResolutionMode.QuickSimAll);
            setup.Prepare(CareerTestSupport.WORLD_SEED);
            setup.Select(setup.Project().Clubs[3].ClubId);
            NewCareerClubDetail detail = setup.Project().SelectedClub;
            setup.Start();
            ClubFinancesViewModel started = new ClubFinancesSource(holder).Project();
            Assert.AreEqual(started.Balance, detail.StartingBalance);
            Assert.AreEqual(started.TransferBudget, detail.TransferBudget);
            Assert.AreEqual(started.WageBudget, detail.WageBudget);
        }

        [Test]
        public void LoadCareer_ContinueAndLoad_InstallTheCareer_AndAFailureStaysVisible()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            var load = new LoadCareerSource(holder, temp.Slots, RoundResolutionMode.QuickSimAll);

            Assert.IsFalse(load.Project().CanContinue);
            Assert.IsEmpty(new CareerScreenText().SavesNote(load.Project()), "a first start has no save to warn about.");
            Assert.IsFalse(load.TryContinue());
            Assert.IsNotNull(load.Project().LastError, "the reason Continue failed is kept.");
            Assert.IsFalse(holder.HasCareer);

            CareerSession original = CareerTestSupport.StartQuick(temp.Slots);
            original.Progress();
            original.SaveTo(CareerSaveSlot.Manual1);
            load.Refresh();
            Assert.IsTrue(load.Project().CanContinue);
            Assert.AreEqual(CareerSaveSlot.Manual1, load.Project().LatestSlot);
            Assert.IsNull(load.Project().LastError);

            Assert.IsTrue(load.TryContinue());
            CareerSession continued = holder.Current;
            Assert.AreEqual(original.Loop.CurrentWorldDay, continued.Loop.CurrentWorldDay);

            // A damaged slot fails visibly and does not replace the active career (§7 rule 4).
            File.WriteAllBytes(temp.Slots.SavePath(CareerSaveSlot.Manual1), new byte[] { 1, 2, 3 });
            Assert.IsFalse(load.TryLoad(CareerSaveSlot.Manual1));
            Assert.IsNotNull(load.Project().LastError);
            Assert.AreSame(continued, holder.Current);

            Assert.IsTrue(load.TryLoad(CareerSaveSlot.Autosave));
            Assert.AreNotSame(continued, holder.Current);
            Assert.IsNull(load.Project().LastError);

            File.WriteAllBytes(temp.Slots.SavePath(CareerSaveSlot.Autosave), new byte[] { 1, 2, 3 });
            Assert.IsFalse(load.TryLoad(CareerSaveSlot.Autosave));
            Assert.IsFalse(load.Project().CanContinue);
            Assert.IsNotEmpty(new CareerScreenText().SavesNote(load.Project()), "saves exist, but none can be loaded.");
        }

        [Test]
        public void LoadCareer_ACorruptNewestSlot_IsInvalidated_SoContinueFallsBackToTheOlderSave()
        {
            using var temp = new TempSlots();
            CareerSession original = CareerTestSupport.StartQuick(temp.Slots);
            original.SaveTo(CareerSaveSlot.Manual1);
            string savePath = temp.Slots.SavePath(CareerSaveSlot.Manual1);
            File.WriteAllBytes(savePath, new byte[] { 1, 2, 3 });

            var holder = new CareerSessionHolder();
            var load = new LoadCareerSource(holder, temp.Slots, RoundResolutionMode.QuickSimAll);
            Assert.AreEqual(CareerSaveSlot.Manual1, load.Project().LatestSlot, "precondition: the corrupt slot is newest.");

            Assert.IsFalse(load.TryContinue());
            Assert.IsNotNull(load.Project().LastError);
            Assert.IsFalse(holder.HasCareer);
            Assert.AreEqual(CareerSlotState.Damaged, temp.Slots.Describe(CareerSaveSlot.Manual1).State);
            Assert.AreEqual(3, File.ReadAllBytes(savePath).Length, "invalidation keeps the save bytes.");
            Assert.IsFalse(temp.Slots.RestoreDamaged(CareerSaveSlot.Manual1),
                "a set-aside sidecar never comes back over a save it does not describe.");
            Assert.AreEqual(CareerSaveSlot.Autosave, load.Project().LatestSlot);

            Assert.IsTrue(load.TryContinue(), "Continue moves on to the older, loadable autosave.");
            Assert.IsTrue(holder.HasCareer);
        }

        [Test]
        public void LoadCareer_AnUnloadableSlot_IsNotInvalidated()
        {
            using var temp = new TempSlots();
            CareerSession original = CareerTestSupport.StartQuick(temp.Slots);
            original.SaveTo(CareerSaveSlot.Manual2);
            string sidecar = Path.Combine(temp.Directory, "manual-2.slot");
            string text = File.ReadAllText(sidecar);
            string current = "seasonSaveFormat=" + SeasonSaveConstants.SEASON_SAVE_FORMAT_VERSION;
            File.WriteAllText(sidecar, text.Replace(current, "seasonSaveFormat=" + (SeasonSaveConstants.SEASON_SAVE_FORMAT_VERSION - 1)));

            var load = new LoadCareerSource(new CareerSessionHolder(), temp.Slots, RoundResolutionMode.QuickSimAll);
            Assert.IsFalse(load.TryLoad(CareerSaveSlot.Manual2));
            Assert.AreEqual(CareerSlotState.Incompatible, temp.Slots.Describe(CareerSaveSlot.Manual2).State,
                "a refused load of an Incompatible slot leaves its D-10 classification alone.");
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-10-18 | —      | Initial creation (§5-P7): 7 locks over Career Home, the season |
// |         |            |        | dispatcher, New Career and Load Career.                        |
// | 1.1     | 2026-10-27 | —      | PR 519 review: +2 locks — a corrupt newest slot is invalidated |
// |         |            |        | so Continue falls back; a refused Incompatible slot is kept.   |
// | 1.2     | 2026-10-27 | —      | PR 519 review 4: the corrupt slot's set-aside sidecar cannot   |
// |         |            |        | be restored over the save it no longer describes.              |
// | 1.3     | 2026-11-19 | —      | Verify schedule projection, refresh and resume.                |
// | 1.4     | 2026-11-19 | —      | Verify calendar paging across the season.                     |
// | 1.5     | 2026-11-19 | —      | Verify fixture paging coverage, bounds and the current page.  |
// | 1.6     | 2026-11-19 | —      | Lock round scores through resume, rollover and fixture retry. |
// | 1.7     | 2026-11-20 | —      | Verify standings paging coverage, bounds and the managed-club page. |
// | 1.9 | 2026-12-27 | — | Club positions and last managed match; the fixture and standings paging tests go with the paging types. |
// | 1.10 | 2026-12-29 | — | New Career: the details of every club match the eleven it would field. |
// | 1.11 | 2026-12-29 | — | New Career: the money shown is the money the career starts with. |
// | 1.12 | 2026-12-30 | — | Career Home: the last five results of every club, on both sides and across a season roll; the places that lead to Europe and relegation. |
// | 1.13 | 2026-12-30 | — | Form is latest first, and a load keeps every score. |
// | 1.14 | 2026-12-31 | — | Finished seasons and the league place after each match. |
// | 1.15 | 2026-12-31 | — | Month calendar, and both clubs' places after each match. |
#endregion
