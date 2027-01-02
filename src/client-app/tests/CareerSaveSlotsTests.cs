// File:     src/client-app/tests/CareerSaveSlotsTests.cs
// Created:  2026-10-18
// Modified: 2027-01-01 (PR #607 review: interrupted overwrites in every state)
// Modified (prior): 2026-12-31 (PR #607 review: delete after an interrupted overwrite)
// Modified (prior): 2026-12-31 (PR #607 review: delete by content, lock, leftovers)
// Modified (prior): 2026-12-31 (PR #607 review: delete only the confirmed save)
// Modified (prior): 2026-12-31
// Modified (prior): 2026-12-22 (#43 T1)
// Prior-Modified: 2026-11-25
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P7 (D-P7-2, D-10), Code Standards #20
// Purpose:  Locks the slot store: empty listing, write/describe round trip, sequence-based latest,
//           D-10 incompatibility (listed, never loaded or continued) including nested sub-blob
//           versions, damage detection and invalidation, no stray temporary files after a write, and a
//           failed write never splitting the save from its sidecar, and recovery at open of a write
//           interrupted between its two swaps, which keeps every file when a sidecar is unreadable, and
//           a load refusing a save whose bytes no longer match its sidecar's digest.

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;

using NUnit.Framework;

using TacticalDirector.LivingWorld;
using TacticalDirector.SeasonSave;
using TacticalDirector.Transfers;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class CareerSaveSlotsTests
    {
        [Test]
        public void AFreshStore_ListsFourEmptySlots_AndHasNoLatest()
        {
            using var temp = new TempSlots();
            CareerSlotSummary[] rows = temp.Slots.List();

            Assert.AreEqual(1 + ClientAppConstants.CAREER_MANUAL_SLOT_COUNT, rows.Length);
            for (int i = 0; i < rows.Length; i++)
            {
                Assert.AreEqual((CareerSaveSlot)i, rows[i].Slot);
                Assert.AreEqual(CareerSlotState.Empty, rows[i].State);
            }

            Assert.IsFalse(temp.Slots.TryGetLatest(out _));
            Assert.Throws<InvalidOperationException>(() => temp.Slots.Load(CareerSaveSlot.Manual1));
        }

        [Test]
        public void Write_RecordsTheCareerFacts_AndLeavesNoTemporaryFiles()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.Progress();

            CareerSlotSummary written = session.SaveTo(CareerSaveSlot.Manual1);
            CareerSlotSummary read = temp.Slots.Describe(CareerSaveSlot.Manual1);

            Assert.AreEqual(CareerSlotState.Ready, read.State);
            Assert.AreEqual(written.Sequence, read.Sequence);
            Assert.AreEqual(SeasonSaveConstants.SEASON_SAVE_FORMAT_VERSION, read.SeasonSaveFormatVersion);
            Assert.AreEqual(CareerTestSupport.WORLD_SEED, read.WorldSeed);
            Assert.AreEqual(CareerTestSupport.MANAGED_CLUB, read.ManagedClubId);
            Assert.AreEqual(session.ManagedClubName, read.ManagedClubName);
            Assert.AreEqual(session.Loop.CurrentWorldDay, read.WorldDay);
            Assert.AreEqual(session.Loop.State.Calendar.RoundCount, read.RoundCount);
            Assert.AreEqual(session.Loop.State.PositionOf(session.ManagedClubId), read.LeaguePosition);
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.tmp"));
        }

        [Test]
        public void Latest_IsTheHighestSequence_NotTheSlotOrder()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual3);
            session.Progress();
            session.SaveTo(CareerSaveSlot.Manual1);

            Assert.IsTrue(temp.Slots.TryGetLatest(out CareerSlotSummary latest));
            Assert.AreEqual(CareerSaveSlot.Manual1, latest.Slot);
            Assert.Greater(latest.Sequence, temp.Slots.Describe(CareerSaveSlot.Manual3).Sequence);
            Assert.Greater(temp.Slots.Describe(CareerSaveSlot.Manual3).Sequence,
                temp.Slots.Describe(CareerSaveSlot.Autosave).Sequence);
        }

        [Test]
        public void ASaveFromAnotherFormatVersion_IsIncompatible_NeverLoadedOrContinued()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual2);

            string sidecar = Path.Combine(temp.Directory, "manual-2.slot");
            string text = File.ReadAllText(sidecar);
            string current = "seasonSaveFormat=" + SeasonSaveConstants.SEASON_SAVE_FORMAT_VERSION;
            Assert.IsTrue(text.Contains(current), "precondition: the sidecar records the format version.");
            File.WriteAllText(sidecar, text.Replace(current, "seasonSaveFormat=" + (SeasonSaveConstants.SEASON_SAVE_FORMAT_VERSION + 1)));

            CareerSlotSummary row = temp.Slots.Describe(CareerSaveSlot.Manual2);
            Assert.AreEqual(CareerSlotState.Incompatible, row.State);
            Assert.AreEqual(session.ManagedClubName, row.ManagedClubName, "an incompatible slot still shows what it was.");
            Assert.Throws<InvalidOperationException>(() => temp.Slots.Load(CareerSaveSlot.Manual2));
            Assert.IsTrue(temp.Slots.TryGetLatest(out CareerSlotSummary latest));
            Assert.AreEqual(CareerSaveSlot.Autosave, latest.Slot,
                "Continue skips the newer but incompatible slot (D-10).");

            session.SaveTo(CareerSaveSlot.Manual2);
            Assert.AreEqual(CareerSlotState.Ready, temp.Slots.Describe(CareerSaveSlot.Manual2).State,
                "an incompatible slot is freely overwritten.");
        }

        [Test]
        public void Version8Career_CanContinueAndUpgradeToVersion9()
        {
            using var current = new TempSlots();
            using var legacy = new TempSlots();
            CareerSession uninterrupted = CareerTestSupport.StartQuick(current.Slots);
            CareerTestSupport.ProgressUntil(uninterrupted, CareerProgressAction.PlayMatchday);
            uninterrupted.Progress();
            uninterrupted.SaveTo(CareerSaveSlot.Manual1);

            WriteVersion8Fixture(current, legacy);
            var reopened = new CareerSaveSlots(legacy.Directory);
            CareerSlotSummary before = reopened.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Ready, before.State);
            Assert.AreEqual(8u, before.SeasonSaveFormatVersion);
            Assert.AreEqual(1, before.RoundsPlayed);

            CareerSession resumed = CareerSession.ContinueLatest(reopened, RoundResolutionMode.QuickSimAll);
            Assert.AreEqual(before.WorldDay, resumed.Loop.CurrentWorldDay);
            Assert.AreEqual(before.RoundsPlayed, resumed.Loop.State.Calendar.NextRoundIndex);

            CareerTestSupport.ProgressUntil(uninterrupted, CareerProgressAction.PlayMatchday);
            uninterrupted.Progress();
            CareerTestSupport.ProgressUntil(resumed, CareerProgressAction.PlayMatchday);
            resumed.Progress();
            CareerSlotSummary upgraded = resumed.SaveTo(CareerSaveSlot.Manual1);

            Assert.AreEqual(CareerSlotState.Ready, upgraded.State);
            Assert.AreEqual(9u, upgraded.SeasonSaveFormatVersion);
            Assert.AreEqual(2, upgraded.RoundsPlayed);
            byte[] upgradedSave = File.ReadAllBytes(reopened.SavePath(CareerSaveSlot.Manual1));
            Assert.That(SeasonSaveCodec.Decode(upgradedSave).CompetitionBlob, Is.Not.Empty);
            CollectionAssert.AreEqual(File.ReadAllBytes(current.Slots.SavePath(CareerSaveSlot.Autosave)), upgradedSave);
            Assert.DoesNotThrow(() => CareerSession.Resume(reopened, CareerSaveSlot.Manual1, RoundResolutionMode.QuickSimAll));
        }

        private static void WriteVersion8Fixture(TempSlots current, TempSlots legacy)
        {
            SeasonSaveBlobs payloads = SeasonSaveCodec.Decode(
                File.ReadAllBytes(current.Slots.SavePath(CareerSaveSlot.Manual1)));
            using var frame = new MemoryStream();
            using var writer = new BinaryWriter(frame);
            writer.Write(8u);
            writer.Write((byte)0); // Career slots save between matches.
            foreach (byte[] block in new[]
            {
                payloads.WorldBlob, payloads.SeasonBlob, payloads.TrainingBlob, payloads.MedicalBlob,
                payloads.AppearanceBlob, payloads.ProgressionBlob, payloads.DisciplineBlob, payloads.FinanceBlob,
                payloads.TransfersBlob
            })
            {
                writer.Write((uint)block.Length);
                writer.Write(block);
            }

            byte[] save = frame.ToArray();
            File.WriteAllBytes(legacy.Slots.SavePath(CareerSaveSlot.Manual1), save);
            using var sha = SHA256.Create();
            string digest = BitConverter.ToString(sha.ComputeHash(save)).Replace("-", "").ToLowerInvariant();

            string[] sidecar = File.ReadAllLines(Path.Combine(current.Directory, "manual-1.slot"));
            for (int i = 0; i < sidecar.Length; i++)
            {
                string line = sidecar[i];
                if (line.StartsWith("seasonSaveFormat=", StringComparison.Ordinal))
                {
                    sidecar[i] = "seasonSaveFormat=8";
                }
                else if (line.StartsWith("nestedFormats=", StringComparison.Ordinal))
                {
                    // v8 has the same nested formats through transfers.
                    sidecar[i] = line.Substring(0, line.IndexOf(",competition=", StringComparison.Ordinal));
                }
                else if (line.StartsWith("saveDigest=", StringComparison.Ordinal))
                {
                    sidecar[i] = "saveDigest=" + digest;
                }
            }

            File.WriteAllLines(Path.Combine(legacy.Directory, "manual-1.slot"), sidecar);
        }

        [Test]
        public void AMissingSave_OrAnUnreadableSidecar_IsDamaged()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            session.SaveTo(CareerSaveSlot.Manual2);

            File.Delete(temp.Slots.SavePath(CareerSaveSlot.Manual1));
            File.WriteAllText(Path.Combine(temp.Directory, "manual-2.slot"), "not a sidecar");

            Assert.AreEqual(CareerSlotState.Damaged, temp.Slots.Describe(CareerSaveSlot.Manual1).State);
            Assert.AreEqual(CareerSlotState.Damaged, temp.Slots.Describe(CareerSaveSlot.Manual2).State);
            Assert.Throws<InvalidOperationException>(() => temp.Slots.Load(CareerSaveSlot.Manual2));
        }

        [Test]
        public void AFailedWrite_LeavesNoTemporaryFile_AndThePreviousSlotStateIntact()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);

            // A directory squatting on the destination makes the swap fail after the temp save is written.
            Directory.CreateDirectory(temp.Slots.SavePath(CareerSaveSlot.Manual1));

            Assert.Catch<IOException>(() => session.SaveTo(CareerSaveSlot.Manual1));
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.tmp"), "a failed write must clean up its temp file.");
            Assert.IsFalse(session.IsBusy);
            Assert.AreEqual(CareerSlotState.Ready, temp.Slots.Describe(CareerSaveSlot.Autosave).State);
        }

        [Test]
        public void AFailedSidecarWrite_KeepsThePreviousSaveAndSidecarAsAPair()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            CareerSlotSummary first = session.SaveTo(CareerSaveSlot.Manual1);
            byte[] firstBytes = File.ReadAllBytes(temp.Slots.SavePath(CareerSaveSlot.Manual1));
            session.Progress();
            Assert.AreNotEqual(first.WorldDay, session.Loop.CurrentWorldDay, "precondition: the career moved on.");

            // A directory squatting on the sidecar temp makes the metadata write fail.
            Directory.CreateDirectory(Path.Combine(temp.Directory, "manual-1.slot.tmp"));
            Assert.Catch(() => session.SaveTo(CareerSaveSlot.Manual1));

            CareerSlotSummary row = temp.Slots.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Ready, row.State);
            Assert.AreEqual(first.Sequence, row.Sequence);
            CollectionAssert.AreEqual(firstBytes, File.ReadAllBytes(temp.Slots.SavePath(CareerSaveSlot.Manual1)),
                "the previous save is not replaced when its sidecar cannot be written.");
            Assert.AreEqual(row.WorldDay, temp.Slots.Load(CareerSaveSlot.Manual1).World.CurrentWorldTick);
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.tmp"));
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.bak"));
        }

        [Test]
        public void AFailedSidecarSwap_PutsTheBackedUpSaveBack()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            string savePath = temp.Slots.SavePath(CareerSaveSlot.Manual1);
            byte[] firstBytes = File.ReadAllBytes(savePath);
            session.Progress();

            // A directory squatting on the sidecar itself: both temps are written and the save is
            // swapped in, then the sidecar swap fails — the rollback path.
            string sidecar = Path.Combine(temp.Directory, "manual-1.slot");
            File.Delete(sidecar);
            Directory.CreateDirectory(sidecar);
            Assert.Catch(() => session.SaveTo(CareerSaveSlot.Manual1));

            CollectionAssert.AreEqual(firstBytes, File.ReadAllBytes(savePath), "the backed-up save is restored.");
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.tmp"));
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.bak"), "a restored backup is consumed.");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ASaveFromAnotherNestedFormat_IsIncompatible(bool transfers)
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual2);

            // The same outer version, but another world-store or transfers sub-blob format.
            string sidecar = Path.Combine(temp.Directory, "manual-2.slot");
            string text = File.ReadAllText(sidecar);
            string stamp = "nestedFormats=" + CareerSaveSlots.NestedFormatStamp;
            Assert.IsTrue(text.Contains(stamp), "precondition: the sidecar records the nested stamp.");
            string key = transfers ? "transfers=" : "world=";
            uint version = transfers ? TransfersConstants.TRANSFERS_SAVE_FORMAT_VERSION
                : LivingWorldConstants.WORLD_STORE_FORMAT_VERSION;
            string current = key + version;
            string older = key + (version - 1);
            Assert.IsTrue(stamp.Contains(current), "precondition: the sub-blob format is recorded.");
            File.WriteAllText(sidecar, text.Replace(stamp, stamp.Replace(current, older)));

            CareerSlotSummary row = temp.Slots.Describe(CareerSaveSlot.Manual2);
            Assert.AreEqual(CareerSlotState.Incompatible, row.State);
            Assert.AreEqual(SeasonSaveConstants.SEASON_SAVE_FORMAT_VERSION, row.SeasonSaveFormatVersion,
                "precondition: only the nested version differs.");
            Assert.Throws<InvalidOperationException>(() => temp.Slots.Load(CareerSaveSlot.Manual2));
            Assert.IsTrue(temp.Slots.TryGetLatest(out CareerSlotSummary latest));
            Assert.AreEqual(CareerSaveSlot.Autosave, latest.Slot);
        }

        [Test]
        public void AnOlderSidecarLayout_IsIncompatible_AndACurrentOneWithoutTheStamp_IsDamaged()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            session.SaveTo(CareerSaveSlot.Manual2);

            string currentFormat = "format=" + ClientAppConstants.CAREER_SLOT_META_FORMAT_VERSION + "\n";
            string stampLine = "nestedFormats=" + CareerSaveSlots.NestedFormatStamp + "\n";
            string one = Path.Combine(temp.Directory, "manual-1.slot");
            string two = Path.Combine(temp.Directory, "manual-2.slot");
            File.WriteAllText(one, File.ReadAllText(one).Replace(stampLine, "").Replace(currentFormat, "format=1\n"));
            File.WriteAllText(two, File.ReadAllText(two).Replace(stampLine, ""));

            Assert.AreEqual(CareerSlotState.Incompatible, temp.Slots.Describe(CareerSaveSlot.Manual1).State,
                "a sidecar of the earlier layout is a D-10 incompatible save, not a damaged one.");
            Assert.AreEqual(CareerSlotState.Damaged, temp.Slots.Describe(CareerSaveSlot.Manual2).State);
        }

        [Test]
        public void TheNestedStamp_CoversEverySubBlobTheClientWrites()
        {
            // Drift guard: a new season-save sub-blob must join CareerSaveSlots.NestedFormatStamp. The
            // stamp is the ten mandatory blobs plus the world snapshot nested in the world blob; the
            // optional match blob is the one the client never writes.
            int blobFields = typeof(SeasonSaveBlobs)
                .GetFields(BindingFlags.Public | BindingFlags.Instance)
                .Count(f => f.FieldType == typeof(byte[]));
            Assert.AreEqual(11, blobFields, "SeasonSaveBlobs changed: update NestedFormatStamp and this pin.");
            Assert.AreEqual(blobFields, CareerSaveSlots.NestedFormatStamp.Split(',').Length);
        }

        [Test]
        public void MarkDamaged_KeepsTheSaveBytes_AndTheSlotIsOverwritable()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);

            Assert.IsTrue(temp.Slots.MarkDamaged(CareerSaveSlot.Manual1));
            Assert.AreEqual(CareerSlotState.Damaged, temp.Slots.Describe(CareerSaveSlot.Manual1).State);
            Assert.IsTrue(File.Exists(temp.Slots.SavePath(CareerSaveSlot.Manual1)));

            session.SaveTo(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Ready, temp.Slots.Describe(CareerSaveSlot.Manual1).State);
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.damaged"),
                "a write replaces the set-aside sidecar of the save it overwrote.");
            Assert.IsFalse(temp.Slots.RestoreDamaged(CareerSaveSlot.Manual1), "nothing is left to restore.");
        }

        [Test]
        public void RestoreDamaged_UndoesMarkDamaged_WhileTheSidecarStillMatchesTheSave()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            CareerSlotSummary written = session.SaveTo(CareerSaveSlot.Manual1);

            // A load that failed on this build's code, not the file: the invalidation must be undoable.
            Assert.IsTrue(temp.Slots.MarkDamaged(CareerSaveSlot.Manual1));
            Assert.IsTrue(File.Exists(Path.Combine(temp.Directory, "manual-1.slot.damaged")),
                "the sidecar is set aside, not deleted.");

            Assert.IsTrue(temp.Slots.RestoreDamaged(CareerSaveSlot.Manual1));
            CareerSlotSummary row = temp.Slots.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Ready, row.State);
            Assert.AreEqual(written.Sequence, row.Sequence);
            Assert.IsTrue(temp.Slots.TryGetLatest(out CareerSlotSummary latest));
            Assert.AreEqual(CareerSaveSlot.Manual1, latest.Slot);
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.damaged"));
        }

        [Test]
        public void RestoreDamaged_Refuses_WhenTheSaveNoLongerMatches()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            string savePath = temp.Slots.SavePath(CareerSaveSlot.Manual1);

            temp.Slots.MarkDamaged(CareerSaveSlot.Manual1);
            File.WriteAllBytes(savePath, new byte[] { 1, 2, 3 });

            Assert.IsFalse(temp.Slots.RestoreDamaged(CareerSaveSlot.Manual1));
            Assert.AreEqual(CareerSlotState.Damaged, temp.Slots.Describe(CareerSaveSlot.Manual1).State);
            Assert.IsTrue(File.Exists(Path.Combine(temp.Directory, "manual-1.slot.damaged")),
                "a refused restore keeps the set-aside sidecar.");
        }

        [Test]
        public void ASequenceHandedOutWhileASlotIsSetAside_NeverTiesWithIt()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            CareerSlotSummary setAside = session.SaveTo(CareerSaveSlot.Manual1);
            temp.Slots.MarkDamaged(CareerSaveSlot.Manual1);

            CareerSlotSummary newer = session.SaveTo(CareerSaveSlot.Manual2);
            Assert.IsTrue(temp.Slots.RestoreDamaged(CareerSaveSlot.Manual1));

            Assert.Greater(newer.Sequence, setAside.Sequence);
            Assert.IsTrue(temp.Slots.TryGetLatest(out CareerSlotSummary latest));
            Assert.AreEqual(CareerSaveSlot.Manual2, latest.Slot, "the save written meanwhile stays the latest.");
        }

        [Test]
        public void AnInterruptedSidecarSwap_ThatLeftThePreviousSidecarOnlyAsItsBackup_IsRecovered()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            CareerSlotSummary written = session.SaveTo(CareerSaveSlot.Manual1);
            string sidecar = Path.Combine(temp.Directory, "manual-1.slot");

            // File.Replace can fail after renaming the replaced file to the backup name; with the save
            // already put back, the previous sidecar then exists only as its backup.
            File.Move(sidecar, sidecar + ".bak");
            Assert.AreEqual(CareerSlotState.Damaged, temp.Slots.Describe(CareerSaveSlot.Manual1).State,
                "precondition: without recovery the slot is unusable.");

            var reopened = new CareerSaveSlots(temp.Directory);
            CareerSlotSummary row = reopened.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Ready, row.State);
            Assert.AreEqual(written.Sequence, row.Sequence);
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.bak"));
        }

        [Test]
        public void AnInterruptedFirstSave_IsCompletedWhenTheStoreReopens()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            CareerSlotSummary written = session.SaveTo(CareerSaveSlot.Manual1);

            // Between the two swaps of a first write: the save is in place, its sidecar still staged.
            string sidecar = Path.Combine(temp.Directory, "manual-1.slot");
            File.Move(sidecar, sidecar + ".tmp");
            Assert.AreEqual(CareerSlotState.Damaged, temp.Slots.Describe(CareerSaveSlot.Manual1).State,
                "precondition: without recovery the slot is unusable.");

            var reopened = new CareerSaveSlots(temp.Directory);
            CareerSlotSummary row = reopened.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Ready, row.State);
            Assert.AreEqual(written.Sequence, row.Sequence);
            Assert.IsTrue(reopened.TryGetLatest(out CareerSlotSummary latest));
            Assert.AreEqual(CareerSaveSlot.Manual1, latest.Slot);
            Assert.AreEqual(row.WorldDay, reopened.Load(CareerSaveSlot.Manual1).World.CurrentWorldTick);
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.tmp"));
        }

        [Test]
        public void AnInterruptedOverwrite_WithTheSaveSwappedIn_IsCompletedWhenTheStoreReopens()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            session.Progress();
            CareerSlotSummary newer = session.SaveTo(CareerSaveSlot.Manual2);

            // Stage Manual1 as an overwrite interrupted after its save swap: the old save is the
            // backup, the new save is live, the new sidecar is staged, the old sidecar still in place.
            string save1 = temp.Slots.SavePath(CareerSaveSlot.Manual1);
            File.Move(save1, save1 + ".bak");
            File.Copy(temp.Slots.SavePath(CareerSaveSlot.Manual2), save1);
            File.Copy(Path.Combine(temp.Directory, "manual-2.slot"), Path.Combine(temp.Directory, "manual-1.slot.tmp"));
            // Interrupted inside the sidecar's own replace: the old sidecar already moved to its backup.
            File.Move(Path.Combine(temp.Directory, "manual-1.slot"), Path.Combine(temp.Directory, "manual-1.slot.bak"));

            var reopened = new CareerSaveSlots(temp.Directory);
            CareerSlotSummary row = reopened.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Ready, row.State);
            Assert.AreEqual(newer.WorldDay, row.WorldDay, "the staged sidecar describing the live save is swapped in.");
            Assert.AreEqual(newer.WorldDay, reopened.Load(CareerSaveSlot.Manual1).World.CurrentWorldTick);
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.tmp"));
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.bak"));
        }

        [Test]
        public void AnInterruptedOverwrite_WhoseSidecarWasLost_PutsTheBackupBack()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            CareerSlotSummary older = session.SaveTo(CareerSaveSlot.Manual1);
            string save1 = temp.Slots.SavePath(CareerSaveSlot.Manual1);
            byte[] olderBytes = File.ReadAllBytes(save1);
            session.Progress();
            session.SaveTo(CareerSaveSlot.Manual2);

            // The new save is live and the old one is the backup, but the staged sidecar is truncated.
            File.Move(save1, save1 + ".bak");
            File.Copy(temp.Slots.SavePath(CareerSaveSlot.Manual2), save1);
            File.WriteAllText(Path.Combine(temp.Directory, "manual-1.slot.tmp"), "format=2\nseq");

            var reopened = new CareerSaveSlots(temp.Directory);
            CareerSlotSummary row = reopened.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Ready, row.State);
            Assert.AreEqual(older.Sequence, row.Sequence);
            CollectionAssert.AreEqual(olderBytes, File.ReadAllBytes(save1), "the previous pair is put back.");
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.tmp"));
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.bak"));
        }

        [Test]
        public void ALockedStagedSidecar_IsKeptByRecovery_AndRecoveredOnceUnlocked()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            CareerSlotSummary written = session.SaveTo(CareerSaveSlot.Manual1);
            string staged = Path.Combine(temp.Directory, "manual-1.slot.tmp");
            File.Move(Path.Combine(temp.Directory, "manual-1.slot"), staged);

            // Unreadable is not invalid: recovery must stop, not judge the sidecar and delete it.
            using (new FileStream(staged, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                Assert.DoesNotThrow(() => new CareerSaveSlots(temp.Directory));
            }

            Assert.IsTrue(File.Exists(staged), "the staged sidecar survives a recovery that could not read it.");
            var reopened = new CareerSaveSlots(temp.Directory);
            CareerSlotSummary row = reopened.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Ready, row.State);
            Assert.AreEqual(written.Sequence, row.Sequence);
            Assert.IsTrue(reopened.TryGetLatest(out _));
        }

        [Test]
        public void StrayTempsBesideAConsistentPair_AreRemovedAndThePairKept()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            CareerSlotSummary written = session.SaveTo(CareerSaveSlot.Manual1);
            string save1 = temp.Slots.SavePath(CareerSaveSlot.Manual1);
            byte[] bytes = File.ReadAllBytes(save1);

            // A write that stopped before its first swap, plus a backup left after a completed one.
            File.WriteAllText(save1 + ".tmp", "partial");
            File.WriteAllText(save1 + ".tmp.tmp", "partial");
            File.WriteAllText(Path.Combine(temp.Directory, "manual-1.slot.tmp"), "partial");
            File.WriteAllText(save1 + ".bak", "previous");

            var reopened = new CareerSaveSlots(temp.Directory);
            Assert.AreEqual(written.Sequence, reopened.Describe(CareerSaveSlot.Manual1).Sequence);
            CollectionAssert.AreEqual(bytes, File.ReadAllBytes(save1));
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.tmp"));
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.bak"));
        }

        [Test]
        public void ASetAsideSlot_IsNotRevivedOrRolledBack_ByStaleBackups()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            string save1 = temp.Slots.SavePath(CareerSaveSlot.Manual1);
            string sidecar1 = Path.Combine(temp.Directory, "manual-1.slot");
            byte[] olderSave = File.ReadAllBytes(save1);
            byte[] olderSidecar = File.ReadAllBytes(sidecar1);
            session.Progress();
            session.SaveTo(CareerSaveSlot.Manual1);
            byte[] newerSave = File.ReadAllBytes(save1);

            // A committed write whose backup cleanup failed, then a load failure set the slot aside.
            File.WriteAllBytes(save1 + ".bak", olderSave);
            File.WriteAllBytes(sidecar1 + ".bak", olderSidecar);
            Assert.IsTrue(temp.Slots.MarkDamaged(CareerSaveSlot.Manual1));

            var reopened = new CareerSaveSlots(temp.Directory);
            Assert.AreEqual(CareerSlotState.Damaged, reopened.Describe(CareerSaveSlot.Manual1).State,
                "the stale backup must not make the set-aside slot Ready again.");
            CollectionAssert.AreEqual(newerSave, File.ReadAllBytes(save1), "the committed save is not rolled back.");
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.bak"));
            Assert.IsTrue(reopened.RestoreDamaged(CareerSaveSlot.Manual1), "the slot can still be restored.");
        }

        [Test]
        public void AnOverwriteOfASetAsideSlot_InterruptedInsideTheSaveSwap_KeepsItsSaveRestorable()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            CareerSlotSummary setAside = session.SaveTo(CareerSaveSlot.Manual1);
            string save1 = temp.Slots.SavePath(CareerSaveSlot.Manual1);
            byte[] setAsideBytes = File.ReadAllBytes(save1);
            temp.Slots.MarkDamaged(CareerSaveSlot.Manual1);
            session.Progress();
            session.SaveTo(CareerSaveSlot.Manual2);

            // File.Replace moved the old save to its backup and stopped before the new one moved in.
            File.Move(save1, save1 + ".bak");
            File.Copy(temp.Slots.SavePath(CareerSaveSlot.Manual2), save1 + ".tmp");
            File.Copy(Path.Combine(temp.Directory, "manual-2.slot"), Path.Combine(temp.Directory, "manual-1.slot.tmp"));

            var reopened = new CareerSaveSlots(temp.Directory);
            Assert.AreEqual(CareerSlotState.Damaged, reopened.Describe(CareerSaveSlot.Manual1).State);
            CollectionAssert.AreEqual(setAsideBytes, File.ReadAllBytes(save1), "the only copy of the save is put back.");
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.bak"));
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.tmp"));
            Assert.IsTrue(reopened.RestoreDamaged(CareerSaveSlot.Manual1));
            Assert.AreEqual(setAside.Sequence, reopened.Describe(CareerSaveSlot.Manual1).Sequence);
        }

        [Test]
        public void FinishingAnInterruptedOverwriteOfASetAsideSlot_ClearsTheSetAsideSidecar()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            temp.Slots.MarkDamaged(CareerSaveSlot.Manual1);
            session.Progress();
            CareerSlotSummary newer = session.SaveTo(CareerSaveSlot.Manual2);

            // The overwrite's save swap landed; its sidecar is still staged.
            string save1 = temp.Slots.SavePath(CareerSaveSlot.Manual1);
            File.Move(save1, save1 + ".bak");
            File.Copy(temp.Slots.SavePath(CareerSaveSlot.Manual2), save1);
            File.Copy(Path.Combine(temp.Directory, "manual-2.slot"), Path.Combine(temp.Directory, "manual-1.slot.tmp"));

            var reopened = new CareerSaveSlots(temp.Directory);
            CareerSlotSummary row = reopened.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Ready, row.State);
            Assert.AreEqual(newer.WorldDay, row.WorldDay);
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.damaged"), "a finished write clears it, as Write does.");
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.bak"));
        }

        [Test]
        public void AWriteThatCannotClearALeftover_StillSucceeds()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            temp.Slots.MarkDamaged(CareerSaveSlot.Manual1);
            string damaged = Path.Combine(temp.Directory, "manual-1.slot.damaged");

            // Cleanup after the new pair is live is best effort: a held file must not fail the write.
            CareerSlotSummary written;
            using (new FileStream(damaged, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                written = session.SaveTo(CareerSaveSlot.Manual1);
            }

            CareerSlotSummary row = temp.Slots.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Ready, row.State);
            Assert.AreEqual(written.Sequence, row.Sequence);
            Assert.IsFalse(temp.Slots.RestoreDamaged(CareerSaveSlot.Manual1), "a live sidecar is never replaced.");
        }

        [Test]
        public void ASidecarBackupThatPairsWithNothing_IsDropped_SoLaterOpensSkipRecovery()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            string sidecar1 = Path.Combine(temp.Directory, "manual-1.slot");
            File.Copy(sidecar1, sidecar1 + ".bak");
            File.WriteAllBytes(temp.Slots.SavePath(CareerSaveSlot.Manual1), new byte[] { 1, 2, 3 });

            var reopened = new CareerSaveSlots(temp.Directory);
            Assert.AreEqual(CareerSlotState.Ready, reopened.Describe(CareerSaveSlot.Manual1).State,
                "Describe reads the sidecar, not the save; a later load failure invalidates the slot.");
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "*.slot.bak"));
        }

        [Test]
        public void Load_RefusesASaveWhoseBytesNoLongerMatchItsSidecar()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            session.Progress();
            session.SaveTo(CareerSaveSlot.Manual2);

            // A different but valid save under Manual2's sidecar: #30's decoder accepts it, so only the
            // recorded digest can tell that the file is not the one this sidecar describes.
            File.Copy(temp.Slots.SavePath(CareerSaveSlot.Manual1), temp.Slots.SavePath(CareerSaveSlot.Manual2), overwrite: true);

            Assert.AreEqual(CareerSlotState.Ready, temp.Slots.Describe(CareerSaveSlot.Manual2).State,
                "Describe reads the sidecar only; the digest is checked on load.");
            Assert.Throws<InvalidDataException>(() => temp.Slots.Load(CareerSaveSlot.Manual2));
            Assert.DoesNotThrow(() => temp.Slots.Load(CareerSaveSlot.Manual1), "an intact slot still loads.");
        }

        [Test]
        public void Delete_RemovesEveryFileOfTheSlot_AndContinueMovesOn()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            string save = temp.Slots.SavePath(CareerSaveSlot.Manual1);
            // Leftovers of an interrupted write: a reopened store would restore the save from its backup.
            foreach (string leftover in new[] { ".tmp", ".tmp.tmp", ".bak" }) File.Copy(save, save + leftover);
            string sidecar = Path.ChangeExtension(save, ".slot");
            foreach (string leftover in new[] { ".tmp", ".bak", ".damaged" }) File.Copy(sidecar, sidecar + leftover);

            Assert.AreEqual(CareerDeleteOutcome.Deleted, temp.Slots.Delete(temp.Slots.Describe(CareerSaveSlot.Manual1)));

            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "manual-1*"));
            Assert.AreEqual(2, Directory.GetFiles(temp.Directory, "autosave*").Length, "Other saves are untouched.");
            var reopened = new CareerSaveSlots(temp.Directory);
            Assert.AreEqual(CareerSlotState.Empty, reopened.Describe(CareerSaveSlot.Manual1).State);
            Assert.IsTrue(reopened.TryGetLatest(out CareerSlotSummary latest));
            Assert.AreEqual(CareerSaveSlot.Autosave, latest.Slot);
            Assert.AreEqual(CareerDeleteOutcome.Deleted, reopened.Delete(reopened.Describe(CareerSaveSlot.Manual1)),
                "An empty slot stays empty.");
        }

        [Test]
        public void Delete_RemovesASaveThatCannotBeLoaded()
        {
            using var temp = new TempSlots();
            CareerTestSupport.StartQuick(temp.Slots);
            Assert.IsTrue(temp.Slots.MarkDamaged(CareerSaveSlot.Autosave));
            temp.Slots.Delete(temp.Slots.Describe(CareerSaveSlot.Autosave));
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "autosave*"));
        }

        [Test]
        public void Delete_OfASaveInUse_FailsAndTheSaveStillLoads()
        {
            if (Path.DirectorySeparatorChar != '\\') Assert.Ignore("Only Windows refuses to delete a file in use.");
            using var temp = new TempSlots();
            CareerTestSupport.StartQuick(temp.Slots);
            using (File.Open(temp.Slots.SavePath(CareerSaveSlot.Autosave), FileMode.Open, FileAccess.Read, FileShare.Read))
                Assert.Throws<IOException>(() => temp.Slots.Delete(temp.Slots.Describe(CareerSaveSlot.Autosave)));
            Assert.AreEqual(CareerSlotState.Ready, temp.Slots.Describe(CareerSaveSlot.Autosave).State);
            Assert.DoesNotThrow(() => temp.Slots.Load(CareerSaveSlot.Autosave));
        }

        /// <summary>Two running games share the folder; the second one writes between the question and the answer.</summary>
        [TestCase(false)]
        [TestCase(true)]
        public void Delete_OfASaveThatWasReplacedSinceItWasShown_DeletesNothing(bool isDamaged)
        {
            using var temp = new TempSlots();
            CareerTestSupport.StartQuick(temp.Slots);
            if (isDamaged) Assert.IsTrue(temp.Slots.MarkDamaged(CareerSaveSlot.Autosave));
            CareerSlotSummary shown = temp.Slots.Describe(CareerSaveSlot.Autosave);

            var other = new CareerSaveSlots(temp.Directory);
            CareerSession.StartNew(CareerTestSupport.WORLD_SEED + 1, CareerTestSupport.MANAGED_CLUB + 1, other, RoundResolutionMode.QuickSimAll);
            if (isDamaged) Assert.IsTrue(other.MarkDamaged(CareerSaveSlot.Autosave));

            Assert.AreEqual(CareerDeleteOutcome.SlotChanged, temp.Slots.Delete(in shown));
            Assert.IsTrue(File.Exists(temp.Slots.SavePath(CareerSaveSlot.Autosave)));
            CareerSlotSummary now = temp.Slots.Describe(CareerSaveSlot.Autosave);
            Assert.AreEqual(CareerDeleteOutcome.Deleted, temp.Slots.Delete(in now), "The new save goes once it is confirmed itself.");
            Assert.AreEqual(CareerSlotState.Empty, temp.Slots.Describe(CareerSaveSlot.Autosave).State);
        }

        /// <summary>A copy can keep the time of the file it replaces, so only the contents tell two saves apart.</summary>
        [TestCase(false)]
        [TestCase(true)]
        public void Delete_OfASaveReplacedWithTheSameFileTime_DeletesNothing(bool isDamaged)
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            session.Progress();
            session.SaveTo(CareerSaveSlot.Manual2);
            if (isDamaged) Assert.IsTrue(temp.Slots.MarkDamaged(CareerSaveSlot.Manual1));
            string save = temp.Slots.SavePath(CareerSaveSlot.Manual1);
            CareerSlotSummary shown = temp.Slots.Describe(CareerSaveSlot.Manual1);
            System.DateTime time = File.GetLastWriteTimeUtc(save);
            File.Copy(temp.Slots.SavePath(CareerSaveSlot.Manual2), save, overwrite: true);
            File.SetLastWriteTimeUtc(save, time);

            CareerSlotSummary now = temp.Slots.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual((shown.State, shown.SavedAtUtc), (now.State, now.SavedAtUtc), "precondition: only the contents differ.");
            Assert.AreEqual(CareerDeleteOutcome.SlotChanged, temp.Slots.Delete(in shown));
            Assert.IsTrue(File.Exists(save));
            now = temp.Slots.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Damaged, now.State, "the description fits no save, so it is set aside.");
            Assert.AreEqual(CareerDeleteOutcome.Deleted, temp.Slots.Delete(in now));
        }

        /// <summary>
        /// Another game died between the two swaps of an overwrite: the slot lists the old career over the new save. The
        /// player who confirms the old career must not lose the new one.
        /// </summary>
        [TestCase(CareerSlotState.Ready, true)]
        [TestCase(CareerSlotState.Incompatible, true)]
        [TestCase(CareerSlotState.Incompatible, false)]
        [TestCase(CareerSlotState.Damaged, true)]
        public void Delete_AfterAnInterruptedOverwrite_KeepsTheNewSave_AndShowsIt(CareerSlotState old, bool hasDigest)
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            session.Progress();
            session.SaveTo(CareerSaveSlot.Manual2);
            if (old == CareerSlotState.Damaged) Assert.IsTrue(temp.Slots.MarkDamaged(CareerSaveSlot.Manual1));
            if (old == CareerSlotState.Incompatible) MakeIncompatible(temp, hasDigest);
            string save = InterruptAnOverwrite(temp);
            byte[] written = File.ReadAllBytes(save);
            CareerSlotSummary shown = temp.Slots.Describe(CareerSaveSlot.Manual1), newer = temp.Slots.Describe(CareerSaveSlot.Manual2);
            Assert.AreEqual(old, shown.State, "precondition");
            Assert.AreNotEqual(newer.Sequence, shown.Sequence, "precondition: the old career is listed.");

            Assert.AreEqual(CareerDeleteOutcome.SlotChanged, temp.Slots.Delete(in shown));
            Assert.AreEqual(written, File.ReadAllBytes(save));
            CareerSlotSummary now = temp.Slots.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual((CareerSlotState.Ready, newer.Sequence, newer.WorldDay), (now.State, now.Sequence, now.WorldDay));
            Assert.DoesNotThrow(() => temp.Slots.Load(CareerSaveSlot.Manual1));
            Assert.AreEqual(CareerDeleteOutcome.Deleted, temp.Slots.Delete(in now), "It goes once it is confirmed itself.");
        }

        /// <summary>The first sidecar layout records no digest, so only the replaced save's backup shows the interruption.</summary>
        [Test]
        public void Delete_ThroughAnOldLayout_WithTheNewDescriptionLost_KeepsTheNewSave()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            session.Progress();
            session.SaveTo(CareerSaveSlot.Manual2);
            MakeIncompatible(temp, hasDigest: false);
            string save = InterruptAnOverwrite(temp);
            File.Delete(Path.Combine(temp.Directory, "manual-1.slot.tmp"));
            CareerSlotSummary shown = temp.Slots.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Incompatible, shown.State, "precondition");

            Assert.AreEqual(CareerDeleteOutcome.SlotChanged, temp.Slots.Delete(in shown));
            Assert.IsTrue(File.Exists(save));
            CareerSlotSummary now = temp.Slots.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Damaged, now.State);
            Assert.AreEqual(CareerDeleteOutcome.Deleted, temp.Slots.Delete(in now));
        }

        /// <summary>A repair that a file in use prevents must not be skipped: the player would delete the new save.</summary>
        [Test]
        public void Delete_WhenTheInterruptedOverwriteCannotBeRepaired_Fails()
        {
            if (Path.DirectorySeparatorChar != '\\') Assert.Ignore("Only Windows refuses to move a file in use.");
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            session.SaveTo(CareerSaveSlot.Manual1);
            session.Progress();
            session.SaveTo(CareerSaveSlot.Manual2);
            Assert.IsTrue(temp.Slots.MarkDamaged(CareerSaveSlot.Manual1));
            string save = InterruptAnOverwrite(temp);
            CareerSlotSummary shown = temp.Slots.Describe(CareerSaveSlot.Manual1);
            using (File.Open(Path.Combine(temp.Directory, "manual-1.slot.tmp"), FileMode.Open, FileAccess.Read, FileShare.None))
                Assert.Throws<IOException>(() => temp.Slots.Delete(in shown));
            Assert.IsTrue(File.Exists(save));
            Assert.AreEqual(CareerDeleteOutcome.SlotChanged, temp.Slots.Delete(in shown), "the file is free again, so the slot is repaired.");
            Assert.AreEqual(CareerSlotState.Ready, temp.Slots.Describe(CareerSaveSlot.Manual1).State);
        }

        /// <summary>An incompatible save that no write interrupted goes at the first confirmation.</summary>
        [TestCase(true)]
        [TestCase(false)]
        public void Delete_RemovesAnIncompatibleSave(bool hasDigest)
        {
            using var temp = new TempSlots();
            CareerTestSupport.StartQuick(temp.Slots).SaveTo(CareerSaveSlot.Manual1);
            MakeIncompatible(temp, hasDigest);
            CareerSlotSummary shown = temp.Slots.Describe(CareerSaveSlot.Manual1);
            Assert.AreEqual(CareerSlotState.Incompatible, shown.State, "precondition");
            Assert.AreEqual(CareerDeleteOutcome.Deleted, temp.Slots.Delete(in shown));
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "manual-1*"));
        }

        // Manual slot 1 as another build wrote it: a later save version, or the first sidecar layout without a digest.
        private static void MakeIncompatible(TempSlots temp, bool hasDigest)
        {
            string sidecar = Path.Combine(temp.Directory, "manual-1.slot");
            string[] lines = File.ReadAllLines(sidecar);
            string version = "seasonSaveFormat=" + SeasonSaveConstants.SEASON_SAVE_FORMAT_VERSION;
            Assert.Contains(version, lines, "precondition: the sidecar records the format version.");
            File.WriteAllLines(sidecar, hasDigest
                ? System.Array.ConvertAll(lines, line => line == version ? "seasonSaveFormat=" + (SeasonSaveConstants.SEASON_SAVE_FORMAT_VERSION + 1) : line)
                : System.Array.ConvertAll(System.Array.FindAll(lines, line => !line.StartsWith("saveDigest=") && !line.StartsWith("nestedFormats=")),
                    line => line.StartsWith("format=") ? "format=1" : line));
        }

        // Manual slot 2's save is written over manual slot 1, and the game dies before the description follows.
        private static string InterruptAnOverwrite(TempSlots temp)
        {
            string save = temp.Slots.SavePath(CareerSaveSlot.Manual1);
            File.Copy(save, save + ".bak");
            File.Copy(temp.Slots.SavePath(CareerSaveSlot.Manual2), save, overwrite: true);
            File.Copy(Path.Combine(temp.Directory, "manual-2.slot"), Path.Combine(temp.Directory, "manual-1.slot.tmp"));
            return save;
        }

        /// <summary>Another running game that is writing holds the lock file, so nothing here changes a file meanwhile.</summary>
        [Test]
        public void AnotherGamesWrite_KeepsEveryChangeOut()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            CareerSlotSummary shown = temp.Slots.Describe(CareerSaveSlot.Autosave);
            string save = temp.Slots.SavePath(CareerSaveSlot.Autosave);
            string unfinished = temp.Slots.SavePath(CareerSaveSlot.Manual1) + ".tmp";
            File.WriteAllBytes(unfinished, new byte[] { 1 });
            using (new FileStream(Path.Combine(temp.Directory, "careers.lock"), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                Assert.Throws<IOException>(() => temp.Slots.Delete(in shown));
                Assert.Throws<IOException>(() => session.SaveTo(CareerSaveSlot.Manual2));
                Assert.IsFalse(temp.Slots.MarkDamaged(CareerSaveSlot.Autosave));
                Assert.AreEqual(CareerSlotState.Ready, new CareerSaveSlots(temp.Directory).Describe(CareerSaveSlot.Autosave).State,
                    "a second game still reads the saves.");
                Assert.IsTrue(File.Exists(unfinished), "what the other game is writing is not a leftover.");
            }

            Assert.IsTrue(File.Exists(save));
            Assert.AreEqual(CareerDeleteOutcome.Deleted, temp.Slots.Delete(in shown), "the lock is free again.");
            _ = new CareerSaveSlots(temp.Directory);
            Assert.IsFalse(File.Exists(unfinished));
        }

        /// <summary>A write waits for the other game instead of failing at once.</summary>
        [Test]
        public void AWriteWaitsForAnotherGamesWrite()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var held = new FileStream(Path.Combine(temp.Directory, "careers.lock"), FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            using var release = new System.Threading.Timer(_ => held.Dispose(), null, 200, System.Threading.Timeout.Infinite);
            Assert.DoesNotThrow(() => session.SaveTo(CareerSaveSlot.Manual1));
        }

        /// <summary>Only the set-aside description of a damaged save is left: the slot stays listed until it can go too.</summary>
        [Test]
        public void ALeftoverOfADeletedDamagedSave_CanBeDeletedAgain()
        {
            using var temp = new TempSlots();
            CareerTestSupport.StartQuick(temp.Slots);
            Assert.IsTrue(temp.Slots.MarkDamaged(CareerSaveSlot.Autosave));
            string save = temp.Slots.SavePath(CareerSaveSlot.Autosave), leftover = Path.ChangeExtension(save, ".slot.damaged");
            if (Path.DirectorySeparatorChar == '\\')
            {
                using (File.Open(leftover, FileMode.Open, FileAccess.Read, FileShare.Read))
                    Assert.AreEqual(CareerDeleteOutcome.DeletedWithLeftovers, temp.Slots.Delete(temp.Slots.Describe(CareerSaveSlot.Autosave)));
            }
            else
            {
                File.Delete(save);
            }

            Assert.IsFalse(File.Exists(save));
            CareerSlotSummary row = temp.Slots.Describe(CareerSaveSlot.Autosave);
            Assert.AreEqual(CareerSlotState.Damaged, row.State);
            Assert.AreEqual(CareerDeleteOutcome.Deleted, temp.Slots.Delete(in row));
            Assert.IsFalse(File.Exists(leftover));
            Assert.AreEqual(CareerSlotState.Empty, temp.Slots.Describe(CareerSaveSlot.Autosave).State);
        }

        /// <summary>The season's days name it in the picker. A save written before they were recorded loads without them.</summary>
        [Test]
        public void TheSeasonsDays_AreRecorded_AndOptional()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            SeasonCalendar calendar = session.Loop.State.Calendar;
            CareerSlotSummary row = temp.Slots.Describe(CareerSaveSlot.Autosave);
            Assert.IsTrue(row.HasSeasonDays);
            Assert.AreEqual((calendar.DayOfRound(0), calendar.DayOfRound(calendar.RoundCount - 1)), (row.SeasonFirstDay, row.SeasonLastDay));

            string sidecar = Path.ChangeExtension(temp.Slots.SavePath(CareerSaveSlot.Autosave), ".slot");
            File.WriteAllLines(sidecar, System.Array.FindAll(File.ReadAllLines(sidecar), line => !line.StartsWith("season") || line.StartsWith("seasonNumber") || line.StartsWith("seasonSaveFormat")));
            row = temp.Slots.Describe(CareerSaveSlot.Autosave);
            Assert.AreEqual(CareerSlotState.Ready, row.State);
            Assert.IsFalse(row.HasSeasonDays);
            Assert.DoesNotThrow(() => temp.Slots.Load(CareerSaveSlot.Autosave));
        }

        [Test]
        public void Delete_WithTheDescriptionInUse_SaysThatTheSaveIsGone()
        {
            if (Path.DirectorySeparatorChar != '\\') Assert.Ignore("Only Windows refuses to delete a file in use.");
            using var temp = new TempSlots();
            CareerTestSupport.StartQuick(temp.Slots);
            string save = temp.Slots.SavePath(CareerSaveSlot.Autosave);
            using (File.Open(Path.ChangeExtension(save, ".slot"), FileMode.Open, FileAccess.Read, FileShare.Read))
                Assert.AreEqual(CareerDeleteOutcome.DeletedWithLeftovers, temp.Slots.Delete(temp.Slots.Describe(CareerSaveSlot.Autosave)));
            Assert.IsFalse(File.Exists(save));
            Assert.AreEqual(CareerDeleteOutcome.Deleted, temp.Slots.Delete(temp.Slots.Describe(CareerSaveSlot.Autosave)),
                "The leftover goes with the next delete.");
            Assert.IsEmpty(Directory.GetFiles(temp.Directory, "autosave*"));
        }

        [Test]
        public void TheSaveTime_IsTheLastWrite_AndNeverDecidesTheLatest()
        {
            using var temp = new TempSlots();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            var old = new System.DateTime(2020, 2, 3, 4, 5, 6, System.DateTimeKind.Utc);
            session.SaveTo(CareerSaveSlot.Manual1);
            File.SetLastWriteTimeUtc(temp.Slots.SavePath(CareerSaveSlot.Manual1), old);
            Assert.AreEqual(old, temp.Slots.Describe(CareerSaveSlot.Manual1).SavedAtUtc);
            Assert.IsTrue(temp.Slots.TryGetLatest(out CareerSlotSummary latest));
            Assert.AreEqual(CareerSaveSlot.Manual1, latest.Slot, "The write sequence decides, not the file's time.");

            CareerSlotSummary written = session.SaveTo(CareerSaveSlot.Manual1);
            Assert.Greater(written.SavedAtUtc, old, "Overwriting a save renews its time.");
            Assert.AreEqual(written.SavedAtUtc, temp.Slots.Describe(CareerSaveSlot.Manual1).SavedAtUtc);
        }

        [Test]
        public void Constructor_RefusesAnEmptyDirectory()
        {
            Assert.Throws<ArgumentException>(() => new CareerSaveSlots(""));
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-10-18 | —      | Initial creation (§5-P7): 6 slot-store locks incl. D-10.       |
// | 1.1     | 2026-10-19 | —      | Self-review: a failed write cleans up its temp file (7 locks). |
// | 1.2     | 2026-10-27 | —      | PR 519 review: +6 locks — a failed sidecar write or swap keeps |
// |         |            |        | the previous pair, nested-format and older-layout D-10 cases,  |
// |         |            |        | the stamp drift guard, MarkDamaged (13 locks).                 |
// | 1.3     | 2026-10-27 | —      | PR 519 review 2: +4 locks — recovery at open of an interrupted |
// |         |            |        | first save, an interrupted overwrite (completed, or backup put |
// |         |            |        | back), and stray temps beside a consistent pair (17 locks).    |
// | 1.4     | 2026-10-27 | —      | PR 519 review 3: +1 lock — a locked staged sidecar survives    |
// |         |            |        | recovery and is recovered once unlocked (18 locks).            |
// | 1.5     | 2026-10-27 | —      | PR 519 review 4: +4 locks — RestoreDamaged undoes MarkDamaged, |
// |         |            |        | refuses a save that no longer matches, never ties a sequence;  |
// |         |            |        | a sidecar left only as its backup is recovered (22 locks).     |
// | 1.6     | 2026-10-29 | —      | PR 522 review: +5 locks — stale backups never revive or roll   |
// |         |            |        | back a set-aside slot; an overwrite interrupted inside the     |
// |         |            |        | save swap keeps the set-aside save restorable; finishing a     |
// |         |            |        | write clears .damaged; held cleanup never fails a committed    |
// |         |            |        | write; an unpaired sidecar backup is dropped (27 locks).       |
// | 1.7     | 2026-10-30 | —      | PR 521 merge: #31 stamp drift and incompatibility locks.       |
// | 1.8     | 2026-11-25 | —      | +1 lock — Load refuses a valid save whose bytes do not match   |
// |         |            |        | its sidecar's digest; an intact slot still loads.              |
// | 1.9 | 2026-12-22 | — | Use an unsupported future frame for the incompatibility test. |
// | 1.10 | 2026-12-22 | — | Cover client resume and upgrade from a version 8 career. |
// | 1.11 | 2026-12-31 | — | Deleting a slot and the time a save was written. |
// | 1.12 | 2026-12-31 | — | PR #607 review: a replaced save is not deleted, and a leftover file is reported. |
// | 1.13 | 2026-12-31 | — | PR #607 review: delete by content, the lock between running games, and leftovers; the season's days in the sidecar. |
// | 1.14 | 2026-12-31 | — | PR #607 review: an interrupted overwrite is not deleted through the old description. |
// | 1.15 | 2027-01-01 | — | PR #607 review: an interrupted overwrite of an incompatible or damaged slot; a repair that fails; deleting an incompatible save. |
#endregion
