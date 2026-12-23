// File:     src/competition/CompetitionSaveCodec.cs
// Created:  2026-12-22
// Modified: 2026-12-22 (#43 T1 review, ERR-043-003)
// Prior-Modified: 2026-12-22
// Author:   —
// Spec:     Competition Structure #43 FR-CP-003/012/013/025, Appendix B; Code Standards #20
// Purpose:  Encodes and validates the independently versioned league binding.

using System;
using System.IO;

using TacticalDirector.DeterministicSim;

namespace TacticalDirector.Competition
{
    /// <summary>Versioned byte representation of the singleton competition registry.</summary>
    public static class CompetitionSaveCodec
    {
        /// <summary>[DERIVED] Bytes for the competition id, format and zero entrant count.</summary>
        private const int BINDING_BYTES = sizeof(int) + sizeof(byte) + sizeof(uint);

        /// <summary>[DERIVED] Bytes for magic, version and instance count.</summary>
        private const int HEADER_BYTES = sizeof(uint) * 3;

        /// <summary>[FIXED] The minimal registry contains only the league binding.</summary>
        private const int LEAGUE_ONLY_COUNT = 1;

        /// <summary>Serializes the registered league binding.</summary>
        public static byte[] Encode(CompetitionSet competitions)
        {
            if (competitions == null)
            {
                throw new ArgumentNullException(nameof(competitions));
            }

            if (competitions.Count != LEAGUE_ONLY_COUNT)
            {
                throw new InvalidOperationException("Competition save v1 requires exactly one competition.");
            }

            Competition league = competitions.At(0);
            byte[] bytes = new byte[HEADER_BYTES + BINDING_BYTES];
            int offset = 0;
            CanonicalSerializer.WriteU32(bytes, ref offset, CompetitionConstants.COMPETITION_SAVE_MAGIC);
            CanonicalSerializer.WriteU32(bytes, ref offset, CompetitionConstants.COMPETITION_SAVE_FORMAT_VERSION);
            CanonicalSerializer.WriteU32(bytes, ref offset, (uint)competitions.Count);
            CanonicalSerializer.WriteI32(bytes, ref offset, league.CompetitionId);
            CanonicalSerializer.WriteU8(bytes, ref offset, (byte)league.Format);
            CanonicalSerializer.WriteU32(bytes, ref offset, 0);
            return bytes;
        }

        /// <summary>Restores a registry after validating every field of the league binding.</summary>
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
            if (version != CompetitionConstants.COMPETITION_SAVE_FORMAT_VERSION)
            {
                throw new InvalidDataException($"Competition save version {version} is unsupported. " +
                    $"Expected {CompetitionConstants.COMPETITION_SAVE_FORMAT_VERSION}.");
            }

            uint count = CanonicalSerializer.ReadU32(bytes, ref offset);
            if (count != LEAGUE_ONLY_COUNT)
            {
                throw new InvalidDataException($"Competition save v1 requires exactly one competition, found {count}.");
            }

            int expectedBytes = HEADER_BYTES + BINDING_BYTES;
            if (bytes.Length != expectedBytes)
            {
                throw new InvalidDataException($"Competition save v1 requires {expectedBytes} bytes, found {bytes.Length}.");
            }

            int id = CanonicalSerializer.ReadI32(bytes, ref offset);
            var format = (CompetitionFormat)CanonicalSerializer.ReadU8(bytes, ref offset);
            uint entrants = CanonicalSerializer.ReadU32(bytes, ref offset);
            if (id != CompetitionConstants.LEAGUE_COMPETITION_ID || format != CompetitionFormat.RoundRobin
                || entrants != 0)
            {
                throw new InvalidDataException($"Competition save has invalid league binding " +
                    $"(id {id}, format {(byte)format}, entrants {entrants}).");
            }

            return new CompetitionSet(new Competition(id, format));
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                            |
// | 1.0     | 2026-12-22 | —      | Adds the versioned league block. |
// | 1.1     | 2026-12-22 | —      | Report malformed block values consistently. |
#endregion
