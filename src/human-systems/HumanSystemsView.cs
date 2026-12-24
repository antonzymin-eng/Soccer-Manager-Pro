// File:     src/human-systems/HumanSystemsView.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Captures committed ordered edges for the future Living World value route.

using System;

using static TacticalDirector.HumanSystems.HumanSystemsConstants;

namespace TacticalDirector.HumanSystems
{
    /// <summary>A read-only snapshot of pairwise strengths. The default view emits zero edges.</summary>
    public readonly struct HumanSystemsView
    {
        private readonly PairwiseRelationship[] _relationships;

        /// <summary>Number of ordered relationships in the snapshot.</summary>
        public int Count => _relationships?.Length ?? 0;

        private HumanSystemsView(PairwiseRelationship[] relationships)
        {
            _relationships = relationships;
        }

        /// <summary>Captures a club’s committed relationships in canonical order.</summary>
        public static HumanSystemsView Capture(PairwiseRelationshipStore relationships)
        {
            if (relationships == null)
            {
                throw new ArgumentNullException(nameof(relationships));
            }

            var snapshot = new PairwiseRelationship[relationships.Count];
            for (int i = 0; i < snapshot.Length; i++)
            {
                snapshot[i] = relationships.GetAt(i);
            }

            return new HumanSystemsView(snapshot);
        }

        /// <summary>Copies the snapshot into three primitive buffers, rescaling strength to [0,1].</summary>
        public void CopyEdges(Span<int> fromPlayerIds, Span<int> toPlayerIds, Span<float> edgeStrengths)
        {
            if (fromPlayerIds.Length < Count || toPlayerIds.Length < Count || edgeStrengths.Length < Count)
            {
                throw new ArgumentException("Each destination must have room for the entire relationship snapshot.");
            }

            for (int i = 0; i < Count; i++)
            {
                PairwiseRelationship relationship = _relationships[i];
                fromPlayerIds[i] = relationship.FromPlayerId;
                toPlayerIds[i] = relationship.ToPlayerId;
                edgeStrengths[i] = relationship.StrengthPermille / (float)PERMILLE_DENOM;
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
#endregion
