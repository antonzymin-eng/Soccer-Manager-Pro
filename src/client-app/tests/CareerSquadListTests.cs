// File:     src/client-app/tests/CareerSquadListTests.cs
// Created:  2026-12-31
// Modified: 2026-12-31 (PR #607 review: status in the details)
// Modified (prior): 2026-12-31 (optional columns; places in the formation)
// Modified (prior): 2026-12-31
// Author:   —
// Spec:     Interactive Unity client §5-P7, Code Standards #20
// Purpose:  The squad table's filters, column order, totals, star scale and text, and the facts read from a career.

using System;
using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;

using TacticalDirector.Discipline;
using TacticalDirector.InjuriesMedical;
using TacticalDirector.PlayerDatabase;
using TacticalDirector.PlayerProgression;
using TacticalDirector.SeasonSave;
using TacticalDirector.TrainingSystem;
using TacticalDirector.Transfers;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class CareerSquadListTests
    {
        private static CareerSquadViewModel.Player Player(int id, string name, PlayerPosition position, int age, int slot = 0,
            int ability = 5000, int potential = 6000, int condition = 7000, long wage = 1000, int seasons = 3, int injuryDays = 0, int ban = 0)
        {
            PlayerRecord record = PlayerRecord.CreateDefault(id);
            record.FirstName = name;
            record.LastName = "";
            record.Position = position;
            record.Age = age;
            var medical = new MedicalViewModel(injuryDays > 0 ? InjurySeverity.Minor : InjurySeverity.None, injuryDays, 0, injuryDays == 0);
            Contract? contract = seasons > 0 ? new Contract(id, wage, seasons) : (Contract?)null;
            return new CareerSquadViewModel.Player(in record, slot, in medical, ban, ability, potential, condition, contract);
        }

        // In the source's order: starters by slot, then the rest by position.
        private static CareerSquadViewModel Squad() => new CareerSquadViewModel("Club", true, Array.AsReadOnly(new[]
        {
            Player(1, "Kai", PlayerPosition.Goalkeeper, 30, slot: 1, ability: 6000, condition: 9000, wage: 900),
            Player(2, "Ben", PlayerPosition.Defender, 22, slot: 2, potential: 9000, ban: 2),
            Player(3, "Gus", PlayerPosition.Goalkeeper, 19, seasons: 0),
            Player(4, "Dan", PlayerPosition.Defender, 25, injuryDays: 3, seasons: 1),
            Player(5, "Ari", PlayerPosition.Forward, 27, ability: 7000, wage: 5000, injuryDays: 20, ban: 1)
        }), 10);

        private static string Names(CareerSquadList list)
        {
            CareerSquadViewModel squad = Squad();
            var listed = new List<int>();
            list.Write(in squad, listed);
            return string.Join(" ", listed.Select(index => squad.Players[index].Name));
        }

        [TestCase(CareerSquadList.Column.Lineup, "Ben Kai Gus Dan Ari", "Kai Ben Gus Dan Ari")]
        [TestCase(CareerSquadList.Column.Position, "Kai Gus Ben Dan Ari", "Ari Ben Dan Kai Gus")]
        [TestCase(CareerSquadList.Column.Name, "Ari Ben Dan Gus Kai", "Kai Gus Dan Ben Ari")]
        [TestCase(CareerSquadList.Column.Age, "Gus Ben Dan Ari Kai", "Kai Ari Dan Ben Gus")]
        [TestCase(CareerSquadList.Column.Ability, "Ari Kai Ben Gus Dan", "Ben Gus Dan Kai Ari")]
        [TestCase(CareerSquadList.Column.Potential, "Ben Kai Gus Dan Ari", "Kai Gus Dan Ari Ben")]
        [TestCase(CareerSquadList.Column.Condition, "Kai Ben Gus Dan Ari", "Ben Gus Dan Ari Kai")]
        [TestCase(CareerSquadList.Column.Wage, "Ari Ben Dan Kai Gus", "Gus Kai Ben Dan Ari")]
        [TestCase(CareerSquadList.Column.Contract, "Gus Dan Kai Ben Ari", "Kai Ben Ari Dan Gus")]
        [TestCase(CareerSquadList.Column.Status, "Ari Dan Ben Kai Gus", "Kai Gus Ben Dan Ari")]
        public void AHeadingSortsAndASecondClickReverses(CareerSquadList.Column column, string first, string second)
        {
            CareerSquadList list = default;
            Assert.AreEqual("Kai Ben Gus Dan Ari", Names(list), "The starting eleven comes first by default.");
            list = list.SortBy(column);
            bool isAscending = list.IsAscending;
            Assert.AreEqual(first, Names(list));
            list = list.SortBy(column);
            Assert.AreEqual(second, Names(list));
            Assert.AreNotEqual(isAscending, list.IsAscending);
            Assert.AreEqual(first, Names(list.SortBy(column)));
        }

        [Test]
        public void OnePositionAndOneAvailabilityApplyTogetherAndSwitchOff()
        {
            CareerSquadList list = default;
            Assert.IsTrue(list.IsEveryone);
            list = list.Toggle(CareerSquadList.Filter.Defender);
            Assert.AreEqual("Ben Dan", Names(list));
            list = list.Toggle(CareerSquadList.Filter.Injured);
            Assert.AreEqual("Dan", Names(list));
            list = list.Toggle(CareerSquadList.Filter.Forward);
            Assert.AreEqual("Ari", Names(list), "Another position replaces the first and keeps the availability.");
            Assert.IsTrue(list.IsOn(CareerSquadList.Filter.Injured));
            Assert.IsFalse(list.IsOn(CareerSquadList.Filter.Defender));
            list = list.Toggle(CareerSquadList.Filter.Forward);
            Assert.AreEqual("Dan Ari", Names(list));
            Assert.AreEqual("Ben Ari", Names(list.Toggle(CareerSquadList.Filter.Suspended)), "Ari has an injury and a ban.");
            Assert.AreEqual("Kai Gus", Names(list.Toggle(CareerSquadList.Filter.Available)));
            Assert.AreEqual("", Names(list.Toggle(CareerSquadList.Filter.Midfielder)));

            list = list.SortBy(CareerSquadList.Column.Age).Everyone();
            Assert.IsTrue(list.IsEveryone);
            Assert.AreEqual("Gus Ben Dan Ari Kai", Names(list), "All keeps the sorted column.");
        }

        [Test]
        public void FiltersCountTheWholeSquadAndAMissingSquadIsEmpty()
        {
            CareerSquadViewModel squad = Squad(), missing = default;
            int[] counts = Enum.GetValues(typeof(CareerSquadList.Filter)).Cast<CareerSquadList.Filter>()
                .Select(filter => CareerSquadList.Count(in squad, filter)).ToArray();
            CollectionAssert.AreEqual(new[] { 2, 2, 0, 1, 2, 2, 2 }, counts);

            var listed = new List<int> { 1 };
            default(CareerSquadList).Write(in missing, listed);
            Assert.IsEmpty(listed);
            Assert.AreEqual(0, CareerSquadList.Count(in missing, CareerSquadList.Filter.Available));
            Assert.AreEqual(0, missing.AverageAgeTenths);
            Assert.AreEqual(0, missing.TotalWages);
            Assert.AreEqual("", new CareerScreenText().SquadSummary(in missing));
        }

        [Test]
        public void SummaryAddsUpTheSquad()
        {
            CareerSquadViewModel squad = Squad();
            Assert.AreEqual("5 players | Average age 24.6 | Injured: 2 | Suspended: 2 | Wages: 7900 per period",
                new CareerScreenText().SquadSummary(in squad));
            var rich = new CareerSquadViewModel("Club", true, Array.AsReadOnly(new[]
            {
                Player(1, "A", PlayerPosition.Forward, 20, wage: long.MaxValue), Player(2, "B", PlayerPosition.Forward, 20)
            }));
            Assert.AreEqual(long.MaxValue, rich.TotalWages, "A legal wage may not overflow the sum.");
        }

        [Test]
        public void EveryOptionalColumnSortsAndReadsAsText()
        {
            PlayerRecord first = PlayerRecord.CreateDefault(1), second = PlayerRecord.CreateDefault(2);
            first.LastName = "A";
            second.LastName = "B";
            first.Attributes.WeakFootRating = 2;
            second.Attributes.WeakFootRating = 4;
            int[] low = first.Attributes.ToArray(), high = second.Attributes.ToArray();
            for (int i = 0; i < low.Length; i++)
            {
                low[i] = 3;
                high[i] = 17;
            }

            first.Attributes.FromArray(low);
            second.Attributes.FromArray(high);
            var once = new MedicalViewModel(InjurySeverity.None, 0, 1, true);
            var often = new MedicalViewModel(InjurySeverity.None, 0, 4, true);
            var squad = new CareerSquadViewModel("Club", true, Array.AsReadOnly(new[]
            {
                new CareerSquadViewModel.Player(in first, 0, in once, 0, fatigue: 100, trainingFocus: TrainingFocus.Rest, yellowCards: 1, value: 50),
                new CareerSquadViewModel.Player(in second, 0, in often, 0, fatigue: 2599, trainingFocus: TrainingFocus.Tactical, yellowCards: 3, value: 7000)
            }));
            var expected = new Dictionary<CareerSquadList.Column, string>
            {
                [CareerSquadList.Column.Value] = "7000", [CareerSquadList.Column.Fatigue] = "25%",
                [CareerSquadList.Column.TrainingFocus] = "Tactical", [CareerSquadList.Column.Injuries] = "4",
                [CareerSquadList.Column.YellowCards] = "3", [CareerSquadList.Column.WeakFoot] = "4"
            };
            var text = new CareerScreenText();
            var listed = new List<int>();
            CareerSquadViewModel.Player shown = squad.Players[1];
            for (int i = (int)CareerSquadList.Column.Value; i < CareerTables.Squad.Count; i++)
            {
                var column = (CareerSquadList.Column)i;
                Assert.AreEqual(expected.TryGetValue(column, out string words) ? words : "17", text.SquadCell("cell", in squad, in shown, column), CareerTables.Squad[i].Key);
                CareerSquadList list = default(CareerSquadList).SortBy(column);
                list.Write(in squad, listed);
                CollectionAssert.AreEqual(column == CareerSquadList.Column.TrainingFocus ? new[] { 0, 1 } : new[] { 1, 0 }, listed, CareerTables.Squad[i].Key);
                list.SortBy(column).Write(in squad, listed);
                CollectionAssert.AreEqual(column == CareerSquadList.Column.TrainingFocus ? new[] { 1, 0 } : new[] { 0, 1 }, listed, CareerTables.Squad[i].Key);
            }
        }

        /// <summary>Ben is suspended and healthy, Dan only injured, Ari both, and Kai available.</summary>
        [Test]
        public void TheDetailsNameEveryReasonForAnAbsence()
        {
            CareerSquadViewModel squad = Squad();
            var text = new CareerScreenText();
            Assert.AreEqual(new[]
            {
                "Available", "Banned, 2 matches", "Available", "Minor injury, back about 7/14/2026", "Minor injury, back about 7/31/2026; Banned, 1 match"
            }, squad.Players.Select(player => text.StatusDetail(in squad, in player)).ToArray());
        }

        [Test]
        public void EveryPlaceInTheFormationHasItsOwnName()
        {
            var text = new CareerScreenText();
            string[] places = Enumerable.Range(0, 12).Select(slot =>
            {
                CareerSquadViewModel.Player player = Player(1, "A", PlayerPosition.Forward, 20, slot);
                return text.PickedPlace(in player);
            }).ToArray();
            CollectionAssert.AreEqual(new[] { "", "GK", "LB", "LCB", "RCB", "RB", "LM", "LCM", "RCM", "RM", "LST", "RST" }, places);
            CareerSquadViewModel.Player back = Player(1, "A", PlayerPosition.Defender, 20, 2), reserve = Player(1, "A", PlayerPosition.Defender, 20);
            Assert.AreEqual("LB (4-4-2)", text.PickedDetail(in back));
            Assert.AreEqual("Not picked", text.PickedDetail(in reserve));
        }

        [TestCase(0, 1, "0.5 of 5")]
        [TestCase(1499, 1, "0.5 of 5")]
        [TestCase(1500, 2, "1.0 of 5")]
        [TestCase(5000, 5, "2.5 of 5")]
        [TestCase(6499, 6, "3.0 of 5")]
        [TestCase(6500, 7, "3.5 of 5")]
        [TestCase(10000, 10, "5.0 of 5")]
        public void AbilityRoundsToHalfStars(int ability, int halves, string words)
        {
            Assert.AreEqual(halves, CareerSquadViewModel.HalfStars(ability));
            Assert.AreEqual(words, new CareerScreenText().Stars("cell", ability));
        }

        [Test]
        public void ContractsAndConditionReadAsWords()
        {
            var text = new CareerScreenText();
            CareerSquadViewModel squad = Squad();
            CareerSquadViewModel.Player long3 = squad.Players[0], none = squad.Players[2], last = squad.Players[3];
            Assert.AreEqual("3 seasons", text.ContractLength("a", in long3));
            Assert.AreEqual("3 seasons left", text.ContractLength("b", in long3, true));
            Assert.AreEqual("1 season", text.ContractLength("c", in last));
            Assert.AreEqual("-", text.ContractLength("d", in none));
            Assert.AreEqual("No contract", text.ContractLength("e", in none, true));
            Assert.AreEqual("-", text.Wage("f", in none));
            Assert.AreEqual("90%", text.Condition("g", in long3));
            CareerSquadViewModel.Player tired = Player(9, "T", PlayerPosition.Forward, 20, condition: 9999);
            Assert.AreEqual("99%", text.Condition("h", in tired), "Only full condition reads 100%.");
        }

        [Test]
        public void AttributeGroupsNameEveryAttributeOnce()
        {
            var text = new CareerScreenText();
            int[] indices = CareerAttributeGroup.All.SelectMany(group => group.Attributes).Select(item => item.index).OrderBy(i => i).ToArray();
            CollectionAssert.AreEqual(Enumerable.Range(0, AttrIdx.Count).ToArray(), indices);
            foreach (CareerAttributeGroup group in CareerAttributeGroup.All)
            {
                Assert.IsNotEmpty(text.Label(group.TitleRole));
                foreach ((string role, int _) in group.Attributes) Assert.IsNotEmpty(text.Label(role));
            }
        }

        [Test]
        public void ANewCareersSquadCarriesTheOwnersValues()
        {
            using var temp = new TempSlots();
            var holder = new CareerSessionHolder();
            CareerSession session = CareerTestSupport.StartQuick(temp.Slots);
            holder.Set(session);
            CareerSquadViewModel squad = new CareerSquadSource(holder).Project();
            SeasonLoop loop = session.Loop;
            int club = loop.State.ManagedClubId;
            TransfersState transfers = loop.TransfersSnapshot();
            var text = new CareerScreenText();
            Assert.AreEqual(loop.CurrentWorldDay, squad.WorldDay);
            foreach (CareerSquadViewModel.Player player in squad.Players)
            {
                LifecycleViewModel life = loop.Progression.LifecycleView(club, player.Id);
                Assert.AreEqual(life.Age, player.Age);
                Assert.AreEqual(life.CurrentAbility, player.CurrentAbility);
                Assert.AreEqual(life.PotentialAbility, player.PotentialAbility);
                Assert.That(player.PotentialAbility, Is.GreaterThanOrEqualTo(player.CurrentAbility));
                Assert.AreEqual(loop.Career.TrainingView(club, player.Id).Condition, player.Condition);
                Assert.That(player.Condition, Is.InRange(1, TrainingSystemConstants.ConditionMax));
                Assert.IsTrue(transfers.TryGetContract(player.Id, out Contract contract));
                Assert.AreEqual(contract.WagePerPeriod, player.Contract?.WagePerPeriod);
                Assert.AreEqual(contract.LengthSeasons, player.Contract?.LengthSeasons);
                Assert.AreEqual(loop.Career.TrainingView(club, player.Id).TrainingFatigue, player.Fatigue);
                Assert.AreEqual(loop.Career.TrainingView(club, player.Id).Focus, player.TrainingFocus);
                Assert.AreEqual(loop.Career.MedicalView(club, player.Id).InjuryCount, player.InjuryCount);
                Assert.AreEqual(loop.Discipline.EntryFor(player.Id, DisciplineConstants.LeagueCompetitionKey).Yellows, player.YellowCards);
                Assert.AreEqual(PlayerValuation.ValuePlayer(in player.Attributes, player.Age), player.Value);
                CareerSquadViewModel.Player shown = player;
                Assert.AreEqual(player.Attributes.Pace.ToString(), text.Attribute(in shown, AttrIdx.Pace));
            }

            TestContext.WriteLine("abilities " + string.Join(" ", squad.Players.Select(p => p.CurrentAbility + "/" + p.PotentialAbility)));
        }
    }
}

#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-12-31 | — | Filters, sorting, totals, stars, texts and the values read from a career. |
// | 1.1 | 2026-12-31 | — | Optional columns and the places in the formation. |
// | 1.2 | 2026-12-31 | — | PR #607 review: the status in the details of suspended and injured players. |
#endregion
