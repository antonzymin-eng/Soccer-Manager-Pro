// File:     src/match-presentation/tests/PresentationStructureTests.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48 §5, Code Standards #20
// Purpose:  Structural locks: the reference set in both directions, the engine members read, no
//           display strings, and no parallel slot types.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

using NUnit.Framework;

using TacticalDirector.TestingStrategy;

namespace TacticalDirector.MatchPresentation.Tests
{
    [TestFixture]
    internal sealed class PresentationStructureTests
    {
        private const string Assembly48 = "TacticalDirector.MatchPresentation";

        private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic
            | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        // T-MP-BOUND-002. By name: the general reverse scan runs in the other direction and would miss it.
        [Test]
        public void NeverReferences_MatchClientCore_WhichIsAWritePath()
        {
            Assert.That(References(ProductionAsmdef()), Has.No.Member("TacticalDirector.MatchClientCore"));
        }

        // T-MP-BOUND-003, as an exact set so any new reference is a reviewed change here and in §4.1.
        [Test]
        public void ReferencesExactlyThePermittedAssemblies()
        {
            CollectionAssert.AreEquivalent(
                new[]
                {
                    "TacticalDirector.MatchEngine",
                    "TacticalDirector.EventSystem",
                    "TacticalDirector.BallPhysics",
                    "TacticalDirector.DeterministicSim",
                    "TacticalDirector.ProjectConstants",
                },
                References(ProductionAsmdef()));
        }

        // T-MP-BOUND-001 and the #48 half of T-MP-BOUND-004. T2/T3 add the client consumers here.
        [Test]
        public void NothingButItsOwnTests_ReferencesThisAssembly()
        {
            FileInfo[] asmdefs = Source("src").GetFiles("*.asmdef", SearchOption.AllDirectories);
            Assert.Greater(asmdefs.Length, 20, "scanned too few asmdefs; the source root is wrong");

            string[] consumers = asmdefs
                .Where(asmdef => References(asmdef).Contains(Assembly48))
                .Select(asmdef => Path.GetFileNameWithoutExtension(asmdef.Name))
                .ToArray();
            CollectionAssert.AreEqual(new[] { "match-presentation-tests" }, consumers);
        }

        // T-MP-BOUND-008 at T0. The engine object and its state types are not named at all, and the
        // constants read are pinned, so a new read shows up in this diff. T1 widens it to the
        // Appendix C observation members.
        [Test]
        public void ReadsNoEngineState_AndOnlyThePinnedConstants()
        {
            var constants = new SortedSet<string>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, string> file in ProductionCode())
            {
                foreach (Match match in Regex.Matches(file.Value, @"\bMatchEngineConstants\.(\w+)"))
                {
                    constants.Add(match.Groups[1].Value);
                }

                Assert.IsFalse(
                    Regex.IsMatch(file.Value, @"\b(BallState|AgentState|BallView|AgentView|FacingDirection|RunTick)\b"),
                    file.Key + " names engine state");
                Assert.IsFalse(
                    Regex.IsMatch(file.Value, @"\bMatchEngine\s*\.\s*MatchEngine\b|\bMatchEngine\s+\w+\s*[,;)=]"),
                    file.Key + " holds the engine");
            }

            CollectionAssert.AreEqual(new[] { "AgentIdSpace", "SQUAD_SIZE", "TEAM_COUNT" }, constants);
        }

        // T-MP-LOC-004, half one: no declared member can carry text.
        [Test]
        public void NoMemberCarriesAString()
        {
            var offenders = new List<string>();
            Type[] types = typeof(CueMapper).Assembly.GetTypes()
                .Where(type => type.Namespace == Assembly48)
                .ToArray();
            Assert.Greater(types.Length, 14, "scanned too few types");
            foreach (Type type in types)
            {
                offenders.AddRange(type.GetFields(Declared)
                    .Where(field => field.FieldType == typeof(string))
                    .Select(field => type.Name + "." + field.Name));
                offenders.AddRange(type.GetMethods(Declared)
                    .Where(method => method.ReturnType == typeof(string))
                    .Select(method => type.Name + "." + method.Name));
            }

            CollectionAssert.IsEmpty(offenders, "#48 emits identities, never text (FR-MP-016)");
        }

        // T-MP-LOC-004, half two.
        [Test]
        public void NoSourceFormatsAString()
        {
            foreach (KeyValuePair<string, string> file in ProductionCode())
            {
                Assert.IsFalse(
                    Regex.IsMatch(file.Value, @"\$""|\$@""|\bstring\s*\.|\bString\s*\.|\.ToString\s*\(|\bStringBuilder\b"),
                    file.Key + " formats a string");
            }
        }

        // T-MP-ID-003 at T0: no stream can move if no stream type is named.
        [Test]
        public void NoSourceNamesARandomStreamOrAClock()
        {
            foreach (KeyValuePair<string, string> file in ProductionCode())
            {
                Assert.IsFalse(
                    Regex.IsMatch(file.Value, @"\bDeterministicRngService\b|\bSystem\.Random\b|\bnew Random\b|\bDateTime\b|\bStopwatch\b"),
                    file.Key + " names a random stream or a clock");
            }
        }

        // T-MP-BOUND-007.
        [Test]
        public void DeclaresNoParallelTextTypes()
        {
            string[] names = typeof(CueMapper).Assembly.GetTypes().Select(type => type.Name).ToArray();
            foreach (string foreign in new[] { "InteractionSlots", "MediaSlots", "InboxSlots", "TextTemplateId" })
            {
                CollectionAssert.DoesNotContain(names, foreign);
            }
        }

        private static DirectoryInfo Source(string relativePath)
        {
            DirectoryInfo root = RepositoryRoot.Find(TestContext.CurrentContext.TestDirectory);
            Assert.IsNotNull(root, "repository root not found from the test directory");
            var directory = new DirectoryInfo(Path.Combine(root.FullName, relativePath));
            Assert.IsTrue(directory.Exists, relativePath + " is missing");
            return directory;
        }

        private static FileInfo ProductionAsmdef() =>
            Source("src/match-presentation").GetFiles("match-presentation.asmdef").Single();

        private static string[] References(FileInfo asmdef)
        {
            Match block = Regex.Match(
                File.ReadAllText(asmdef.FullName), @"""references""\s*:\s*\[(.*?)\]", RegexOptions.Singleline);
            return Regex.Matches(block.Groups[1].Value, @"""([^""]+)""")
                .Cast<Match>()
                .Select(match => match.Groups[1].Value)
                .ToArray();
        }

        /// <summary>Production sources with comments removed, so prose cannot trip or satisfy a scan.</summary>
        private static List<KeyValuePair<string, string>> ProductionCode()
        {
            FileInfo[] files = Source("src/match-presentation").GetFiles("*.cs");
            Assert.Greater(files.Length, 14, "scanned too few sources");
            return files
                .Select(file => new KeyValuePair<string, string>(
                    file.Name, Regex.Replace(File.ReadAllText(file.FullName), @"//[^\n]*", string.Empty)))
                .ToList();
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
