// File:     src/client-app/MatchWindowLayout.cs
// Created:  2026-12-28
// Modified: 2026-12-29 (undefined window numbers refused)
// Modified (prior): 2026-12-28
// Author:   —
// Spec:     Interactive Unity client design §5-P5b (owner request December 28, 2026), Code Standards #20
// Purpose:  Which information window sits in which area while a match is simulated without watching.

using System;
using System.Collections.Generic;

namespace TacticalDirector.ClientApp
{
    /// <summary>One information window. Saved by name, so a member may be added but not renamed.</summary>
    public enum MatchWindow
    {
        /// <summary>The home side's shape.</summary>
        HomeFormation,
        /// <summary>The home side's eleven, with cards and changes.</summary>
        HomeLineup,
        /// <summary>The home side's own statistics.</summary>
        HomeStatistics,
        /// <summary>The home side's bench.</summary>
        HomeBench,
        /// <summary>Both sides' statistics next to each other.</summary>
        MatchStatistics,
        /// <summary>Goals, cards and substitutions as they happen.</summary>
        MatchEvents,
        /// <summary>Mentality, substitutions and their outcomes.</summary>
        TeamChanges,
        /// <summary>The away side's shape.</summary>
        AwayFormation,
        /// <summary>The away side's eleven, with cards and changes.</summary>
        AwayLineup,
        /// <summary>The away side's own statistics.</summary>
        AwayStatistics,
        /// <summary>The away side's bench.</summary>
        AwayBench
    }

    /// <summary>Where a window sits.</summary>
    public enum MatchWindowArea
    {
        /// <summary>Left column.</summary>
        Left,
        /// <summary>Middle column.</summary>
        Middle,
        /// <summary>Right column.</summary>
        Right,
        /// <summary>Not shown.</summary>
        Hidden
    }

    /// <summary>
    /// Every window is in exactly one area, in order. The default puts the home side on the left, detailed match
    /// statistics in the middle and the away side on the right.
    /// </summary>
    public sealed class MatchWindowLayout
    {
        private const string FORMAT = "1";
        private const char AREA_SEPARATOR = '|';
        private const char WINDOW_SEPARATOR = ',';
        private static readonly MatchWindow[][] Defaults =
        {
            new[] { MatchWindow.HomeFormation, MatchWindow.HomeLineup, MatchWindow.HomeStatistics },
            new[] { MatchWindow.MatchStatistics, MatchWindow.MatchEvents, MatchWindow.TeamChanges },
            new[] { MatchWindow.AwayFormation, MatchWindow.AwayLineup, MatchWindow.AwayStatistics },
            new[] { MatchWindow.HomeBench, MatchWindow.AwayBench }
        };
        private readonly List<MatchWindow>[] _areas = new List<MatchWindow>[Defaults.Length];

        /// <summary>The default layout.</summary>
        public MatchWindowLayout()
        {
            for (int i = 0; i < _areas.Length; i++)
                _areas[i] = new List<MatchWindow>();
            Reset();
        }

        /// <summary>The windows of <paramref name="area"/>, top to bottom.</summary>
        public IReadOnlyList<MatchWindow> In(MatchWindowArea area) => _areas[(int)area];

        /// <summary>The area that holds <paramref name="window"/>.</summary>
        public MatchWindowArea AreaOf(MatchWindow window)
        {
            for (int i = 0; i < _areas.Length; i++)
                if (_areas[i].Contains(window))
                    return (MatchWindowArea)i;
            throw new ArgumentOutOfRangeException(nameof(window));
        }

        /// <summary>The area <paramref name="window"/> has by default; a bench window belongs under its own side.</summary>
        public static MatchWindowArea HomeAreaOf(MatchWindow window)
        {
            if (window == MatchWindow.HomeBench)
                return MatchWindowArea.Left;
            if (window == MatchWindow.AwayBench)
                return MatchWindowArea.Right;
            for (int i = 0; i < Defaults.Length; i++)
                if (Array.IndexOf(Defaults[i], window) >= 0)
                    return (MatchWindowArea)i;
            throw new ArgumentOutOfRangeException(nameof(window));
        }

        /// <summary>Puts <paramref name="window"/> last in <paramref name="area"/>; no change when it is already there.</summary>
        public void MoveTo(MatchWindow window, MatchWindowArea area)
        {
            MatchWindowArea from = AreaOf(window);
            if (from == area)
                return;
            _areas[(int)from].Remove(window);
            _areas[(int)area].Add(window);
        }

        /// <summary>Whether <paramref name="window"/> can move by <paramref name="step"/> (-1 up, 1 down) in its area.</summary>
        public bool CanShift(MatchWindow window, int step)
        {
            List<MatchWindow> area = _areas[(int)AreaOf(window)];
            int to = area.IndexOf(window) + step;
            return (step == 1 || step == -1) && to >= 0 && to < area.Count;
        }

        /// <summary>Swaps <paramref name="window"/> with its neighbour above (-1) or below (1), when it has one.</summary>
        public void Shift(MatchWindow window, int step)
        {
            if (!CanShift(window, step))
                return;
            List<MatchWindow> area = _areas[(int)AreaOf(window)];
            int from = area.IndexOf(window);
            area[from] = area[from + step];
            area[from + step] = window;
        }

        /// <summary>Restores the default layout.</summary>
        public void Reset()
        {
            for (int i = 0; i < _areas.Length; i++)
            {
                _areas[i].Clear();
                _areas[i].AddRange(Defaults[i]);
            }
        }

        /// <summary>The layout as one line of text for the player's settings.</summary>
        public string Save()
        {
            var parts = new string[_areas.Length];
            parts[0] = FORMAT;
            for (int i = 0; i < _areas.Length - 1; i++)
                parts[i + 1] = string.Join(WINDOW_SEPARATOR.ToString(), _areas[i]);
            return string.Join(AREA_SEPARATOR.ToString(), parts);
        }

        /// <summary>
        /// Applies text written by <see cref="Save"/>. Text this version cannot read in full changes nothing and
        /// returns false. A window the text does not name is hidden.
        /// </summary>
        public bool TryLoad(string saved)
        {
            string[] parts = (saved ?? "").Split(AREA_SEPARATOR);
            if (parts.Length != _areas.Length || parts[0] != FORMAT)
                return false;
            var areas = new List<MatchWindow>[_areas.Length];
            var seen = new HashSet<MatchWindow>();
            for (int i = 0; i < areas.Length - 1; i++)
            {
                areas[i] = new List<MatchWindow>();
                if (parts[i + 1].Length == 0)
                    continue;
                foreach (string name in parts[i + 1].Split(WINDOW_SEPARATOR))
                {
                    // Enum.TryParse also accepts numbers. A defined one prints as its name and an undefined one as the
                    // same number, so both checks are needed.
                    if (!Enum.TryParse(name, out MatchWindow window) || !Enum.IsDefined(typeof(MatchWindow), window) ||
                        window.ToString() != name || !seen.Add(window))
                        return false;
                    areas[i].Add(window);
                }
            }

            areas[areas.Length - 1] = new List<MatchWindow>();
            foreach (MatchWindow window in (MatchWindow[])Enum.GetValues(typeof(MatchWindow)))
                if (seen.Add(window))
                    areas[areas.Length - 1].Add(window);
            for (int i = 0; i < _areas.Length; i++)
            {
                _areas[i].Clear();
                _areas[i].AddRange(areas[i]);
            }

            return true;
        }
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-28 | —      | Three areas of movable windows, with a default and a saved form. |
// | 1.1     | 2026-12-29 | —      | PR #607 review: a saved number outside the enum is refused instead of failing later. |
#endregion
