// File:     src/client-app/NewCareerClubDetail.cs
// Created:  2026-12-29
// Modified: 2026-12-29 (starting finances)
// Modified (prior): 2026-12-29
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P7 (D-P7-1), UI / Client Framework #38 §3.1,
//           Code Standards #20
// Purpose:  What New Career shows about the selected club: its squad's average age and starting eleven, and the
//           money it starts with.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using TacticalDirector.ClubFinances;
using TacticalDirector.MatchEngine;
using TacticalDirector.PlayerDatabase;

namespace TacticalDirector.ClientApp
{
    /// <summary>
    /// A read-only summary of one previewed club. The eleven is the one <see cref="SquadRating"/> says the
    /// club would field, so the screen cannot promise a side that the career then does not start with. The money is
    /// what #40 gives every club at the start of a career.
    /// </summary>
    public sealed class NewCareerClubDetail
    {
        /// <summary>The whole squad's average age in tenths of a year, rounded.</summary>
        public readonly int AverageAgeTenths;

        /// <summary>The starting eleven, strongest player first.</summary>
        public readonly ReadOnlyCollection<Player> StartingEleven;

        /// <summary>Cash balance on the first day; negative when overdrawn.</summary>
        public readonly long StartingBalance;

        /// <summary>First season's transfer budget.</summary>
        public readonly long TransferBudget;

        /// <summary>First season's wage budget.</summary>
        public readonly long WageBudget;

        private NewCareerClubDetail(int averageAgeTenths, ReadOnlyCollection<Player> startingEleven,
            in ClubFinances.ClubFinances finances)
        {
            AverageAgeTenths = averageAgeTenths;
            StartingEleven = startingEleven;
            StartingBalance = finances.Balance;
            TransferBudget = finances.TransferBudget;
            WageBudget = finances.WageBudget;
        }

        /// <summary>Summarises <paramref name="squad"/>.</summary>
        /// <exception cref="ArgumentNullException"><paramref name="squad"/> is null.</exception>
        /// <exception cref="ArgumentException">The squad cannot field a starting eleven.</exception>
        public static NewCareerClubDetail From(Squad squad)
        {
            if (squad == null)
            {
                throw new ArgumentNullException(nameof(squad));
            }

            int[] starters = SquadRating.StartingElevenPlayerIds(squad);
            var players = new List<PlayerRecord>(starters.Length);
            int ages = 0;
            for (int i = 0; i < squad.Count; i++)
            {
                PlayerRecord player = squad.GetPlayer(i);
                ages += player.Age;
                if (Array.IndexOf(starters, player.PlayerId) >= 0)
                {
                    players.Add(player);
                }
            }

            players.Sort((a, b) =>
            {
                int byRating = SquadRating.PlayerRating(in b.Attributes).CompareTo(SquadRating.PlayerRating(in a.Attributes));
                return byRating != 0 ? byRating : a.PlayerId.CompareTo(b.PlayerId);
            });
            var rows = new Player[players.Count];
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i] = new Player(players[i].FirstName, players[i].LastName, players[i].Position, players[i].Age);
            }

            int tenths = (ages * ClientAppConstants.AGE_TENTHS + squad.Count / 2) / squad.Count;
            return new NewCareerClubDetail(tenths, Array.AsReadOnly(rows),
                ClubFinances.ClubFinances.CreateInitial(ClubFinancesConstants.StartingClubBalance));
        }

        /// <summary>One player of the starting eleven.</summary>
        public readonly struct Player
        {
            /// <summary>Given name.</summary>
            public readonly string FirstName;

            /// <summary>Family name.</summary>
            public readonly string LastName;

            /// <summary>Squad-management position.</summary>
            public readonly PlayerPosition Position;

            /// <summary>Age in years.</summary>
            public readonly int Age;

            /// <summary>Constructs the row.</summary>
            public Player(string firstName, string lastName, PlayerPosition position, int age)
            {
                FirstName = firstName;
                LastName = lastName;
                Position = position;
                Age = age;
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-29 | —      | Owner request: New Career shows the selected club's details. |
// | 1.1     | 2026-12-29 | —      | The money the club starts with. |
#endregion
