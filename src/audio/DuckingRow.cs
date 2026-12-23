// File:     src/audio/DuckingRow.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51, Code Standards #20
// Purpose:  One mix rule: while the trigger bus sounds, attenuate the ducked bus.

using System;

namespace TacticalDirector.Audio
{
    /// <summary>
    /// One ducking rule (FR-AU-013). The trigger is a bus sounding, never a game event (FR-AU-014): this
    /// assembly has no way to know that a goal was scored. The default value is not a valid row.
    /// </summary>
    public readonly struct DuckingRow
    {
        /// <summary>The bus whose activity applies the rule.</summary>
        public readonly AudioBus Trigger;

        /// <summary>The bus that is attenuated.</summary>
        public readonly AudioBus Ducked;

        /// <summary>Reduction in the ducked bus's level at full effect, per-mille, in 1 to 1000.</summary>
        public readonly int AttenuationPerMille;

        /// <summary>Time to reach full effect (ms).</summary>
        public readonly int AttackMs;

        /// <summary>Time to recover once the trigger stops (ms).</summary>
        public readonly int ReleaseMs;

        /// <summary>Creates a rule.</summary>
        /// <exception cref="ArgumentException">The rule ducks its own trigger (FR-AU-017).</exception>
        /// <exception cref="ArgumentOutOfRangeException">A bus is <c>Master</c> or undefined, the
        /// attenuation is outside 1 to 1000, or a time is negative.</exception>
        public DuckingRow(
            AudioBus trigger, AudioBus ducked, int attenuationPerMille, int attackMs, int releaseMs)
        {
            // Master carries every bus, so a rule naming it on either side ducks its own trigger
            // (ERR-051-002).
            AudioBusGate.RequireRoutable(trigger, nameof(trigger));
            AudioBusGate.RequireRoutable(ducked, nameof(ducked));
            if (trigger == ducked)
            {
                throw new ArgumentException("A bus cannot duck itself.", nameof(ducked));
            }

            if (attenuationPerMille <= 0 || attenuationPerMille > AudioConstants.GAIN_UNITY_PER_MILLE)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(attenuationPerMille), attenuationPerMille, "The attenuation is outside 1 to 1000.");
            }

            if (attackMs < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(attackMs), attackMs, "The time is negative.");
            }

            if (releaseMs < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(releaseMs), releaseMs, "The time is negative.");
            }

            Trigger = trigger;
            Ducked = ducked;
            AttenuationPerMille = attenuationPerMille;
            AttackMs = attackMs;
            ReleaseMs = releaseMs;
        }

        /// <summary>Whether this row was constructed. False only for the default value.</summary>
        public bool IsDeclared => AttenuationPerMille > 0;
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
#endregion
