// File:     src/season-save/SeasonRecord.cs
// Created:  2026-12-31
// Modified: 2026-12-31 (every fixture has a result)
// Modified (prior): 2026-12-31
// Author:   —
// Spec:     Season & Competition Loop #30 §2.2 (FR-SN-036), Appendix B, Code Standards #20
// Purpose:  One finished season of a career: its fixtures with their scores and the day of each round.

using System;
using System.Collections.ObjectModel;

namespace TacticalDirector.SeasonSave
{
    /// <summary>
    /// A finished season as the career keeps it (FR-SN-036). It is immutable, so a <see cref="SeasonState"/> and its
    /// clones share it. The final table is not stored, because the scores add up to it.
    /// </summary>
    public sealed class SeasonRecord
    {
        /// <summary>The season's number in the career; 0 is the first.</summary>
        public int SeasonNumber { get; }

        /// <summary>The fixtures of every club, in schedule order.</summary>
        public ReadOnlyCollection<Fixture> Fixtures { get; }

        /// <summary>The day of each round, with every round behind the cursor.</summary>
        public SeasonCalendar Calendar { get; }

        /// <summary>Constructs a record from copies of the arrays.</summary>
        /// <exception cref="ArgumentNullException">An array is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="seasonNumber"/> is negative.</exception>
        /// <exception cref="ArgumentException">
        /// There is no fixture, a fixture has no result or its round has no day, or the days are not in ascending order.
        /// </exception>
        public SeasonRecord(int seasonNumber, Fixture[] fixtures, uint[] roundDays)
        {
            if (fixtures == null) throw new ArgumentNullException(nameof(fixtures));
            if (roundDays == null) throw new ArgumentNullException(nameof(roundDays));
            if (seasonNumber < 0)
                throw new ArgumentOutOfRangeException(nameof(seasonNumber), seasonNumber, "A season number is not negative.");
            if (fixtures.Length == 0)
                throw new ArgumentException("A finished season has at least one fixture.", nameof(fixtures));
            foreach (Fixture fixture in fixtures)
            {
                if (fixture.RoundIndex >= roundDays.Length)
                    throw new ArgumentException($"Round {fixture.RoundIndex} of season {seasonNumber} has no day.", nameof(roundDays));
                if (!fixture.Played)
                    throw new ArgumentException(
                        $"Finished season {seasonNumber} has no result for {fixture.HomeClubId} v {fixture.AwayClubId}.", nameof(fixtures));
            }

            SeasonNumber = seasonNumber;
            Fixtures = Array.AsReadOnly((Fixture[])fixtures.Clone());
            Calendar = SeasonCalendar.Create(roundDays.Length, roundDays);
        }

        /// <summary>Whether every saved field equals <paramref name="other"/>'s.</summary>
        public bool FieldsEqual(SeasonRecord other)
        {
            if (ReferenceEquals(this, other)) return true;
            if (other == null || SeasonNumber != other.SeasonNumber || Fixtures.Count != other.Fixtures.Count ||
                !Calendar.FieldsEqual(other.Calendar))
                return false;
            for (int i = 0; i < Fixtures.Count; i++)
                if (!Fixtures[i].FieldsEqual(other.Fixtures[i])) return false;
            return true;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-31 | —      | FR-SN-036 (owner request): finished seasons stay in the career. |
// | 1.1     | 2026-12-31 | —      | ERR-030-064 (PR #607 review): every fixture of a finished season has a result. |
#endregion
