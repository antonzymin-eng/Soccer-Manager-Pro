// File:     src/client-app/CareerTables.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client §5-P7 (owner request December 31, 2026), Code Standards #20
// Purpose:  The columns that the career's tables offer.

using System;
using System.Collections.Generic;

using TacticalDirector.PlayerDatabase;

namespace TacticalDirector.ClientApp
{
    /// <summary>
    /// The columns of each career table that the player can arrange. A column's index in its list is its identity:
    /// <see cref="CareerSquadList.Column"/>, <see cref="LeagueColumn"/> or <see cref="FixtureColumn"/>.
    /// </summary>
    public static class CareerTables
    {
        /// <summary>The league table's columns, in the order of <see cref="CareerScreenText.WriteTableRow"/>.</summary>
        public enum LeagueColumn
        {
            /// <summary>League place.</summary>
            Position,
            /// <summary>Club name.</summary>
            Club,
            /// <summary>Matches played.</summary>
            Played,
            /// <summary>Wins.</summary>
            Won,
            /// <summary>Draws.</summary>
            Drawn,
            /// <summary>Defeats.</summary>
            Lost,
            /// <summary>Goals scored.</summary>
            GoalsFor,
            /// <summary>Goals conceded.</summary>
            GoalsAgainst,
            /// <summary>Goal difference.</summary>
            GoalDifference,
            /// <summary>Points.</summary>
            Points,
            /// <summary>The latest results.</summary>
            Form
        }

        /// <summary>The fixture list's columns.</summary>
        public enum FixtureColumn
        {
            /// <summary>The score, or what stands in its place before the match.</summary>
            Score,
            /// <summary>The other club.</summary>
            Opponent,
            /// <summary>Home or away.</summary>
            Venue,
            /// <summary>Matchday number.</summary>
            Matchday,
            /// <summary>Date.</summary>
            Date,
            /// <summary>Day of the week.</summary>
            Weekday,
            /// <summary>Competition.</summary>
            Competition,
            /// <summary>The opponent's place: after a played match, or today.</summary>
            OpponentPlace
        }

        // Room for a small badge and the gap to the name.
        private const int BADGE_LEAD = 32;

        /// <summary>The squad table, by <see cref="CareerSquadList.Column"/>.</summary>
        public static IReadOnlyList<TableColumn> Squad { get; } = SquadColumns();

        /// <summary>The league table, by <see cref="LeagueColumn"/>.</summary>
        public static IReadOnlyList<TableColumn> League { get; } = Array.AsReadOnly(new[]
        {
            Standing(LeagueColumn.Position, "table.position", "table.position.name", 40, 28),
            new TableColumn(nameof(LeagueColumn.Club), "table.club", "table.club", "columns.table", 190, 182, isRequired: true, lead: BADGE_LEAD),
            Standing(LeagueColumn.Played, "table.played", "table.played.name", 30, 20),
            Standing(LeagueColumn.Won, "table.won", "table.won.name", 30, 20),
            Standing(LeagueColumn.Drawn, "table.drawn", "table.drawn.name", 30, 20),
            Standing(LeagueColumn.Lost, "table.lost", "table.lost.name", 30, 20),
            Standing(LeagueColumn.GoalsFor, "table.goals_for", "table.goals_for.name", 32, 26),
            Standing(LeagueColumn.GoalsAgainst, "table.goals_against", "table.goals_against.name", 32, 26),
            Standing(LeagueColumn.GoalDifference, "table.goal_difference", "table.goal_difference.name", 36, 32),
            Standing(LeagueColumn.Points, "table.points", "table.points.name", 36, 28),
            Standing(LeagueColumn.Form, "table.form", "table.form", 112, 102)
        });

        /// <summary>The fixture list, by <see cref="FixtureColumn"/>.</summary>
        public static IReadOnlyList<TableColumn> Fixtures { get; } = Array.AsReadOnly(new[]
        {
            Match(FixtureColumn.Score, "fixtures.score", 110, 76),
            new TableColumn(nameof(FixtureColumn.Opponent), "fixtures.opponent", "fixtures.opponent", "columns.match", 230, 184, isRequired: true, lead: BADGE_LEAD),
            Match(FixtureColumn.Venue, "fixtures.venue", 90, 84),
            Match(FixtureColumn.Matchday, "fixtures.matchday", 80, 66),
            Match(FixtureColumn.Date, "fixtures.date", 96, 82),
            Match(FixtureColumn.Weekday, "fixtures.weekday", 56, 40, false),
            Match(FixtureColumn.Competition, "fixtures.competition", 100, 84, false),
            new TableColumn(nameof(FixtureColumn.OpponentPlace), "fixtures.place", "fixtures.place.name", "columns.match", 60, 44, false)
        });

        private static TableColumn Standing(LeagueColumn column, string heading, string name, int width, int minimum) =>
            new TableColumn(column.ToString(), heading, name, "columns.table", width, minimum);

        private static TableColumn Match(FixtureColumn column, string role, int width, int minimum, bool isDefault = true) =>
            new TableColumn(column.ToString(), role, role, "columns.match", width, minimum, isDefault);

        private static IReadOnlyList<TableColumn> SquadColumns()
        {
            var columns = new List<TableColumn>((int)CareerSquadList.Column.FirstAttribute + AttrIdx.Count);
            void Add(CareerSquadList.Column column, string heading, string name, string group, int width, int minimum, bool isDefault = true, bool isRequired = false) =>
                columns.Add(new TableColumn(column.ToString(), "squad.column." + heading, "player." + name, "columns." + group, width, minimum, isDefault, isRequired));

            Add(CareerSquadList.Column.Lineup, "lineup", "lineup", "player", 60, 57);
            Add(CareerSquadList.Column.Position, "short_position", "position", "player", 46, 36);
            Add(CareerSquadList.Column.Name, "name", "name", "player", 160, 132, isRequired: true);
            Add(CareerSquadList.Column.Age, "age", "age", "player", 42, 38);
            Add(CareerSquadList.Column.Ability, "ability", "ability", "player", 92, 72);
            Add(CareerSquadList.Column.Potential, "potential", "potential", "player", 92, 72);
            Add(CareerSquadList.Column.Condition, "condition", "condition", "fitness", 80, 64);
            Add(CareerSquadList.Column.Wage, "wage", "wage", "contract", 64, 46);
            Add(CareerSquadList.Column.Contract, "contract", "contract", "contract", 86, 78);
            Add(CareerSquadList.Column.Status, "status", "status", "fitness", 180, 134);
            Add(CareerSquadList.Column.Value, "value", "value", "contract", 84, 64, false);
            Add(CareerSquadList.Column.Fatigue, "fatigue", "fatigue", "fitness", 64, 54, false);
            Add(CareerSquadList.Column.TrainingFocus, "training", "training", "fitness", 84, 70, false);
            Add(CareerSquadList.Column.Injuries, "injuries", "injuries", "fitness", 64, 54, false);
            Add(CareerSquadList.Column.YellowCards, "yellow_cards", "yellow_cards", "fitness", 64, 54, false);
            Add(CareerSquadList.Column.WeakFoot, "weak_foot", "weak_foot", "player", 76, 66, false);
            var attributes = new TableColumn[AttrIdx.Count];
            foreach (CareerAttributeGroup group in CareerAttributeGroup.All)
                foreach ((string role, int index) in group.Attributes)
                    // The key is saved, so it is the role's own word and not the changeable index.
                    attributes[index] = new TableColumn(role, role + ".short", role, group.TitleRole, 40, 32, false);
            columns.AddRange(attributes);
            return columns.AsReadOnly();
        }
    }
}

#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-12-31 | — | Columns of the squad table, the league table and the fixture list. |
#endregion
