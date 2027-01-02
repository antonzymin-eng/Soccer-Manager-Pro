// File:     src/season-save/tests/SeasonStateTests.cs
// Created:  2026-07-25
// Modified: 2026-12-31 (ERR-030-064)
// Modified (prior): 2026-12-31 (FR-SN-036: finished seasons)
// Modified (prior): 2026-12-30 (ERR-030-062: match scores)
// Modified (prior): 2026-09-08
// Author:   —
// Spec:     Season & Competition Loop #30 §2.2, §3.3, §5.4/§5.6, FR-SN-009/011/013b/033, KD-4/KD-7;
//           Testing Strategy #19
// Purpose:  Unit locks for the T0 season value types: the calendar cursor + KD-4 invariant, the board
//           objective / on-track projection, the match-outcome payload, SeasonState coherence gates,
//           and the observer-neutral SeasonViewModel.

using System.Linq;

using NUnit.Framework;
using TacticalDirector.SeasonSave;

namespace TacticalDirector.SeasonSave.Tests
{
    [TestFixture]
    public sealed class SeasonCalendarTests
    {
        [Test]
        public void Linear_ProducesEvenlySpacedAscendingDays()
        {
            SeasonCalendar calendar = SeasonCalendar.Linear(roundCount: 6, firstRoundDay: 10, daysBetweenRounds: 7);

            Assert.That(calendar.RoundCount, Is.EqualTo(6));
            Assert.That(calendar.NextRoundIndex, Is.EqualTo(0));
            Assert.That(calendar.DayOfRound(0), Is.EqualTo(10u));
            Assert.That(calendar.DayOfRound(1), Is.EqualTo(17u));
            Assert.That(calendar.DayOfRound(5), Is.EqualTo(10u + 5u * 7u));
            Assert.That(calendar.NextFixtureDay(), Is.EqualTo(10u));
            Assert.That(calendar.IsSeasonComplete, Is.False);
        }

        [Test]
        public void Create_NonAscendingDays_Throws()
        {
            Assert.Throws<System.ArgumentException>(
                () => SeasonCalendar.Create(0, new uint[] { 5, 5 }), "equal days are ambiguous");
            Assert.Throws<System.ArgumentException>(
                () => SeasonCalendar.Create(0, new uint[] { 9, 3 }), "days must not go backwards");
            Assert.Throws<System.ArgumentException>(
                () => SeasonCalendar.Create(0, System.Array.Empty<uint>()));
        }

        [Test]
        public void Create_CursorOutOfRange_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () => SeasonCalendar.Create(-1, new uint[] { 1, 2 }));
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () => SeasonCalendar.Create(3, new uint[] { 1, 2 }), "cursor may equal length, not exceed");
        }

        [Test]
        public void Create_CursorAtLength_IsSeasonComplete()
        {
            SeasonCalendar calendar = SeasonCalendar.Create(2, new uint[] { 1, 2 });

            Assert.That(calendar.IsSeasonComplete, Is.True);
            Assert.Throws<System.InvalidOperationException>(() => calendar.NextFixtureDay());
            Assert.Throws<System.InvalidOperationException>(() => calendar.AdvancedOneRound());
        }

        [Test]
        public void Create_DoesNotAliasCallerArray()
        {
            var days = new uint[] { 1, 2, 3 };
            SeasonCalendar calendar = SeasonCalendar.Create(0, days);

            days[1] = 999;

            Assert.That(calendar.DayOfRound(1), Is.EqualTo(2u),
                "the calendar must snapshot-copy the day mapping");
        }

        /// <summary>KD-4 / FR-SN-011: the next fixture day is never behind the current world day.</summary>
        [Test]
        public void SatisfiesCursorInvariant_HoldsAtOrAheadOfWorldDay_FailsBehind()
        {
            SeasonCalendar calendar = SeasonCalendar.Create(1, new uint[] { 10, 20, 30 });

            Assert.That(calendar.SatisfiesCursorInvariant(20u), Is.True, "equal day satisfies");
            Assert.That(calendar.SatisfiesCursorInvariant(19u), Is.True, "world behind fixture satisfies");
            Assert.That(calendar.SatisfiesCursorInvariant(21u), Is.False, "world past the fixture violates");
        }

        [Test]
        public void SatisfiesCursorInvariant_CompletedSeason_IsVacuouslyTrue()
        {
            SeasonCalendar calendar = SeasonCalendar.Create(2, new uint[] { 10, 20 });
            Assert.That(calendar.SatisfiesCursorInvariant(9999u), Is.True);
        }

        [Test]
        public void AdvancedOneRound_MovesCursorAndLeavesOriginalUnchanged()
        {
            SeasonCalendar calendar = SeasonCalendar.Create(0, new uint[] { 1, 2, 3 });
            SeasonCalendar advanced = calendar.AdvancedOneRound();

            Assert.That(advanced.NextRoundIndex, Is.EqualTo(1));
            Assert.That(calendar.NextRoundIndex, Is.EqualTo(0), "the value type must not mutate in place");
        }

        [Test]
        public void Linear_OverflowingSchedule_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () => SeasonCalendar.Linear(roundCount: 3, firstRoundDay: uint.MaxValue - 1, daysBetweenRounds: 10));
        }
    }

    [TestFixture]
    public sealed class BoardStateTests
    {
        [Test]
        public void IsOnTrack_MeetsObjectiveAtOrAboveTarget()
        {
            var board = BoardState.Fresh(new BoardObjective(4));

            Assert.That(board.IsOnTrack(1), Is.True);
            Assert.That(board.IsOnTrack(4), Is.True, "at the target counts as met");
            Assert.That(board.IsOnTrack(5), Is.False);
        }

        [Test]
        public void Fresh_StartsFullySecure()
        {
            var board = BoardState.Fresh(new BoardObjective(1));
            Assert.That(board.JobSecurityPerMille, Is.EqualTo(SeasonLoopConstants.JobSecurityScale));
        }

        [Test]
        public void Constructor_RejectsOutOfRangeJobSecurity()
        {
            var objective = new BoardObjective(1);
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new BoardState(objective, -1));
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () => new BoardState(objective, SeasonLoopConstants.JobSecurityScale + 1));
        }

        [Test]
        public void Constructor_RejectsDefaultBoardObjective()
        {
            Assert.Throws<System.ArgumentException>(() => new BoardState(default, 500));
            Assert.Throws<System.ArgumentException>(() => BoardState.Fresh(default));
        }

        [Test]
        public void BoardObjective_RejectsNonPositiveTarget()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new BoardObjective(0));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new BoardObjective(-3));
        }

        [Test]
        public void BoardObjective_RejectsNonPositiveObservedPosition()
        {
            var objective = new BoardObjective(4);
            Assert.Throws<System.ArgumentOutOfRangeException>(() => objective.IsMetBy(0));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => objective.IsMetBy(-1));
        }
    }

    [TestFixture]
    public sealed class MatchResultTests
    {
        [Test]
        public void WinnerAndDraw_ReflectTheScoreline()
        {
            var homeWin = new MatchResult(10, 11, 2, 0, 0, 5u);
            Assert.That(homeWin.WinnerClubId, Is.EqualTo(10));
            Assert.That(homeWin.IsDraw, Is.False);

            var awayWin = new MatchResult(10, 11, 0, 3, 0, 5u);
            Assert.That(awayWin.WinnerClubId, Is.EqualTo(11));

            var draw = new MatchResult(10, 11, 1, 1, 0, 5u);
            Assert.That(draw.IsDraw, Is.True);
            Assert.That(draw.WinnerClubId, Is.Null);
        }

        [Test]
        public void Constructor_RejectsIncoherentResults()
        {
            Assert.Throws<System.ArgumentException>(() => new MatchResult(10, 10, 1, 0, 0, 0u));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new MatchResult(10, 11, -1, 0, 0, 0u));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new MatchResult(10, 11, 0, -1, 0, 0u));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new MatchResult(10, 11, 0, 0, -1, 0u));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new MatchResult(-1, 11, 0, 0, 0, 0u));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new MatchResult(10, -1, 0, 0, 0, 0u));
        }
    }

    [TestFixture]
    public sealed class FixtureTests
    {
        [Test]
        public void MarkPlayed_ReturnsNewValueLeavingOriginalUnplayed()
        {
            var fixture = new Fixture(0, 10, 11);
            Fixture played = fixture.MarkPlayed(3, 1);

            Assert.That(fixture.Played, Is.False, "the readonly original must be unchanged");
            Assert.That(played.Played, Is.True);
            Assert.That(played.HomeClubId, Is.EqualTo(10));
            Assert.That(played.AwayClubId, Is.EqualTo(11));
            Assert.That(played.RoundIndex, Is.EqualTo(0));
            Assert.That(played.HomeGoals, Is.EqualTo(3));
            Assert.That(played.AwayGoals, Is.EqualTo(1));
        }

        /// <summary>A fixture is played once, with a score that is possible.</summary>
        [Test]
        public void MarkPlayed_RejectsASecondScoreAndNegativeGoals()
        {
            var fixture = new Fixture(0, 10, 11);
            Fixture played = fixture.MarkPlayed(0, 0);
            Assert.Throws<System.InvalidOperationException>(() => played.MarkPlayed(0, 0));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => fixture.MarkPlayed(-1, 0));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => fixture.MarkPlayed(0, -1));
        }

        /// <summary>Two seasons that differ only in one score are not equal.</summary>
        [Test]
        public void FieldsEqual_ComparesScores()
        {
            SeasonState a = SeasonState.CreateNew(new[] { 10, 11 }, 10, 1UL, new BoardObjective(1), 5u, 7u);
            SeasonState b = a.Clone(), c = a.Clone();
            a.MarkFixturePlayed(0, 2, 1);
            b.MarkFixturePlayed(0, 3, 1);
            c.MarkFixturePlayed(0, 2, 0);
            Assert.That(a.FieldsEqual(b), Is.False);
            Assert.That(a.FieldsEqual(c), Is.False);
        }

        [Test]
        public void Constructor_RejectsSelfFixtureAndNegativeRound()
        {
            Assert.Throws<System.ArgumentException>(() => new Fixture(0, 10, 10));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new Fixture(-1, 10, 11));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new Fixture(0, -1, 11));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new Fixture(0, 10, -1));
        }

        [Test]
        public void Involves_MatchesEitherClub()
        {
            var fixture = new Fixture(2, 10, 11);
            Assert.That(fixture.Involves(10), Is.True);
            Assert.That(fixture.Involves(11), Is.True);
            Assert.That(fixture.Involves(12), Is.False);
        }
    }

    [TestFixture]
    public sealed class SeasonStateTests
    {
        private static readonly int[] FourClubs = { 10, 11, 12, 13 };

        private static SeasonState NewSeason(int managedClubId = 10) =>
            SeasonState.CreateNew(
                FourClubs,
                managedClubId,
                SeasonLoopConstants.IDENTITY_PERMUTATION_SEED,
                new BoardObjective(2),
                firstRoundDay: 1,
                daysBetweenRounds: 7);

        [Test]
        public void CreateNew_BuildsScheduleTableAndCalendarCoherently()
        {
            SeasonState state = NewSeason();

            Assert.That(state.ClubCount, Is.EqualTo(4));
            Assert.That(state.FixtureCount, Is.EqualTo(4 * 3), "N*(N-1) fixtures");
            Assert.That(state.Calendar.RoundCount, Is.EqualTo(FixtureScheduler.RoundCount(4)));
            Assert.That(state.Calendar.NextRoundIndex, Is.EqualTo(0));
            Assert.That(state.SeasonNumber, Is.EqualTo(0));
            Assert.That(state.ManagedClubId, Is.EqualTo(10));
            Assert.That(state.ClubCount, Is.EqualTo(4));
            Assert.That(state.TableRow(10).Played, Is.EqualTo(0));
        }

        [Test]
        public void Constructor_RejectsManagedClubOutsideClubSet()
        {
            Assert.Throws<System.ArgumentException>(
                () => SeasonState.CreateNew(
                    FourClubs, 99, 0UL, new BoardObjective(1), 1, 7),
                "the managed club must be in the competition");
        }

        [Test]
        public void Constructor_RejectsFixtureNamingAClubOutsideTheSet()
        {
            var fixtures = new[] { new Fixture(0, 10, 99) };

            Assert.Throws<System.ArgumentException>(
                () => new SeasonState(
                    0UL, 0, 10, FourClubs, fixtures,
                    LeagueTable.Empty(FourClubs),
                    SeasonCalendar.Linear(1, 1, 7),
                    BoardState.Fresh(new BoardObjective(1))));
        }

        [Test]
        public void Constructor_RejectsTableThatDoesNotCoverTheClubSet()
        {
            Assert.Throws<System.ArgumentException>(
                () => new SeasonState(
                    0UL, 0, 10, FourClubs, System.Array.Empty<Fixture>(),
                    LeagueTable.Empty(new[] { 10, 11 }),   // only 2 of the 4 clubs
                    SeasonCalendar.Linear(1, 1, 7),
                    BoardState.Fresh(new BoardObjective(1))));
        }

        [Test]
        public void Constructor_RejectsDuplicateClubIdAndNegativeSeasonNumber()
        {
            Assert.Throws<System.ArgumentException>(
                () => new SeasonState(
                    0UL, 0, 10, new[] { 10, 10, 11 }, System.Array.Empty<Fixture>(),
                    LeagueTable.Empty(new[] { 10, 11 }),
                    SeasonCalendar.Linear(1, 1, 7),
                    BoardState.Fresh(new BoardObjective(1))));

            Assert.Throws<System.ArgumentOutOfRangeException>(
                () => new SeasonState(
                    0UL, -1, 10, FourClubs, System.Array.Empty<Fixture>(),
                    LeagueTable.Empty(FourClubs),
                    SeasonCalendar.Linear(1, 1, 7),
                    BoardState.Fresh(new BoardObjective(1))));
        }

        /// <summary>
        /// The copy-then-validate discipline: mutating the caller's arrays after construction must not
        /// reach inside the state (the recurring live-array aliasing defect class).
        /// </summary>
        [Test]
        public void Constructor_DoesNotAliasCallerArrays()
        {
            var clubs = new[] { 10, 11, 12, 13 };
            Fixture[] fixtures = FixtureScheduler.Generate(clubs, 0UL);

            var state = new SeasonState(
                0UL, 0, 10, clubs, fixtures,
                LeagueTable.Empty(clubs),
                SeasonCalendar.Linear(FixtureScheduler.RoundCount(4), 1, 7),
                BoardState.Fresh(new BoardObjective(1)));

            int originalHome = state.FixtureAt(0).HomeClubId;
            fixtures[0] = new Fixture(0, 12, 13);
            clubs[0] = 999;

            Assert.That(state.FixtureAt(0).HomeClubId, Is.EqualTo(originalHome),
                "the schedule must be snapshot-copied");
            Assert.That(state.ClubIds[0], Is.EqualTo(10), "the club set must be snapshot-copied");
        }

        /// <summary>
        /// KD-7 / FR-SN-032: the table is season state, so construction must snapshot-copy it. A caller
        /// retaining the <see cref="LeagueTable"/> it passed in must not be able to mutate the season
        /// afterwards — the reference-type half of the copy-then-validate discipline.
        /// </summary>
        [Test]
        public void Constructor_SnapshotCopiesTheTable_CallerCannotMutateSeasonState()
        {
            LeagueTable caller = LeagueTable.Empty(FourClubs);
            var state = new SeasonState(
                0UL, 0, 10, FourClubs, FixtureScheduler.Generate(FourClubs, 0UL),
                caller,
                SeasonCalendar.Linear(FixtureScheduler.RoundCount(4), 1, 7),
                BoardState.Fresh(new BoardObjective(1)));

            caller.ApplyResult(10, 11, 5, 0);

            Assert.That(state.TableRow(10).Played, Is.EqualTo(0),
                "mutating the caller's table must not reach the season");
            Assert.That(state.TableRow(10).Points, Is.EqualTo(0));
        }

        /// <summary>The public read path exposes the table without exposing a mutation path.</summary>
        [Test]
        public void TableProjections_ExposeReadOnlyViews()
        {
            SeasonState state = NewSeason();
            state.ApplyResult(new MatchResult(13, 10, 3, 0, 0, 0u));

            Assert.That(state.TableOrdered()[0].ClubId, Is.EqualTo(13), "ordered by tie-break");
            Assert.That(state.TableRowsInClubIdOrder()[0].ClubId, Is.EqualTo(10), "canonical order");
            Assert.That(state.TableRow(13).Won, Is.EqualTo(1));
            Assert.That(state.PositionOf(13), Is.EqualTo(1));
            Assert.That(state.PositionOf(10), Is.EqualTo(4));
        }

        [Test]
        public void UnplayedFixtureIndicesInRound_ReturnsWholeRoundThenShrinksAsPlayed()
        {
            SeasonState state = NewSeason();

            int[] round0 = state.UnplayedFixtureIndicesInRound(0);
            Assert.That(round0.Length, Is.EqualTo(2), "a 4-club round holds N/2 = 2 fixtures");

            state.MarkFixturePlayed(round0[0], 1, 0);

            Assert.That(state.UnplayedFixtureIndicesInRound(0).Length, Is.EqualTo(1));
            Assert.That(state.FixtureAt(round0[0]).Played, Is.True);
            Assert.That(state.FixtureAt(round0[1]).Played, Is.False);
        }

        [Test]
        public void Fixtures_AccessorReturnsCopy_NotALiveView()
        {
            SeasonState state = NewSeason();
            var snapshot = state.Fixtures;

            state.MarkFixturePlayed(0, 5, 0);

            Assert.That(snapshot[0].Played, Is.False,
                "a previously handed-out fixture collection must not see later mutations");
            Assert.That(state.Fixtures[0].Played, Is.True);
        }

        [Test]
        public void Clone_IsDeepAcrossFixturesAndTable()
        {
            SeasonState state = NewSeason();
            SeasonState clone = state.Clone();

            Assert.That(state.FieldsEqual(clone), Is.True, "a fresh clone is field-identical");

            clone.MarkFixturePlayed(0, 3, 0);
            clone.ApplyResult(new MatchResult(10, 11, 3, 0, 0, 0u));

            Assert.That(state.FixtureAt(0).Played, Is.False, "original schedule untouched");
            Assert.That(state.TableRow(10).Played, Is.EqualTo(0), "original table untouched");
            Assert.That(state.FieldsEqual(clone), Is.False);
        }

        [Test]
        public void BeginNextSeason_ResetsTableAndAdvancesCounters()
        {
            SeasonState state = NewSeason();
            state.ApplyResult(new MatchResult(10, 11, 4, 0, 0, 0u));
            state.MarkFixturePlayed(0, 4, 0);
            state.AdvanceCursorOneRound();

            ulong nextSeed = 777UL;
            Fixture[] nextFixtures = FixtureScheduler.Generate(FourClubs, nextSeed);
            SeasonCalendar nextCalendar = SeasonCalendar.Linear(FixtureScheduler.RoundCount(4), 400, 7);

            PlayRest(state);
            state.BeginNextSeason(nextSeed, nextFixtures, nextCalendar);

            Assert.That(state.SeasonNumber, Is.EqualTo(1));
            Assert.That(state.Seed, Is.EqualTo(nextSeed));
            Assert.That(state.Calendar.NextRoundIndex, Is.EqualTo(0), "cursor reset");
            Assert.That(state.TableRow(10).Played, Is.EqualTo(0), "table reset");
            Assert.That(state.FixtureAt(0).Played, Is.False, "fresh schedule is unplayed");
            Assert.That(state.Fixtures.All(f => f.HomeGoals == 0 && f.AwayGoals == 0), Is.True, "no old score remains");
        }

        [Test]
        public void BeginNextSeason_KeepsTheFinishedSeasonAndItsFinalTable()
        {
            SeasonState state = NewSeason();
            Fixture played = state.FixtureAt(0);
            state.ApplyResult(new MatchResult(played.HomeClubId, played.AwayClubId, 4, 1, 0, 1u));
            state.MarkFixturePlayed(0, 4, 1);
            uint[] days = state.Calendar.RoundDaysCopy();

            Roll(state);

            Assert.That(state.PastSeasons.Count, Is.EqualTo(1));
            SeasonRecord past = state.PastSeasons[0];
            Assert.That(past.SeasonNumber, Is.EqualTo(0));
            Assert.That(past.Fixtures.Count, Is.EqualTo(state.FixtureCount));
            Assert.That(past.Fixtures[0].HomeGoals, Is.EqualTo(4));
            Assert.That(past.Fixtures[0].AwayGoals, Is.EqualTo(1));
            Assert.That(past.Calendar.RoundDaysCopy(), Is.EqualTo(days));
            Assert.That(past.Calendar.IsSeasonComplete, Is.True);

            // Playing on must not change the finished season.
            state.MarkFixturePlayed(0, 2, 2);
            Assert.That(past.Fixtures[0].HomeGoals, Is.EqualTo(4));
            Assert.That(state.Clone().FieldsEqual(state), Is.True, "a copy keeps finished seasons");
        }

        [Test]
        public void BeginNextSeason_WithAMissingResult_ChangesNothing()
        {
            SeasonState state = NewSeason();
            SeasonState before = state.Clone();
            Assert.Throws<System.ArgumentException>(() => state.BeginNextSeason(
                state.Seed + 1, FixtureScheduler.Generate(FourClubs, state.Seed + 1), state.Calendar.ShiftedToNextSeason(30u)));
            Assert.That(state.FieldsEqual(before), Is.True);
        }

        /// <summary>A finished season's table is replayed from its scores, so every club and goal count must fit one.</summary>
        [Test]
        public void Constructor_RejectsAFinishedSeasonThatNoTableCanHold()
        {
            SeasonState state = NewSeason();
            Fixture[] results = state.Fixtures.Select(fixture => fixture.MarkPlayed(1, 0)).ToArray();
            void Build(params Fixture[] past) => _ = new SeasonState(1UL, 20, 10, FourClubs, state.Fixtures.ToArray(),
                LeagueTable.Empty(FourClubs), state.Calendar, state.Board,
                new[] { new SeasonRecord(3, past, state.Calendar.RoundDaysCopy()) });

            Assert.DoesNotThrow(() => Build(results));
            Fixture first = results[0];
            Fixture[] unknown = results.ToArray();
            unknown[0] = new Fixture(first.RoundIndex, first.HomeClubId, 9999).MarkPlayed(1, 0);
            Assert.Throws<System.ArgumentException>(() => Build(unknown), "an unknown club");
            Assert.Throws<System.ArgumentException>(() => Build(first), "clubs without a match");
            Fixture[] huge = state.Fixtures.Select(fixture => fixture.MarkPlayed(int.MaxValue / 2, 0)).ToArray();
            Assert.Throws<System.ArgumentException>(() => Build(huge), "goals beyond a table column");
            Assert.Throws<System.ArgumentException>(() => Build(state.Fixtures.ToArray()), "fixtures without a result");
        }

        [Test]
        public void BeginNextSeason_DropsTheOldestSeasonAtTheLimit()
        {
            SeasonState state = NewSeason();
            for (int i = 0; i <= SeasonLoopConstants.PAST_SEASON_LIMIT; i++) Roll(state);

            Assert.That(state.PastSeasons.Count, Is.EqualTo(SeasonLoopConstants.PAST_SEASON_LIMIT));
            Assert.That(state.PastSeasons[0].SeasonNumber, Is.EqualTo(1), "season 0 made room");
            Assert.That(state.PastSeasons.Last().SeasonNumber, Is.EqualTo(state.SeasonNumber - 1));
        }

        [Test]
        public void Constructor_RejectsTooManyOrUnorderedFinishedSeasons()
        {
            SeasonState state = NewSeason();
            Fixture[] results = state.Fixtures.Select(fixture => fixture.MarkPlayed(1, 0)).ToArray();
            SeasonRecord Record(int number) => new SeasonRecord(number, results, state.Calendar.RoundDaysCopy());
            void Build(params SeasonRecord[] past) => _ = new SeasonState(1UL, 20, 10, FourClubs, state.Fixtures.ToArray(),
                LeagueTable.Empty(FourClubs), state.Calendar, state.Board, past);

            Assert.DoesNotThrow(() => Build(Record(3), Record(4)));
            Assert.Throws<System.ArgumentException>(() => Build(Record(4), Record(3)));
            Assert.Throws<System.ArgumentException>(() => Build(Record(4), Record(4)));
            Assert.Throws<System.ArgumentException>(() => Build(Record(20)), "a finished season is before the current one");
            Assert.Throws<System.ArgumentException>(() => Build(Record(3), null));
            Assert.Throws<System.ArgumentException>(
                () => Build(Enumerable.Range(0, SeasonLoopConstants.PAST_SEASON_LIMIT + 1).Select(Record).ToArray()));
        }

        private static void Roll(SeasonState state)
        {
            PlayRest(state);
            state.BeginNextSeason(
                state.Seed + 1, FixtureScheduler.Generate(FourClubs, state.Seed + 1), state.Calendar.ShiftedToNextSeason(30u));
        }

        // Only a season with every result can be kept as a finished one.
        private static void PlayRest(SeasonState state)
        {
            for (int i = 0; i < state.FixtureCount; i++)
            {
                Fixture fixture = state.FixtureAt(i);
                if (fixture.Played) continue;
                state.ApplyResult(new MatchResult(fixture.HomeClubId, fixture.AwayClubId, 1, 0, fixture.RoundIndex, 1u));
                state.MarkFixturePlayed(i, 1, 0);
            }
        }

        [Test]
        public void BeginNextSeason_RejectsMismatchedFixtureCount()
        {
            SeasonState state = NewSeason();

            Assert.Throws<System.ArgumentException>(
                () => state.BeginNextSeason(1UL, new[] { new Fixture(0, 10, 11) },
                    SeasonCalendar.Linear(1, 1, 7)));
        }

        [Test]
        public void BeginNextSeason_RejectsFixtureNamingAClubOutsideTheSet()
        {
            SeasonState state = NewSeason();
            Fixture[] next = FixtureScheduler.Generate(FourClubs, 5UL);
            next[0] = new Fixture(0, 10, 99);

            Assert.Throws<System.ArgumentException>(
                () => state.BeginNextSeason(
                    5UL, next, SeasonCalendar.Linear(FixtureScheduler.RoundCount(4), 400, 7)));
        }

        [Test]
        public void BeginNextSeason_RejectsCalendarShorterThanTheSchedule()
        {
            SeasonState state = NewSeason();
            Fixture[] next = FixtureScheduler.Generate(FourClubs, 5UL);

            Assert.Throws<System.ArgumentException>(
                () => state.BeginNextSeason(5UL, next, SeasonCalendar.Linear(2, 400, 7)),
                "a 6-round schedule cannot ride a 2-round calendar");
        }

        [Test]
        public void BeginNextSeason_RejectsCalendarMappingNoRounds()
        {
            // The constructor's zero-round guard, mirrored onto the roll — this is the #43
            // promotion/relegation seam, and the coverage check above goes vacuous on an empty schedule,
            // so without this guard a roll could install a default(SeasonCalendar) that
            // SeasonStateCodec.Encode writes and Decode refuses (breaking the FR-SN-022 round-trip).
            SeasonState state = NewSeason();
            Fixture[] next = FixtureScheduler.Generate(FourClubs, 5UL);

            Assert.Throws<System.ArgumentException>(
                () => state.BeginNextSeason(5UL, next, default(SeasonCalendar)),
                "a calendar mapping no rounds must be refused at the roll, not just at construction");
        }

        /// <summary>
        /// A calendar that does not cover the schedule's rounds would strand the cursor mid-season
        /// (and throw from DayOfRound), so the constructor rejects it — including the degenerate
        /// default(SeasonCalendar), whose RoundCount is 0.
        /// </summary>
        [Test]
        public void Constructor_RejectsCalendarShorterThanTheSchedule()
        {
            Fixture[] fixtures = FixtureScheduler.Generate(FourClubs, 0UL);

            Assert.Throws<System.ArgumentException>(
                () => new SeasonState(
                    0UL, 0, 10, FourClubs, fixtures,
                    LeagueTable.Empty(FourClubs),
                    SeasonCalendar.Linear(2, 1, 7),   // schedule spans 6 rounds
                    BoardState.Fresh(new BoardObjective(1))));

            Assert.Throws<System.ArgumentException>(
                () => new SeasonState(
                    0UL, 0, 10, FourClubs, fixtures,
                    LeagueTable.Empty(FourClubs),
                    default,                           // RoundCount 0
                    BoardState.Fresh(new BoardObjective(1))));
        }

        /// <summary>
        /// Two seasons created from identical inputs are field-identical — the FR-SN-030 shape at the
        /// value-type level (the full two-run season lock lands with the T2 loop).
        /// </summary>
        [Test]
        public void CreateNew_TwiceWithSameInputs_IsFieldIdentical()
        {
            Assert.That(NewSeason().FieldsEqual(NewSeason()), Is.True);
        }
    }

    [TestFixture]
    public sealed class SeasonViewModelTests
    {
        private static readonly int[] FourClubs = { 10, 11, 12, 13 };

        private static SeasonState NewSeason() =>
            SeasonState.CreateNew(
                FourClubs, 10, SeasonLoopConstants.IDENTITY_PERMUTATION_SEED,
                new BoardObjective(2), firstRoundDay: 1, daysBetweenRounds: 7);

        [Test]
        public void From_ProjectsTableCalendarAndBoard()
        {
            SeasonState state = NewSeason();
            state.ApplyResult(new MatchResult(10, 11, 3, 0, 0, 0u));

            SeasonViewModel view = state.View();

            Assert.That(view.ManagedClubId, Is.EqualTo(10));
            Assert.That(view.Table.Count, Is.EqualTo(4));
            Assert.That(view.Table[0].ClubId, Is.EqualTo(10), "the winner tops the ordered table");
            Assert.That(view.ManagedClubPosition, Is.EqualTo(1));
            Assert.That(view.ObjectiveTargetPosition, Is.EqualTo(2));
            Assert.That(view.IsOnTrack, Is.True, "1st meets a top-2 objective");
            Assert.That(view.RoundCount, Is.EqualTo(FixtureScheduler.RoundCount(4)));
            Assert.That(view.NextRoundIndex, Is.EqualTo(0));
            Assert.That(view.IsSeasonComplete, Is.False);
            Assert.That(view.Fixtures.Count, Is.EqualTo(12));
        }

        /// <summary>
        /// FR-SN-033 observer-neutrality: building and reading a view leaves the season state
        /// field-identical.
        /// </summary>
        [Test]
        public void From_IsObserverNeutral()
        {
            SeasonState state = NewSeason();
            state.ApplyResult(new MatchResult(12, 13, 1, 1, 0, 0u));
            SeasonState before = state.Clone();

            SeasonViewModel view = state.View();
            _ = view.Table;
            _ = view.Fixtures;
            _ = view.IsOnTrack;
            _ = state.View();

            Assert.That(state.FieldsEqual(before), Is.True,
                "reading the view model must not perturb season state");
        }

        /// <summary>The view is a snapshot — later season mutation does not reach a handed-out view.</summary>
        [Test]
        public void View_IsASnapshotNotALiveWindow()
        {
            SeasonState state = NewSeason();
            SeasonViewModel view = state.View();

            state.ApplyResult(new MatchResult(10, 11, 5, 0, 0, 0u));
            state.MarkFixturePlayed(0, 5, 0);

            Assert.That(view.Table[0].Played, Is.EqualTo(0),
                "the previously taken view must still show the pre-result table");
            Assert.That(view.Fixtures[0].Played, Is.False);
        }

        [Test]
        public void From_NullState_Throws()
        {
            Assert.Throws<System.ArgumentNullException>(() => SeasonViewModel.From(null));
        }
    }

    [TestFixture]
    public sealed class SeasonStateCouplingTests
    {
        [Test]
        public void SeasonState_InstanceFieldCount_MatchesFieldsEqualSet()
        {
            // Mechanical coupling guard, the PassExecutorStateTests.cs:348 / ShotExecutorStateTests.cs:376
            // analogue. FieldsEqual is the equality oracle the T1 codec round-trip (FR-SN-022) and the T2
            // two-run determinism lock (FR-SN-030) assert against. A field added here but omitted from
            // BOTH the codec and FieldsEqual makes the round-trip pass while the save silently drops it —
            // invisible in-process, surfacing only as a corrupted season after a reload. This count trips
            // first. (10 = _clubIds + _fixtures + _pastSeasons + the seven auto-property backing fields: Seed,
            // SeasonNumber, ManagedClubId, Table, Calendar, Board and PastSeasons, the read-only view of _pastSeasons.)
            int fieldCount = typeof(SeasonState)
                .GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .Length;

            Assert.AreEqual(10, fieldCount,
                "SeasonState instance field count changed. If you added serialized season state, extend " +
                "FieldsEqual + Clone + the T1 SeasonStateCodec, then update this count.");
        }

        // SeasonState.FieldsEqual does not compare SeasonState's own fields structurally — it reaches
        // INTO the aggregates (Board.JobSecurityPerMille, Board.Objective.TargetPositionOrBetter, the
        // four Fixture columns inline) and delegates to SeasonCalendar.FieldsEqual and
        // LeagueTable.FieldsEqual (which hand-enumerates nine LeagueTableRow columns). So the guard above
        // is necessary but NOT sufficient: a column added to any aggregate leaves SeasonState's own count
        // unchanged, the guard stays green, FieldsEqual silently ignores the column, and the FR-SN-022
        // round-trip passes while the codec drops it. Every traversed type needs its own count.
        [TestCase(typeof(LeagueTableRow), 9)]
        [TestCase(typeof(Fixture), 6)]
        [TestCase(typeof(SeasonRecord), 3)]
        [TestCase(typeof(SeasonCalendar), 2)]
        [TestCase(typeof(BoardState), 2)]
        [TestCase(typeof(BoardObjective), 1)]
        public void AggregateValueType_InstanceFieldCount_MatchesFieldsEqualTraversal(
            System.Type type, int expectedFieldCount)
        {
            int fieldCount = type
                .GetFields(System.Reflection.BindingFlags.Public |
                           System.Reflection.BindingFlags.NonPublic |
                           System.Reflection.BindingFlags.Instance)
                .Length;

            Assert.AreEqual(expectedFieldCount, fieldCount,
                $"{type.Name} instance field count changed. SeasonState.FieldsEqual traverses this type, " +
                "so a new field must be added to the traversal (and to the T1 codec) or it will be " +
                "silently dropped by a round-trip that still passes. Then update this count.");
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                     |
// | 1.0     | 2026-07-25 | —      | Initial suite (#30 T0): calendar/KD-4 invariant, board,   |
// |         |            |        | match result, fixture, SeasonState coherence + aliasing,  |
// |         |            |        | and SeasonViewModel observer-neutrality locks.            |
// | 1.1     | 2026-07-25 | —      | AR pass 3: added the SeasonState instance-field-count     |
// |         |            |        | coupling guard (FieldsEqual/Clone/T1-codec omission lock).|
// | 1.2     | 2026-07-25 | —      | AR pass 4: v1.1's guard covered SeasonState only, but    |
// |         |            |        | FieldsEqual traverses five aggregate value types — added |
// |         |            |        | counts for LeagueTableRow/Fixture/SeasonCalendar/Board-  |
// |         |            |        | State/BoardObjective (sibling-drift, PM AR-7 M-1 class).  |
// | 1.3     | 2026-07-25 | —      | #30 T1 AR pass 1: + BeginNextSeason_RejectsCalendarMapping|
// |         |            |        | NoRounds — the roll's coverage check is vacuous on an     |
// |         |            |        | empty schedule, so the zero-round guard is mirrored there.|
// | 1.4     | 2026-09-08 | —      | Regression coverage for invalid club ids and observed board positions. |
// | 1.5     | 2026-09-08 | —      | Regression coverage for default board-objective rejection. |
// | 1.6     | 2026-12-30 | —      | ERR-030-062: scores on played fixtures. |
// | 1.7     | 2026-12-31 | —      | FR-SN-036: finished seasons are kept, limited, ordered and copied. |
// | 1.8     | 2026-12-31 | —      | ERR-030-064: finished seasons need every result and the career's clubs. |
#endregion
