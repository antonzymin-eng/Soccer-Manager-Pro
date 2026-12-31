// File:     src/season-save/Fixture.cs
// Created:  2026-07-25
// Modified: 2026-12-31 (FR-SN-036: finished seasons)
// Modified (prior): 2026-12-30 (ERR-030-062: the score)
// Modified (prior): 2026-09-08
// Author:   —
// Spec:     Season & Competition Loop #30 §2.2 (data structures); §3.1 (generation); §3.4 (play);
//           Appendix B row 7 (byte layout); Code Standards #20
// Purpose:  One scheduled fixture in the season's serialized schedule (#30 KD-5). The fixture list is
//           the IMMUTABLE schedule; the only thing that changes as a season runs is the Played flag,
//           and the resolved score is recorded on the LeagueTable, never here (§2.2).

namespace TacticalDirector.SeasonSave
{
    /// <summary>
    /// One fixture in the season schedule (#30 §2.2): a round index, the home and away clubs, and, once
    /// it has been resolved, its score.
    /// <para>
    /// <b>Immutability contract (§2.2).</b> The spec calls <c>Fixture</c> a readonly struct whose
    /// <c>Played</c> is "the only mutable-on-play field" — which a readonly struct cannot express
    /// directly. It is resolved here the idiomatic way: the struct stays fully readonly and
    /// <see cref="MarkPlayed"/> returns a NEW value, so the season's fixture array is updated by
    /// slot replacement (<c>fixtures[i] = fixtures[i].MarkPlayed(home, away)</c>) rather than in-place field
    /// mutation. That keeps the §3.4 pseudocode's <c>f.Played := true</c> semantics while preserving
    /// the readonly-struct guarantee that a copy handed to a caller can never be aliased into the
    /// stored schedule (the #30 FR-SN-033 observer-neutrality posture).
    /// </para>
    /// <para>
    /// The score is saved with the fixture (ERR-030-062). <see cref="LeagueTable"/> stays the standings
    /// of record; <see cref="SeasonStateCodec"/> refuses a season whose scores do not add up to it.
    /// </para>
    /// </summary>
    public readonly struct Fixture
    {
        /// <summary>Zero-based round index within the season schedule (first leg rounds
        /// <c>0 .. M-2</c>, second leg offset by <c>M-1</c> — #30 §3.1).</summary>
        public readonly int RoundIndex;

        /// <summary>The home club's <c>ClubId</c>.</summary>
        public readonly int HomeClubId;

        /// <summary>The away club's <c>ClubId</c>.</summary>
        public readonly int AwayClubId;

        /// <summary>True once this fixture has been resolved and applied to the table (#30 §3.4).</summary>
        public readonly bool Played;

        /// <summary>Goals scored by the home club; 0 until <see cref="Played"/>.</summary>
        public readonly int HomeGoals;

        /// <summary>Goals scored by the away club; 0 until <see cref="Played"/>.</summary>
        public readonly int AwayGoals;

        /// <summary>
        /// Constructs a fixture. Fail-loud on a negative round index or a self-fixture
        /// (<c>home == away</c>) — the F2 class, gated here at construction so a malformed fixture can
        /// never enter a schedule (the project's validate-at-the-consuming-seam discipline).
        /// </summary>
        /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="roundIndex"/> is negative.</exception>
        /// <exception cref="System.ArgumentException"><paramref name="homeClubId"/> equals <paramref name="awayClubId"/>.</exception>
        public Fixture(int roundIndex, int homeClubId, int awayClubId)
        {
            if (roundIndex < 0)
            {
                throw new System.ArgumentOutOfRangeException(
                    nameof(roundIndex), roundIndex, "roundIndex must be non-negative.");
            }

            if (homeClubId < 0 || awayClubId < 0)
            {
                throw new System.ArgumentOutOfRangeException(
                    homeClubId < 0 ? nameof(homeClubId) : nameof(awayClubId),
                    homeClubId < 0 ? homeClubId : awayClubId,
                    "Fixture club ids must be non-negative.");
            }

            if (homeClubId == awayClubId)
            {
                throw new System.ArgumentException(
                    $"A fixture cannot be a self-fixture; got homeClubId == awayClubId == {homeClubId}.",
                    nameof(awayClubId));
            }

            RoundIndex = roundIndex;
            HomeClubId = homeClubId;
            AwayClubId = awayClubId;
            Played = false;
            HomeGoals = 0;
            AwayGoals = 0;
        }

        private Fixture(in Fixture scheduled, int homeGoals, int awayGoals)
        {
            RoundIndex = scheduled.RoundIndex;
            HomeClubId = scheduled.HomeClubId;
            AwayClubId = scheduled.AwayClubId;
            Played = true;
            HomeGoals = homeGoals;
            AwayGoals = awayGoals;
        }

        /// <summary>
        /// Returns a copy of this fixture as played with the given score — the slot-replacement form of
        /// §3.4's <c>f.Played := true</c>. A fixture is played once.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">The fixture is already played.</exception>
        /// <exception cref="System.ArgumentOutOfRangeException">A goal count is negative.</exception>
        public Fixture MarkPlayed(int homeGoals, int awayGoals)
        {
            if (Played)
            {
                throw new System.InvalidOperationException(
                    $"The fixture {HomeClubId} v {AwayClubId} in round {RoundIndex} is already played.");
            }

            if (homeGoals < 0 || awayGoals < 0)
            {
                throw new System.ArgumentOutOfRangeException(
                    homeGoals < 0 ? nameof(homeGoals) : nameof(awayGoals),
                    homeGoals < 0 ? homeGoals : awayGoals,
                    "Goal counts must be non-negative.");
            }

            return new Fixture(in this, homeGoals, awayGoals);
        }

        /// <summary>Whether every field equals <paramref name="other"/>'s.</summary>
        internal bool FieldsEqual(in Fixture other) =>
            RoundIndex == other.RoundIndex && HomeClubId == other.HomeClubId && AwayClubId == other.AwayClubId &&
            Played == other.Played && HomeGoals == other.HomeGoals && AwayGoals == other.AwayGoals;

        /// <summary>True when <paramref name="clubId"/> is one of the two clubs in this fixture.</summary>
        public bool Involves(int clubId) => HomeClubId == clubId || AwayClubId == clubId;
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                              |
// | 1.0     | 2026-07-25 | —      | Initial implementation (#30 T0). Readonly struct + MarkPlayed()    |
// |         |            |        | slot-replacement resolving the §2.2 readonly/mutable-Played        |
// |         |            |        | tension; ctor fail-loud on negative round / self-fixture.          |
// | 1.1     | 2026-09-08 | —      | Reject negative home and away club identities.                     |
// | 1.2     | 2026-12-30 | —      | ERR-030-062: a played fixture carries its score; played only once.  |
// | 1.3     | 2026-12-31 | —      | Field comparison shared by the season state and finished seasons.   |
#endregion
