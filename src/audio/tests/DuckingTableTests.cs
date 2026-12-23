// File:     src/audio/tests/DuckingTableTests.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51 §5, Code Standards #20
// Purpose:  The ducking rules: self-ducking, Master, cycles of every length, and the acyclic
//           shapes that must be accepted.

using System;

using NUnit.Framework;

namespace TacticalDirector.Audio.Tests
{
    // Every magnitude here is a test input. Appendix C leaves the shipped values to the mix pass.
    [TestFixture]
    internal sealed class DuckingTableTests
    {
        [Test]
        public void Row_CannotDuckItsOwnTrigger()
        {
            for (int bus = 1; bus < AudioConstants.AudioBusCount; bus++)
            {
                var same = (AudioBus)bus;
                Assert.Throws<ArgumentException>(() => Row(same, same));
            }
        }

        // ERR-051-002: Master carries every bus, so either side naming it is a hidden self-duck.
        [TestCase(AudioBus.Master)]
        [TestCase((AudioBus)(-1))]
        [TestCase((AudioBus)6)]
        public void Row_CannotNameMasterOrAnUndefinedBus_OnEitherSide(AudioBus bus)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Row(bus, AudioBus.Crowd));
            Assert.Throws<ArgumentOutOfRangeException>(() => Row(AudioBus.Crowd, bus));
        }

        [Test]
        public void Row_KeepsItsValues_AndRefusesMalformedOnes()
        {
            var row = new DuckingRow(AudioBus.Commentary, AudioBus.Crowd, 1000, 0, 7);
            Assert.AreEqual(AudioBus.Commentary, row.Trigger);
            Assert.AreEqual(AudioBus.Crowd, row.Ducked);
            Assert.AreEqual(1000, row.AttenuationPerMille);
            Assert.AreEqual(0, row.AttackMs);
            Assert.AreEqual(7, row.ReleaseMs);

            Assert.Throws<ArgumentOutOfRangeException>(() => Row(attenuation: 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => Row(attenuation: 1001));
            Assert.Throws<ArgumentOutOfRangeException>(() => Row(attack: -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => Row(release: -1));
        }

        [Test]
        public void Table_RefusesATwoBusCycle_InEitherOrder()
        {
            Assert.Throws<ArgumentException>(
                () => Table(Row(AudioBus.Music, AudioBus.Crowd), Row(AudioBus.Crowd, AudioBus.Music)));
            Assert.Throws<ArgumentException>(
                () => Table(Row(AudioBus.Crowd, AudioBus.Music), Row(AudioBus.Music, AudioBus.Crowd)));
        }

        [Test]
        public void Table_RefusesALongCycle_EvenBesideValidRules()
        {
            Assert.Throws<ArgumentException>(() => Table(
                Row(AudioBus.UI, AudioBus.Music),
                Row(AudioBus.Music, AudioBus.SFX),
                Row(AudioBus.SFX, AudioBus.Crowd),
                Row(AudioBus.Crowd, AudioBus.Commentary),
                Row(AudioBus.Commentary, AudioBus.Music)));
        }

        // The Appendix C shape, a chain and a diamond. A check that merely counted repeats would fail one.
        [Test]
        public void Table_AcceptsEveryAcyclicShape()
        {
            Assert.AreEqual(3, Table(
                Row(AudioBus.Commentary, AudioBus.Crowd),
                Row(AudioBus.Commentary, AudioBus.Music),
                Row(AudioBus.UI, AudioBus.Music)).Count);
            Assert.AreEqual(4, Table(
                Row(AudioBus.UI, AudioBus.Commentary),
                Row(AudioBus.Commentary, AudioBus.SFX),
                Row(AudioBus.SFX, AudioBus.Crowd),
                Row(AudioBus.Crowd, AudioBus.Music)).Count);
            Assert.AreEqual(4, Table(
                Row(AudioBus.UI, AudioBus.Crowd),
                Row(AudioBus.UI, AudioBus.SFX),
                Row(AudioBus.Crowd, AudioBus.Music),
                Row(AudioBus.SFX, AudioBus.Music)).Count);
            Assert.AreEqual(0, Table().Count);
        }

        [Test]
        public void Table_RefusesAnUnsetRow()
        {
            Assert.Throws<ArgumentException>(() => Table(Row(), default));
        }

        [Test]
        public void Table_DoesNotChange_WhenItsSourceDoes()
        {
            DuckingRow[] authored = { Row(AudioBus.Commentary, AudioBus.Crowd) };
            var table = new DuckingTable(authored);
            authored[0] = Row(AudioBus.UI, AudioBus.Music);
            Assert.AreEqual(AudioBus.Commentary, table.RowAt(0).Trigger);
            Assert.Throws<ArgumentOutOfRangeException>(() => table.RowAt(1));
            Assert.Throws<ArgumentOutOfRangeException>(() => table.RowAt(-1));
        }

        private static DuckingRow Row(
            AudioBus trigger = AudioBus.Commentary,
            AudioBus ducked = AudioBus.Crowd,
            int attenuation = 400,
            int attack = 50,
            int release = 200) =>
            new DuckingRow(trigger, ducked, attenuation, attack, release);

        private static DuckingTable Table(params DuckingRow[] rows) => new DuckingTable(rows);
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
#endregion
