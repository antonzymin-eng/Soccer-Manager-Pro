// File:     src/audio/AudioBus.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51, Code Standards #20
// Purpose:  The closed bus set, and the one routability rule the catalogue and the ducking table
//           share.

using System;

namespace TacticalDirector.Audio
{
    /// <summary>
    /// The mixer buses. A closed set, so a cue cannot be routed to a bus that does not exist
    /// (FR-AU-010/012).
    /// <para>
    /// ORDINAL STABILITY — APPEND-ONLY. Settings and ducking rows are both keyed on the ordinal, and
    /// neither has a version gate, so a reorder would silently re-point every volume slider and mix rule.
    /// </para>
    /// </summary>
    public enum AudioBus : int
    {
        /// <summary>The composition point every other bus feeds. Never a target for an entry or a
        /// ducking row.</summary>
        Master = 0,

        /// <summary>Menu and match music.</summary>
        Music = 1,

        /// <summary>Ball strikes, impacts and whistles.</summary>
        SFX = 2,

        /// <summary>Crowd ambience and reactions.</summary>
        Crowd = 3,

        /// <summary>Spoken lines.</summary>
        Commentary = 4,

        /// <summary>Clicks, confirmations and notifications.</summary>
        UI = 5,
    }

    /// <summary>Validity gate for <see cref="AudioBus"/> values cast from integers.</summary>
    internal static class AudioBusGate
    {
        /// <summary>Refuses <c>Master</c> and undefined ordinals.</summary>
        internal static void RequireRoutable(AudioBus bus, string parameterName)
        {
            if (bus <= AudioBus.Master || (int)bus > AudioConstants.AudioRoutableBusCount)
            {
                throw new ArgumentOutOfRangeException(
                    parameterName, bus, "The bus is Master or undefined, so nothing can be routed to it.");
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
#endregion
