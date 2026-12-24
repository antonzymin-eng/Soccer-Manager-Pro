// File:     src/human-systems/CliqueDeriver.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Derives cliques and chemistry on demand from the authoritative directed edges.

using System;
using System.Collections.Generic;

using static TacticalDirector.HumanSystems.HumanSystemsConstants;

namespace TacticalDirector.HumanSystems
{
    /// <summary>Read-only squad social projections (§3.2).</summary>
    public static class CliqueDeriver
    {
        /// <summary>Returns connected groups of at least two players linked by mutually strong ties.</summary>
        public static int[][] DeriveCliques(PairwiseRelationshipStore relationships)
        {
            if (relationships == null)
            {
                throw new ArgumentNullException(nameof(relationships));
            }

            ReadOnlySpan<int> players = relationships.PlayerIds;
            Span<bool> visited = stackalloc bool[players.Length];
            visited.Clear();
            Span<int> component = stackalloc int[players.Length];
            var cliques = new List<int[]>();
            for (int i = 0; i < players.Length; i++)
            {
                if (visited[i])
                {
                    continue;
                }

                int count = 1;
                component[0] = players[i];
                visited[i] = true;
                for (int next = 0; next < count; next++)
                {
                    int from = component[next];
                    for (int j = 0; j < players.Length; j++)
                    {
                        int to = players[j];
                        if (!visited[j] && relationships.HasStrongEdge(from, to) && relationships.HasStrongEdge(to, from))
                        {
                            visited[j] = true;
                            component[count++] = to;
                        }
                    }
                }

                if (count > 1)
                {
                    int[] members = component.Slice(0, count).ToArray();
                    Array.Sort(members);
                    cliques.Add(members);
                }
            }

            return cliques.ToArray();
        }

        /// <summary>Returns the mean strength of stored ordered relationships, or the neutral value for no edges.</summary>
        public static int DeriveChemistryPermille(PairwiseRelationshipStore relationships)
        {
            if (relationships == null)
            {
                throw new ArgumentNullException(nameof(relationships));
            }

            if (relationships.Count == 0)
            {
                return RelationshipNeutralPermille;
            }

            int total = 0;
            for (int i = 0; i < relationships.Count; i++)
            {
                total += relationships.GetAt(i).StrengthPermille;
            }

            return total / relationships.Count;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
#endregion
