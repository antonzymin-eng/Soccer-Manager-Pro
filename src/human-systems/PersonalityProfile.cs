// File:     src/human-systems/PersonalityProfile.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Carries the five stable personality traits owned by #33.

using System;

using TacticalDirector.PlayerDatabase;

using static TacticalDirector.HumanSystems.HumanSystemsConstants;

namespace TacticalDirector.HumanSystems
{
    /// <summary>Stable per-player traits, each on the 1–20 scale.</summary>
    public readonly struct PersonalityProfile
    {
        /// <summary>Professionalism trait.</summary>
        public byte Professionalism { get; }

        /// <summary>Ambition trait.</summary>
        public byte Ambition { get; }

        /// <summary>Loyalty trait.</summary>
        public byte Loyalty { get; }

        /// <summary>Temperament trait.</summary>
        public byte Temperament { get; }

        /// <summary>Determination trait.</summary>
        public byte Determination { get; }

        /// <summary>Creates the neutral personality used for new players.</summary>
        public static PersonalityProfile Create()
        {
            return new PersonalityProfile(TraitNeutral, TraitNeutral, TraitNeutral, TraitNeutral, TraitNeutral);
        }

        /// <summary>Creates a profile from five in-range trait values.</summary>
        public PersonalityProfile(byte professionalism, byte ambition, byte loyalty, byte temperament, byte determination)
        {
            Professionalism = professionalism;
            Ambition = ambition;
            Loyalty = loyalty;
            Temperament = temperament;
            Determination = determination;
            Validate();
        }

        internal void Validate()
        {
            if (!IsValidTrait(Professionalism) || !IsValidTrait(Ambition) || !IsValidTrait(Loyalty)
                || !IsValidTrait(Temperament) || !IsValidTrait(Determination))
            {
                throw new ArgumentOutOfRangeException(nameof(PersonalityProfile), "Personality traits must be in [1,20].");
            }
        }

        private static bool IsValidTrait(byte trait)
        {
            return trait >= PlayerDatabaseConstants.ATTRIBUTE_MIN && trait <= PlayerDatabaseConstants.ATTRIBUTE_MAX;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
#endregion
