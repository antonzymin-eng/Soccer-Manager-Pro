// File:     src/audio/CueKey.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51, Code Standards #20
// Purpose:  #51's own cue catalogue identity.

using System;

namespace TacticalDirector.Audio
{
    /// <summary>
    /// A catalogue identity, owned by #51. The client shell maps #48's <c>CueId</c> to it, and
    /// #51 never learns that type exists (FR-AU-003/004).
    /// The default value is not a valid identity.
    /// </summary>
    public readonly struct CueKey : IEquatable<CueKey>
    {
        /// <summary>The identity. Positive for every constructed value.</summary>
        public readonly int Value;

        /// <summary>Creates an identity.</summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is not
        /// positive.</exception>
        public CueKey(int value)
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
        public bool Equals(CueKey other) => Value == other.Value;

        /// <inheritdoc />
        public override bool Equals(object obj) => obj is CueKey other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => Value;

        /// <summary>Value equality.</summary>
        public static bool operator ==(CueKey left, CueKey right) => left.Equals(right);

        /// <summary>Value inequality.</summary>
        public static bool operator !=(CueKey left, CueKey right) => !left.Equals(right);
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
#endregion
