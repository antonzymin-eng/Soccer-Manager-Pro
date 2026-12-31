// File:     src/client-app/CareerSlotSummary.cs
// Created:  2026-10-18
// Modified: 2026-12-31 (seasons named by their years)
// Modified (prior): 2026-12-31 (PR #607 review: delete only the confirmed save)
// Modified (prior): 2026-12-31
// Modified (prior): 2026-10-18
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P7 (D-P7-2), Code Standards #20
// Purpose:  One row of the Load Career picker: the slot, its state, and the career facts recorded in its
//           sidecar when it was written — enough to choose a save without decoding it.

using System;

namespace TacticalDirector.ClientApp
{
    /// <summary>
    /// A save slot as the picker shows it (§5-P7). The career facts are meaningful only when
    /// <see cref="State"/> is <see cref="CareerSlotState.Ready"/> or <see cref="CareerSlotState.Incompatible"/>
    /// (both have a readable sidecar); for <see cref="CareerSlotState.Empty"/> and
    /// <see cref="CareerSlotState.Damaged"/> they are zero / empty.
    /// </summary>
    public readonly struct CareerSlotSummary
    {
        /// <summary>The slot this row describes.</summary>
        public readonly CareerSaveSlot Slot;

        /// <summary>The slot's state.</summary>
        public readonly CareerSlotState State;

        /// <summary>
        /// The store-wide write sequence at which this slot was last written (monotonic across every slot
        /// of one store). The highest <see cref="CareerSlotState.Ready"/> sequence is what Continue loads.
        /// </summary>
        public readonly long Sequence;

        /// <summary>The season-save format version the save was written under.</summary>
        public readonly uint SeasonSaveFormatVersion;

        /// <summary>The career's world seed.</summary>
        public readonly ulong WorldSeed;

        /// <summary>The managed club's id.</summary>
        public readonly int ManagedClubId;

        /// <summary>The managed club's display name at the time of writing.</summary>
        public readonly string ManagedClubName;

        /// <summary>#30's season counter (0 = the career's first season).</summary>
        public readonly int SeasonNumber;

        /// <summary>The world day the save was taken on.</summary>
        public readonly uint WorldDay;

        /// <summary>Rounds played in that season when the save was taken.</summary>
        public readonly int RoundsPlayed;

        /// <summary>Rounds in that season.</summary>
        public readonly int RoundCount;

        /// <summary>The managed club's league position (1-based) when the save was taken.</summary>
        public readonly int LeaguePosition;

        /// <summary>
        /// When the save file was last written, in UTC, from the file itself. <c>default</c> when unknown. For display
        /// only: <see cref="Sequence"/> decides which save is the latest.
        /// </summary>
        public readonly DateTime SavedAtUtc;

        /// <summary>The world day of that season's first round (meaningful only when <see cref="HasSeasonDays"/>).</summary>
        public readonly uint SeasonFirstDay;

        /// <summary>The world day of that season's last round (meaningful only when <see cref="HasSeasonDays"/>).</summary>
        public readonly uint SeasonLastDay;

        // The SHA-256 of the save file, or null when there is none or it cannot be read.
        internal readonly string FileDigest;

        /// <summary>Constructs a summary row.</summary>
        public CareerSlotSummary(
            CareerSaveSlot slot,
            CareerSlotState state,
            long sequence,
            uint seasonSaveFormatVersion,
            ulong worldSeed,
            int managedClubId,
            string managedClubName,
            int seasonNumber,
            uint worldDay,
            int roundsPlayed,
            int roundCount,
            int leaguePosition,
            DateTime savedAtUtc = default,
            uint seasonFirstDay = 0,
            uint seasonLastDay = 0,
            string fileDigest = null)
        {
            Slot = slot;
            State = state;
            Sequence = sequence;
            SeasonSaveFormatVersion = seasonSaveFormatVersion;
            WorldSeed = worldSeed;
            ManagedClubId = managedClubId;
            ManagedClubName = managedClubName ?? string.Empty;
            SeasonNumber = seasonNumber;
            WorldDay = worldDay;
            RoundsPlayed = roundsPlayed;
            RoundCount = roundCount;
            LeaguePosition = leaguePosition;
            SavedAtUtc = savedAtUtc;
            SeasonFirstDay = seasonFirstDay;
            SeasonLastDay = seasonLastDay;
            FileDigest = fileDigest;
        }

        /// <summary>
        /// True when the save records its season's days, which name the season by its years. A save written before
        /// December 31, 2026 does not. A season never ends on day 0.
        /// </summary>
        public bool HasSeasonDays => SeasonLastDay > 0;

        /// <summary>A row for a slot with no readable sidecar.</summary>
        public static CareerSlotSummary Without(CareerSaveSlot slot, CareerSlotState state) =>
            new CareerSlotSummary(slot, state, 0, 0, 0, 0, string.Empty, 0, 0, 0, 0, 0);

        internal CareerSlotSummary WithFile(DateTime savedAtUtc, string fileDigest) =>
            new CareerSlotSummary(Slot, State, Sequence, SeasonSaveFormatVersion, WorldSeed, ManagedClubId,
                ManagedClubName, SeasonNumber, WorldDay, RoundsPlayed, RoundCount, LeaguePosition, savedAtUtc,
                SeasonFirstDay, SeasonLastDay, fileDigest);

        /// <summary>
        /// Whether <paramref name="other"/> describes the same save in the same slot, byte for byte. A file time can be
        /// copied with a file, so it proves nothing.
        /// </summary>
        internal bool IsSameSave(in CareerSlotSummary other) => Slot == other.Slot && State == other.State &&
            Sequence == other.Sequence && WorldSeed == other.WorldSeed && ManagedClubId == other.ManagedClubId &&
            FileDigest == other.FileDigest;

        /// <summary>True when the slot can be loaded.</summary>
        public bool IsLoadable => State == CareerSlotState.Ready;
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-10-18 | —      | Initial creation (§5-P7): the picker row.                      |
// | 1.1     | 2026-12-31 | —      | The time the save was written, for display.                    |
// | 1.2     | 2026-12-31 | —      | PR #607 review: compare two reads of a slot.                   |
// | 1.3     | 2026-12-31 | —      | The season's first and last round day, absent in older saves. |
// | 1.4     | 2026-12-31 | —      | PR #607 review: two reads of a slot are compared by the save file's digest, not its time. |
#endregion
