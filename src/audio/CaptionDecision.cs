// File:     src/audio/CaptionDecision.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51, Code Standards #20
// Purpose:  The caption decision every catalogue entry must state: a caption, or a justified
//           absence of one.

using System;

namespace TacticalDirector.Audio
{
    /// <summary>
    /// Whether a cue is captioned. There is no default decision (FR-AU-024): the default value is
    /// undeclared and <see cref="CueEntry"/> refuses it, so a cue cannot go uncaptioned by omission.
    /// </summary>
    public readonly struct CaptionDecision
    {
        /// <summary>Whether the cue has a caption.</summary>
        public readonly bool HasCaption;

        /// <summary>The caption. Valid only when <see cref="HasCaption"/> is true.</summary>
        public readonly CaptionId Caption;

        /// <summary>Why there is no caption (FR-AU-027). Positive only when <see cref="HasCaption"/> is
        /// false.</summary>
        public readonly int JustificationId;

        private CaptionDecision(bool hasCaption, CaptionId caption, int justificationId)
        {
            HasCaption = hasCaption;
            Caption = caption;
            JustificationId = justificationId;
        }

        /// <summary>Whether a decision was made. False only for the default value.</summary>
        public bool IsDeclared => HasCaption || JustificationId > 0;

        /// <summary>The cue is captioned.</summary>
        /// <exception cref="ArgumentException"><paramref name="caption"/> is the default
        /// value.</exception>
        public static CaptionDecision Captioned(CaptionId caption)
        {
            if (!caption.IsValid)
            {
                throw new ArgumentException("A captioned cue needs a caption identity.", nameof(caption));
            }

            return new CaptionDecision(true, caption, 0);
        }

        /// <summary>The cue has no caption, for a stated reason. Normal for ambience (FR-AU-026).</summary>
        /// <param name="justificationId">Positive id of the authored reason.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="justificationId"/> is not
        /// positive.</exception>
        public static CaptionDecision NoCaption(int justificationId)
        {
            if (justificationId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(justificationId), justificationId, "An uncaptioned cue needs a justification.");
            }

            return new CaptionDecision(false, default, justificationId);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
#endregion
