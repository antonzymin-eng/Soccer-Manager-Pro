// File:     src/audio/CueCatalogue.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51, Code Standards #20
// Purpose:  The immutable cue catalogue, keyed on #51's own CueKey.

using System;
using System.Collections.Generic;

namespace TacticalDirector.Audio
{
    /// <summary>
    /// Every cue the game can play, fixed at construction. It proves its own entries coherent. Whether
    /// every #48 cue maps to an entry is the shell's check, because only the shell sees both id spaces
    /// (§4.4). An empty catalogue is valid and silent.
    /// </summary>
    public sealed class CueCatalogue
    {
        private readonly CueEntry[] _entries;
        private readonly Dictionary<CueKey, int> _indexByKey;

        /// <summary>Copies <paramref name="entries"/> into a catalogue.</summary>
        /// <exception cref="ArgumentException">An entry is the default value, or two entries share a
        /// key.</exception>
        public CueCatalogue(ReadOnlySpan<CueEntry> entries)
        {
            _entries = entries.ToArray();
            _indexByKey = new Dictionary<CueKey, int>(_entries.Length);
            for (int i = 0; i < _entries.Length; i++)
            {
                CueKey key = _entries[i].Key;
                if (!key.IsValid)
                {
                    throw new ArgumentException("A catalogue entry was never constructed.", nameof(entries));
                }

                if (_indexByKey.ContainsKey(key))
                {
                    throw new ArgumentException("Two catalogue entries share a key.", nameof(entries));
                }

                _indexByKey.Add(key, i);
            }
        }

        /// <summary>Number of entries.</summary>
        public int Count => _entries.Length;

        /// <summary>Returns entry <paramref name="index"/>, in authored order.</summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside
        /// <c>[0, Count)</c>.</exception>
        public CueEntry EntryAt(int index)
        {
            if (index < 0 || index >= _entries.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "No such catalogue entry.");
            }

            return _entries[index];
        }

        /// <summary>Looks up a cue. Returns false when the catalogue has no such key.</summary>
        public bool TryGet(CueKey key, out CueEntry entry)
        {
            if (_indexByKey.TryGetValue(key, out int index))
            {
                entry = _entries[index];
                return true;
            }

            entry = default;
            return false;
        }

        /// <summary>Looks up a cue that must exist.</summary>
        /// <exception cref="KeyNotFoundException">The catalogue has no such key.</exception>
        public CueEntry Require(CueKey key)
        {
            if (!TryGet(key, out CueEntry entry))
            {
                throw new KeyNotFoundException("The catalogue has no entry for the key.");
            }

            return entry;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
#endregion
