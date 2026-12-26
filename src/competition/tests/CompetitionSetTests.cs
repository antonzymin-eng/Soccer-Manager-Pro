// File:     src/competition/tests/CompetitionSetTests.cs
// Created:  2026-12-22
// Modified: 2026-12-24 (#43 T2 review, ERR-043-005)
// Prior-Modified: 2026-12-23 (#43 T2 round-robin foundation)
// Prior-Modified: 2026-12-22 (#43 T1 review, ERR-043-003)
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

        [TestCase(21, 0)]  // second competition id overlaps the league binding
        [TestCase(25, 1)]  // second competition has a knockout format
        [TestCase(34, 5)]  // second entrant duplicates the first
        [TestCase(54, 2)]  // noncanonical played flag
        [TestCase(54, 1)]  // played fixture is missing from the standings
        public void DivisionCodecRejectsIncoherentRecords(int offset, byte value)
        {
            byte[] bytes = CompetitionSaveCodec.Encode(new CompetitionSet(UnplayedTwoClubDivision()));
            Assert.AreEqual(2, bytes[4], "A second division uses its own block version.");
            Assert.AreNotEqual(value, bytes[offset]);
            bytes[offset] = value;

            Assert.Throws<InvalidDataException>(() => CompetitionSaveCodec.Decode(bytes));
        }

        /// <summary>Every truncated length and one extra byte are refused as invalid data.</summary>
        [Test]
        public void DivisionCodecRejectsEveryTruncationAndTrailingBytes()
        {
            byte[] bytes = CompetitionSaveCodec.Encode(new CompetitionSet(UnplayedTwoClubDivision()));
            for (int length = 0; length < bytes.Length; length++)
            {
                var truncated = new byte[length];
                Array.Copy(bytes, truncated, length);
                Assert.Throws<InvalidDataException>(() => CompetitionSaveCodec.Decode(truncated),
                    $"length {length}");
            }

            var padded = new byte[bytes.Length + 1];
            Array.Copy(bytes, padded, bytes.Length);
            Assert.Throws<InvalidDataException>(() => CompetitionSaveCodec.Decode(padded));
        }

        /// <summary>Counts beyond the remaining bytes are refused before any allocation.</summary>
        [TestCase(26)] // entrant count
        [TestCase(38)] // fixture count
        [TestCase(68)] // standings count
        public void DivisionCodecRejectsOversizeCounts(int countOffset)
        {
            byte[] bytes = CompetitionSaveCodec.Encode(new CompetitionSet(UnplayedTwoClubDivision()));
            Assert.AreEqual(2, bytes[countOffset], "The offset must name a two-element count.");
            for (int i = 0; i < sizeof(uint); i++)
            {
                bytes[countOffset + i] = 0xFF;
            }

            var error = Assert.Throws<InvalidDataException>(() => CompetitionSaveCodec.Decode(bytes));
            StringAssert.Contains("4294967295", error.Message);
        }

        /// <summary>Goal totals no set of scores could produce are refused, mirrored for both clubs.</summary>
        [TestCase(1, 0, 0, 0, 1, false)] // won, but lost 0-1
        [TestCase(1, 0, 0, 1, 1, false)] // won, but level on goals
        [TestCase(0, 1, 0, 1, 0, false)] // drew, but won 1-0
        [TestCase(0, 0, 1, 1, 1, false)] // lost, but level on goals
        [TestCase(1, 0, 0, 1, 0, true)]
        [TestCase(0, 1, 0, 2, 2, true)]
        [TestCase(0, 0, 1, 1, 3, true)]
        public void DivisionStandingsMustAgreeWithTheirGoals(
            int won, int drawn, int lost, int goalsFor, int goalsAgainst, bool isPossible)
        {
            var row = new RoundRobinStandingRecord(5, 1, won, drawn, lost,
                goalsFor, goalsAgainst, goalsFor - goalsAgainst, won * 3 + drawn);
            var opponent = new RoundRobinStandingRecord(9, 1, lost, drawn, won,
                goalsAgainst, goalsFor, goalsAgainst - goalsFor, lost * 3 + drawn);
            var fixtures = new[]
            {
                new RoundRobinFixtureRecord(1, 0, 5, 9, true),
                new RoundRobinFixtureRecord(1, 1, 9, 5, false)
            };

            TestDelegate build = () => new RoundRobinDivision(1, new[] { 5, 9 }, fixtures, new[] { row, opponent });
            if (isPossible)
            {
                Assert.DoesNotThrow(build);
            }
            else
            {
                Assert.Throws<ArgumentException>(build);
            }
        }

        /// <summary>A saved 0-1 loss relabelled as a win keeps every total balanced and is still refused.</summary>
        [Test]
        public void DivisionCodecRejectsASwappedResult()
        {
            var division = new RoundRobinDivision(1, new[] { 5, 9 }, new[]
            {
                new RoundRobinFixtureRecord(1, 0, 5, 9, true),
                new RoundRobinFixtureRecord(1, 1, 9, 5, false)
            }, new[]
            {
                new RoundRobinStandingRecord(5, 1, 0, 0, 1, 0, 1, -1, 0),
                new RoundRobinStandingRecord(9, 1, 1, 0, 0, 1, 0, 1, 3)
            });
            byte[] bytes = CompetitionSaveCodec.Encode(new CompetitionSet(division));
            Assert.DoesNotThrow(() => CompetitionSaveCodec.Decode(bytes));
            bytes[80] = 1;  // club 5 won
            bytes[88] = 0;  // club 5 lost
            bytes[116] = 0; // club 9 won
            bytes[124] = 1; // club 9 lost

            var error = Assert.Throws<InvalidDataException>(() => CompetitionSaveCodec.Decode(bytes));
            StringAssert.Contains("Club 5 cannot have 1 wins", error.Message);
        }

        /// <summary>
        /// Two completed fixtures between four clubs with no other matches. Every row is possible alone and
        /// the totals balance, so only a comparison within each fixture finds the contradiction.
        /// </summary>
        [TestCase(1, 0, 0, 1, 1, 0, 0, 1, true)]  // 5 beat 9 and 12 beat 20, both 1-0
        [TestCase(1, 0, 1, 0, 0, 1, 0, 1, false)] // 5 and 9 both won 1-0; 12 and 20 both lost
        [TestCase(0, 1, 0, 1, 1, 0, 1, 0, false)] // the same with the fixtures exchanged
        [TestCase(1, 0, 0, 2, 2, 0, 0, 1, false)] // results agree but the scores do not
        public void ClubsWithOneSharedMatchMustAgreeOnIt(
            int goalsFor5, int goalsAgainst5, int goalsFor9, int goalsAgainst9,
            int goalsFor12, int goalsAgainst12, int goalsFor20, int goalsAgainst20, bool isCoherent)
        {
            var fixtures = new[]
            {
                new RoundRobinFixtureRecord(1, 0, 5, 9, true),
                new RoundRobinFixtureRecord(1, 0, 20, 12, true),
                new RoundRobinFixtureRecord(1, 1, 5, 12, false),
                new RoundRobinFixtureRecord(1, 1, 9, 20, false),
                new RoundRobinFixtureRecord(1, 2, 5, 20, false),
                new RoundRobinFixtureRecord(1, 2, 12, 9, false),
                new RoundRobinFixtureRecord(1, 3, 9, 5, false),
                new RoundRobinFixtureRecord(1, 3, 12, 20, false),
                new RoundRobinFixtureRecord(1, 4, 12, 5, false),
                new RoundRobinFixtureRecord(1, 4, 20, 9, false),
                new RoundRobinFixtureRecord(1, 5, 20, 5, false),
                new RoundRobinFixtureRecord(1, 5, 9, 12, false)
            };
            var standings = new[]
            {
                OneMatchRow(5, goalsFor5, goalsAgainst5), OneMatchRow(9, goalsFor9, goalsAgainst9),
                OneMatchRow(12, goalsFor12, goalsAgainst12), OneMatchRow(20, goalsFor20, goalsAgainst20)
            };

            TestDelegate build = () => new RoundRobinDivision(1, new[] { 5, 9, 12, 20 }, fixtures, standings);
            if (isCoherent)
            {
                Assert.DoesNotThrow(build);
            }
            else
            {
                StringAssert.Contains("disagree about their only match", Assert.Throws<ArgumentException>(build).Message);
            }
        }

        private static RoundRobinStandingRecord OneMatchRow(int clubId, int goalsFor, int goalsAgainst)
        {
            int won = goalsFor > goalsAgainst ? 1 : 0;
            int drawn = goalsFor == goalsAgainst ? 1 : 0;
            return new RoundRobinStandingRecord(clubId, 1, won, drawn, 1 - won - drawn,
                goalsFor, goalsAgainst, goalsFor - goalsAgainst, won * 3 + drawn);
        }

        private static RoundRobinDivision UnplayedTwoClubDivision()
        {
            return new RoundRobinDivision(1, new[] { 5, 9 }, new[]
            {
                new RoundRobinFixtureRecord(1, 0, 5, 9, false),
                new RoundRobinFixtureRecord(1, 1, 9, 5, false)
            }, new[]
            {
                new RoundRobinStandingRecord(5, 0, 0, 0, 0, 0, 0, 0, 0),
                new RoundRobinStandingRecord(9, 0, 0, 0, 0, 0, 0, 0, 0)
            });
        }

        [Test]
        public void PromotionRelegationReproducesTheWorkedSwapWithoutMutatingInputs()
        {
            var upper = new[] { 0, 1, 3, 4, 5, 6, 7, 8, 10, 11, 19, 2 };
            var lower = new[] { 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 41 };
            var upperOrder = new[] { 0, 1, 3, 4, 5, 6, 7, 10, 11, 8, 2, 19 };
            var lowerOrder = new[] { 30, 27, 41, 20, 21, 22, 23, 24, 25, 26, 28, 29 };

            var result = PromotionRelegation.Apply(upper, lower, upperOrder, lowerOrder, 3, 3);
            var repeated = PromotionRelegation.Apply(upper, lower, upperOrder, lowerOrder, 3, 3);

            CollectionAssert.AreEqual(new[] { 0, 1, 3, 4, 5, 6, 7, 10, 11, 27, 30, 41 }, result.Upper);
            CollectionAssert.AreEqual(new[] { 2, 8, 19, 20, 21, 22, 23, 24, 25, 26, 28, 29 }, result.Lower);
            CollectionAssert.AreEqual(result.Upper, repeated.Upper);
            CollectionAssert.AreEqual(result.Lower, repeated.Lower);
            Assert.AreEqual(2, upper[11]);
            Assert.AreEqual(41, lower[11]);
        }

        [Test]
        public void PromotionRelegationForOneDivisionRetainsEveryClub()
        {
            var result = PromotionRelegation.Apply(new[] { 1, 2, 3 }, Array.Empty<int>(),
                new[] { 3, 1, 2 }, Array.Empty<int>(), 3, 3);

            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, result.Upper);
            Assert.IsEmpty(result.Lower);
        }

        [Test]
        public void PromotionRelegationRejectsOverlappingAndMismatchedTables()
        {
            Assert.Throws<ArgumentException>(() => PromotionRelegation.Apply(
                new[] { 1, 2 }, new[] { 2, 3 }, new[] { 1, 2 }, new[] { 3, 2 }, 1, 1));
            Assert.Throws<ArgumentException>(() => PromotionRelegation.Apply(
                new[] { 1, 2 }, new[] { 3, 4 }, new[] { 1, 2 }, new[] { 3, 3 }, 1, 1));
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
// | 1.3 | 2026-12-23 | — | Lock the T2 membership transform and malformed division records. |
// | 1.4 | 2026-12-24 | — | Lock division framing guards and goal-total coherence (ERR-043-005). |
// | 1.5 | 2026-12-24 | — | Lock agreement between clubs whose only match was against each other (ERR-043-005). |
#endregion
