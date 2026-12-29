// File:     src/client-app/S0MatchSheets.cs
// Created:  2026-12-28
// Modified: 2026-12-28
// Author:   —
// Spec:     Interactive Unity client design §5-P5b (owner request December 28, 2026), Positioning AI #12 §3.1.1,
//           Code Standards #20
// Purpose:  Formation, line-up, bench and event text for both sides, read from accepted frames only.

using System;
using System.Collections.Generic;

using UnityEngine;

using TacticalDirector.MatchClientCore;
using TacticalDirector.MatchEngine;
using TacticalDirector.MatchViewer;
using TacticalDirector.PositioningAI;
using TacticalDirector.TacticalInstructions;

namespace TacticalDirector.ClientApp
{
    /// <summary>
    /// The two team sheets and the list of what has happened. Events come from differences between consecutive
    /// accepted frames, so a card shown to a player who is replaced in the same frame is counted in the
    /// statistics but has no row here.
    /// </summary>
    public sealed class S0MatchSheets
    {
        /// <summary>One player of an eleven or a bench.</summary>
        public readonly struct PlayerRow
        {
            /// <summary>Shirt number.</summary>
            public readonly string Shirt;
            /// <summary>First and last name.</summary>
            public readonly string Name;
            /// <summary>Goalkeeper, cards and changes in words; may be empty.</summary>
            public readonly string Status;
            /// <summary>Whether the player has left the pitch with a red card.</summary>
            public readonly bool IsSentOff;
            internal PlayerRow(string shirt, string name, string status, bool isSentOff)
            {
                IsSentOff = isSentOff;
                Shirt = shirt;
                Name = name;
                Status = status;
            }
        }

        /// <summary>One goal, card or substitution.</summary>
        public readonly struct EventRow
        {
            /// <summary>Match minute.</summary>
            public readonly string Minute;
            /// <summary>What happened. A goal names the side only; the engine publishes no scorer.</summary>
            public readonly string Text;
            internal EventRow(string minute, string text)
            {
                Minute = minute;
                Text = text;
            }
        }

        private readonly S0TextFormatter _text;
        private readonly LiveAgentCue[] _cues = new LiveAgentCue[MatchEngineConstants.SQUAD_SIZE];
        private readonly PlayerRow[][] _lineups = Rows(MatchEngineConstants.PLAYERS_PER_TEAM);
        private readonly PlayerRow[][] _benches = Rows(MatchEngineConstants.SUBSTITUTES_PER_TEAM);
        private readonly Vector2[][] _shapes = { new Vector2[MatchEngineConstants.PLAYERS_PER_TEAM], new Vector2[MatchEngineConstants.PLAYERS_PER_TEAM] };
        private readonly string[] _formations = { "", "" };
        private readonly List<EventRow> _events = new List<EventRow>();
        private readonly int[] _goals = new int[MatchEngineConstants.TEAM_COUNT];
        private int _eventCell;

        internal S0MatchSheets(S0TextFormatter text)
        {
            _text = text;
        }

        /// <summary>Whether a frame has been read, so every sheet has content.</summary>
        public bool IsReady { get; private set; }

        /// <summary>The side's eleven in formation-slot order, goalkeeper first.</summary>
        public IReadOnlyList<PlayerRow> Lineup(int team) => _lineups[team];

        /// <summary>The side's bench.</summary>
        public IReadOnlyList<PlayerRow> Bench(int team) => _benches[team];

        /// <summary>The formation's name, such as 4-4-2.</summary>
        public string Formation(int team) => _formations[team];

        /// <summary>
        /// Each slot's place in the formation as a share of the pitch: x from the left goal line, y from the lower
        /// touchline. The away side is turned round, as on the match pitch.
        /// </summary>
        public IReadOnlyList<Vector2> Shape(int team) => _shapes[team];

        /// <summary>Goals, cards and substitutions, newest first.</summary>
        public IReadOnlyList<EventRow> Events => _events;

        /// <summary>Reads one accepted frame. Returns whether any sheet changed.</summary>
        internal bool Observe(in LiveMatchFrame frame, MatchIdentityContext identity, int minute)
        {
            bool isFirst = !IsReady, changed = isFirst;
            if (isFirst)
                ReadFormations(in frame);
            changed |= ReadGoals(0, frame.Score.Home, minute);
            changed |= ReadGoals(1, frame.Score.Away, minute);
            for (int i = 0; i < _cues.Length; i++)
            {
                LiveAgentCue now = frame.AgentCues[i], before = _cues[i];
                _cues[i] = now;
                if (isFirst || (now.PlayerId == before.PlayerId && now.YellowCards == before.YellowCards && now.IsSentOff == before.IsSentOff))
                    continue;
                changed = true;
                MatchPlayerIdentity player = identity.Resolve(in frame, i);
                if (now.PlayerId != before.PlayerId)
                    AddEvent(minute, "event.substitution", Team(player.TeamId), player.FirstName, player.LastName, OccupantName(identity, player.TeamId, i));
                else
                    AddEvent(minute, now.IsSentOff && !before.IsSentOff ? "event.red" : "event.yellow", Team(player.TeamId), player.FirstName, player.LastName);
            }

            if (changed)
                ReadPlayers(in frame, identity);
            IsReady = true;
            return changed;
        }

        internal void Clear()
        {
            IsReady = false;
            _events.Clear();
            Array.Clear(_goals, 0, _goals.Length);
            Array.Clear(_cues, 0, _cues.Length);
            for (int team = 0; team < MatchEngineConstants.TEAM_COUNT; team++)
            {
                _formations[team] = "";
                Array.Clear(_lineups[team], 0, _lineups[team].Length);
                Array.Clear(_benches[team], 0, _benches[team].Length);
            }
        }

        private void ReadFormations(in LiveMatchFrame frame)
        {
            for (int team = 0; team < MatchEngineConstants.TEAM_COUNT; team++)
            {
                // The engine fixes the formation at kick-off, so one read is enough.
                TacticFormation formation = team == 0 ? frame.Formations.HomeEffective : frame.Formations.AwayEffective;
                FormationFamily family = TacticTranslation.ToFormationFamily(formation);
                _formations[team] = _text.Label(family == FormationFamily.F433 ? "formation.f433" : family == FormationFamily.F4231 ? "formation.f4231" : "formation.f442");
                FormationSlotRecord[] slots = PositioningAIConstants.GetFormationSlots(family);
                for (int i = 0; i < _shapes[team].Length; i++)
                {
                    var place = new Vector2(slots[i].LongPct, slots[i].LateralPct);
                    _shapes[team][i] = team == 0 ? place : Vector2.one - place;
                }
            }
        }

        private bool ReadGoals(int team, int goals, int minute)
        {
            if (goals == _goals[team])
                return false;
            for (int i = _goals[team]; i < goals; i++)
                AddEvent(minute, "event.goal", Team(team));
            _goals[team] = goals;
            return true;
        }

        private void ReadPlayers(in LiveMatchFrame frame, MatchIdentityContext identity)
        {
            int[] slot = new int[MatchEngineConstants.TEAM_COUNT];
            for (int i = 0; i < _cues.Length; i++)
            {
                MatchPlayerIdentity player = identity.Resolve(in frame, i);
                int team = player.TeamId, row = slot[team]++;
                string cell = "lineup." + team + "." + row, status = "";
                status = Join(cell, status, _cues[i].IsGoalkeeper ? "lineup.goalkeeper" : null);
                status = Join(cell, status, _cues[i].IsSubstitute ? "lineup.came_on" : null);
                status = Join(cell, status, _cues[i].IsSentOff ? "lineup.sent_off" : _cues[i].YellowCards > 0 ? "lineup.yellow" : null);
                _lineups[team][row] = Row(cell, in player, status, _cues[i].IsSentOff);
            }

            for (int team = 0; team < MatchEngineConstants.TEAM_COUNT; team++)
                for (int b = 0; b < MatchEngineConstants.SUBSTITUTES_PER_TEAM; b++)
                {
                    MatchPlayerIdentity player = identity.Bench(team, b);
                    _benches[team][b] = Row("bench." + team + "." + b, in player,
                        _text.Label(identity.IsBenchUsed(in frame, team, b) ? "lineup.came_on" : "lineup.available"), false);
                }
        }

        private PlayerRow Row(string cell, in MatchPlayerIdentity player, string status, bool isSentOff) => new PlayerRow(
            _text.Format(cell + ".shirt", "value.integer", player.ShirtNumber),
            _text.Format(cell + ".name", "lineup.name", player.FirstName, player.LastName), status, isSentOff);

        private string Join(string cell, string status, string role) => role == null ? status : status.Length == 0
            ? _text.Label(role)
            : _text.Format(cell + "." + role, "lineup.join", status, _text.Label(role));

        // Read before the rows are rebuilt, so the row still names the player who left.
        private string OccupantName(MatchIdentityContext identity, int team, int agent)
        {
            int row = 0;
            for (int i = 0; i < agent; i++)
                if (identity.Roster.TeamId(i) == team)
                    row++;
            return _lineups[team][row].Name;
        }

        private string Team(int team) => _text.Label(team == 0 ? "team.home" : "team.away");

        private void AddEvent(int minute, string role, params object[] arguments)
        {
            string cell = "event." + _eventCell++;
            _events.Insert(0, new EventRow(_text.Format(cell + ".minute", "value.integer", minute), _text.Format(cell, role, arguments)));
        }

        private static PlayerRow[][] Rows(int count) => new[] { new PlayerRow[count], new PlayerRow[count] };
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-28 | —      | Team sheets and match events for the line-up drop-down and the simulated-match windows. |
#endregion
