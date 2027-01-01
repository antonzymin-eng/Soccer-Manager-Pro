// File:     src/client-app/CareerSquadViewModel.cs
// Created:  2026-12-21
// Modified: 2026-12-31 (facts for optional columns)
// Modified (prior): 2026-12-31 (facts for the squad table)
// Modified (prior): 2026-12-27 (injured and suspended counts)
// Modified (prior): 2026-12-21
// Author:   —
// Spec:     UI / Client Framework #38 §3.1, Season & Competition Loop #30 §3.4, Code Standards #20
// Purpose:  Immutable managed-squad snapshot shared by the Squad screen and Career Home.

using System;
using System.Collections.ObjectModel;

using TacticalDirector.InjuriesMedical;
using TacticalDirector.PlayerDatabase;
using TacticalDirector.PlayerProgression;
using TacticalDirector.TrainingSystem;
using TacticalDirector.Transfers;

namespace TacticalDirector.ClientApp
{
    /// <summary>The managed club's current roster, automatic lineup preview, and availability.</summary>
    public readonly struct CareerSquadViewModel
    {
        /// <summary>One player in the managed club's current roster.</summary>
        public readonly struct Player
        {
            /// <summary>Career-unique player identity.</summary>
            public readonly int Id;

            /// <summary>Display name from the current player record.</summary>
            public readonly string Name;

            /// <summary>Natural position from the current player record.</summary>
            public readonly PlayerPosition Position;

            /// <summary>One-based selection order, or zero when outside the automatic XI.</summary>
            public readonly int StartingSlot;

            /// <summary>Current injury severity.</summary>
            public readonly InjurySeverity Injury;

            /// <summary>World-days of recovery remaining.</summary>
            public readonly int RecoveryDays;

            /// <summary>League matches remaining on a ban.</summary>
            public readonly int BanMatches;

            /// <summary>Age in whole years.</summary>
            public readonly int Age;

            /// <summary>Current ability, from 0 to <see cref="PlayerProgressionConstants.ABILITY_MAX"/>.</summary>
            public readonly int CurrentAbility;

            /// <summary>The ability that the player can reach, on the same scale.</summary>
            public readonly int PotentialAbility;

            /// <summary>Physical condition, from 0 to <c>TrainingSystemConstants.ConditionMax</c>.</summary>
            public readonly int Condition;

            /// <summary>Training fatigue, from 0 to <c>TrainingSystemConstants.TrainingFatigueMax</c>.</summary>
            public readonly int Fatigue;

            /// <summary>What the player trains.</summary>
            public readonly TrainingFocus TrainingFocus;

            /// <summary>Injuries since the career began, with the current one.</summary>
            public readonly int InjuryCount;

            /// <summary>League yellow cards that count towards the next ban.</summary>
            public readonly int YellowCards;

            /// <summary>The value from attributes and age that transfer offers start from.</summary>
            public readonly long Value;

            /// <summary>The contract, or null when the career records none.</summary>
            public readonly Contract? Contract;

            /// <summary>The 31 attributes, each from 1 to 20.</summary>
            public readonly PlayerAttributes Attributes;

            /// <summary>Whether the player has a current injury.</summary>
            public bool IsInjured => Injury != InjurySeverity.None;

            /// <summary>Whether the player is serving a league ban.</summary>
            public bool IsSuspended => BanMatches > 0;

            /// <summary>Whether the player's natural position is goalkeeper.</summary>
            public bool IsGoalkeeper => Position == PlayerPosition.Goalkeeper;

            /// <summary>Whether the player has an active injury or league ban.</summary>
            public bool HasAbsence => IsInjured || IsSuspended;

            internal Player(in PlayerRecord player, int startingSlot, in MedicalViewModel medical, int banMatches,
                int currentAbility = 0, int potentialAbility = 0, int condition = 0, Contract? contract = null,
                int fatigue = 0, TrainingFocus trainingFocus = TrainingFocus.Balanced, int yellowCards = 0, long value = 0)
            {
                Id = player.PlayerId;
                Name = (player.FirstName + " " + player.LastName).Trim();
                Position = player.Position;
                StartingSlot = startingSlot;
                Injury = medical.Severity;
                RecoveryDays = medical.RecoveryRemaining;
                BanMatches = banMatches;
                Age = player.Age;
                CurrentAbility = currentAbility;
                PotentialAbility = potentialAbility;
                Condition = condition;
                Contract = contract;
                Fatigue = fatigue;
                TrainingFocus = trainingFocus;
                InjuryCount = medical.InjuryCount;
                YellowCards = yellowCards;
                Value = value;
                Attributes = player.Attributes;
            }
        }

        /// <summary>The managed club's display name.</summary>
        public readonly string ClubName;

        /// <summary>Whether the club has an unplayed fixture this season.</summary>
        public readonly bool HasRemainingFixture;

        /// <summary>Automatic starters in selection order, followed by the rest of the roster in position order.</summary>
        public readonly ReadOnlyCollection<Player> Players;

        /// <summary>The career's day, from which recovery days count.</summary>
        public readonly uint WorldDay;

        /// <summary>Whether a managed roster is currently published.</summary>
        public bool HasSquad => Players != null;

        /// <summary>Whether the snapshot includes an automatically selected lineup.</summary>
        public bool HasStartingEleven => HasSquad && Players.Count > 0 && Players[0].StartingSlot > 0;

        /// <summary>Players with a current injury.</summary>
        public int InjuredCount => Count(isInjury: true);

        /// <summary>Players serving a league ban.</summary>
        public int SuspendedCount => Count(isInjury: false);

        /// <summary>The squad's average age in tenths of a year, or zero without players.</summary>
        public int AverageAgeTenths
        {
            get
            {
                int count = HasSquad ? Players.Count : 0, ages = 0;
                for (int i = 0; i < count; i++) ages += Players[i].Age;
                return count == 0 ? 0 : (ages * ClientAppConstants.AGE_TENTHS + count / 2) / count;
            }
        }

        /// <summary>All contracted wages for one period. A sum above the largest long stays there.</summary>
        public long TotalWages
        {
            get
            {
                long total = 0;
                for (int i = 0; HasSquad && i < Players.Count; i++)
                {
                    long wage = Players[i].Contract?.WagePerPeriod ?? 0;
                    total = wage > long.MaxValue - total ? long.MaxValue : total + wage;
                }

                return total;
            }
        }

        /// <summary>An ability in half stars, from 1 to <see cref="ClientAppConstants.ABILITY_HALF_STARS"/>.</summary>
        public static int HalfStars(int ability)
        {
            const int FULL = ClientAppConstants.ABILITY_HALF_STARS;
            int max = PlayerProgressionConstants.ABILITY_MAX;
            return Math.Min(FULL, Math.Max(1, (ability * FULL + max / 2) / max));
        }

        private int Count(bool isInjury)
        {
            int count = 0;
            for (int i = 0; Players != null && i < Players.Count; i++)
            {
                if (isInjury ? Players[i].IsInjured : Players[i].IsSuspended)
                {
                    count++;
                }
            }

            return count;
        }

        internal CareerSquadViewModel(string clubName, bool hasRemainingFixture, ReadOnlyCollection<Player> players, uint worldDay = 0)
        {
            WorldDay = worldDay;
            ClubName = clubName;
            HasRemainingFixture = hasRemainingFixture;
            Players = players;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                             |
// | 1.0     | 2026-12-21 | —      | Project the managed roster and its availability.  |
// | 1.1 | 2026-12-21 | — | Reflect the medical and discipline data supplied by every playable career. |
// | 1.2 | 2026-12-27 | — | Count injured and suspended players for the availability and attention cards. |
// | 1.3 | 2026-12-31 | — | Age, abilities, condition, contract and attributes per player; average age, wages and half stars for the squad table. |
// | 1.4 | 2026-12-31 | — | Training fatigue and focus, injuries, yellow cards and value for optional columns. |
#endregion
