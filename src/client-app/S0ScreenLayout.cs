// File:     src/client-app/S0ScreenLayout.cs
// Created:  2026-10-08
// Modified: 2026-12-28 (round player markers replace the placed shirt labels)
// Modified (prior): 2026-10-08
// Author:   —
// Spec:     S0 binding contracts §3, p5b-real-client-acceptance §20 J-08, Code Standards #20
// Purpose:  Host-free size rule for the player markers on the match pitch.

using System;

namespace TacticalDirector.ClientApp
{
    /// <summary>Presentation-only geometry policy; its inputs are pixels measured by the Unity binding.</summary>
    public static class S0ScreenLayout
    {
        /// <summary>
        /// Diameter in pixels of every player marker: <paramref name="wantedDiameter"/>, but never more than
        /// <paramref name="maximumMetres"/> of pitch, so that players close together can be told apart. When that
        /// leaves less than <paramref name="readableDiameter"/>, <paramref name="showsNumbers"/> is false for all
        /// markers, never for some (owner decision J-08).
        /// </summary>
        /// <param name="pixelsPerMetre">Pitch scale on screen, above 0.</param>
        /// <param name="wantedDiameter">Diameter at the player's text size, in pixels, above 0.</param>
        /// <param name="readableDiameter">Smallest diameter that holds two legible digits, in pixels, above 0.</param>
        /// <param name="maximumMetres">Largest pitch distance one marker may cover, in metres, above 0.</param>
        /// <param name="showsNumbers">Whether every marker shows its shirt number.</param>
        /// <example>6.6 px/m, 52 px wanted, 22 px readable and 3.5 m: 23.1 px, with numbers.</example>
        public static float MarkerDiameter(float pixelsPerMetre, float wantedDiameter, float readableDiameter, float maximumMetres, out bool showsNumbers)
        {
            RequirePositive(pixelsPerMetre, nameof(pixelsPerMetre));
            RequirePositive(wantedDiameter, nameof(wantedDiameter));
            RequirePositive(readableDiameter, nameof(readableDiameter));
            RequirePositive(maximumMetres, nameof(maximumMetres));
            float diameter = Math.Min(wantedDiameter, pixelsPerMetre * maximumMetres);
            showsNumbers = diameter >= readableDiameter;
            return diameter;
        }

        private static void RequirePositive(float value, string name)
        {
            if (float.IsNaN(value) || float.IsInfinity(value) || value <= 0f)
                throw new ArgumentOutOfRangeException(name);
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-10-08 | —      | Measured reflow and marker-preserving label deconfliction. |
// | 1.1     | 2026-10-08 | —      | Nonfatal capacity result, complete-grid fallback and measured scroll-surface height. |
// | 2.0     | 2026-12-28 | —      | Owner request: one marker size rule replaces label placement and the pitch/rail columns, which nothing uses now. |
#endregion
