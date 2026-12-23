// File:     src/human-systems/PairwiseRelationship.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Represents one directed, club-scoped relationship.

namespace TacticalDirector.HumanSystems
{
    /// <summary>An ordered relationship with integer per-mille strength.</summary>
    public readonly struct PairwiseRelationship
    {
        /// <summary>Career player ID at the start of the directed edge.</summary>
        public int FromPlayerId { get; }

        /// <summary>Career player ID at the end of the directed edge.</summary>
        public int ToPlayerId { get; }

        /// <summary>Strength in [0,1000].</summary>
        public int StrengthPermille { get; }

        internal PairwiseRelationship(int fromPlayerId, int toPlayerId, int strengthPermille)
        {
            FromPlayerId = fromPlayerId;
            ToPlayerId = toPlayerId;
            StrengthPermille = strengthPermille;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
#endregion
