// File:     src/perception-system/EventBusRegistrar.cs
// Created:  2026-05-30
// Modified: 2026-12-10 (v1.3: guard set only after registration succeeds, so a failed boot is not masked)
// Modified (prior): 2026-12-10 (v1.2: s_registered idempotency guard, sibling-registrar precedent)
// Modified (prior): 2026-05-30
// Author:   —
// Spec:     Perception System #7 §4.6.5, Event System #17 §3.7.4, Code Standards #20
// Purpose:  Registers Perception System event types with EventRegistry at boot time.
//           Call Initialize() before the first EventBus.Publish call in the match lifecycle.

using TacticalDirector.DeterministicSim;
using TacticalDirector.EventSystem;

namespace TacticalDirector.PerceptionSystem
{
    /// <summary>
    /// Registers Perception System event types with EventRegistry.
    /// Must be called during boot phase before first DrainTick (FR-EVT-020).
    /// Perception System #7 §4.6.5 / Event System #17 §3.7.4.
    /// </summary>
    public static class EventBusRegistrar
    {
        // Idempotency guard: RegisterExternalRow throws ERR_EVT_ORDINAL_COLLISION on a row that is
        // already initialised, so a second Initialize() (two test fixtures booting the registry in
        // one Unity domain) would throw. Matches the Goalkeeper Mechanics, Pass Mechanics and
        // Decision Tree registrars, and the assumption EventBusWiringSmokeTests states. The flag is set
        // only after RegisterExternalRow returns: if registration throws (an ordinal collision), a
        // retry throws again instead of returning with the event still unregistered.
        private static bool s_registered;

        /// <summary>
        /// Registers PerceptionRefreshEvent (0x10) with EventRegistry.
        /// Idempotent: subsequent calls after the first are no-ops.
        /// </summary>
        public static void Initialize()
        {
            if (s_registered)
            {
                return;
            }

            EventRegistry.RegisterExternalRow<PerceptionRefreshEvent>(
                ordinal: 0x10, tier: 2, version: 1,
                subsystemOrdinal: SubsystemOrdinals.PerceptionSystem, maxPerTick: 5,
                producerPhaseIndex: (byte)PhaseId.AI);
            s_registered = true;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                   |
// | 1.0     | 2026-05-30 | —      | Initial implementation.                                                    |
// | 1.1     | 2026-05-30 | —      | AR-2 fix: replaced raw int literals with SubsystemOrdinals.PerceptionSystem |
// |         |            |        | and (byte)PhaseId.AI — prevents silent mismatch on enum reorder.           |
// | 1.2     | 2026-12-10 | —      | s_registered idempotency guard (sibling-registrar precedent), so PerceptionGeometryCacheTests can boot the registry for HandleForcedRefresh alongside EventBusWiringSmokeTests. |
// | 1.3     | 2026-12-10 | —      | s_registered set after RegisterExternalRow succeeds, so a collision on 0x10 still throws on retry instead of leaving PerceptionRefreshEvent silently unregistered (Codex review of PR #580). |
#endregion
