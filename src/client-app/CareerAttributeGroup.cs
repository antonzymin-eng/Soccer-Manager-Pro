// File:     src/client-app/CareerAttributeGroup.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client §5-P7, Player Database #27 (AttrIdx), Code Standards #20
// Purpose:  The attribute groups that the squad's player details show, with their label roles.

using System;
using System.Collections.Generic;

using TacticalDirector.PlayerDatabase;

namespace TacticalDirector.ClientApp
{
    /// <summary>A titled group of player attributes, each named by a <see cref="CareerScreenText"/> role.</summary>
    public sealed class CareerAttributeGroup
    {
        /// <summary>The label role of the group's title.</summary>
        public string TitleRole { get; }

        /// <summary>Each attribute's label role and its <see cref="AttrIdx"/>.</summary>
        public IReadOnlyList<(string role, int index)> Attributes { get; }

        /// <summary>Whether the group matters only for goalkeepers.</summary>
        public bool IsGoalkeeping { get; }

        private CareerAttributeGroup(string titleRole, bool isGoalkeeping, params (string role, int index)[] attributes)
        {
            TitleRole = titleRole;
            IsGoalkeeping = isGoalkeeping;
            Attributes = Array.AsReadOnly(attributes);
        }

        /// <summary>Every group, in the order shown.</summary>
        public static IReadOnlyList<CareerAttributeGroup> All { get; } = Array.AsReadOnly(new[]
        {
            new CareerAttributeGroup("attributes.technical", false,
                ("attribute.passing", AttrIdx.Passing), ("attribute.technique", AttrIdx.Technique),
                ("attribute.first_touch", AttrIdx.FirstTouchAbility), ("attribute.dribbling", AttrIdx.Dribbling),
                ("attribute.crossing", AttrIdx.Crossing), ("attribute.finishing", AttrIdx.Finishing),
                ("attribute.long_shots", AttrIdx.LongShots), ("attribute.heading", AttrIdx.Heading),
                ("attribute.tackling", AttrIdx.Tackling), ("attribute.marking", AttrIdx.Marking)),
            new CareerAttributeGroup("attributes.mental", false,
                ("attribute.decisions", AttrIdx.Decisions), ("attribute.vision", AttrIdx.Vision),
                ("attribute.composure", AttrIdx.Composure), ("attribute.anticipation", AttrIdx.Anticipation),
                ("attribute.positioning", AttrIdx.Positioning), ("attribute.concentration", AttrIdx.Concentration),
                ("attribute.teamwork", AttrIdx.Teamwork), ("attribute.work_rate", AttrIdx.WorkRate),
                ("attribute.aggression", AttrIdx.Aggression)),
            new CareerAttributeGroup("attributes.physical", false,
                ("attribute.pace", AttrIdx.Pace), ("attribute.acceleration", AttrIdx.Acceleration),
                ("attribute.agility", AttrIdx.Agility), ("attribute.balance", AttrIdx.Balance),
                ("attribute.strength", AttrIdx.Strength), ("attribute.stamina", AttrIdx.Stamina)),
            new CareerAttributeGroup("attributes.goalkeeping", true,
                ("attribute.reflexes", AttrIdx.Reflexes), ("attribute.handling", AttrIdx.Handling),
                ("attribute.aerial", AttrIdx.Aerial), ("attribute.one_on_one", AttrIdx.OneVsOne),
                ("attribute.throwing", AttrIdx.Throwing), ("attribute.kicking", AttrIdx.Kicking))
        });
    }
}

#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-12-31 | — | Technical, mental, physical and goalkeeping groups for the player details. |
#endregion
