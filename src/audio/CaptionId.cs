// File:     src/audio/CaptionId.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51, Code Standards #20
// Purpose:  #51's own caption identity, rendered elsewhere.

using System;

namespace TacticalDirector.Audio
{
    /// <summary>
    /// A caption identity, owned by #51. The localization boundary renders it; #51 holds no
    /// text and no localization key (FR-AU-025/028).
    /// The default value is not a valid identity.
    /// </summary>
    public readonly struct CaptionId : IEquatable<CaptionId>
    {
        /// <summary>The identity. Positive for every constructed value.</summary>
        public readonly int Value;

        /// <summary>Creates an identity.</summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is not
        /// positive.</exception>
        public CaptionId(int value)
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "An identity must be positive.");
            }

            Value = value;
        }

        /// <summary>Whether this is a constructed identity rather than the default value.</summary>
        public bool IsValid => Value > 0;

        /// <inheritdoc />
        public bool Equals(CaptionId other) => Value == other.Value;

        /// <inheritdoc />
        public override bool Equals(object obj) => obj is CaptionId other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => Value;

        /// <summary>Value equality.</summary>
        public static bool operator ==(CaptionId left, CaptionId right) => left.Equals(right);

        /// <summary>Value inequality.</summary>
        public static bool operator !=(CaptionId left, CaptionId right) => !left.Equals(right);
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
#endregion
