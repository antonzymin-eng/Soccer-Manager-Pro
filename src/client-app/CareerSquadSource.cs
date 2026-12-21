// File:     src/client-app/CareerSquadSource.cs
// Created:  2026-12-21
// Modified: 2026-12-21
// Author:   —
// Spec:     UI / Client Framework #38 §3.1, Season & Competition Loop #30 §3.4, Code Standards #20
// Purpose:  Read the live managed roster, automatic selection, injuries and league bans on the career worker.

using System;
using System.Collections.Generic;

using TacticalDirector.Discipline;
using TacticalDirector.InjuriesMedical;
using TacticalDirector.PlayerDatabase;
using TacticalDirector.SeasonSave;
using TacticalDirector.UiFramework;

namespace TacticalDirector.ClientApp
{
    internal sealed class CareerSquadSource : IViewModelSource<CareerSquadViewModel>
    {
        private readonly CareerSessionHolder _holder;

        internal CareerSquadSource(CareerSessionHolder holder) => _holder = holder;

        /// <inheritdoc />
        public CareerSquadViewModel Project()
        {
            CareerSession session = _holder.Current;
            if (session == null)
                return default;

            SeasonLoop loop = session.Loop;
            SeasonState season = loop.State;
            int club = season.ManagedClubId;
            Squad squad = loop.Progression == null
                ? session.League.ResolveByClubId(club)
                : loop.Progression.SquadFor(club);

            bool hasRemainingFixture = false;
            for (int i = 0; i < season.FixtureCount; i++)
            {
                Fixture fixture = season.FixtureAt(i);
                if (!fixture.Played && fixture.Involves(club))
                {
                    hasRemainingFixture = true;
                    break;
                }
            }

            int[] eleven = hasRemainingFixture ? loop.PreviewStartingEleven(squad) : Array.Empty<int>();
            PlayerCareerStates career = loop.Career;
            DisciplineState discipline = loop.Discipline;
            var players = new List<CareerSquadViewModel.Player>(squad.Count);
            for (int i = 0; i < squad.Count; i++)
            {
                PlayerRecord player = squad.GetPlayer(i);
                MedicalViewModel medical = career == null ? default : career.MedicalView(club, player.PlayerId);
                int ban = discipline?.EntryFor(player.PlayerId, DisciplineConstants.LeagueCompetitionKey)
                    .BanMatchesRemaining ?? 0;
                players.Add(new CareerSquadViewModel.Player(in player, Array.IndexOf(eleven, player.PlayerId) + 1,
                    in medical, ban));
            }

            players.Sort(static (left, right) =>
            {
                if (left.StartingSlot != 0 || right.StartingSlot != 0)
                {
                    if (left.StartingSlot == 0) return 1;
                    if (right.StartingSlot == 0) return -1;
                    return left.StartingSlot.CompareTo(right.StartingSlot);
                }

                int position = left.Position.CompareTo(right.Position);
                return position == 0 ? left.Id.CompareTo(right.Id) : position;
            });
            return new CareerSquadViewModel(session.ManagedClubName, career != null, discipline != null,
                hasRemainingFixture, players.AsReadOnly());
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                             |
// | 1.0     | 2026-12-21 | —      | Read the squad and availability for both screens. |
#endregion
