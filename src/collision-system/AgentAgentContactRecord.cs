// File:     src/collision-system/AgentAgentContactRecord.cs
// Created:  2026-12-12
// Author:   —
// Spec:     Collision System #3 §3.3.1–§3.3.2, FR-07 (ERR-003-011); Code Standards #20
// Purpose:  Observation-only record of one agent-agent overlap processed in one collision pass,
//           written by CollisionSystem only while contact recording is enabled (collision trace
//           seam; docs/tracking/collision-grounded-review-preregistration.md §8).

namespace TacticalDirector.CollisionSystem
{
    /// <summary>
    /// Which fall/stumble draw an agent received in one agent-agent response.
    /// Collision System #3 §3.3.2 (fall and stumble thresholds).
    /// </summary>
    public enum CollisionDrawZone : byte
    {
        /// <summary>No draw: inactive (grounded), not closing, or force below the stumble threshold.</summary>
        None = 0,

        /// <summary>Opposing-team contact above the fall threshold: one draw, fall or (on failure) stumble.</summary>
        Fall = 1,

        /// <summary>Force above the stumble threshold only: one draw, stumble or nothing.</summary>
        Stumble = 2
    }

    /// <summary>
    /// One agent-agent overlap confirmed by the narrow phase in one collision pass. Written only
    /// while <see cref="CollisionSystem.SetContactRecording"/> is enabled; never serialized and never
    /// read by simulation code. Agent ids are canonical: <see cref="LowAgentId"/> &lt;
    /// <see cref="HighAgentId"/>, and "Low"/"High" fields refer to those agents.
    /// </summary>
    public struct AgentAgentContactRecord
    {
        /// <summary>Lower agent id of the pair.</summary>
        public int LowAgentId;

        /// <summary>Higher agent id of the pair.</summary>
        public int HighAgentId;

        /// <summary>True when both agents are on the same team.</summary>
        public bool IsSameTeam;

        /// <summary>False when the pair was skipped because both agents were grounded: no response,
        /// no draw, not recorded in the contact-onset set (FR-07, ERR-003-011).</summary>
        public bool IsProcessed;

        /// <summary>True when this processed pair emitted an AGENT_AGENT onset event this pass
        /// (it was not recorded on the previous executed pass).</summary>
        public bool IsOnset;

        /// <summary>Closing speed along the low → high normal (m/s); &gt; 0 means approaching.</summary>
        public float ClosingSpeed;

        /// <summary>Impact force (N) = impulse / ContactDurationS; 0 when not closing.</summary>
        public float ImpactForce;

        /// <summary>True when the low agent was grounded (inactive) at the response.</summary>
        public bool LowWasGrounded;

        /// <summary>True when the high agent was grounded (inactive) at the response.</summary>
        public bool HighWasGrounded;

        /// <summary>Draw the low agent received.</summary>
        public CollisionDrawZone LowDrawZone;

        /// <summary>Probability the low agent's draw used [0, 1].</summary>
        public float LowDrawProbability;

        /// <summary>True when the low agent's draw produced a fall (knockdown flag set).</summary>
        public bool LowFell;

        /// <summary>True when the low agent's draw produced a stumble.</summary>
        public bool LowStumbled;

        /// <summary>Draw the high agent received.</summary>
        public CollisionDrawZone HighDrawZone;

        /// <summary>Probability the high agent's draw used [0, 1].</summary>
        public float HighDrawProbability;

        /// <summary>True when the high agent's draw produced a fall (knockdown flag set).</summary>
        public bool HighFell;

        /// <summary>True when the high agent's draw produced a stumble.</summary>
        public bool HighStumbled;
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                                 |
// | 1.0     | 2026-12-12 | —      | Collision trace seam: per-pair observation record and draw-zone enum. |
#endregion
