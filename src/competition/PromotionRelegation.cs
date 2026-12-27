// File:     src/competition/PromotionRelegation.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Competition Structure #43 §§2–5 and Appendix B; Code Standards #20
// Purpose:  Stages the boundary membership swap from the final ranked tables.


using System;
using System.Collections.Generic;

namespace TacticalDirector.Competition
{
    /// <summary>The draw-free promotion and relegation transform for two adjacent divisions.</summary>
    public static class PromotionRelegation
    {
        /// <summary>
        /// Returns new ascending membership arrays. Rankings come from the season table owner in
        /// best-to-worst order. An empty lower division and ranking represent a single-division world.
        /// </summary>
        public static (int[] Upper, int[] Lower) Apply(
            IReadOnlyList<int> upperClubIds,
            IReadOnlyList<int> lowerClubIds,
            IReadOnlyList<int> upperFinalOrder,
            IReadOnlyList<int> lowerFinalOrder,
            int promotionCount,
            int relegationCount)
        {
            int[] upper = CopyMembership(upperClubIds, upperFinalOrder);
            int[] lower = CopyMembership(lowerClubIds, lowerFinalOrder);
            if (upper.Length < 2 || lower.Length == 1)
            {
                throw new ArgumentException("A configured division needs at least two clubs.");
            }

            if (lower.Length == 0)
            {
                return (upper, lower);
            }

            if (promotionCount < 0 || promotionCount != relegationCount
                || promotionCount > Math.Min(upper.Length, lower.Length))
            {
                throw new ArgumentException("Promotion and relegation counts must match and fit both divisions.");
            }

            foreach (int clubId in lower)
            {
                if (Array.BinarySearch(upper, clubId) >= 0)
                {
                    throw new ArgumentException($"Club {clubId} belongs to both divisions.");
                }
            }

            // The source rankings are detached from the canonical membership arrays.
            for (int index = 0; index < promotionCount; index++)
            {
                int relegated = upperFinalOrder[upper.Length - 1 - index];
                int promoted = lowerFinalOrder[index];
                int upperIndex = Array.IndexOf(upper, relegated);
                int lowerIndex = Array.IndexOf(lower, promoted);
                upper[upperIndex] = promoted;
                lower[lowerIndex] = relegated;
            }

            Array.Sort(upper);
            Array.Sort(lower);
            return (upper, lower);
        }

        private static int[] CopyMembership(IReadOnlyList<int> clubIds, IReadOnlyList<int> ranking)
        {
            if (clubIds == null)
            {
                throw new ArgumentNullException(nameof(clubIds));
            }

            if (ranking == null)
            {
                throw new ArgumentNullException(nameof(ranking));
            }

            if (clubIds.Count != ranking.Count)
            {
                throw new ArgumentException("The final standings must cover every club.", nameof(ranking));
            }

            var remaining = new HashSet<int>();
            var membership = new int[clubIds.Count];
            for (int i = 0; i < clubIds.Count; i++)
            {
                int id = clubIds[i];
                if (id < 0 || !remaining.Add(id))
                {
                    throw new ArgumentException($"Invalid or duplicate club id {id}.", nameof(clubIds));
                }
                membership[i] = id;
            }
            for (int i = 0; i < ranking.Count; i++)
            {
                if (!remaining.Remove(ranking[i]))
                {
                    throw new ArgumentException($"Final standings contain a foreign or repeated club {ranking[i]}.",
                        nameof(ranking));
                }
            }
            Array.Sort(membership);
            return membership;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial T2 implementation. |
#endregion
