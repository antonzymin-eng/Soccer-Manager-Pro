// File:     src/client-app/tests/CareerEngineResumeTests.cs
// Created:  2026-12-12
// Modified: 2026-12-18 (v1.2: [Timeout(7200000)] for Unity's 180 s default per-test limit)
// Modified (prior): 2026-12-12 (v1.1: the resumed career saves to an initially empty slot — Codex review of 4e736d8)
// Author:   —
// Spec:     docs/tracking/path-to-playable-roadmap.md PM-2 exit criterion 2 (#30 T1 contract),
//           Season & Competition Loop #30 §4 (save/resume), Code Standards #20
// Purpose:  Locks PM-2 exit criterion 2 on the production default round mode. A career in
//           ManagedThroughEngine saved mid-season and resumed continues exactly as the uninterrupted
//           career: same season state, same snapshot and a byte-identical save. Before this lock, CI
//           covered CareerSession resume only in QuickSimAll (CareerSessionTests), and the engine path only
//           for one round of a four-club league (SeasonLoopTests). This lock runs in one process, so it
//           cannot see process-static state surviving a quit. The cross-process check is the env-gated
//           PilotPm2ResumeProbeTests, and the Unity check is the PM-2 acceptance host runbook.
//           Three engine-played rounds, about one minute on the Linux shim, hence the sim_ tier. Unity's
//           default per-test limit is 180 s, and the full main run of December 18, 2026 exceeded it
//           (298.8 s), so the test carries the same two-hour timeout as the real-engine SeasonSave tests.

using System.IO;

using NUnit.Framework;

using TacticalDirector.SeasonSave;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class CareerEngineResumeTests
    {
        [Test]
        [Timeout(7200000)]
        public void sim_ResumedEngineCareer_ContinuesExactlyAsTheUninterruptedOne()
        {
            using var temp = new TempSlots();
            CareerSession straight = CareerSession.StartNew(
                CareerTestSupport.WORLD_SEED, CareerTestSupport.MANAGED_CLUB, temp.Slots,
                RoundResolutionMode.ManagedThroughEngine);

            PlayRound(straight);
            Assert.AreEqual(1, straight.Loop.EnginePlayedFixtures, "round 1's managed fixture must run through the engine.");

            byte[] beforeSave = straight.Loop.Snapshot();
            straight.SaveTo(CareerSaveSlot.Manual1);
            CollectionAssert.AreEqual(beforeSave, straight.Loop.Snapshot(),
                "saving must not change the season, or the continuing career is not the uninterrupted one.");
            byte[] midSeasonSave = File.ReadAllBytes(temp.Slots.SavePath(CareerSaveSlot.Manual1));

            PlayRound(straight);
            Assert.AreEqual(2, straight.Loop.EnginePlayedFixtures, "round 2's managed fixture must run through the engine.");
            straight.SaveTo(CareerSaveSlot.Manual2);
            byte[] straightSave = File.ReadAllBytes(temp.Slots.SavePath(CareerSaveSlot.Manual2));
            byte[] straightSnapshot = straight.Loop.Snapshot();
            CollectionAssert.AreNotEqual(midSeasonSave, straightSave,
                "the round-2 save must differ from the round-1 save, or the comparison below proves nothing.");

            CareerSession resumed = CareerSession.Resume(
                temp.Slots, CareerSaveSlot.Manual1, RoundResolutionMode.ManagedThroughEngine);
            Assert.AreEqual(CareerChangeKind.Resumed, resumed.LastChange.Kind);
            Assert.AreEqual(straight.ManagedClubName, resumed.ManagedClubName);

            PlayRound(resumed);
            // The counter is diagnostic and not saved, so it restarts at zero on resume.
            Assert.AreEqual(1, resumed.Loop.EnginePlayedFixtures, "the resumed round's managed fixture must run through the engine.");

            Assert.AreEqual(straight.Loop.CurrentWorldDay, resumed.Loop.CurrentWorldDay);
            Assert.IsTrue(straight.Loop.State.FieldsEqual(resumed.Loop.State),
                "the resumed career's season state diverged from the uninterrupted one.");
            CollectionAssert.AreEqual(straightSnapshot, resumed.Loop.Snapshot());
            Assert.AreEqual(straight.LastChange.ManagedResult.HomeGoals, resumed.LastChange.ManagedResult.HomeGoals);
            Assert.AreEqual(straight.LastChange.ManagedResult.AwayGoals, resumed.LastChange.ManagedResult.AwayGoals);

            // v1.1: the resumed career writes to a slot that is empty until now. Overwriting Manual2 would let
            // a failed write leave the uninterrupted career's save in place and pass the comparison. Save bytes
            // do not depend on the slot: the slot and its sequence number live in the sidecar.
            string resumedPath = temp.Slots.SavePath(CareerSaveSlot.Manual3);
            Assert.IsFalse(File.Exists(resumedPath), "Manual3 must start empty, so only the resumed career can fill it.");
            resumed.SaveTo(CareerSaveSlot.Manual3);
            Assert.IsTrue(File.Exists(resumedPath), "the resumed career's save must have been written.");
            byte[] resumedSave = File.ReadAllBytes(resumedPath);
            CollectionAssert.AreEqual(straightSave, resumedSave,
                "PM-2 criterion 2: the resumed career's save must be byte-identical to the uninterrupted one's.");
        }

        private static void PlayRound(CareerSession session)
        {
            CareerTestSupport.ProgressUntil(session, CareerProgressAction.PlayMatchday);
            session.Progress();
            Assert.IsTrue(session.LastChange.HasManagedResult, "a matchday must report the managed fixture's result.");
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-12 | —      | Initial creation: in-process ManagedThroughEngine resume lock  |
// |         |            |        | (save after round 1; resumed round 2 matches the uninterrupted |
// |         |            |        | career by state, snapshot and save bytes).                     |
// | 1.1     | 2026-12-12 | —      | Codex review of 4e736d8 (P1): the resumed save goes to the     |
// |         |            |        | empty Manual3, asserted absent before and present after, so a  |
// |         |            |        | failed write cannot reuse the uninterrupted career's Manual2.  |
// | 1.2     | 2026-12-18 | —      | [Timeout(7200000)]: the test exceeded Unity's 180 s default    |
// |         |            |        | (298.8 s) in the full EditMode run on main d6d5b889, and Unity |
// |         |            |        | reported no comparison result. SeasonSave precedent of         |
// |         |            |        | 2026-10-09; assertions unchanged.                              |
#endregion
