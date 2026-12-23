// File:     src/audio/AssetRef.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51, Code Standards #20
// Purpose:  The set of interchangeable assets a cue may play. It exposes the set; picking a member
//           is the host's.

using System;

namespace TacticalDirector.Audio
{
    /// <summary>
    /// One asset, or a set of variants of one sound (ERR-051-001, Appendix B.2). Asset ids are opaque;
    /// the host binds each to a clip.
    /// <para>
    /// #51 exposes the set and never picks from it. Picking needs a random source, which would be
    /// mutable state in this assembly, so the host does it with a display-only source (FR-AU-033).
    /// </para>
    /// The default value has no assets and is refused by <see cref="CueEntry"/>.
    /// </summary>
    public readonly struct AssetRef
    {
        // Private and copied on the way in, so no caller can edit a registered cue.
        private readonly int[] _assetIds;

        /// <summary>Creates a reference to one or more assets, in authored order.</summary>
        /// <param name="assetIds">Positive, distinct ids. A repeated id is refused because it would
        /// silently weight the host's choice.</param>
        /// <exception cref="ArgumentException"><paramref name="assetIds"/> is empty or repeats an
        /// id.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An id is not positive.</exception>
        public AssetRef(ReadOnlySpan<int> assetIds)
        {
            if (assetIds.IsEmpty)
            {
                throw new ArgumentException("An asset reference needs at least one asset.", nameof(assetIds));
            }

            for (int i = 0; i < assetIds.Length; i++)
            {
                if (assetIds[i] <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(assetIds), assetIds[i], "An asset id must be positive.");
                }

                if (assetIds.Slice(0, i).IndexOf(assetIds[i]) >= 0)
                {
                    throw new ArgumentException("An asset id is repeated.", nameof(assetIds));
                }
            }

            _assetIds = assetIds.ToArray();
        }

        /// <summary>Number of assets. Zero only for the default value.</summary>
        public int VariantCount => _assetIds == null ? 0 : _assetIds.Length;

        /// <summary>Returns the id of variant <paramref name="index"/>, in authored order.</summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside
        /// <c>[0, VariantCount)</c>.</exception>
        public int Variant(int index)
        {
            if (index < 0 || index >= VariantCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "No such variant.");
            }

            return _assetIds[index];
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
#endregion
