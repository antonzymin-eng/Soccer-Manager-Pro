// File:     src/client-app/ClientChangeRecord.cs
// Created:  2026-10-08
// Modified: 2026-12-23 (why a request ended without applying)
// Modified (prior): 2026-10-21 (Gate J J-02: engine-typed refusal reason)
// Author:   —
// Spec:     S0 journey §14.5, binding contracts §2.3, Code Standards #20
// Purpose:  Session-local request identity and persistent outcome without prediction; a refusal reason only
//           when the engine typed one.

using TacticalDirector.MatchClientCore;
using TacticalDirector.MatchEngine;

namespace TacticalDirector.ClientApp
{
    /// <summary>Read-only request history row; only its owning adapter can settle it.</summary>
    public sealed class ClientChangeRecord
    {
        /// <summary>The exact command captured before its one dispatch.</summary>
        public ManagerCommand Command { get; }
        /// <summary>Captured outgoing identity; later pitch occupants cannot rewrite history.</summary>
        public MatchPlayerIdentity Outgoing { get; }
        /// <summary>Captured bench identity.</summary>
        public MatchPlayerIdentity Incoming { get; }
        /// <summary>Persistent outcome; Pending is an enqueue fact only.</summary>
        public ClientChangeStatus Status { get; internal set; }
        /// <summary>Driver-stamped outcome tick; meaningful only for Applied/Refused.</summary>
        public ulong OutcomeTick { get; internal set; }
        /// <summary>Engine-typed substitution refusal; Accepted means no typed reason is known.</summary>
        public SubstitutionRequestStatus RefusalReason { get; internal set; }
        /// <summary>Why a NotApplied request ended; Unattributed means no frame evidence named a cause.</summary>
        public ClientChangeEndReason EndReason { get; internal set; }
        /// <summary>The engine queued this substitution, which now waits for a stoppage; not proof of execution.</summary>
        internal bool EngineAccepted { get; set; }
        internal ulong AcceptedTick { get; set; }

        internal ClientChangeRecord(in ManagerCommand command, in MatchPlayerIdentity outgoing, in MatchPlayerIdentity incoming)
        {
            Command = command;
            Outgoing = outgoing;
            Incoming = incoming;
            Status = ClientChangeStatus.Pending;
        }
    }

    /// <summary>Client request outcomes independent of the simulation's command enum.</summary>
    public enum ClientChangeStatus
    {
        /// <summary>Registered and dispatched; no outcome suffix yet.</summary>
        Pending,
        /// <summary>Exact new applied suffix evidence.</summary>
        Applied,
        /// <summary>Exact new refused suffix evidence; a substitution may carry the engine's typed reason.</summary>
        Refused,
        /// <summary>Still unmatched after the completed end barrier.</summary>
        NotApplied,
        /// <summary>Dispatch threw locally.</summary>
        SendFailure
    }

    /// <summary>Observed cause of a NotApplied outcome; never inferred beyond the frame that proves it.</summary>
    public enum ClientChangeEndReason
    {
        /// <summary>Not a NotApplied row, or the request left the engine queue with no observed cause.</summary>
        Unattributed,
        /// <summary>Full time came first.</summary>
        MatchEnded,
        /// <summary>The outgoing player was sent off while the request waited.</summary>
        OutgoingSentOff
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-10-08 | —      | Captured payload/identity and persistent request status. |
// | 1.1     | 2026-10-15 | —      | Match Flow §6 (PR #505): internal EngineAccepted / AcceptedTick, so an accepted substitution stays Pending until roster evidence shows it executed. |
// | 1.2     | 2026-10-21 | —      | Gate J J-02: RefusalReason carries the engine's typed SubstitutionRequestStatus from the refused record. |
// | 1.3     | 2026-12-23 | —      | substitution-outcome-copy: EndReason records whether a NotApplied request ended at full time or because the outgoing player was sent off. |
#endregion
