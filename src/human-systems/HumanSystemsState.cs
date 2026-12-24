// File:     src/human-systems/HumanSystemsState.cs
// Created:  2026-12-23
// Modified: 2026-12-24
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Owns the per-player records keyed by stable career player ID.

using System;
using System.Collections.Generic;

using static TacticalDirector.HumanSystems.HumanSystemsConstants;

namespace TacticalDirector.HumanSystems
{
    /// <summary>The canonical per-player personality, morale and morale-reason records (FR-HS-002).</summary>
    public sealed class HumanSystemsState
    {
        private sealed class PlayerEntry
        {
            public MoraleState Morale;
            public PersonalityProfile Personality;
            public readonly int[] Strengths = new int[MORALE_CAUSE_SLOT_COUNT];
        }

        private readonly Dictionary<int, PlayerEntry> _players = new Dictionary<int, PlayerEntry>();

        /// <summary>Inserts the neutral record for a new player.</summary>
        public void AddPlayer(int playerId)
        {
            AddPlayer(playerId, MoraleState.Create(), PersonalityProfile.Create());
        }

        /// <summary>Inserts a validated record with no morale reasons.</summary>
        public void AddPlayer(int playerId, in MoraleState morale, in PersonalityProfile personality)
        {
            if (playerId < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerId));
            }

            morale.Validate();
            personality.Validate();
            _players.Add(playerId, new PlayerEntry { Morale = morale, Personality = personality });
        }

        /// <summary>Removes a player’s per-player data, including every morale reason.</summary>
        public bool RemovePlayer(int playerId) => _players.Remove(playerId);

        /// <summary>Reads a player’s current morale as a value.</summary>
        public int MoraleOf(int playerId) => _players[playerId].Morale.MoralePermille;

        /// <summary>Reads a copy of a player’s current personality profile.</summary>
        public PersonalityProfile PersonalityOf(int playerId) => _players[playerId].Personality;

        /// <summary>
        /// Copies the player’s non-zero reasons in <see cref="MoraleCause"/> order and returns how many were written.
        /// A destination of <see cref="MORALE_CAUSE_SLOT_COUNT"/> entries is always large enough.
        /// </summary>
        public int ReasonsOf(int playerId, Span<MoraleReason> destination)
        {
            PlayerEntry player = _players[playerId];
            int count = 0;
            for (int i = 0; i < player.Strengths.Length; i++)
            {
                count += player.Strengths[i] != 0 ? 1 : 0;
            }

            if (destination.Length < count)
            {
                throw new ArgumentException("The destination must have room for every reason.", nameof(destination));
            }

            int written = 0;
            for (int i = 0; i < player.Strengths.Length; i++)
            {
                int strength = player.Strengths[i];
                if (strength != 0)
                {
                    var cause = (MoraleCause)i;
                    destination[written++] = new MoraleReason(
                        cause, strength, MoraleReasonRules.EffectPermille(cause, strength, in player.Personality));
                }
            }

            return count;
        }

        /// <summary>
        /// Adds one event to a player’s remembered reasons. Morale itself first moves at the next day step, so an event
        /// recorded after today’s step is kept rather than lost (FR-HS-012).
        /// </summary>
        public void RecordReason(int playerId, MoraleCause cause, int deltaPermille)
        {
            if (MoraleReasonRules.IsStanding(cause))
            {
                throw new ArgumentException("A standing cause is supplied with the day input.", nameof(cause));
            }

            if (!MoraleReasonRules.IsWithinReasonLimit(deltaPermille))
            {
                throw new ArgumentOutOfRangeException(nameof(deltaPermille));
            }

            AddToStrength(_players[playerId], cause, deltaPermille);
        }

        /// <summary>
        /// Records one played fixture for every listed player. The caller passes the club’s whole roster, whoever played
        /// or was available, once per fixture (FR-HS-031). An unknown or repeated player changes nobody (F8).
        /// </summary>
        public void RecordClubResult(ReadOnlySpan<int> playerIds, MatchDayResult result, ResultExpectation expectation)
        {
            int delta = MoraleReasonRules.ResultDeltaPermille(result, expectation);
            for (int i = 0; i < playerIds.Length; i++)
            {
                if (!_players.ContainsKey(playerIds[i]))
                {
                    throw new KeyNotFoundException($"Player {playerIds[i]} has no human-systems record.");
                }

                if (playerIds.Slice(0, i).IndexOf(playerIds[i]) >= 0)
                {
                    throw new ArgumentException($"Player {playerIds[i]} is listed more than once.", nameof(playerIds));
                }
            }

            for (int i = 0; i < playerIds.Length; i++)
            {
                AddToStrength(_players[playerIds[i]], MoraleCause.RecentResults, delta);
            }
        }

        /// <summary>
        /// Applies a completed transfer: the player forgets everything about the old club except a long injury, and starts
        /// settling in. Morale, personality and the day cursor are unchanged (FR-HS-033).
        /// </summary>
        public void OnClubChanged(int playerId)
        {
            PlayerEntry player = _players[playerId];
            for (int i = 0; i < player.Strengths.Length; i++)
            {
                if (i != (int)MoraleCause.LongInjury)
                {
                    player.Strengths[i] = 0;
                }
            }

            AddToStrength(player, MoraleCause.SettlingIn, MoraleSettlingInPermille);
        }

        /// <summary>Advances the player’s reasons and canonical morale by one world day.</summary>
        public void AdvanceDay(int playerId, in HumanSystemsDayInput input, uint worldDay)
        {
            PlayerEntry player = _players[playerId];
            HumanSystemsDay.AdvanceHumanSystemsDay(
                ref player.Morale, player.Strengths, playerId, in player.Personality, in input, worldDay);
        }

        private static void AddToStrength(PlayerEntry player, MoraleCause cause, int deltaPermille)
        {
            ref int strength = ref player.Strengths[(int)cause];
            strength = MoraleReasonRules.ClampToCap(cause, strength + deltaPermille);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
// | 1.1     | 2026-12-23 | —      | T0b: remembers morale reasons and records results and transfers (ERR-033-006). |
// | 1.2     | 2026-12-24 | —      | RecordClubResult refuses a repeated player ID (F8). |
#endregion
