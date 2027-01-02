// File:     src/client-app/S0PresentationConfiguration.cs
// Created:  2026-10-08
// Modified: 2026-12-29 (the text sizes that Options offers)
// Modified (prior): 2026-10-08
// Author:   —
// Spec:     S0 binding contracts §3, Localization #49 FR-LC-019, Code Standards #20
// Purpose:  Fixed shell-lifetime text scale, separate from simulation and client settings storage.

using System;
using System.Collections.Generic;

namespace TacticalDirector.ClientApp
{
    /// <summary>Read-only shell construction input, never a gameplay or save input.</summary>
    public sealed class S0PresentationConfiguration
    {
        /// <summary>Admits the owner-approved inclusive 100–200% range without clamping.</summary>
        public S0PresentationConfiguration(float textScale = 1f)
        {
            if (float.IsNaN(textScale) || textScale < 1f || textScale > 2f)
                throw new ArgumentOutOfRangeException(nameof(textScale), "S0 text scale must be finite and in [1, 2].");
            TextScale = textScale;
        }

        /// <summary>[FIXED] Shell-lifetime multiplier applied consistently without autoshrink.</summary>
        public float TextScale { get; }

        /// <summary>[FIXED] The text sizes that Options offers, in percent (mockup).</summary>
        public static IReadOnlyList<int> TextSizes { get; } = Array.AsReadOnly(new[] { 100, 125, 150, 175, 200 });

        /// <summary>
        /// Reads a stored text size. False for anything that Options does not offer, so a missing or edited setting
        /// leaves the default size in place instead of stopping the client.
        /// </summary>
        public static bool TryGetScale(int percent, out float scale)
        {
            for (int i = 0; i < TextSizes.Count; i++)
            {
                if (TextSizes[i] == percent)
                {
                    scale = percent / PERCENT;
                    return true;
                }
            }

            scale = 1f;
            return false;
        }

        /// <summary>[FIXED] Percent in one whole.</summary>
        private const float PERCENT = 100f;
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-10-08 | —      | Fixed, validated 100–200% presentation scale. |
// | 1.1     | 2026-12-29 | —      | The text sizes that Options offers, and a safe read of the stored one. |
#endregion
