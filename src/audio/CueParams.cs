// File:     src/audio/CueParams.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51, Code Standards #20
// Purpose:  #51's own playback parameters: attenuation, pan and looping. The default value changes
//           nothing.

using System;

namespace TacticalDirector.Audio
{
    /// <summary>
    /// How a cue is played (ERR-051-001). A different type from
    /// <c>TacticalDirector.MatchPresentation.CueParams</c>, which says what happened in the match; only
    /// the shell's sink adapter may name both, fully qualified (§4.2).
    /// <para>
    /// The level is an attenuation, not a gain, so that the default value plays the cue unchanged. A
    /// gain field would make the default value silent.
    /// </para>
    /// </summary>
    public readonly struct CueParams
    {
        /// <summary>Reduction in level, per-mille: 0 unchanged, 1000 silent.</summary>
        public readonly int AttenuationPerMille;

        /// <summary>Stereo position, per-mille: −1000 hard left, 0 centre, 1000 hard right.</summary>
        public readonly int PanPerMille;

        /// <summary>Whether the cue repeats until stopped.</summary>
        public readonly bool IsLooping;

        /// <summary>Creates playback parameters.</summary>
        /// <exception cref="ArgumentOutOfRangeException">A value is outside its range.</exception>
        public CueParams(int attenuationPerMille, int panPerMille, bool isLooping)
        {
            if (attenuationPerMille < 0 || attenuationPerMille > AudioConstants.GAIN_UNITY_PER_MILLE)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(attenuationPerMille), attenuationPerMille, "The attenuation is outside 0 to 1000.");
            }

            if (panPerMille < -AudioConstants.PAN_LIMIT_PER_MILLE
                || panPerMille > AudioConstants.PAN_LIMIT_PER_MILLE)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(panPerMille), panPerMille, "The pan is outside -1000 to 1000.");
            }

            AttenuationPerMille = attenuationPerMille;
            PanPerMille = panPerMille;
            IsLooping = isLooping;
        }

        /// <summary>
        /// Combines a catalogue entry's authored parameters with those of one call (#51 §3.2). The levels
        /// that remain multiply, the pans add and stop at the limit, and the cue loops if either asks for
        /// it. The default value on either side changes nothing, and the order does not matter.
        /// </summary>
        /// <param name="authored">The entry's <see cref="CueEntry.Params"/>.</param>
        /// <param name="perCall">The parameters passed to this one play.</param>
        public static CueParams Combine(in CueParams authored, in CueParams perCall)
        {
            const int Unity = AudioConstants.GAIN_UNITY_PER_MILLE;
            const int PanLimit = AudioConstants.PAN_LIMIT_PER_MILLE;

            // Rounded to the nearest per-mille. The product is at most 1,000,000, so it cannot overflow.
            int remaining =
                (((Unity - authored.AttenuationPerMille) * (Unity - perCall.AttenuationPerMille)) + (Unity / 2))
                / Unity;
            int pan = Math.Max(-PanLimit, Math.Min(PanLimit, authored.PanPerMille + perCall.PanPerMille));
            return new CueParams(Unity - remaining, pan, authored.IsLooping || perCall.IsLooping);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
// | 1.1     | 2026-12-23 | —      | Add Combine (ERR-051-003).                                     |
#endregion
