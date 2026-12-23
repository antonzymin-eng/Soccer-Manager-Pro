// File:     src/audio/tests/AudioCatalogueTests.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51 §5, Code Standards #20
// Purpose:  Construction-time refusals of the identities, caption decision, asset reference,
//           parameters, entry and catalogue.

using System;
using System.Collections.Generic;

using NUnit.Framework;

namespace TacticalDirector.Audio.Tests
{
    [TestFixture]
    internal sealed class AudioCatalogueTests
    {
        private static readonly CaptionDecision s_ambience = CaptionDecision.NoCaption(1);

        // ── Identities ───────────────────────────────────────────────────────────────────────────

        [TestCase(0)]
        [TestCase(-1)]
        public void Identities_MustBePositive(int value)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CueKey(value));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CaptionId(value));
        }

        [Test]
        public void Identities_CompareByValue()
        {
            Assert.IsTrue(new CueKey(3) == new CueKey(3));
            Assert.IsTrue(new CueKey(3) != new CueKey(4));
            Assert.IsTrue(new CaptionId(3).Equals((object)new CaptionId(3)));
            Assert.IsFalse(new CaptionId(3).Equals((object)new CueKey(3)));
            Assert.IsFalse(default(CueKey).IsValid);
            Assert.IsFalse(default(CaptionId).IsValid);
        }

        // ── Caption decision (T-AU-A11Y-001/002/003) ─────────────────────────────────────────────

        [Test]
        public void CaptionDecision_DefaultIsUndeclared_AndCannotEnterAnEntry()
        {
            Assert.IsFalse(default(CaptionDecision).IsDeclared);
            Assert.Throws<ArgumentException>(
                () => new CueEntry(new CueKey(1), AudioBus.SFX, default, Asset(1), default));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void NoCaption_WithoutAJustification_IsRefused(int justificationId)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CaptionDecision.NoCaption(justificationId));
        }

        [Test]
        public void Captioned_NeedsARealCaption()
        {
            Assert.Throws<ArgumentException>(() => CaptionDecision.Captioned(default));
        }

        [Test]
        public void EachDecision_CarriesOnlyItsOwnFields()
        {
            CaptionDecision captioned = CaptionDecision.Captioned(new CaptionId(8));
            Assert.IsTrue(captioned.IsDeclared);
            Assert.IsTrue(captioned.HasCaption);
            Assert.AreEqual(8, captioned.Caption.Value);
            Assert.AreEqual(0, captioned.JustificationId);

            CaptionDecision none = CaptionDecision.NoCaption(5);
            Assert.IsTrue(none.IsDeclared);
            Assert.IsFalse(none.HasCaption);
            Assert.IsFalse(none.Caption.IsValid);
            Assert.AreEqual(5, none.JustificationId);
        }

        // ── ERR-051-001: the asset reference carries a set ───────────────────────────────────────

        [Test]
        public void AssetRef_CarriesEveryVariant_InAuthoredOrder()
        {
            AssetRef asset = Asset(40, 10, 30, 20);
            Assert.AreEqual(4, asset.VariantCount);
            Assert.AreEqual(40, asset.Variant(0));
            Assert.AreEqual(10, asset.Variant(1));
            Assert.AreEqual(30, asset.Variant(2));
            Assert.AreEqual(20, asset.Variant(3));
            Assert.Throws<ArgumentOutOfRangeException>(() => asset.Variant(4));
            Assert.Throws<ArgumentOutOfRangeException>(() => asset.Variant(-1));
        }

        [Test]
        public void AssetRef_CarriesASingleAsset()
        {
            AssetRef asset = Asset(7);
            Assert.AreEqual(1, asset.VariantCount);
            Assert.AreEqual(7, asset.Variant(0));
        }

        [Test]
        public void AssetRef_VariantSet_SurvivesTheCatalogue_AndItsSourceBeingEdited()
        {
            int[] authored = { 11, 12, 13 };
            CueCatalogue catalogue = Catalogue(Entry(1, new AssetRef(authored)));
            authored[1] = 99;

            AssetRef stored = catalogue.Require(new CueKey(1)).Asset;
            Assert.AreEqual(3, stored.VariantCount);
            Assert.AreEqual(11, stored.Variant(0));
            Assert.AreEqual(12, stored.Variant(1));
            Assert.AreEqual(13, stored.Variant(2));
        }

        [Test]
        public void AssetRef_RefusesAnEmptyRepeatedOrUnsetId()
        {
            Assert.Throws<ArgumentException>(() => Asset());
            Assert.Throws<ArgumentException>(() => Asset(1, 2, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => Asset(1, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => Asset(-3));
            Assert.AreEqual(0, default(AssetRef).VariantCount);
            Assert.Throws<ArgumentOutOfRangeException>(() => default(AssetRef).Variant(0));
            Assert.Throws<ArgumentException>(
                () => new CueEntry(new CueKey(1), AudioBus.SFX, s_ambience, default, default));
        }

        // ── ERR-051-001: the playback parameters ─────────────────────────────────────────────────

        [Test]
        public void CueParams_DefaultChangesNothing()
        {
            CueParams untouched = default;
            Assert.AreEqual(0, untouched.AttenuationPerMille);
            Assert.AreEqual(0, untouched.PanPerMille);
            Assert.IsFalse(untouched.IsLooping);
        }

        [Test]
        public void CueParams_AcceptItsLimits_AndRefusesOnePast()
        {
            var limits = new CueParams(1000, -1000, true);
            Assert.AreEqual(1000, limits.AttenuationPerMille);
            Assert.AreEqual(-1000, limits.PanPerMille);
            Assert.IsTrue(limits.IsLooping);
            Assert.AreEqual(1000, new CueParams(0, 1000, false).PanPerMille);

            Assert.Throws<ArgumentOutOfRangeException>(() => new CueParams(-1, 0, false));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CueParams(1001, 0, false));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CueParams(0, -1001, false));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CueParams(0, 1001, false));
        }

        // ── ERR-051-003: authored and per-call parameters (T-AU-U-009) ───────────────────────────

        [TestCase(0, 0, 0)]
        [TestCase(500, 500, 750)]
        [TestCase(100, 50, 145)]
        [TestCase(1, 1, 2)]
        [TestCase(30, 30, 59)] // 940.9 remains: rounded, not truncated.
        [TestCase(200, 0, 200)]
        [TestCase(0, 200, 200)]
        [TestCase(1000, 300, 1000)]
        [TestCase(300, 1000, 1000)]
        public void Combine_MultipliesTheLevelsThatRemain(int authored, int perCall, int expected)
        {
            CueParams combined = CueParams.Combine(
                new CueParams(authored, 0, false), new CueParams(perCall, 0, false));
            Assert.AreEqual(expected, combined.AttenuationPerMille);
        }

        [TestCase(-300, 100, -200)]
        [TestCase(700, 700, 1000)]
        [TestCase(-700, -700, -1000)]
        [TestCase(1000, -1000, 0)]
        public void Combine_AddsPans_AndStopsAtTheLimit(int authored, int perCall, int expected)
        {
            CueParams combined = CueParams.Combine(
                new CueParams(0, authored, false), new CueParams(0, perCall, false));
            Assert.AreEqual(expected, combined.PanPerMille);
        }

        [TestCase(false, false, false)]
        [TestCase(true, false, true)]
        [TestCase(false, true, true)]
        [TestCase(true, true, true)]
        public void Combine_LoopsIfEitherAsks(bool authored, bool perCall, bool expected)
        {
            CueParams combined = CueParams.Combine(
                new CueParams(0, 0, authored), new CueParams(0, 0, perCall));
            Assert.AreEqual(expected, combined.IsLooping);
        }

        [Test]
        public void Combine_WithTheDefault_KeepsTheOtherSide()
        {
            var values = new CueParams(123, -456, true);
            Assert.AreEqual(values, CueParams.Combine(in values, default));
            Assert.AreEqual(values, CueParams.Combine(default, in values));
        }

        // ── Entry and catalogue (T-AU-U-001/002) ─────────────────────────────────────────────────

        [TestCase(AudioBus.Master)]
        [TestCase((AudioBus)(-1))]
        [TestCase((AudioBus)6)]
        public void Entry_CannotRouteToMasterOrAnUndefinedBus(AudioBus bus)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new CueEntry(new CueKey(1), bus, s_ambience, Asset(1), default));
        }

        [TestCase(AudioBus.Music)]
        [TestCase(AudioBus.SFX)]
        [TestCase(AudioBus.Crowd)]
        [TestCase(AudioBus.Commentary)]
        [TestCase(AudioBus.UI)]
        public void Entry_RoutesToEveryOtherBus_AndKeepsWhatItWasGiven(AudioBus bus)
        {
            var entry = new CueEntry(
                new CueKey(2), bus, CaptionDecision.Captioned(new CaptionId(4)), Asset(6, 5), new CueParams(100, -50, true));
            Assert.AreEqual(2, entry.Key.Value);
            Assert.AreEqual(bus, entry.Bus);
            Assert.AreEqual(4, entry.Caption.Caption.Value);
            Assert.AreEqual(2, entry.Asset.VariantCount);
            Assert.AreEqual(100, entry.Params.AttenuationPerMille);
            Assert.AreEqual(-50, entry.Params.PanPerMille);
            Assert.IsTrue(entry.Params.IsLooping);
        }

        [Test]
        public void Entry_NeedsAKey()
        {
            Assert.Throws<ArgumentException>(
                () => new CueEntry(default, AudioBus.SFX, s_ambience, Asset(1), default));
        }

        [Test]
        public void Catalogue_RefusesADuplicateKey_AndAnUnsetEntry()
        {
            Assert.Throws<ArgumentException>(() => Catalogue(Entry(1, Asset(1)), Entry(2, Asset(2)), Entry(1, Asset(3))));
            Assert.Throws<ArgumentException>(() => Catalogue(Entry(1, Asset(1)), default));
        }

        [Test]
        public void Catalogue_FindsEachEntry_AndReportsAMissingOne()
        {
            CueCatalogue catalogue = Catalogue(Entry(5, Asset(50)), Entry(3, Asset(30)));
            Assert.AreEqual(2, catalogue.Count);
            Assert.AreEqual(5, catalogue.EntryAt(0).Key.Value);
            Assert.AreEqual(30, catalogue.Require(new CueKey(3)).Asset.Variant(0));

            Assert.IsFalse(catalogue.TryGet(new CueKey(4), out CueEntry missing));
            Assert.IsFalse(missing.Key.IsValid);
            Assert.IsFalse(catalogue.TryGet(default, out _));
            Assert.Throws<KeyNotFoundException>(() => catalogue.Require(new CueKey(4)));
            Assert.Throws<ArgumentOutOfRangeException>(() => catalogue.EntryAt(2));
            Assert.Throws<ArgumentOutOfRangeException>(() => catalogue.EntryAt(-1));
        }

        [Test]
        public void Catalogue_DoesNotChange_WhenItsSourceDoes()
        {
            CueEntry[] authored = { Entry(1, Asset(1)) };
            var catalogue = new CueCatalogue(authored);
            authored[0] = Entry(2, Asset(2));
            Assert.IsTrue(catalogue.TryGet(new CueKey(1), out _));
            Assert.AreEqual(1, catalogue.EntryAt(0).Key.Value);
        }

        [Test]
        public void EmptyCatalogue_IsValid()
        {
            Assert.AreEqual(0, Catalogue().Count);
        }

        private static AssetRef Asset(params int[] ids) => new AssetRef(ids);

        private static CueEntry Entry(int key, AssetRef asset) =>
            new CueEntry(new CueKey(key), AudioBus.SFX, s_ambience, asset, default);

        private static CueCatalogue Catalogue(params CueEntry[] entries) => new CueCatalogue(entries);
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
// | 1.1     | 2026-12-23 | —      | Lock the combining rule (ERR-051-003).                         |
#endregion
