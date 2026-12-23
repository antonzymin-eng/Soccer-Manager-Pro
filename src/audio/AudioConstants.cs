// File:     src/audio/AudioConstants.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51, Code Standards #20
// Purpose:  The #51 Appendix A constant catalogue, limited to the constants T0 code consumes.
//           Muted gain, default gains and the budget ceilings land at T1 with the mixer and
//           settings fragment that use them.

using System;

namespace TacticalDirector.Audio
{
    /// <summary>
    /// Constant catalogue for Audio &amp; Sound Design #51 (Appendix A). Client-side only: no value here
    /// reaches the simulation or a save.
    /// </summary>
    public static class AudioConstants
    {
        #region Fixed

        /// <summary>[FIXED] Unity gain in per-mille: the definition of "no change", and the full scale
        /// attenuations are measured on. Appendix A.1.</summary>
        public const int GAIN_UNITY_PER_MILLE = 1000;

        /// <summary>[FIXED] Magnitude of a hard-left or hard-right pan in per-mille. Appendix A.1
        /// (ERR-051-001).</summary>
        public const int PAN_LIMIT_PER_MILLE = 1000;

        #endregion

        #region Derived

        /// <summary>[DERIVED] Number of <see cref="AudioBus"/> members, <c>Master</c> included.
        /// Formula: enum length. Appendix A.2 <c>AUDIO_BUS_COUNT</c>.</summary>
        public static readonly int AudioBusCount = Enum.GetValues(typeof(AudioBus)).Length;

        /// <summary>[DERIVED] Buses a catalogue entry may route to. Formula:
        /// <c>AudioBusCount − 1</c>, because <c>Master</c> is the composition point. Appendix A.2
        /// <c>AUDIO_ROUTABLE_BUS_COUNT</c>.</summary>
        public static readonly int AudioRoutableBusCount = AudioBusCount - 1;

        #endregion
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
#endregion
