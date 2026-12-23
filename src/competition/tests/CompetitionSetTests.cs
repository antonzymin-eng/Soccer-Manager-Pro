// File:     src/competition/tests/CompetitionSetTests.cs
// Created:  2026-12-22
// Modified: 2026-12-22 (#43 T1 review, ERR-043-003)
// Prior-Modified: 2026-12-22 (#43 T1)
// Prior-Modified: 2026-12-22
// Author:   —
// Spec:     Competition Structure #43 §5.1 and §5.7; Discipline & Suspensions #44 FR-DC-012
// Purpose:  Locks the league binding, its public ordinals and its discipline partition.

using System;
using System.IO;

using NUnit.Framework;

using TacticalDirector.Discipline;

namespace TacticalDirector.Competition.Tests
{
    /// <summary>Coverage for the draw-free competition registry.</summary>
    public sealed class CompetitionSetTests
    {
        /// <summary>Genesis creates one round-robin binding to the existing season league.</summary>
        [Test]
        public void GenesisContainsOnlyLeagueBinding()
        {
            var competitions = new CompetitionSet();

            Assert.That(competitions.Count, Is.EqualTo(1));
            Competition league = competitions.Get(CompetitionConstants.LEAGUE_COMPETITION_ID);
            Assert.That(league.CompetitionId, Is.Zero);
            Assert.That(league.Format, Is.EqualTo(CompetitionFormat.RoundRobin));
            Assert.That(competitions.At(0).CompetitionId, Is.EqualTo(league.CompetitionId));
            Assert.That(DisciplineConstants.LeagueCompetitionKey, Is.EqualTo(league.CompetitionId));
        }

        /// <summary>Future additions must preserve the existing format encodings.</summary>
        [Test]
        public void FormatOrdinalsAreStable()
        {
            Assert.That((byte)CompetitionFormat.RoundRobin, Is.Zero);
            Assert.That((byte)CompetitionFormat.Knockout, Is.EqualTo(1));
            Assert.That((byte)CompetitionFormat.GroupThenKnockout, Is.EqualTo(2));
        }

        /// <summary>Lookup refuses unassigned ids instead of returning the league.</summary>
        [TestCase(-1)]
        [TestCase(1)]
        public void LookupRejectsUnknownCompetitionId(int competitionId)
        {
            var competitions = new CompetitionSet();

            Assert.Throws<ArgumentOutOfRangeException>(() => competitions.Get(competitionId));
        }

        /// <summary>The bytes contain only the v1 header and the league binding.</summary>
        [Test]
        public void SaveCodec_PreservesTheCanonicalLeagueBinding()
        {
            byte[] expected =
            {
                (byte)'C', (byte)'O', (byte)'M', (byte)'P',
                1, 0, 0, 0, // Format version
                1, 0, 0, 0, // Instance count
                0, 0, 0, 0, // League id
                0,          // RoundRobin
                0, 0, 0, 0  // Entrant count
            };
            byte[] encoded = CompetitionSaveCodec.Encode(new CompetitionSet());

            CollectionAssert.AreEqual(expected, encoded);
            CollectionAssert.AreEqual(expected, CompetitionSaveCodec.Encode(CompetitionSaveCodec.Decode(encoded)));
        }

        /// <summary>Invalid headers and unexpected league metadata are rejected.</summary>
        [TestCase(0)]
        [TestCase(4)]
        [TestCase(12)]
        [TestCase(16)]
        [TestCase(17)]
        public void SaveCodec_RejectsInvalidLeagueBinding(int fieldOffset)
        {
            byte[] bytes = CompetitionSaveCodec.Encode(new CompetitionSet());
            bytes[fieldOffset] ^= 0x80;

            Assert.Throws<InvalidDataException>(() => CompetitionSaveCodec.Decode(bytes));
        }

        /// <summary>The instance count and trailing-byte guard bound the payload.</summary>
        [Test]
        public void SaveCodec_RejectsOversizeCountTruncationAndTrailingBytes()
        {
            byte[] bytes = CompetitionSaveCodec.Encode(new CompetitionSet());
            byte[] padded = new byte[bytes.Length + 1];
            Array.Copy(bytes, padded, bytes.Length);
            Assert.Throws<InvalidDataException>(() => CompetitionSaveCodec.Decode(padded));

            byte[] truncated = new byte[bytes.Length - 1];
            Array.Copy(bytes, truncated, truncated.Length);
            Assert.Throws<InvalidDataException>(() => CompetitionSaveCodec.Decode(truncated));

            bytes[11] = 0x80;
            var invalidCount = Assert.Throws<InvalidDataException>(() => CompetitionSaveCodec.Decode(bytes));
            StringAssert.Contains("2147483649", invalidCount.Message);
        }

        /// <summary>The competition assembly uses the shared serializer and owns its league binding.</summary>
        [Test]
        public void RegistryDoesNotReferenceSeasonAssemblies()
        {
            foreach (var reference in typeof(CompetitionSet).Assembly.GetReferencedAssemblies())
            {
                if (reference.Name.StartsWith("TacticalDirector.", StringComparison.Ordinal))
                {
                    Assert.That(reference.Name, Is.EqualTo("TacticalDirector.DeterministicSim"));
                }
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                            |
// | 1.0     | 2026-12-22 | —      | Checks the T0 registry contract. |
// | 1.1 | 2026-12-22 | — | Allow the shared serializer assembly. |
// | 1.2 | 2026-12-22 | — | Verify unified malformed-data exceptions and count diagnostics. |
#endregion
