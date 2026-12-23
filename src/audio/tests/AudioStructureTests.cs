// File:     src/audio/tests/AudioStructureTests.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Audio & Sound Design #51 §5, Code Standards #20
// Purpose:  Structural locks: bus ordinals, the leaf reference set, the directional consumer scan,
//           no text, no file access and no random state.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

using NUnit.Framework;

using TacticalDirector.TestingStrategy;

namespace TacticalDirector.Audio.Tests
{
    [TestFixture]
    internal sealed class AudioStructureTests
    {
        private const string Assembly51 = "TacticalDirector.Audio";

        private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic
            | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        // T-AU-U-003. Appending a bus extends this list; changing an existing row is the defect.
        [Test]
        public void AudioBus_OrdinalsAreStable()
        {
            CollectionAssert.AreEqual(
                new[] { "Master=0", "Music=1", "SFX=2", "Crowd=3", "Commentary=4", "UI=5" },
                Enum.GetValues(typeof(AudioBus)).Cast<object>().Select(bus => bus + "=" + (int)bus).ToArray());
            Assert.AreEqual(6, AudioConstants.AudioBusCount);
            Assert.AreEqual(5, AudioConstants.AudioRoutableBusCount);
        }

        // T-AU-BOUND-002/005: a leaf, with no engine and no Unity type reachable.
        [Test]
        public void ReferencesNothing()
        {
            FileInfo asmdef = Source("src/audio").GetFiles("audio.asmdef").Single();
            StringAssert.Contains("\"references\"", File.ReadAllText(asmdef.FullName));
            CollectionAssert.IsEmpty(References(asmdef));
            Assert.IsTrue(
                Regex.IsMatch(File.ReadAllText(asmdef.FullName), @"""noEngineReferences""\s*:\s*true"),
                "the audio contract must stay free of Unity types");
        }

        // T-AU-BOUND-003/004. Directional: this looks only at who references #51. A consumer is not
        // wrong in itself (the shell at T2, a caption boundary at T3), so each is added here by name.
        [Test]
        public void NothingButItsOwnTests_ReferencesThisAssembly()
        {
            FileInfo[] asmdefs = Source("src").GetFiles("*.asmdef", SearchOption.AllDirectories);
            Assert.Greater(asmdefs.Length, 20, "scanned too few asmdefs; the source root is wrong");
            CollectionAssert.AreEqual(
                new[] { "audio-tests" },
                asmdefs.Where(asmdef => References(asmdef).Contains(Assembly51))
                    .Select(asmdef => Path.GetFileNameWithoutExtension(asmdef.Name))
                    .ToArray());
        }

        // T-AU-A11Y-006, half one.
        [Test]
        public void NoMemberCarriesAString()
        {
            Type[] types = typeof(CueCatalogue).Assembly.GetTypes()
                .Where(type => type.Namespace == Assembly51)
                .ToArray();
            Assert.Greater(types.Length, 10, "scanned too few types");
            var offenders = new List<string>();
            foreach (Type type in types)
            {
                offenders.AddRange(type.GetFields(Declared)
                    .Where(field => field.FieldType == typeof(string))
                    .Select(field => type.Name + "." + field.Name));
                offenders.AddRange(type.GetMethods(Declared)
                    .Where(method => method.ReturnType == typeof(string))
                    .Select(method => type.Name + "." + method.Name));
            }

            CollectionAssert.IsEmpty(offenders, "#51 emits identities, never text (FR-AU-028)");
        }

        // T-AU-A11Y-006 half two, T-AU-BOUND-001, and the no-random-state rule (FR-AU-032/033).
        [Test]
        public void NoSourceFormatsText_TouchesAFile_OrHoldsRandomState()
        {
            FileInfo[] files = Source("src/audio").GetFiles("*.cs");
            Assert.Greater(files.Length, 10, "scanned too few sources");
            foreach (FileInfo file in files)
            {
                // Comments are removed so that prose cannot trip the scan.
                string code = Regex.Replace(File.ReadAllText(file.FullName), @"//[^\n]*", string.Empty);
                Assert.IsFalse(
                    Regex.IsMatch(code, @"\$""|\$@""|\bstring\s*\.|\bString\s*\.|\.ToString\s*\(|\bStringBuilder\b"),
                    file.Name + " formats a string");
                Assert.IsFalse(
                    Regex.IsMatch(code, @"\bSystem\.IO\b|\bFile\b|\bPath\b|\bStream\b|\bJson|\bSerializ|\bPlayerPrefs\b"),
                    file.Name + " touches a file or serializer");
                Assert.IsFalse(
                    Regex.IsMatch(code, @"\bRandom\b|\bRng|\bseed\b|\bSplitMix|\bDateTime\b", RegexOptions.IgnoreCase),
                    file.Name + " holds random state");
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

        /// <summary>The assemblies an asmdef lists. An absent list means none.</summary>
        private static string[] References(FileInfo asmdef)
        {
            Match block = Regex.Match(
                File.ReadAllText(asmdef.FullName), @"""references""\s*:\s*\[(.*?)\]", RegexOptions.Singleline);
            return Regex.Matches(block.Groups[1].Value, @"""([^""]+)""")
                .Cast<Match>()
                .Select(match => match.Groups[1].Value)
                .ToArray();
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#51 T0).                                     |
#endregion
