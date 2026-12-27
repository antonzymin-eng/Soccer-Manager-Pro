// File:     src/competition/CompetitionSet.cs
// Created:  2026-12-22
// Modified: 2026-12-23 (#43 T2 round-robin foundation)
// Prior-Modified: 2026-12-22
// Author:   —
// Spec:     Competition Structure #43 §4.3, FR-CP-002/003/004/022/025; Code Standards #20
// Purpose:  Provides the canonically ordered competition registry.

using System;

namespace TacticalDirector.Competition
{
    /// <summary>The league binding and, when configured, one additional round-robin division.</summary>
    public sealed class CompetitionSet
    {
        private readonly Competition[] _competitions;

        /// <summary>Creates the league binding for a new career.</summary>
        public CompetitionSet()
        {
            _competitions = new[] { new Competition() };
        }

        /// <summary>Creates the two-division registry for the supplied additional division.</summary>
        public CompetitionSet(RoundRobinDivision secondDivision)
        {
            if (secondDivision == null)
            {
                throw new ArgumentNullException(nameof(secondDivision));
            }
            _competitions = new[] { new Competition(), new Competition(secondDivision) };
        }

        /// <summary>The number of registered competitions.</summary>
        public int Count => _competitions.Length;

        /// <summary>The additional division, or null when the registry is league-only.</summary>
        public RoundRobinDivision SecondDivision => _competitions.Length == 2 ? _competitions[1].Division : null;

        /// <summary>Returns immutable competition metadata at the given position in id order.</summary>
        public Competition At(int index) => _competitions[index];

        /// <summary>Returns immutable competition metadata for a known competition id.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The given competition id is unknown.</exception>
        public Competition Get(int competitionId)
        {
            foreach (Competition competition in _competitions)
            {
                if (competition.CompetitionId == competitionId)
                {
                    return competition;
                }
            }

            throw new ArgumentOutOfRangeException(nameof(competitionId), competitionId, "Unknown competition id.");
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                              |
// | 1.0     | 2026-12-22 | —      | Adds the draw-free league registry. |
// | 1.1     | 2026-12-22 | —      | Restores a validated league binding. |
// | 1.2     | 2026-12-23 | —      | Holds one additional round-robin division. |
#endregion
