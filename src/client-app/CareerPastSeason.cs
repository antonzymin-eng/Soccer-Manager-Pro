// File:     src/client-app/CareerPastSeason.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client §5-P7 (Fixtures), Season & Competition Loop #30 FR-SN-036
// Purpose:  A finished season from the managed club's side: its matches and where every club finished.

using System;
using System.Collections.ObjectModel;

namespace TacticalDirector.ClientApp
{
    /// <summary>One finished season as Fixtures shows it.</summary>
    public sealed class CareerPastSeason
    {
        private readonly int[] _finalOrder;

        /// <summary>#30's season counter (0 = the career's first season).</summary>
        public int SeasonNumber { get; }

        /// <summary>The managed club's matches in chronological order.</summary>
        public ReadOnlyCollection<CareerFixtureView> Fixtures { get; }

        /// <summary>The world day of the season's first round.</summary>
        public uint FirstDay { get; }

        /// <summary>The world day of the season's last round.</summary>
        public uint LastDay { get; }

        internal CareerPastSeason(int seasonNumber, uint firstDay, uint lastDay,
            ReadOnlyCollection<CareerFixtureView> fixtures, int[] finalOrder)
        {
            SeasonNumber = seasonNumber;
            FirstDay = firstDay;
            LastDay = lastDay;
            Fixtures = fixtures;
            _finalOrder = finalOrder;
        }

        /// <summary>The 1-based place in which <paramref name="clubId"/> finished, or 0 when it was not in the league.</summary>
        public int FinalPlaceOf(int clubId) => Array.IndexOf(_finalOrder, clubId) + 1;
    }
}

#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-12-31 | — | Finished seasons for the Fixtures page (owner request). |
// | 1.1 | 2026-12-31 | — | The season's first and last round day, which name it by its years. |
#endregion
