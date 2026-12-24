// File:     src/human-systems/PairwiseRelationshipStore.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Personalities, Morale & Squad Dynamics #33; Code Standards #20
// Purpose:  Owns bounded directed edges for the players in one actual squad.

using System;
using System.Collections.Generic;

using TacticalDirector.PlayerDatabase;

using static TacticalDirector.HumanSystems.HumanSystemsConstants;

namespace TacticalDirector.HumanSystems
{
    /// <summary>The club-scoped relationship graph, ordered by the two career player IDs.</summary>
    public sealed class PairwiseRelationshipStore
    {
        private readonly int[] _playerIds;
        private readonly SortedList<(int From, int To), int> _strengths;

        /// <summary>The club whose roster defines the valid endpoints.</summary>
        public int ClubId { get; }

        /// <summary>Number of stored directed relationships.</summary>
        public int Count => _strengths.Count;

        internal ReadOnlySpan<int> PlayerIds => _playerIds;

        internal uint LastAdvancedWorldDay { get; set; } = HS_NOT_ADVANCED_SENTINEL;

        /// <summary>Seeds one neutral relationship in each direction between every pair of teammates.</summary>
        public PairwiseRelationshipStore(Squad squad)
        {
            if (squad == null)
            {
                throw new ArgumentNullException(nameof(squad));
            }

            ClubId = squad.ClubId;
            _playerIds = new int[squad.Count];
            for (int i = 0; i < _playerIds.Length; i++)
            {
                _playerIds[i] = squad.GetPlayer(i).PlayerId;
            }

            Array.Sort(_playerIds);
            for (int i = 0; i < _playerIds.Length; i++)
            {
                if (_playerIds[i] < 0 || (i > 0 && _playerIds[i] == _playerIds[i - 1]))
                {
                    throw new ArgumentException("The squad must contain distinct, non-negative player IDs.", nameof(squad));
                }
            }

            _strengths = new SortedList<(int From, int To), int>(_playerIds.Length * (_playerIds.Length - 1));
            foreach (int from in _playerIds)
            {
                foreach (int to in _playerIds)
                {
                    if (from != to)
                    {
                        _strengths.Add((from, to), RelationshipNeutralPermille);
                    }
                }
            }
        }

        /// <summary>Returns a copy of the relationship at the given index in canonical order.</summary>
        public PairwiseRelationship GetAt(int index)
        {
            (int From, int To) key = _strengths.Keys[index];
            return new PairwiseRelationship(key.From, key.To, _strengths.Values[index]);
        }

        /// <summary>Finds the strength for the given ordered pair of teammates.</summary>
        public bool TryGetStrength(int fromPlayerId, int toPlayerId, out int strengthPermille)
        {
            ValidatePair(fromPlayerId, toPlayerId);
            return _strengths.TryGetValue((fromPlayerId, toPlayerId), out strengthPermille);
        }

        /// <summary>Inserts or updates the strength of the given ordered pair of teammates.</summary>
        public void SetStrength(int fromPlayerId, int toPlayerId, int strengthPermille)
        {
            ValidatePair(fromPlayerId, toPlayerId);
            if ((uint)strengthPermille > PERMILLE_DENOM)
            {
                throw new ArgumentOutOfRangeException(nameof(strengthPermille));
            }

            _strengths[(fromPlayerId, toPlayerId)] = strengthPermille;
        }

        /// <summary>Removes the given directed relationship.</summary>
        public bool Remove(int fromPlayerId, int toPlayerId)
        {
            ValidatePair(fromPlayerId, toPlayerId);
            return _strengths.Remove((fromPlayerId, toPlayerId));
        }

        internal bool HasStrongEdge(int fromPlayerId, int toPlayerId)
        {
            return _strengths.TryGetValue((fromPlayerId, toPlayerId), out int strength)
                && strength > CliqueThresholdPermille;
        }

        private void ValidatePair(int fromPlayerId, int toPlayerId)
        {
            if (Array.BinarySearch(_playerIds, fromPlayerId) < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(fromPlayerId), "The player is outside the club roster.");
            }

            if (fromPlayerId == toPlayerId || Array.BinarySearch(_playerIds, toPlayerId) < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(toPlayerId), "A relationship requires two distinct teammates.");
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-23 | —      | Initial #33 T0 implementation. |
#endregion
