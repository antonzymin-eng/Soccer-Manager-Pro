// File:     src/match-presentation/SelectionMix.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  FM-MP-02: the stateless keyed mix that picks a phrasing variant without a random draw.

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// The #49 selection value for one line (FR-MP-012). A pure function of its key: it registers no RNG
    /// stream, moves no cursor and holds no state, so it cannot affect observer neutrality.
    /// </summary>
    public static class SelectionMix
    {
        /// <summary>
        /// Mixes the key into a 64-bit selection value.
        /// </summary>
        /// <param name="tick">Physics tick of the line. Load-bearing (FR-MP-013): without it every goal
        /// by one player would be narrated in the same words for the whole match.</param>
        /// <param name="intent">What the line is about.</param>
        /// <param name="subjectAgentId">Agent the line is about, or
        /// <see cref="MatchPresentationConstants.MP_NO_SUBJECT"/>.</param>
        /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="intent"/> is <c>None</c>
        /// or undefined, <paramref name="tick"/> is negative, or <paramref name="subjectAgentId"/> is
        /// outside the engine's id space.</exception>
        public static ulong Compute(int tick, CommentaryIntent intent, int subjectAgentId)
        {
            PresentationGate.RequireRenderableIntent(intent);
            PresentationGate.RequireTick(tick);
            PresentationGate.RequireAgentOrNone(subjectAgentId);

            ulong z = MatchPresentationConstants.MP_SELECTION_SEED;
            z = SplitMix64Step(z ^ (uint)tick);
            z = SplitMix64Step(z ^ (uint)(int)intent);
            // The shift sends MP_NO_SUBJECT to 0, the neutral input.
            z = SplitMix64Step(z ^ (uint)(subjectAgentId - MatchPresentationConstants.MP_NO_SUBJECT));
            return z;
        }

        /// <summary>One SplitMix64 step from a state of <paramref name="state"/>.</summary>
        private static ulong SplitMix64Step(ulong state)
        {
            unchecked // Spec #16 §3.4.4
            {
                ulong z = state + 0x9E3779B97F4A7C15UL;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
