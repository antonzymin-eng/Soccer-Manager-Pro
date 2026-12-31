// File:     src/client-app/tests/CareerSessionTests.cs
// Created:  2026-10-18
// Modified: 2026-12-31 (the save-byte lock leaves out finished seasons)
// Modified (prior): 2026-12-31 (match scores in the season block, ERR-030-062)
// Modified (prior): 2026-12-22 (#43 T1 review, ERR-030-060)
// Prior-Modified: 2026-12-22 (#43 T1 full-season neutrality regression)
// Prior-Modified: 2026-11-25
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P7 (D-P7-1/2), roadmap C4,
//           Season & Competition Loop #30 §4 (save/resume), Player Progression #28 KD-4, Code Standards #20
// Purpose:  Locks the career session: the C4 new-game chain produces a full composition and an
//           autosave, a resumed career continues exactly as the uninterrupted one would, autosave
//           follows rounds and rolls only, manual saves cannot target the autosave slot, and a caller
//           error on Resume never invalidates a healthy slot, and a save that no longer matches its
//           sidecar is invalidated so Continue moves on. The singleton league preserves the nine
//           original save blocks from career creation through the first season rollover.

using System;
using System.IO;
using System.Security.Cryptography;

using NUnit.Framework;

using TacticalDirector.SeasonSave;
using TacticalDirector.Transfers;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class CareerSessionTests
    {
        [Test]
        public void StartNew_ComposesTheFullCareer_AndWritesTheAutosaveSlot()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);

            Assert.AreEqual(CareerTestSupport.MANAGED_CLUB, session.ManagedClubId);
            Assert.IsNotNull(session.Loop.Career, "#29/#41 career state is wired.");
            Assert.IsNotNull(session.Loop.Progression, "#28 is the roster authority (KD-4).");
            Assert.IsNotNull(session.Loop.Discipline, "#44 tally is wired.");
            Assert.IsNotNull(session.Loop.TransfersSnapshot(), "#31 transfers are wired.");
            Assert.AreEqual(CareerChangeKind.Started, session.LastChange.Kind);
            Assert.IsNull(session.LastAutosaveError);

            CareerSlotSummary autosave = temp.Slots.Describe(CareerSaveSlot.Autosave);
            Assert.AreEqual(CareerSlotState.Ready, autosave.State);
            Assert.AreEqual(CareerTestSupport.WORLD_SEED, autosave.WorldSeed);
            Assert.AreEqual(session.ManagedClubName, autosave.ManagedClubName);
            Assert.AreEqual(0, autosave.SeasonNumber);
        }

        [Test]
        public void StartNew_RefusesAClubOutsideTheLeague()
        {
            using var temp = new TempSlots();
            Assert.Throws<ArgumentException>(() =>
                CareerSession.StartNew(CareerTestSupport.WORLD_SEED, 999, temp.Slots, RoundResolutionMode.QuickSimAll));
            Assert.AreEqual(CareerSlotState.Empty, temp.Slots.Describe(CareerSaveSlot.Autosave).State,
                "a refused start writes nothing.");
        }

        [Test]
        public void Autosave_FollowsRoundsAndRolls_NotDayAdvances()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            long afterStart = temp.Slots.Describe(CareerSaveSlot.Autosave).Sequence;

            session.Progress();
            Assert.AreEqual(CareerChangeKind.DayAdvanced, session.LastChange.Kind);
            Assert.AreEqual(afterStart, temp.Slots.Describe(CareerSaveSlot.Autosave).Sequence,
                "a day advance does not autosave.");

            CareerTestSupport.ProgressUntil(session, CareerProgressAction.PlayMatchday);
            session.Progress();
            CareerSlotSummary afterRound = temp.Slots.Describe(CareerSaveSlot.Autosave);
            Assert.Greater(afterRound.Sequence, afterStart, "a played round autosaves.");
            Assert.AreEqual(1, afterRound.RoundsPlayed);
            Assert.AreEqual(session.Loop.CurrentWorldDay, afterRound.WorldDay);
        }

#if !UNITY_5_3_OR_NEWER
        [Test]
        [Platform("Linux")]
        public void SingletonLeague_PreservesVersion8SaveBytesThroughSeasonRollover()
        {
            // T-CP-NEU-001. Captured on Linux with the .NET shim from pre-#43 commit 2bda4cc.
            // Each digest covers the match flag and all nine length-prefixed v8 save blocks. The season block
            // has kept match scores since ERR-030-062, so they are taken out again before the comparison.
            // Keep the reference on its capture platform because quick sim uses platform math.
            string[] expectedDigests =
            {
                "650D79FB0FB3CEB4656275921C2EBB89AAB184B94DFC6AB14FA06C1FC694DC47", // genesis
                "F0C0A736FCEDD95F8AA515EE9087CB0C2F11B9931B36F7456BD896EC180AB70B", // round-01
                "D38063CF7F7C75188893C55FBB68A9ED318FFD03E5EFB0394E5E2EBB430A1E86", // round-02
                "449E6AF9DEAFCF93630F78FED8B601D783F4276D0DBDD3762FE1C9ED17ED4143", // round-03
                "2DBC511273A7F5DF79D67F668B43985514578DD4E34211859777522B5FD6AD10", // round-04
                "24004F5CDFF7A095DF626AF364E32509F0A0B41BA17D42406606D595ACA1D722", // round-05
                "7265444C7EA37B91412E1FFDD13BAFCFE404E23C9FD4C76858248F99D1D7431C", // round-06
                "FFE98E316AE6C7A9163A54924C539FE399603D63EFD33E2CDD37B02186B42F2B", // round-07
                "ECA5453CE0A7CFA7147EED70B57EE9814A1A302AA809CDAA6C834260500C1746", // round-08
                "A924B8B5FDD39BF15349EE6B6D55A6E1387AA1ACE2CE851F7711E8358327711A", // round-09
                "528F3F94E6F2DD23E88AE1D25E6F2F955A2D1CA492C929094D338A535165938D", // round-10
                "49F31E0DC695BDC02684BBEF497DFC94DAB542F13EA178CF71E82E550EBEC8B6", // round-11
                "01047FFC7156EFB788F824BFEC998918EAF480D79DD092BB6D52D4126D99BDFF", // round-12
                "E989C5A959E99A84FA4142BBB3CA22111667A61107F182EE44F49B8F342393D6", // round-13
                "6352AA227A2C2275D2EA30D1C94EF45882EBFB8388453D9C75508004047A9A27", // round-14
                "7F85870D92E1E42B41810B8C587DA2DD7DCAC642229D6DF4C4E4FA6D3BC7ADEB", // round-15
                "4BE908EB3ED263F95FCAEDF40029D9F75908ACC4C67173497BDE44D1BAEB5850", // round-16
                "F15622C8FBED2307AF20050E285173342E1B998CF4706F6FAF3AD381FBD5045D", // round-17
                "B3CF2C26C9AFE9515DF5DB3250E9ACE296C1DBF2F3AAC1C830DE2B3141FA8F74", // round-18
                "701BD8F13CE00BCE92697A2FFF3284053F6E82013C068A159B888EE9EBDBB191", // round-19
                "C0D2ECC607B8D4B71A24BC3E0D14DC44FFF2570897CF2B7A2CDEE1CBF8097A18", // round-20
                "235CF2ADF96228AAFE8977269F8E08EBD4100AAC64CE3EC4C5593E9E541617B3", // round-21
                "4F8DB7510D0840752EA45DAA1E55966117BC511BD60E8C0F10FF5AFD944F4DEB", // round-22
                "AC3677BB8D5382290C3A5795D5055F25CBC626105141FAFB99EBAA0BF5AF542E", // round-23
                "E3F61B71951AA1D580F943936D1CB7192C38E541870BB81F9A38F6E8546057A4", // round-24
                "00684FF0EF92DE7D16B36507757C45BC74317B0E0E1CC025AD0ADC89BDD219F9", // round-25
                "F82C9C6ECD48DC67873E9E9AA28ACFADC37062CB42E354B129383E01B30055BB", // round-26
                "EBCB9530C1B8D7978669589AAF61D7A3F5123EEF0BBB082DE712CBAB9829BC2A", // round-27
                "8CA4A0244A33B87CAA8FDDBB5C214FE0236FA8151294484ED4A56EDABCF0651D", // round-28
                "14ED5BABF61854352B5195A76247835090182B844BAAAEEBFFDD858E10B36D1C", // round-29
                "EBC728960826C1F0209CDEED9AC645C4EEE5CE8577EF5B96B4744A30FEDAC71F", // round-30
                "DC3046C09F1BBBD1440120CEBE9C459A8BCBE283E15E51A7FA92D7685F02FCCD", // round-31
                "874352E7BCC84AC2D0F9256CAA4EB415970047049FFA5EF168B7B871622C552A", // round-32
                "F501B47C89E058ADBC03F3229AAC1CE06DFA8490678C7BAAA0D16C58277C71B0", // round-33
                "D2A487B1216B2B492EA8225230DD55E14A2D6F3357B38C4160AFAC282DE52ACA", // round-34
                "2E2A76BC097B30277FE3975F113DA770710BA4AC4193B1E2509F0F70879F198F", // round-35
                "FCD37133F5AC1D12A3FCADAC377287DF80990794799ECE3A2847701AB18111CF", // round-36
                "61D623A8B07D474602CDF594DE8DDEB6AD2CA0E658E1F737E9A446240C4A3425", // round-37
                "B5CA84B3930216F7DD9614D79C740BEF4796A80BFA0CDA5194205DE6D2EB4E79", // round-38
                "6013774C9D3598207F3256A0E3A0159B9138596DD625F9FE24E91FB1A2870F6D", // next-season
            };

            using var temp = new TempSlots();
            using var digest = SHA256.Create();
            CareerSession session = CareerSession.StartNew(0x5EED1EA6D0DEC0DEUL, 0, temp.Slots,
                RoundResolutionMode.QuickSimAll);
            string autosavePath = temp.Slots.SavePath(CareerSaveSlot.Autosave);
            const int expectedRoundCount = 38;

            Assert.AreEqual(expectedRoundCount, session.Loop.State.Calendar.RoundCount);
            CheckAutosave(0, "new career");
            for (int round = 1; round <= expectedRoundCount; round++)
            {
                CareerTestSupport.ProgressUntil(session, CareerProgressAction.PlayMatchday);
                session.Progress();
                CheckAutosave(round, $"matchday {round}");
            }

            CareerTestSupport.ProgressUntil(session, CareerProgressAction.StartNextSeason);
            session.Progress();
            Assert.AreEqual(1, session.Loop.State.SeasonNumber);
            CheckAutosave(expectedRoundCount + 1, "start of season two");

            void CheckAutosave(int checkpoint, string label)
            {
                Assert.IsNull(session.LastAutosaveError, label);
                byte[] frame = File.ReadAllBytes(autosavePath);
                using var reader = new BinaryReader(new MemoryStream(frame));
                Assert.AreEqual(9u, reader.ReadUInt32(), label);
                Assert.AreEqual(0, reader.ReadByte(), label);

                // Walk the v8 layout independently of the production frame decoder.
                const int legacyBlockCount = 9;
                const int seasonBlock = 1;
                using var legacy = new MemoryStream();
                using var writer = new BinaryWriter(legacy);
                writer.Write((byte)0);
                for (int block = 0; block < legacyBlockCount; block++)
                {
                    int length = reader.ReadInt32();
                    byte[] bytes = reader.ReadBytes(length);
                    Assert.AreEqual(length, bytes.Length, label);
                    Assert.Less(reader.BaseStream.Position, frame.Length, label);
                    if (block == seasonBlock) bytes = SeasonBlockWithoutScores(bytes, label);
                    writer.Write(bytes.Length);
                    writer.Write(bytes);
                }

                string actualDigest = BitConverter.ToString(digest.ComputeHash(legacy.ToArray()))
                    .Replace("-", string.Empty);
                Assert.AreEqual(expectedDigests[checkpoint], actualDigest, label);
            }
        }

        // Rewrites a format 3 season block as format 1, walking the layout independently of the production codec.
        // Format 2 added the home and away goals after each fixture's played flag, and format 3 added the finished
        // seasons after the board.
        private static byte[] SeasonBlockWithoutScores(byte[] block, string label)
        {
            const int seedSeasonAndManagedClub = 8 + 4 + 4;
            const int fixtureWithoutScore = 4 + 4 + 4 + 1;
            const int tableRow = 9 * 4, board = 4 + 4;
            using var reader = new BinaryReader(new MemoryStream(block));
            using var legacy = new MemoryStream();
            using var writer = new BinaryWriter(legacy);

            Assert.AreEqual(3u, reader.ReadUInt32(), label);
            writer.Write(1u);
            writer.Write(reader.ReadBytes(seedSeasonAndManagedClub));
            int clubs = reader.ReadInt32();
            writer.Write(clubs);
            writer.Write(reader.ReadBytes(clubs * sizeof(int)));
            int fixtures = reader.ReadInt32();
            writer.Write(fixtures);
            for (int i = 0; i < fixtures; i++)
            {
                writer.Write(reader.ReadBytes(fixtureWithoutScore));
                reader.ReadInt32();
                reader.ReadInt32();
            }

            writer.Write(reader.ReadBytes(sizeof(int)));
            int rounds = reader.ReadInt32();
            writer.Write(rounds);
            writer.Write(reader.ReadBytes(rounds * sizeof(uint)));
            int rows = reader.ReadInt32();
            writer.Write(rows);
            writer.Write(reader.ReadBytes(rows * tableRow + board));
            return legacy.ToArray();
        }
#endif

        [Test]
        public void Resume_WithAnUndefinedMode_LeavesAHealthySlotReady()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => CareerSession.Resume(temp.Slots, CareerSaveSlot.Manual1, (RoundResolutionMode)99));
            Assert.AreEqual(CareerSlotState.Ready, temp.Slots.Describe(CareerSaveSlot.Manual1).State,
                "a caller error is not the save's fault.");
            Assert.DoesNotThrow(() => CareerSession.Resume(temp.Slots, CareerSaveSlot.Manual1, RoundResolutionMode.QuickSimAll));
        }

        [Test]
        public void Continue_WithASaveThatNoLongerMatchesItsSidecar_MarksItDamaged_AndThenPicksTheNextSlot()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            uint manual1Day = temp.Slots.Describe(CareerSaveSlot.Manual1).WorldDay;
            session.Progress();
            session.SaveTo(CareerSaveSlot.Manual2);
            Assert.AreNotEqual(manual1Day, temp.Slots.Describe(CareerSaveSlot.Manual2).WorldDay);

            // Manual2 is the latest slot, but its file now holds Manual1's (valid) save.
            File.Copy(temp.Slots.SavePath(CareerSaveSlot.Manual1), temp.Slots.SavePath(CareerSaveSlot.Manual2), overwrite: true);

            Assert.Throws<InvalidDataException>(() =>
                CareerSession.ContinueLatest(temp.Slots, RoundResolutionMode.QuickSimAll));
            Assert.AreEqual(CareerSlotState.Damaged, temp.Slots.Describe(CareerSaveSlot.Manual2).State);
            Assert.IsFalse(temp.Slots.RestoreDamaged(CareerSaveSlot.Manual2),
                "a mismatched save cannot be restored to Ready.");

            CareerSession resumed = CareerSession.ContinueLatest(temp.Slots, RoundResolutionMode.QuickSimAll);
            Assert.AreEqual(manual1Day, resumed.Loop.CurrentWorldDay, "Continue moves on to Manual1.");
        }

        [Test]
        public void ResumedCareer_ContinuesExactlyAsTheUninterruptedOne()
        {
            using var tempA = new TempSlots();
            using var tempB = new TempSlots();
            CareerSession straight = CareerTestSupport.StartQuick(tempA.Slots);
            CareerSession interrupted = CareerTestSupport.StartQuick(tempB.Slots);

            // Play into round 2 on both, save one manually, resume it, and keep both going in lockstep.
            for (int r = 0; r < 2; r++)
            {
                CareerTestSupport.ProgressUntil(straight, CareerProgressAction.PlayMatchday);
                straight.Progress();
                CareerTestSupport.ProgressUntil(interrupted, CareerProgressAction.PlayMatchday);
                interrupted.Progress();
            }

            straight.Progress();
            interrupted.Progress();
            interrupted.SaveTo(CareerSaveSlot.Manual2);
            CareerSession resumed = CareerSession.Resume(tempB.Slots, CareerSaveSlot.Manual2, RoundResolutionMode.QuickSimAll);
            Assert.AreEqual(CareerChangeKind.Resumed, resumed.LastChange.Kind);
            Assert.AreEqual(interrupted.ManagedClubName, resumed.ManagedClubName);
            Assert.IsNotNull(resumed.Loop.TransfersSnapshot(), "resume must retain #31 wiring.");
            CollectionAssert.AreEqual(
                TransfersSaveCodec.Encode(interrupted.Loop.TransfersSnapshot()),
                TransfersSaveCodec.Encode(resumed.Loop.TransfersSnapshot()),
                "resume must preserve the saved contracts, window and committed spend.");

            for (int r = 0; r < 3; r++)
            {
                CareerTestSupport.ProgressUntil(straight, CareerProgressAction.PlayMatchday);
                straight.Progress();
                CareerTestSupport.ProgressUntil(resumed, CareerProgressAction.PlayMatchday);
                resumed.Progress();
            }

            Assert.AreEqual(straight.Loop.CurrentWorldDay, resumed.Loop.CurrentWorldDay);
            Assert.IsTrue(straight.Loop.State.FieldsEqual(resumed.Loop.State),
                "the resumed career's season state diverged from the uninterrupted one.");
            CollectionAssert.AreEqual(straight.Loop.Snapshot(), resumed.Loop.Snapshot());
            Assert.AreEqual(straight.LastChange.ManagedResult.HomeGoals, resumed.LastChange.ManagedResult.HomeGoals);
            Assert.AreEqual(straight.LastChange.ManagedResult.AwayGoals, resumed.LastChange.ManagedResult.AwayGoals);
        }

        [Test]
        public void ContinueLatest_PicksTheMostRecentlyWrittenSlot()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.Progress();
            session.SaveTo(CareerSaveSlot.Manual3);
            uint dayOfManual = session.Loop.CurrentWorldDay;

            CareerSession continued = CareerSession.ContinueLatest(temp.Slots, RoundResolutionMode.QuickSimAll);

            Assert.AreEqual(dayOfManual, continued.Loop.CurrentWorldDay,
                "Manual3 was written after the start autosave, so Continue loads it.");
        }

        [Test]
        public void ContinueLatest_WithNoSave_Throws()
        {
            using var temp = new TempSlots();
            Assert.Throws<InvalidOperationException>(() =>
                CareerSession.ContinueLatest(temp.Slots, RoundResolutionMode.QuickSimAll));
        }

        [Test]
        public void SaveTo_TheAutosaveSlot_IsRefused()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            Assert.Throws<ArgumentException>(() => session.SaveTo(CareerSaveSlot.Autosave));
            Assert.IsFalse(session.IsBusy, "a refused save leaves the session usable.");
        }

        [Test]
        public void Revision_AdvancesWithEveryOperation()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            int before = session.Revision;

            session.Progress();
            Assert.Greater(session.Revision, before);
            int afterProgress = session.Revision;
            session.SaveTo(CareerSaveSlot.Manual1);
            Assert.Greater(session.Revision, afterProgress);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-10-18 | —      | Initial creation (§5-P7): 8 session locks incl. resume ≡       |
// |         |            |        | uninterrupted (state + snapshot bytes).                        |
// | 1.1     | 2026-10-27 | —      | PR 519 review 2: +1 lock — an undefined mode on Resume leaves  |
// |         |            |        | the slot Ready (9 locks).                                      |
// | 1.2     | 2026-10-30 | —      | PR 521 merge: new careers wire #31; resume preserves its blob. |
// | 1.3     | 2026-11-25 | —      | +1 lock — Continue marks a digest-mismatched save Damaged and  |
// |         |            |        | the next Continue picks the older intact slot.                 |
// | 1.4 | 2026-12-22 | — | Verify the resumed competition binding against the frame. |
// | 1.5 | 2026-12-22 | — | Pin full-season save bytes against the pre-#43 baseline. |
// | 1.6 | 2026-12-22 | — | Use the season-save identity test for the registry contract. |
// | 1.7 | 2026-12-31 | — | The pre-#43 comparison takes the match scores of ERR-030-062 out of the season block. |
// | 1.8     | 2026-12-31 | —      | The save-byte lock also leaves out finished seasons (format 3). |
#endregion
