// File:     src/client-app/CareerHomeSource.cs
// Created:  2026-10-18
// Modified: 2026-12-31 (season days; both clubs' places after a match)
// Modified (prior): 2026-12-31 (past seasons, league places and headlines on Fixtures)
// Modified (prior): 2026-12-30 (scores from the saved season; form latest first)
// Modified (prior): 2026-12-30 (recent form for each club)
// Modified (prior): 2026-11-19
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P7 (Career Home), UI / Client Framework
//           #38 §3.1 (FR-UI-002/006/007/008), Season & Competition Loop #30 FR-SN-033, Injuries &
//           Medical #41 FR-MD-023, Code Standards #20
// Purpose:  Career Home's view-model source: a pure read of the active career, cached on the session's
//           revision so a per-frame poll allocates nothing between operations.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using TacticalDirector.PlayerDatabase;
using TacticalDirector.SeasonSave;
using TacticalDirector.UiFramework;

namespace TacticalDirector.ClientApp
{
    /// <summary>
    /// Projects <see cref="CareerHomeViewModel"/> from the career in a <see cref="CareerSessionHolder"/>
    /// (§5-P7). Reading never mutates (FR-UI-006): every value comes from #30's read surface
    /// (<see cref="SeasonLoop.State"/>, <see cref="SeasonLoop.CurrentWorldDay"/>), #41's availability
    /// read, and the session's own change record.
    /// <para>
    /// <b>Allocation.</b> A fresh projection allocates (table, fixtures, and scores). It is rebuilt when the
    /// active session, its <see cref="CareerSession.Revision"/>, or its busy state changes. Otherwise <see cref="Project"/>
    /// returns the cached value. #30 has no other writer than the session (FR-SN-032), so the revision
    /// is a complete change signal.
    /// </para>
    /// </summary>
    public sealed class CareerHomeSource : IViewModelSource<CareerHomeViewModel>
    {
        private static readonly ReadOnlyCollection<CareerFixtureResult> EMPTY_RESULTS =
            Array.AsReadOnly(Array.Empty<CareerFixtureResult>());

        private static readonly ReadOnlyCollection<CareerPastSeason> NO_SEASONS =
            Array.AsReadOnly(Array.Empty<CareerPastSeason>());

        private readonly CareerSessionHolder _holder;
        private CareerSession _cachedSession;
        private int _cachedRevision;
        private bool _cachedBusy;
        private CareerHomeViewModel _cached;

        /// <summary>Creates the source over the client's career holder.</summary>
        /// <exception cref="ArgumentNullException"><paramref name="holder"/> is null.</exception>
        public CareerHomeSource(CareerSessionHolder holder)
        {
            _holder = holder ?? throw new ArgumentNullException(nameof(holder));
        }

        /// <inheritdoc />
        public CareerHomeViewModel Project()
        {
            CareerSession session = _holder.Current;
            if (session == null)
            {
                _cachedSession = null;
                return default;
            }

            if (!ReferenceEquals(session, _cachedSession) || session.Revision != _cachedRevision || session.IsBusy != _cachedBusy)
            {
                // Finished seasons change only at a roll, so the other operations keep the projected ones.
                bool isSameHistory = _cached.HasCareer && ReferenceEquals(session, _cachedSession) &&
                    _cached.SeasonNumber == session.Loop.State.SeasonNumber;
                _cached = Build(session, isSameHistory ? _cached.PastSeasons : ProjectPastSeasons(session));
                _cachedSession = session;
                _cachedRevision = session.Revision;
                _cachedBusy = session.IsBusy;
            }

            return _cached;
        }

        private static CareerHomeViewModel Build(CareerSession session, ReadOnlyCollection<CareerPastSeason> pastSeasons)
        {
            SeasonLoop loop = session.Loop;
            SeasonState state = loop.State;
            SeasonCalendar calendar = state.Calendar;
            int managed = state.ManagedClubId;

            ReadOnlyCollection<LeagueTableRow> table = state.TableOrdered();
            var names = new string[table.Count];
            for (int i = 0; i < names.Length; i++)
            {
                names[i] = session.ClubName(table[i].ClubId);
            }

            ReadOnlyCollection<CareerFixtureView> fixtures = ProjectFixtures(session, state.Fixtures, calendar, out _);
            bool hasNext = false;
            CareerFixtureView next = default;
            for (int i = 0; i < fixtures.Count && !hasNext; i++)
            {
                if (fixtures[i].RoundIndex == calendar.NextRoundIndex && !fixtures[i].IsPlayed)
                {
                    hasNext = true;
                    next = fixtures[i];
                }
            }

            CareerChange change = session.LastChange;
            int position = state.PositionOf(managed);
            BoardState board = state.Board;

            return new CareerHomeViewModel(
                managed,
                session.ManagedClubName,
                state.SeasonNumber,
                loop.CurrentWorldDay,
                calendar.NextRoundIndex,
                calendar.RoundCount,
                position,
                state.TableRow(managed),
                board.Objective.TargetPositionOrBetter,
                board.IsOnTrack(position),
                board.JobSecurityPerMille,
                CountInjured(loop, managed),
                hasNext,
                next.OpponentId,
                next.OpponentName,
                next.IsHome,
                calendar.NextRoundIndex,
                next.WorldDay,
                CareerProgress.DaysUntilNextMatchday(loop),
                CareerProgress.NextAction(loop),
                session.IsBusy,
                in change,
                session.LastAutosaveError,
                table,
                new ReadOnlyCollection<string>(names),
                ProjectForm(table, state),
                ProjectRoundResults(session.League, state),
                fixtures,
                pastSeasons,
                calendar);
        }

        private static ReadOnlyCollection<CareerPastSeason> ProjectPastSeasons(CareerSession session)
        {
            ReadOnlyCollection<SeasonRecord> records = session.Loop.State.PastSeasons;
            if (records.Count == 0)
            {
                return NO_SEASONS;
            }

            var seasons = new CareerPastSeason[records.Count];
            for (int i = 0; i < seasons.Length; i++)
            {
                ReadOnlyCollection<CareerFixtureView> fixtures =
                    ProjectFixtures(session, records[i].Fixtures, records[i].Calendar, out LeagueTable table);
                ReadOnlyCollection<LeagueTableRow> rows = table.OrderedView();
                var order = new int[rows.Count];
                for (int row = 0; row < order.Length; row++)
                {
                    order[row] = rows[row].ClubId;
                }

                SeasonCalendar calendar = records[i].Calendar;
                seasons[i] = new CareerPastSeason(records[i].SeasonNumber, calendar.DayOfRound(0),
                    calendar.DayOfRound(calendar.RoundCount - 1), fixtures, order);
            }

            return Array.AsReadOnly(seasons);
        }

        // One season's matches of the managed club in round order. The table is replayed from the scores round by
        // round, so that each match knows where it left the club; it ends as the season's table.
        private static ReadOnlyCollection<CareerFixtureView> ProjectFixtures(CareerSession session,
            ReadOnlyCollection<Fixture> season, SeasonCalendar calendar, out LeagueTable table)
        {
            int managed = session.Loop.State.ManagedClubId;
            var rounds = new List<Fixture>(season);
            rounds.Sort(static (left, right) => left.RoundIndex.CompareTo(right.RoundIndex));
            var clubs = new SortedSet<int>();
            foreach (Fixture fixture in rounds)
            {
                clubs.Add(fixture.HomeClubId);
                clubs.Add(fixture.AwayClubId);
            }

            var ids = new int[clubs.Count];
            clubs.CopyTo(ids);
            table = LeagueTable.Empty(ids);
            var fixtures = new List<CareerFixtureView>(calendar.RoundCount);
            for (int first = 0, end; first < rounds.Count; first = end)
            {
                for (end = first; end < rounds.Count && rounds[end].RoundIndex == rounds[first].RoundIndex; end++)
                {
                    if (rounds[end].Played)
                    {
                        table.ApplyResult(ResultOf(rounds[end], calendar));
                    }
                }

                for (int i = first; i < end; i++)
                {
                    Fixture fixture = rounds[i];
                    if (!fixture.Involves(managed))
                    {
                        continue;
                    }

                    bool isHome = fixture.HomeClubId == managed;
                    int opponent = isHome ? fixture.AwayClubId : fixture.HomeClubId;
                    fixtures.Add(new CareerFixtureView(fixture.RoundIndex, calendar.DayOfRound(fixture.RoundIndex),
                        opponent, session.ClubName(opponent), isHome, fixture.Played,
                        fixture.Played ? ResultOf(in fixture, calendar) : default,
                        fixture.Played ? table.PositionOf(managed) : 0,
                        fixture.Played ? table.PositionOf(opponent) : 0));
                }
            }

            return fixtures.AsReadOnly();
        }

        private static MatchResult ResultOf(in Fixture fixture, SeasonCalendar calendar) =>
            new MatchResult(fixture.HomeClubId, fixture.AwayClubId, fixture.HomeGoals, fixture.AwayGoals,
                fixture.RoundIndex, calendar.DayOfRound(fixture.RoundIndex));

        // The latest completed round comes first. The unfinished round, if any, is not counted.
        private static ReadOnlyCollection<ReadOnlyCollection<CareerFormMark>> ProjectForm(
            ReadOnlyCollection<LeagueTableRow> table, SeasonState state)
        {
            int played = state.Calendar.NextRoundIndex;
            int rounds = Math.Min(played, ClientAppConstants.FORM_MATCH_COUNT);
            var form = new Dictionary<int, CareerFormMark[]>(table.Count);
            for (int i = 0; i < table.Count; i++)
            {
                form.Add(table[i].ClubId, new CareerFormMark[rounds]);
            }

            for (int i = 0; i < state.FixtureCount; i++)
            {
                Fixture fixture = state.FixtureAt(i);
                int age = played - 1 - fixture.RoundIndex;
                if (!fixture.Played || age < 0 || age >= rounds)
                {
                    continue;
                }

                int difference = fixture.HomeGoals.CompareTo(fixture.AwayGoals);
                form[fixture.HomeClubId][age] = MarkOf(difference);
                form[fixture.AwayClubId][age] = MarkOf(-difference);
            }

            var rows = new ReadOnlyCollection<CareerFormMark>[table.Count];
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i] = Array.AsReadOnly(form[table[i].ClubId]);
            }

            return Array.AsReadOnly(rows);
        }

        private static CareerFormMark MarkOf(int difference) =>
            difference > 0 ? CareerFormMark.Won : difference < 0 ? CareerFormMark.Lost : CareerFormMark.Drawn;

        internal static ReadOnlyCollection<CareerFixtureResult> ProjectRoundResults(League league, SeasonState state)
        {
            // The cursor excludes an unfinished round.
            int round = state.Calendar.NextRoundIndex - 1;
            if (round < 0)
            {
                return EMPTY_RESULTS;
            }

            var results = new List<CareerFixtureResult>(state.ClubCount / 2);
            for (int i = 0; i < state.FixtureCount; i++)
            {
                Fixture fixture = state.FixtureAt(i);
                if (fixture.Played && fixture.RoundIndex == round)
                {
                    results.Add(new CareerFixtureResult(ResultOf(in fixture, state.Calendar),
                        league.ClubAt(fixture.HomeClubId).Name, league.ClubAt(fixture.AwayClubId).Name));
                }
            }

            return results.AsReadOnly();
        }

        private static int CountInjured(SeasonLoop loop, int clubId)
        {
            PlayerCareerStates career = loop.Career;
            if (career == null || loop.Progression == null)
            {
                return 0;
            }

            Squad squad = new ProgressionSquads(loop.Progression).ResolveByClubId(clubId);
            int injured = 0;
            for (int p = 0; p < squad.Count; p++)
            {
                if (!career.IsAvailable(clubId, squad.GetPlayer(p).PlayerId))
                {
                    injured++;
                }
            }

            return injured;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-10-18 | —      | Initial creation (§5-P7): revision-cached Career Home source.  |
// | 1.1     | 2026-11-19 | —      | Project the managed club's dated fixture list and calendar.    |
// | 1.2     | 2026-11-19 | —      | Project scores from the latest completed round.                |
// | 1.3 | 2026-12-30 | — | Recent form from the results this session holds. |
// | 1.4 | 2026-12-30 | — | Form (latest first), round results and fixture scores come from the saved season, so a load keeps them. |
// | 1.5 | 2026-12-31 | — | Finished seasons, and the league place after each match. |
// | 1.6 | 2026-12-31 | — | The first and last round day of finished seasons. |
// | 1.7 | 2026-12-31 | — | PR #607 review: the opponent's place after each match. |
#endregion
