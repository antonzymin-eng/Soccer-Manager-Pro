// File:     src/audio/CueEntry.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51, Code Standards #20
// Purpose:  One catalogue entry. Its constructor refuses every incomplete entry, so an unrouted or
//           undecided cue cannot exist.

using System;

namespace TacticalDirector.Audio
{
    /// <summary>
    /// One cue: its identity, bus, caption decision, assets and authored playback parameters
    /// (Appendix B.2). The default value is not a valid entry and <see cref="CueCatalogue"/> refuses it.
    /// </summary>
    public readonly struct CueEntry
    {
        /// <summary>The cue's identity.</summary>
        public readonly CueKey Key;

        /// <summary>The one bus the cue plays on (FR-AU-011). Never <c>Master</c>.</summary>
        public readonly AudioBus Bus;

        /// <summary>The caption decision (FR-AU-023).</summary>
        public readonly CaptionDecision Caption;

        /// <summary>The assets the host may choose between.</summary>
        public readonly AssetRef Asset;

        /// <summary>The authored playback parameters. Each play combines them with its own through
        /// <see cref="CueParams.Combine"/>; they are never dropped (ERR-051-003).</summary>
        public readonly CueParams Params;

        /// <summary>Creates an entry.</summary>
        /// <exception cref="ArgumentException">The key, caption decision or asset reference is a default
        /// value.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="bus"/> is <c>Master</c> or
        /// undefined.</exception>
        public CueEntry(
            CueKey key, AudioBus bus, in CaptionDecision caption, AssetRef asset, in CueParams parameters)
        {
            if (!key.IsValid)
            {
                throw new ArgumentException("A catalogue entry needs a key.", nameof(key));
            }

            AudioBusGate.RequireRoutable(bus, nameof(bus));
            if (!caption.IsDeclared)
            {
                throw new ArgumentException("A catalogue entry needs a caption decision.", nameof(caption));
            }

            if (asset.VariantCount == 0)
            {
                throw new ArgumentException("A catalogue entry needs an asset.", nameof(asset));
            }

            Key = key;
            Bus = bus;
            Caption = caption;
            Asset = asset;
            Params = parameters;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
// | 1.1     | 2026-12-23 | —      | Say how the authored parameters are used (ERR-051-003).        |
#endregion
