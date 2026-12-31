// File:     src/client-app/CareerHomeViewModel.cs
// Created:  2026-10-18
// Modified: 2026-12-31 (past seasons, league places and headlines on Fixtures)
// Modified (prior): 2026-12-30 (form latest first; last match from the saved season)
// Modified (prior): 2026-12-30 (recent form for each club; what each place leads to)
// Modified (prior): 2026-12-27 (club position lookup and last managed match)
// Modified (prior): 2026-11-19
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P7 (Career Home), ux-detailed-plan.md
//           §7.5 (information hierarchy), ux-experience-architecture.md §5–§7, Season & Competition
//           Loop #30 FR-SN-033 (SeasonViewModel), UI / Client Framework #38 §3.1, Code Standards #20
// Purpose:  The immutable Career Home projection: what changed, what needs attention, what is next,
//           and how to progress — every field read from a LIVE #30/#41 surface, nothing synthesized.

using System;
using System.Collections.ObjectModel;

using TacticalDirector.SeasonSave;

namespace TacticalDirector.ClientApp
{
    /// <summary>
    /// Career Home's view model (§5-P7). Answers ux-detailed-plan §7.5's questions in order:
    /// <b>what changed</b> (<see cref="LastChange"/>), <b>what needs attention</b>
    /// (<see cref="InjuredPlayerCount"/>, <see cref="IsObjectiveOnTrack"/>, <see cref="AutosaveError"/>),
    /// <b>what is next</b> (the next-fixture fields), and <b>how to progress</b>
    /// (<see cref="NextAction"/> / <see cref="IsProgressBlocked"/>). A <c>default</c> value has
    /// <see cref="HasCareer"/> false and <see cref="NextAction"/> <see cref="CareerProgressAction.None"/>.
    /// </summary>
    public readonly struct CareerHomeViewModel
    {
        /// <summary>True when a career is active; every other field is meaningful only then.</summary>
        public readonly bool HasCareer;

        /// <summary>The managed club's id.</summary>
        public readonly int ManagedClubId;

        /// <summary>The managed club's display name.</summary>
        public readonly string ManagedClubName;

        /// <summary>#30's season counter (0 = the career's first season). A display names the season by its years.</summary>
        public readonly int SeasonNumber;

        /// <summary>The current world day.</summary>
        public readonly uint WorldDay;

        /// <summary>Rounds played this season.</summary>
        public readonly int RoundsPlayed;

        /// <summary>Rounds in the season.</summary>
        public readonly int RoundCount;

        /// <summary>The managed club's 1-based league position.</summary>
        public readonly int LeaguePosition;

        /// <summary>The managed club's table row.</summary>
        public readonly LeagueTableRow ManagedRow;

        /// <summary>The board's target ("finish at or above this position").</summary>
        public readonly int ObjectiveTargetPosition;

        /// <summary>True when the current position meets the board objective.</summary>
        public readonly bool IsObjectiveOnTrack;

        /// <summary>Job security, per mille.</summary>
        public readonly int JobSecurityPerMille;

        /// <summary>Managed-club players currently injured (#41 <c>IsAvailable</c> false).</summary>
        public readonly int InjuredPlayerCount;

        /// <summary>True when the next league round has an unplayed fixture for the managed club.</summary>
        public readonly bool HasNextFixture;

        /// <summary>The next opponent's club id (valid when <see cref="HasNextFixture"/>).</summary>
        public readonly int NextOpponentId;

        /// <summary>The next opponent's display name (valid when <see cref="HasNextFixture"/>).</summary>
        public readonly string NextOpponentName;

        /// <summary>True when the managed club is at home in the next fixture.</summary>
        public readonly bool NextFixtureIsHome;

        /// <summary>The next fixture's 0-based round index.</summary>
        public readonly int NextFixtureRoundIndex;

        /// <summary>The next fixture's world day.</summary>
        public readonly uint NextFixtureDay;

        /// <summary>Days until the next matchday (0 on matchday, -1 once the season is complete).</summary>
        public readonly int DaysUntilNextMatchday;

        /// <summary>The single legal progress action.</summary>
        public readonly CareerProgressAction NextAction;

        /// <summary>True while an operation is running — progress is disabled with that reason (§6).</summary>
        public readonly bool IsProgressBlocked;

        /// <summary>The most recent operation.</summary>
        public readonly CareerChange LastChange;

        /// <summary>The last autosave failure's message, or null — persistent until a save succeeds (§7 rule 5).</summary>
        public readonly string AutosaveError;

        /// <summary>The league table in position order.</summary>
        public readonly ReadOnlyCollection<LeagueTableRow> Table;

        /// <summary>Display names parallel to <see cref="Table"/> (row i's club name).</summary>
        public readonly ReadOnlyCollection<string> TableClubNames;

        /// <summary>Recent form parallel to <see cref="Table"/>: up to five completed rounds, latest first.</summary>
        public readonly ReadOnlyCollection<ReadOnlyCollection<CareerFormMark>> TableForm;

        /// <summary>Available scorelines from the latest completed round of the current season, in fixture order.</summary>
        public readonly ReadOnlyCollection<CareerFixtureResult> LatestRoundResults;

        /// <summary>The managed club's dated fixtures in chronological order.</summary>
        public readonly ReadOnlyCollection<CareerFixtureView> Fixtures;

        /// <summary>The career's finished seasons, oldest first (FR-SN-036).</summary>
        public readonly ReadOnlyCollection<CareerPastSeason> PastSeasons;

        /// <summary>The season's world-day schedule, including league rounds when the managed club has a bye.</summary>
        public readonly SeasonCalendar Calendar;

        /// <summary>Constructs a populated view model.</summary>
        /// <exception cref="ArgumentNullException"><paramref name="fixtures"/>, <paramref name="pastSeasons"/> or <paramref name="latestRoundResults"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="calendar"/> has no rounds.</exception>
        public CareerHomeViewModel(
            int managedClubId,
            string managedClubName,
            int seasonNumber,
            uint worldDay,
            int roundsPlayed,
            int roundCount,
            int leaguePosition,
            in LeagueTableRow managedRow,
            int objectiveTargetPosition,
            bool isObjectiveOnTrack,
            int jobSecurityPerMille,
            int injuredPlayerCount,
            bool hasNextFixture,
            int nextOpponentId,
            string nextOpponentName,
            bool nextFixtureIsHome,
            int nextFixtureRoundIndex,
            uint nextFixtureDay,
            int daysUntilNextMatchday,
            CareerProgressAction nextAction,
            bool isProgressBlocked,
            in CareerChange lastChange,
            string autosaveError,
            ReadOnlyCollection<LeagueTableRow> table,
            ReadOnlyCollection<string> tableClubNames,
            ReadOnlyCollection<ReadOnlyCollection<CareerFormMark>> tableForm,
            ReadOnlyCollection<CareerFixtureResult> latestRoundResults,
            ReadOnlyCollection<CareerFixtureView> fixtures,
            ReadOnlyCollection<CareerPastSeason> pastSeasons,
            SeasonCalendar calendar)
        {
            LatestRoundResults = latestRoundResults ?? throw new ArgumentNullException(nameof(latestRoundResults));
            Fixtures = fixtures ?? throw new ArgumentNullException(nameof(fixtures));
            PastSeasons = pastSeasons ?? throw new ArgumentNullException(nameof(pastSeasons));
            if (calendar.RoundCount == 0)
            {
                throw new ArgumentException("A career schedule requires a round calendar.", nameof(calendar));
            }

            Calendar = calendar;
            HasCareer = true;
            ManagedClubId = managedClubId;
            ManagedClubName = managedClubName ?? string.Empty;
            SeasonNumber = seasonNumber;
            WorldDay = worldDay;
            RoundsPlayed = roundsPlayed;
            RoundCount = roundCount;
            LeaguePosition = leaguePosition;
            ManagedRow = managedRow;
            ObjectiveTargetPosition = objectiveTargetPosition;
            IsObjectiveOnTrack = isObjectiveOnTrack;
            JobSecurityPerMille = jobSecurityPerMille;
            InjuredPlayerCount = injuredPlayerCount;
            HasNextFixture = hasNextFixture;
            NextOpponentId = nextOpponentId;
            NextOpponentName = nextOpponentName ?? string.Empty;
            NextFixtureIsHome = nextFixtureIsHome;
            NextFixtureRoundIndex = nextFixtureRoundIndex;
            NextFixtureDay = nextFixtureDay;
            DaysUntilNextMatchday = daysUntilNextMatchday;
            NextAction = nextAction;
            IsProgressBlocked = isProgressBlocked;
            LastChange = lastChange;
            AutosaveError = autosaveError;
            Table = table;
            TableClubNames = tableClubNames;
            TableForm = tableForm;
        }

        // UI publication can mark the retained snapshot busy without reading the live session.
        internal CareerHomeViewModel WithProgressBlocked(bool blocked) => !HasCareer ? default :
            new CareerHomeViewModel(
                ManagedClubId, ManagedClubName, SeasonNumber, WorldDay,
                RoundsPlayed, RoundCount, LeaguePosition, ManagedRow,
                ObjectiveTargetPosition, IsObjectiveOnTrack, JobSecurityPerMille, InjuredPlayerCount,
                HasNextFixture, NextOpponentId, NextOpponentName, NextFixtureIsHome,
                NextFixtureRoundIndex, NextFixtureDay, DaysUntilNextMatchday, NextAction,
                blocked, LastChange, AutosaveError,
                Table, TableClubNames, TableForm, LatestRoundResults, Fixtures, PastSeasons, Calendar);

        /// <summary>True once every round is played (the boundary roll is next).</summary>
        public bool IsSeasonComplete => HasCareer && RoundsPlayed >= RoundCount;

        /// <summary>Index in <see cref="Fixtures"/> of the club's next unplayed fixture, or -1 when none is left.</summary>
        public int NextFixtureIndex
        {
            get
            {
                for (int i = 0; Fixtures != null && i < Fixtures.Count; i++)
                {
                    if (!Fixtures[i].IsPlayed)
                    {
                        return i;
                    }
                }

                return -1;
            }
        }

        /// <summary>The 1-based table position of <paramref name="clubId"/>, or 0 when the table does not list it.</summary>
        public int PositionOf(int clubId)
        {
            for (int i = 0; Table != null && i < Table.Count; i++)
            {
                if (Table[i].ClubId == clubId)
                {
                    return i + 1;
                }
            }

            return 0;
        }

        /// <summary>
        /// The 1-based places of the table that lead to <paramref name="zone"/>. False when the table is too short to
        /// hold every zone.
        /// </summary>
        public bool TryGetZone(CareerTableZone zone, out int first, out int last)
        {
            const int EUROPEAN = ClientAppConstants.TOP_EUROPEAN_CUP_PLACES + ClientAppConstants.OTHER_EUROPEAN_CUP_PLACES;
            const int LOWER = ClientAppConstants.RELEGATION_PLAY_OFF_PLACES + ClientAppConstants.RELEGATION_PLACES;
            int clubs = Table == null ? 0 : Table.Count;
            first = last = 0;
            if (clubs < EUROPEAN + LOWER)
            {
                return false;
            }

            switch (zone)
            {
                case CareerTableZone.TopEuropeanCup:
                    first = 1;
                    last = ClientAppConstants.TOP_EUROPEAN_CUP_PLACES;
                    return true;
                case CareerTableZone.OtherEuropeanCups:
                    first = ClientAppConstants.TOP_EUROPEAN_CUP_PLACES + 1;
                    last = EUROPEAN;
                    return true;
                case CareerTableZone.RelegationPlayOff:
                    first = clubs - LOWER + 1;
                    last = clubs - ClientAppConstants.RELEGATION_PLACES;
                    return true;
                case CareerTableZone.Relegation:
                    first = clubs - ClientAppConstants.RELEGATION_PLACES + 1;
                    last = clubs;
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>What the 1-based <paramref name="place"/> leads to.</summary>
        public CareerTableZone ZoneOf(int place)
        {
            for (CareerTableZone zone = CareerTableZone.TopEuropeanCup; zone <= CareerTableZone.Relegation; zone++)
            {
                if (TryGetZone(zone, out int first, out int last) && place >= first && place <= last)
                {
                    return zone;
                }
            }

            return CareerTableZone.None;
        }

        /// <summary>
        /// The managed club's match in <see cref="LatestRoundResults"/>. False before the season's first round
        /// is complete.
        /// </summary>
        public bool TryGetLastMatch(out CareerFixtureResult match)
        {
            for (int i = 0; LatestRoundResults != null && i < LatestRoundResults.Count; i++)
            {
                MatchResult result = LatestRoundResults[i].Result;
                if (result.HomeClubId == ManagedClubId || result.AwayClubId == ManagedClubId)
                {
                    match = LatestRoundResults[i];
                    return true;
                }
            }

            match = default;
            return false;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-10-18 | —      | Initial creation (§5-P7): the Career Home projection.          |
// | 1.1     | 2026-11-03 | —      | Copy cached Home with the UI operation-blocked flag.           |
// | 1.2     | 2026-11-19 | —      | Require the fixture list and calendar on every active snapshot. |
// | 1.3     | 2026-11-19 | —      | Require round scores and retain them in the busy snapshot.     |
// | 1.4     | 2026-12-27 | —      | Club position lookup and last managed match for the Career Home cards. |
// | 1.5 | 2026-12-30 | — | Recent form for each club in the table, and the places that lead to Europe or relegation. |
// | 1.6 | 2026-12-30 | — | Form is latest first; the last match comes from the saved round alone, so LastResultOpponentName is gone. |
// | 1.7 | 2026-12-31 | — | Finished seasons for the Fixtures page. |
// | 1.8 | 2026-12-31 | — | Comment: the month calendar reads the season calendar. |
#endregion
