// File:     src/competition/CompetitionSaveCodec.cs
// Created:  2026-12-22
// Modified: 2026-12-23 (ERR-043-004 season number)
// Prior-Modified: 2026-12-23 (#43 T2 round-robin foundation)
// Prior-Modified: 2026-12-22 (#43 T1 review, ERR-043-003)
// Prior-Modified: 2026-12-22
// Author:   —
// Spec:     Competition Structure #43 FR-CP-003/012/013/025, Appendix B; Code Standards #20
// Purpose:  Encodes the singleton league binding or the two-division registry.

using System;
using System.IO;

using TacticalDirector.DeterministicSim;

namespace TacticalDirector.Competition
{
    /// <summary>Versioned byte representation of the competition registry.</summary>
    public static class CompetitionSaveCodec
    {
        /// <summary>[DERIVED] Bytes for the competition id, format and entrant count.</summary>
        private const int BINDING_BYTES = sizeof(int) + sizeof(byte) + sizeof(uint);

        /// <summary>[DERIVED] Bytes for magic, version and instance count.</summary>
        private const int HEADER_BYTES = sizeof(uint) * 3;

        /// <summary>[DERIVED] Bytes for round index, club ids and played flag.</summary>
        private const int FIXTURE_BYTES = sizeof(int) * 3 + sizeof(byte);

        /// <summary>[DERIVED] Bytes for the nine standings columns.</summary>
        private const int STANDING_BYTES = sizeof(int) * 9;

        /// <summary>[FIXED] Number of competition entries in the singleton format.</summary>
        private const int LEAGUE_ONLY_COUNT = 1;

        /// <summary>[FIXED] Number of competition entries in the two-division format.</summary>
        private const int TWO_DIVISION_COUNT = 2;

        /// <summary>Writes COMP v1 for the binding and COMP v2 when an additional division is present.</summary>
        public static byte[] Encode(CompetitionSet competitions)
        {
            if (competitions == null)
            {
                throw new ArgumentNullException(nameof(competitions));
            }

            RoundRobinDivision division = competitions.SecondDivision;
            int size = HEADER_BYTES + BINDING_BYTES;
            uint version = CompetitionConstants.COMPETITION_SAVE_FORMAT_VERSION;
            if (division != null)
            {
                version = CompetitionConstants.COMPETITION_DIVISION_SAVE_FORMAT_VERSION;
                size = checked(size + BINDING_BYTES + sizeof(int) + 2 * sizeof(uint)
                    + division.EntrantClubIds.Count * sizeof(int)
                    + division.Fixtures.Count * FIXTURE_BYTES
                    + division.Standings.Count * STANDING_BYTES);
            }

            byte[] bytes = new byte[size];
            int offset = 0;
            CanonicalSerializer.WriteU32(bytes, ref offset, CompetitionConstants.COMPETITION_SAVE_MAGIC);
            CanonicalSerializer.WriteU32(bytes, ref offset, version);
            CanonicalSerializer.WriteU32(bytes, ref offset, (uint)competitions.Count);
            WriteEntry(bytes, ref offset, CompetitionConstants.LEAGUE_COMPETITION_ID, 0);
            if (division != null)
            {
                WriteDivision(bytes, ref offset, division);
            }
            return bytes;
        }

        private static void WriteEntry(byte[] bytes, ref int offset, int competitionId, int entrantCount)
        {
            CanonicalSerializer.WriteI32(bytes, ref offset, competitionId);
            CanonicalSerializer.WriteU8(bytes, ref offset, (byte)CompetitionFormat.RoundRobin);
            CanonicalSerializer.WriteU32(bytes, ref offset, (uint)entrantCount);
        }

        private static void WriteDivision(byte[] bytes, ref int offset, RoundRobinDivision division)
        {
            WriteEntry(bytes, ref offset, division.CompetitionId, division.EntrantClubIds.Count);
            foreach (int clubId in division.EntrantClubIds)
            {
                CanonicalSerializer.WriteI32(bytes, ref offset, clubId);
            }

            CanonicalSerializer.WriteI32(bytes, ref offset, division.SeasonNumber);
            CanonicalSerializer.WriteU32(bytes, ref offset, (uint)division.Fixtures.Count);
            foreach (RoundRobinFixtureRecord fixture in division.Fixtures)
            {
                CanonicalSerializer.WriteI32(bytes, ref offset, fixture.RoundIndex);
                CanonicalSerializer.WriteI32(bytes, ref offset, fixture.HomeClubId);
                CanonicalSerializer.WriteI32(bytes, ref offset, fixture.AwayClubId);
                CanonicalSerializer.WriteU8(bytes, ref offset, fixture.Played ? (byte)1 : (byte)0);
            }

            CanonicalSerializer.WriteU32(bytes, ref offset, (uint)division.Standings.Count);
            foreach (RoundRobinStandingRecord row in division.Standings)
            {
                CanonicalSerializer.WriteI32(bytes, ref offset, row.ClubId);
                CanonicalSerializer.WriteI32(bytes, ref offset, row.Played);
                CanonicalSerializer.WriteI32(bytes, ref offset, row.Won);
                CanonicalSerializer.WriteI32(bytes, ref offset, row.Drawn);
                CanonicalSerializer.WriteI32(bytes, ref offset, row.Lost);
                CanonicalSerializer.WriteI32(bytes, ref offset, row.GoalsFor);
                CanonicalSerializer.WriteI32(bytes, ref offset, row.GoalsAgainst);
                CanonicalSerializer.WriteI32(bytes, ref offset, row.GoalDifference);
                CanonicalSerializer.WriteI32(bytes, ref offset, row.Points);
            }
        }

        /// <summary>Validates and restores either supported COMP layout.</summary>
        public static CompetitionSet Decode(byte[] bytes)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }

            int offset = 0;
            if (bytes.Length < HEADER_BYTES)
            {
                throw new InvalidDataException($"Competition save header requires {HEADER_BYTES} bytes, found {bytes.Length}.");
            }

            uint magic = CanonicalSerializer.ReadU32(bytes, ref offset);
            if (magic != CompetitionConstants.COMPETITION_SAVE_MAGIC)
            {
                throw new InvalidDataException($"Competition save format identifier 0x{magic:X8} is invalid. Expected COMP.");
            }

            uint version = CanonicalSerializer.ReadU32(bytes, ref offset);
            bool hasDivision = version == CompetitionConstants.COMPETITION_DIVISION_SAVE_FORMAT_VERSION;
            if (!hasDivision && version != CompetitionConstants.COMPETITION_SAVE_FORMAT_VERSION)
            {
                throw new InvalidDataException($"Competition save version {version} is unsupported.");
            }

            uint count = CanonicalSerializer.ReadU32(bytes, ref offset);
            int expectedCount = hasDivision ? TWO_DIVISION_COUNT : LEAGUE_ONLY_COUNT;
            if (count != expectedCount)
            {
                throw new InvalidDataException(
                    $"Competition save v{version} requires {expectedCount} competition(s), found {count}.");
            }

            int bindingEnd = HEADER_BYTES + BINDING_BYTES;
            if (bytes.Length < bindingEnd || (!hasDivision && bytes.Length != bindingEnd))
            {
                throw new InvalidDataException(
                    $"Competition save v{version} has an invalid size of {bytes.Length} bytes for its league binding.");
            }

            ReadLeagueBinding(bytes, ref offset);
            return hasDivision ? DecodeAdditionalDivision(bytes, offset) : new CompetitionSet();
        }

        private static void ReadLeagueBinding(byte[] bytes, ref int offset)
        {
            int id = CanonicalSerializer.ReadI32(bytes, ref offset);
            var format = (CompetitionFormat)CanonicalSerializer.ReadU8(bytes, ref offset);
            uint entrants = CanonicalSerializer.ReadU32(bytes, ref offset);
            if (id != CompetitionConstants.LEAGUE_COMPETITION_ID || format != CompetitionFormat.RoundRobin
                || entrants != 0)
            {
                throw new InvalidDataException($"Competition save has invalid league binding " +
                    $"(id {id}, format {(byte)format}, entrants {entrants}).");
            }
        }

        private static CompetitionSet DecodeAdditionalDivision(byte[] bytes, int offset)
        {
            try
            {
                SaveBlobFramingHelpers.Require(offset, BINDING_BYTES, bytes.Length, "Competition save", "division binding");
                int id = CanonicalSerializer.ReadI32(bytes, ref offset);
                byte format = CanonicalSerializer.ReadU8(bytes, ref offset);
                if (id <= CompetitionConstants.LEAGUE_COMPETITION_ID || format != (byte)CompetitionFormat.RoundRobin)
                {
                    throw new InvalidDataException($"Invalid additional division id {id} or format {format}.");
                }

                int entrantCount = SaveBlobFramingHelpers.ReadCount(
                    bytes, ref offset, bytes.Length, sizeof(int), "Competition save", "division entrant");
                var entrants = new int[entrantCount];
                for (int i = 0; i < entrants.Length; i++)
                {
                    entrants[i] = CanonicalSerializer.ReadI32(bytes, ref offset);
                }

                SaveBlobFramingHelpers.Require(offset, sizeof(int), bytes.Length, "Competition save", "division season number");
                int seasonNumber = CanonicalSerializer.ReadI32(bytes, ref offset);
                RoundRobinFixtureRecord[] fixtures = ReadFixtures(bytes, ref offset, id);
                RoundRobinStandingRecord[] standings = ReadStandings(bytes, ref offset);
                if (offset != bytes.Length)
                {
                    throw new InvalidDataException($"Competition save has {bytes.Length - offset} trailing bytes.");
                }

                return new CompetitionSet(new RoundRobinDivision(id, seasonNumber, entrants, fixtures, standings));
            }
            catch (Exception error) when (error is ArgumentException || error is InvalidOperationException)
            {
                throw new InvalidDataException($"Invalid additional division: {error.Message}", error);
            }
        }

        private static RoundRobinFixtureRecord[] ReadFixtures(byte[] bytes, ref int offset, int competitionId)
        {
            int count = SaveBlobFramingHelpers.ReadCount(
                bytes, ref offset, bytes.Length, FIXTURE_BYTES, "Competition save", "division fixture");
            var fixtures = new RoundRobinFixtureRecord[count];
            for (int i = 0; i < fixtures.Length; i++)
            {
                int round = CanonicalSerializer.ReadI32(bytes, ref offset);
                int home = CanonicalSerializer.ReadI32(bytes, ref offset);
                int away = CanonicalSerializer.ReadI32(bytes, ref offset);
                byte played = CanonicalSerializer.ReadU8(bytes, ref offset);
                if (played > 1)
                {
                    throw new InvalidDataException($"Invalid played flag {played} at division fixture {i}.");
                }
                fixtures[i] = new RoundRobinFixtureRecord(competitionId, round, home, away, played == 1);
            }
            return fixtures;
        }

        private static RoundRobinStandingRecord[] ReadStandings(byte[] bytes, ref int offset)
        {
            int count = SaveBlobFramingHelpers.ReadCount(
                bytes, ref offset, bytes.Length, STANDING_BYTES, "Competition save", "division standings row");
            var standings = new RoundRobinStandingRecord[count];
            for (int i = 0; i < standings.Length; i++)
            {
                standings[i] = new RoundRobinStandingRecord(
                    CanonicalSerializer.ReadI32(bytes, ref offset), // club id
                    CanonicalSerializer.ReadI32(bytes, ref offset), // played
                    CanonicalSerializer.ReadI32(bytes, ref offset), // won
                    CanonicalSerializer.ReadI32(bytes, ref offset), // drawn
                    CanonicalSerializer.ReadI32(bytes, ref offset), // lost
                    CanonicalSerializer.ReadI32(bytes, ref offset), // goals for
                    CanonicalSerializer.ReadI32(bytes, ref offset), // goals against
                    CanonicalSerializer.ReadI32(bytes, ref offset), // goal difference
                    CanonicalSerializer.ReadI32(bytes, ref offset)); // points
            }
            return standings;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                            |
// | 1.0     | 2026-12-22 | —      | Adds the versioned league block. |
// | 1.1     | 2026-12-22 | —      | Report malformed block values consistently. |
// | 1.2     | 2026-12-23 | —      | Encode and restore version 2 division snapshots. |
// | 1.3     | 2026-12-23 | —      | Version 2 carries the division's season number (ERR-043-004). |
#endregion
