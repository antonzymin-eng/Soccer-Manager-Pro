// File:     src/match-presentation/CueParams.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  What the cue mapper knows about an event: when, who and where. The client shell
//           translates it into #51's own parameter type.

using UnityEngine;

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// The facts a cue carries. A different type from <c>TacticalDirector.Audio.CueParams</c>: only the
    /// shell's sink adapter may name both, fully qualified (#51 §4.2).
    /// </summary>
    public readonly struct CueParams
    {
        /// <summary>Physics tick the event was observed on.</summary>
        public readonly int Tick;

        /// <summary>Team the event names (0 home, 1 away), or
        /// <see cref="MatchPresentationConstants.MP_NO_TEAM"/> when the event names none. It is the
        /// team in the event, not a team inferred from the agent.</summary>
        public readonly int TeamId;

        /// <summary>Agent the event is about, or
        /// <see cref="MatchPresentationConstants.MP_NO_SUBJECT"/>.</summary>
        public readonly int SubjectAgentId;

        /// <summary>Whether <see cref="Location"/> is meaningful.</summary>
        public readonly bool HasLocation;

        /// <summary>World position of the event (m, corner origin). Zero when
        /// <see cref="HasLocation"/> is false.</summary>
        public readonly Vector3 Location;

        /// <summary>Creates the facts of an event that has a location.</summary>
        /// <exception cref="System.ArgumentOutOfRangeException">A value is malformed.</exception>
        public CueParams(int tick, int teamId, int subjectAgentId, Vector3 location)
            : this(tick, teamId, subjectAgentId, true, location)
        {
        }

        /// <summary>Creates the facts of an event that has no location.</summary>
        /// <exception cref="System.ArgumentOutOfRangeException">A value is malformed.</exception>
        public CueParams(int tick, int teamId, int subjectAgentId)
            : this(tick, teamId, subjectAgentId, false, Vector3.zero)
        {
        }

        private CueParams(int tick, int teamId, int subjectAgentId, bool hasLocation, Vector3 location)
        {
            PresentationGate.RequireTick(tick);
            if (teamId != MatchPresentationConstants.MP_NO_TEAM)
            {
                PresentationGate.RequireTeam(teamId);
            }

            if (subjectAgentId != MatchPresentationConstants.MP_NO_SUBJECT)
            {
                PresentationGate.RequireOnPitchAgent(subjectAgentId);
            }

            PresentationGate.RequireFinite(location);
            Tick = tick;
            TeamId = teamId;
            SubjectAgentId = subjectAgentId;
            HasLocation = hasLocation;
            Location = location;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
