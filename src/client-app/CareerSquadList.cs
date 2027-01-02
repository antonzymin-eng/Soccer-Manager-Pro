// File:     src/client-app/CareerSquadList.cs
// Created:  2026-12-31
// Modified: 2026-12-31 (optional columns)
// Modified (prior): 2026-12-31
// Author:   —
// Spec:     Interactive Unity client §5-P7, Code Standards #20
// Purpose:  Which players the squad table lists and in which order: position and status filters, and the sorted column.

using System;
using System.Collections.Generic;

using TacticalDirector.PlayerDatabase;

namespace TacticalDirector.ClientApp
{
    /// <summary>The squad table's filters and sorted column. The default lists everyone, starting eleven first.</summary>
    public readonly struct CareerSquadList
    {
        /// <summary>
        /// Every column the table offers. The ones up to <see cref="Status"/> are shown at first, in this order. The
        /// attributes follow <see cref="FirstAttribute"/> by their <see cref="AttrIdx"/>.
        /// </summary>
        public enum Column
        {
            /// <summary>The place in the tactic: starters in the formation's order, then the rest by position.</summary>
            Lineup,
            /// <summary>Playing position, goalkeepers first.</summary>
            Position,
            /// <summary>Display name.</summary>
            Name,
            /// <summary>Age.</summary>
            Age,
            /// <summary>Current ability.</summary>
            Ability,
            /// <summary>Potential ability.</summary>
            Potential,
            /// <summary>Physical condition.</summary>
            Condition,
            /// <summary>Contracted wage.</summary>
            Wage,
            /// <summary>Seasons left on the contract.</summary>
            Contract,
            /// <summary>Availability: the longest absence.</summary>
            Status,
            /// <summary>Value from attributes and age.</summary>
            Value,
            /// <summary>Training fatigue.</summary>
            Fatigue,
            /// <summary>What the player trains.</summary>
            TrainingFocus,
            /// <summary>Injuries since the career began.</summary>
            Injuries,
            /// <summary>League yellow cards towards the next ban.</summary>
            YellowCards,
            /// <summary>Skill with the weaker foot.</summary>
            WeakFoot,
            /// <summary>The attribute with index 0; the others follow it.</summary>
            FirstAttribute
        }

        /// <summary>The filters: at most one position and one availability are on at a time.</summary>
        public enum Filter
        {
            /// <summary>Goalkeepers.</summary>
            Goalkeeper = PlayerPosition.Goalkeeper,
            /// <summary>Defenders.</summary>
            Defender = PlayerPosition.Defender,
            /// <summary>Midfielders.</summary>
            Midfielder = PlayerPosition.Midfielder,
            /// <summary>Forwards.</summary>
            Forward = PlayerPosition.Forward,
            /// <summary>No injury and no league ban.</summary>
            Available,
            /// <summary>A current injury, with or without a ban.</summary>
            Injured,
            /// <summary>A current league ban, with or without an injury.</summary>
            Suspended
        }

        private readonly Filter? _position, _availability;

        /// <summary>The sorted column.</summary>
        public readonly Column SortedBy;

        /// <summary>Whether the column's usual order is reversed.</summary>
        public readonly bool IsReversed;

        private CareerSquadList(Filter? position, Filter? availability, Column sortedBy, bool isReversed)
        {
            _position = position;
            _availability = availability;
            SortedBy = sortedBy;
            IsReversed = isReversed;
        }

        /// <summary>Whether no filter is on.</summary>
        public bool IsEveryone => !_position.HasValue && !_availability.HasValue;

        /// <summary>Whether <paramref name="filter"/> is on.</summary>
        public bool IsOn(Filter filter) => _position == filter || _availability == filter;

        /// <summary>
        /// Whether the values go up from the first row to the last. Name, age, contract, place, position and training
        /// focus start with the lowest, the other columns with the highest.
        /// </summary>
        public bool IsAscending => StartsHigh(SortedBy) == IsReversed;

        /// <summary>The same order without filters.</summary>
        public CareerSquadList Everyone() => new CareerSquadList(null, null, SortedBy, IsReversed);

        /// <summary>Switches <paramref name="filter"/>: on in place of another of its kind, or off.</summary>
        public CareerSquadList Toggle(Filter filter)
        {
            Filter? chosen = IsOn(filter) ? (Filter?)null : filter;
            return IsPosition(filter)
                ? new CareerSquadList(chosen, _availability, SortedBy, IsReversed)
                : new CareerSquadList(_position, chosen, SortedBy, IsReversed);
        }

        /// <summary>Sorts by <paramref name="column"/>, or reverses the order when it already was the sorted one.</summary>
        public CareerSquadList SortBy(Column column) =>
            new CareerSquadList(_position, _availability, column, column == SortedBy && !IsReversed);

        /// <summary>How many of the squad's players <paramref name="filter"/> matches.</summary>
        public static int Count(in CareerSquadViewModel squad, Filter filter)
        {
            int count = 0;
            for (int i = 0; squad.HasSquad && i < squad.Players.Count; i++)
            {
                CareerSquadViewModel.Player player = squad.Players[i];
                if (Matches(in player, filter)) count++;
            }

            return count;
        }

        /// <summary>Writes the listed players' indices in <paramref name="squad"/> to <paramref name="listed"/>, in order.</summary>
        public void Write(in CareerSquadViewModel squad, List<int> listed)
        {
            listed.Clear();
            if (!squad.HasSquad) return;
            IReadOnlyList<CareerSquadViewModel.Player> players = squad.Players;
            for (int i = 0; i < players.Count; i++)
            {
                CareerSquadViewModel.Player player = players[i];
                if ((!_position.HasValue || Matches(in player, _position.Value)) &&
                    (!_availability.HasValue || Matches(in player, _availability.Value)))
                    listed.Add(i);
            }

            CareerSquadList list = this;
            listed.Sort((left, right) =>
            {
                CareerSquadViewModel.Player first = players[left], second = players[right];
                int order = list.Compare(in first, in second);
                // Equal players keep the squad's own order in both directions.
                return order != 0 ? order : left.CompareTo(right);
            });
        }

        private static bool IsPosition(Filter filter) => filter < Filter.Available;

        private static bool Matches(in CareerSquadViewModel.Player player, Filter filter)
        {
            switch (filter)
            {
                case Filter.Available: return !player.HasAbsence;
                case Filter.Injured: return player.IsInjured;
                case Filter.Suspended: return player.IsSuspended;
                default: return (int)player.Position == (int)filter;
            }
        }

        private int Compare(in CareerSquadViewModel.Player first, in CareerSquadViewModel.Player second)
        {
            // The squad already is in lineup order; players outside it stay last when the starters are reversed.
            if (SortedBy == Column.Lineup)
            {
                if (first.StartingSlot == 0 || second.StartingSlot == 0)
                    return (first.StartingSlot == 0).CompareTo(second.StartingSlot == 0);
                return Directed(first.StartingSlot.CompareTo(second.StartingSlot));
            }

            if (SortedBy == Column.Name)
                return Directed(string.Compare(first.Name, second.Name, StringComparison.CurrentCultureIgnoreCase));
            return Directed(Value(in first).CompareTo(Value(in second)));
        }

        private int Directed(int order) => IsAscending ? order : -order;

        private static bool StartsHigh(Column column) =>
            column >= Column.Ability && column != Column.Contract && column != Column.TrainingFocus;

        private long Value(in CareerSquadViewModel.Player player)
        {
            switch (SortedBy)
            {
                case Column.Position: return (long)player.Position;
                case Column.Age: return player.Age;
                case Column.Ability: return player.CurrentAbility;
                case Column.Potential: return player.PotentialAbility;
                case Column.Condition: return player.Condition;
                // Without a contract a player comes below every contracted one.
                case Column.Wage: return player.Contract?.WagePerPeriod ?? -1;
                case Column.Contract: return player.Contract?.LengthSeasons ?? 0;
                // Injuries by their length, then bans, then available players.
                case Column.Status: return player.IsInjured ? (long)int.MaxValue + player.RecoveryDays : player.BanMatches;
                case Column.Value: return player.Value;
                case Column.Fatigue: return player.Fatigue;
                case Column.TrainingFocus: return (long)player.TrainingFocus;
                case Column.Injuries: return player.InjuryCount;
                case Column.YellowCards: return player.YellowCards;
                case Column.WeakFoot: return player.Attributes.WeakFootRating;
                default: return player.Attributes.ToArray()[SortedBy - Column.FirstAttribute];
            }
        }
    }
}

#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-12-31 | — | Position and status filters and column sorting for the squad table. |
// | 1.1 | 2026-12-31 | — | Optional columns: value, fatigue, training focus, injuries, yellow cards, weaker foot and every attribute. |
#endregion
