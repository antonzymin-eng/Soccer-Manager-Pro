// File:     src/client-app/CareerSquadViewModel.cs
// Created:  2026-12-21
// Modified: 2026-12-27 (injured and suspended counts)
// Modified (prior): 2026-12-21
// Author:   —
// Spec:     UI / Client Framework #38 §3.1, Season & Competition Loop #30 §3.4, Code Standards #20
// Purpose:  Immutable managed-squad snapshot shared by the Squad and Availability screens.

using System.Collections.ObjectModel;

using TacticalDirector.InjuriesMedical;
using TacticalDirector.PlayerDatabase;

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

            /// <summary>Whether the player has a current injury.</summary>
            public bool IsInjured => Injury != InjurySeverity.None;

            /// <summary>Whether the player is serving a league ban.</summary>
            public bool IsSuspended => BanMatches > 0;

            /// <summary>Whether the player has an active injury or league ban.</summary>
            public bool HasAbsence => IsInjured || IsSuspended;

            internal Player(in PlayerRecord player, int startingSlot, in MedicalViewModel medical, int banMatches)
            {
                Id = player.PlayerId;
                Name = (player.FirstName + " " + player.LastName).Trim();
                Position = player.Position;
                StartingSlot = startingSlot;
                Injury = medical.Severity;
                RecoveryDays = medical.RecoveryRemaining;
                BanMatches = banMatches;
            }
        }

        /// <summary>The managed club's display name.</summary>
        public readonly string ClubName;

        /// <summary>Whether the club has an unplayed fixture this season.</summary>
        public readonly bool HasRemainingFixture;

        /// <summary>Automatic starters in selection order, followed by the rest of the roster in position order.</summary>
        public readonly ReadOnlyCollection<Player> Players;

        /// <summary>Whether a managed roster is currently published.</summary>
        public bool HasSquad => Players != null;

        /// <summary>Whether the snapshot includes an automatically selected lineup.</summary>
        public bool HasStartingEleven => HasSquad && Players.Count > 0 && Players[0].StartingSlot > 0;

        /// <summary>Players with a current injury.</summary>
        public int InjuredCount => Count(isInjury: true);

        /// <summary>Players serving a league ban.</summary>
        public int SuspendedCount => Count(isInjury: false);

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

        internal CareerSquadViewModel(string clubName, bool hasRemainingFixture, ReadOnlyCollection<Player> players)
        {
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
#endregion
