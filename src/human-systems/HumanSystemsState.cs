// File:     src/human-systems/HumanSystemsState.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Owns the paired per-player records keyed by stable career player ID.

using System;
using System.Collections.Generic;

namespace TacticalDirector.HumanSystems
{
    /// <summary>The canonical per-player personality and morale records (FR-HS-002).</summary>
    public sealed class HumanSystemsState
    {
        private readonly Dictionary<int, (MoraleState Morale, PersonalityProfile Personality)> _players =
            new Dictionary<int, (MoraleState Morale, PersonalityProfile Personality)>();

        /// <summary>Inserts the neutral record for a new player.</summary>
        public void AddPlayer(int playerId)
        {
            AddPlayer(playerId, MoraleState.Create(), PersonalityProfile.Create());
        }

        /// <summary>Inserts a complete, validated record for a player.</summary>
        public void AddPlayer(int playerId, in MoraleState morale, in PersonalityProfile personality)
        {
            if (playerId < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerId));
            }

            morale.Validate();
            personality.Validate();
            _players.Add(playerId, (morale, personality));
        }

        /// <summary>Removes a player’s per-player data.</summary>
        public bool RemovePlayer(int playerId) => _players.Remove(playerId);

        /// <summary>Reads a player’s current morale as a value.</summary>
        public int MoraleOf(int playerId) => _players[playerId].Morale.MoralePermille;

        /// <summary>Reads a copy of a player’s current personality profile.</summary>
        public PersonalityProfile PersonalityOf(int playerId) => _players[playerId].Personality;

        /// <summary>Advances the player’s canonical morale from committed daily values.</summary>
        public void AdvanceDay(int playerId, in HumanSystemsDayInput input, uint worldDay)
        {
            (MoraleState Morale, PersonalityProfile Personality) player = _players[playerId];
            HumanSystemsDay.AdvanceHumanSystemsDay(ref player.Morale, playerId, in player.Personality, in input, worldDay);
            _players[playerId] = player;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
#endregion
