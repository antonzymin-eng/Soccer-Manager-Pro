// File:     src/match-presentation/PresentationGate.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  The fail-loud input gates shared by every #48 surface (failure modes F1 to F3), kept
//           in one place so no surface can apply a weaker one.

using System;

using TacticalDirector.MatchEngine;

using UnityEngine;

namespace TacticalDirector.MatchPresentation
{
    /// <summary>
    /// Shared input gates. Malformed input is refused, never repaired: repairing it would hide a
    /// simulation defect behind presentation (#48 §2.3 F3).
    /// </summary>
    internal static class PresentationGate
    {
        /// <summary>Refuses <c>None</c> and undefined intents (F1). A range test, because
        /// <c>Enum.IsDefined</c> boxes; the ordinal tests lock the roster contiguous.</summary>
        internal static void RequireRenderableIntent(CommentaryIntent intent)
        {
            if (intent <= CommentaryIntent.None
                || (int)intent >= MatchPresentationConstants.CommentaryIntentCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(intent), intent, "The commentary intent is None or undefined.");
            }
        }

        /// <summary>Refuses <c>None</c> and undefined cues (F2).</summary>
        internal static void RequireDefinedCue(CueId cue)
        {
            if (cue <= CueId.None || (int)cue >= MatchPresentationConstants.CueIdCount)
            {
                throw new ArgumentOutOfRangeException(nameof(cue), cue, "The cue id is None or undefined.");
            }
        }

        /// <summary>Refuses a negative tick.</summary>
        internal static void RequireTick(int tick)
        {
            if (tick < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(tick), tick, "The tick is negative.");
            }
        }

        /// <summary>Refuses an id that is not one of the on-pitch agent slots.</summary>
        internal static void RequireOnPitchAgent(int agentId)
        {
            if (agentId < 0 || agentId >= MatchEngineConstants.SQUAD_SIZE)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(agentId), agentId, "The agent id is not an on-pitch slot.");
            }
        }

        /// <summary>Refuses an id that is neither the absent sentinel nor an on-pitch slot.</summary>
        internal static void RequireOnPitchAgentOrNone(int agentId)
        {
            if (agentId != MatchPresentationConstants.MP_NO_SUBJECT)
            {
                RequireOnPitchAgent(agentId);
            }
        }

        /// <summary>Refuses a negative goal count.</summary>
        internal static void RequireScore(int goals)
        {
            if (goals < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(goals), goals, "The score is negative.");
            }
        }

        /// <summary>Refuses an id that is neither the absent sentinel nor in the engine's id space,
        /// which includes the synthetic bench ids a substitution carries.</summary>
        internal static void RequireAgentOrNone(int agentId)
        {
            if (agentId < MatchPresentationConstants.MP_NO_SUBJECT
                || agentId >= MatchEngineConstants.AgentIdSpace)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(agentId), agentId, "The agent id is outside the engine's id space.");
            }
        }

        /// <summary>Refuses a team index that is neither home nor away.</summary>
        internal static void RequireTeam(int teamId)
        {
            if (teamId < 0 || teamId >= MatchEngineConstants.TEAM_COUNT)
            {
                throw new ArgumentOutOfRangeException(nameof(teamId), teamId, "The team id is undefined.");
            }
        }

        /// <summary>Refuses a non-finite pitch position.</summary>
        internal static void RequireFinite(Vector2 position)
        {
            RequireFinite(position.x);
            RequireFinite(position.y);
        }

        /// <summary>Refuses a non-finite world position.</summary>
        internal static void RequireFinite(Vector3 position)
        {
            RequireFinite(position.x);
            RequireFinite(position.y);
            RequireFinite(position.z);
        }

        /// <summary>Refuses a non-finite scalar.</summary>
        internal static void RequireFinite(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "The value is not finite.");
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
// | 1.1     | 2026-12-23 | —      | Add the on-pitch-or-none and score gates.                      |
#endregion
