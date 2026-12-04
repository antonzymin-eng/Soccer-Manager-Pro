// File:     src/heading-mechanics/HeadingJumpKinematics.cs
// Created:  2026-05-28
// Modified: 2026-09-08
// Modified: 2026-12-04 (#441: share the final eligible contact frame)
// Author:   —
// Spec:     Heading Mechanics #10 §3.3, KD-4, KD-18, FR-HE-004, FR-HE-019, FR-HE-021, FR-HE-031, Code Standards #20
// Purpose:  JumpReach formula (FM-010-001) and Stage 0 synthetic parabolic Z trajectory.

using UnityEngine;

namespace TacticalDirector.HeadingMechanics
{
    /// <summary>
    /// JumpReach derivation and Stage 0 synthetic vertical-axis (Z) jump trajectory.
    /// AM #2 §3.6 defers Z>0 kinematics; #10 owns the synthetic trajectory at Stage 0 (KD-18 / FR-HE-019).
    /// JumpReach is computed once per jump phase (FR-HE-031), not per physics tick.
    /// Heading Mechanics #10 §3.3.
    /// </summary>
    public static class HeadingJumpKinematics
    {
        /// <summary>
        /// Computes JumpReach (m) — the apex head altitude above the ground for one jump phase.
        /// FM-010-001: JumpReach = JUMP_REACH_BASE_M + K_STRENGTH·Strength_norm + K_BALANCE·Balance_norm + K_HEADING·Heading_norm.
        /// Computed once per jump phase per FR-HE-031.
        /// Attributes normalised to [0, 1] using ATTR_MAX = 20 (matching Agent Movement #2 [1–20] range).
        /// Heading Mechanics #10 §3.3 / KD-4 / FR-HE-021.
        /// </summary>
        /// <param name="attrs">Agent attributes snapshot (Heading, Strength, Balance in [1, 20]).</param>
        public static float ComputeJumpReach(HeadingAgentAttributes attrs)
        {
            float headingNorm  = Clamp01Norm(attrs.Heading);
            float strengthNorm = Clamp01Norm(attrs.Strength);
            float balanceNorm  = Clamp01Norm(attrs.Balance);

            return HeadingMechanicsConstants.JUMP_REACH_BASE_M
                 + HeadingMechanicsConstants.JumpReachKStrength * strengthNorm
                 + HeadingMechanicsConstants.JumpReachKBalance  * balanceNorm
                 + HeadingMechanicsConstants.JumpReachKHeading  * headingNorm;
        }

        /// <summary>
        /// Returns the 60 Hz apex frame index for the jump that started at jumpStartFrame.
        /// apexFrame = jumpStartFrame + round(JUMP_PHASE_DURATION_MS * JUMP_APEX_FRACTION / FRAME_MS).
        /// Heading Mechanics #10 §3.3.
        /// </summary>
        /// <param name="jumpStartFrame">Frame at which the agent left the ground. Must be ≥ 0.</param>
        public static int ComputeApexFrame(int jumpStartFrame)
        {
            RequireValidStartFrame(jumpStartFrame);
            float apexOffsetFrames = HeadingMechanicsConstants.JumpPhaseDurationMs
                                   * HeadingMechanicsConstants.JumpApexFraction
                                   / HeadingMechanicsConstants.FrameMs;
            return checked(jumpStartFrame + Mathf.RoundToInt(apexOffsetFrames));
        }

        /// <summary>
        /// Returns the 60 Hz frame at which the agent lands (end of aerial phase).
        /// landingFrame = jumpStartFrame + round(JUMP_PHASE_DURATION_MS / FRAME_MS).
        /// Heading Mechanics #10 §3.3.
        /// </summary>
        /// <param name="jumpStartFrame">Frame at which the agent left the ground. Must be ≥ 0.</param>
        public static int ComputeLandingFrame(int jumpStartFrame)
        {
            RequireValidStartFrame(jumpStartFrame);
            float totalFrames = HeadingMechanicsConstants.JumpPhaseDurationMs
                              / HeadingMechanicsConstants.FrameMs;
            return checked(jumpStartFrame + Mathf.RoundToInt(totalFrames));
        }

        internal static int ComputeLastContactFrame(int jumpStartFrame, int apexFrame)
        {
            return Mathf.Min(ComputeLandingFrame(jumpStartFrame),
                apexFrame + HeadingMechanicsConstants.FramesLateTolerance);
        }

        /// <summary>
        /// Returns the agent head Z coordinate (m) at the given physics frame during the aerial phase.
        /// Parabola peaking at the integer apexFrame with peak value jumpReachM (§3.3 outline:
        /// "parabolic interpolation peaking at apexFrame with peak value JumpReach_m").
        /// The normalised time u is time-warped so u = 0.5 lands exactly on the rounded apexFrame:
        /// rising half spans [0, apexOffset], falling half spans [apexOffset, totalPhaseFrames].
        /// (A single u = offset / totalPhaseFrames peaks at the continuous midpoint 19.5, NOT the
        ///  rounded apexFrame 20, so the apex sample fell ~1.7 mm short of jumpReach — dotnet-CI
        ///  quarantine PRODUCTION-DEFECT.) Standing height baseline absorbed into jumpReachM.
        /// Returns 0 when currentFrame is outside the aerial window.
        /// Heading Mechanics #10 §3.3 / KD-18 / FR-HE-019.
        /// </summary>
        /// <param name="jumpStartFrame">Frame at which the agent left the ground.</param>
        /// <param name="jumpReachM">Pre-computed JumpReach for this jump phase (from ComputeJumpReach).</param>
        /// <param name="currentFrame">Current 60 Hz physics frame.</param>
        public static float ComputeHeadZ(int jumpStartFrame, float jumpReachM, int currentFrame)
        {
            int totalPhaseFrames = Mathf.RoundToInt(
                HeadingMechanicsConstants.JumpPhaseDurationMs / HeadingMechanicsConstants.FrameMs);
            int apexOffset = Mathf.RoundToInt(
                HeadingMechanicsConstants.JumpPhaseDurationMs * HeadingMechanicsConstants.JumpApexFraction
                / HeadingMechanicsConstants.FrameMs);

            int offset = currentFrame - jumpStartFrame;
            if (offset < 0 || offset > totalPhaseFrames)
            {
                return 0.0f;
            }

            // Time-warp so the parabola peak (u = 0.5) coincides with the rounded apexFrame.
            float u;
            if (apexOffset <= 0 || apexOffset >= totalPhaseFrames)
            {
                u = (float)offset / totalPhaseFrames; // degenerate guard: fall back to symmetric span
            }
            else if (offset <= apexOffset)
            {
                u = 0.5f * offset / apexOffset;
            }
            else
            {
                u = 0.5f + 0.5f * (offset - apexOffset) / (totalPhaseFrames - apexOffset);
            }

            return jumpReachM * HeadingMechanicsConstants.PARABOLA_AMPLITUDE * u * (1.0f - u);
        }

        // ── Private helpers ──────────────────────────────────────────────────────────

        private static float Clamp01Norm(int attribute)
        {
            float clamped = Mathf.Clamp(attribute,
                HeadingMechanicsConstants.ATTR_MIN,
                HeadingMechanicsConstants.ATTR_MAX);
            return clamped / HeadingMechanicsConstants.ATTR_MAX;
        }

        private static void RequireValidStartFrame(int jumpStartFrame)
        {
            if (jumpStartFrame < 0)
            {
                throw new System.ArgumentOutOfRangeException(
                    nameof(jumpStartFrame), jumpStartFrame, "jumpStartFrame must be non-negative.");
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                   |
// | 1.0     | 2026-05-28 | —      | Initial implementation.                                          |
// | 1.1     | 2026-05-28 | —      | AR-1 M-2: 4.0f literal → PARABOLA_AMPLITUDE constant.             |
// | 1.2     | 2026-06-12 | —      | Dotnet-CI quarantine adjudication (PRODUCTION-DEFECT, ComputeHeadZ_AtApex):   |
// |         |            |        | ComputeHeadZ used u = offset/totalPhaseFrames, peaking at the CONTINUOUS      |
// |         |            |        | midpoint (offset 19.5), but ComputeApexFrame rounds the apex to offset 20, so |
// |         |            |        | the apex sample read 2.6483 m, not jumpReach 2.65. §3.3 (outline) requires the |
// |         |            |        | parabola to peak AT apexFrame with peak value JumpReach. u is now time-warped |
// |         |            |        | (rising [0,apexOffset], falling [apexOffset,total]) so u=0.5 lands exactly on  |
// |         |            |        | the rounded apexFrame; endpoints and monotonicity unchanged. No constants.    |
// | 1.3     | 2026-09-08 | —      | Reject negative starts and checked-overflow frame arithmetic.      |
// | 1.4     | 2026-12-04 | —      | ERR-010-006: share the inclusive contact-window end between prediction and expiry. |
#endregion
