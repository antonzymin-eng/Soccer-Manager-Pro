// File:     src/client-app/tests/PilotPm2ResumeProbeTests.cs
// Created:  2026-12-10
// Author:   —
// Spec:     docs/tracking/path-to-playable-roadmap.md PM-2 exit criterion 2 (#30 T1 contract)
// Purpose:  PM-2 REVIEW PROBE — env-gated (TD_PM2_PROBE=<phase>). Fails on a byte difference against
//           TD_PM2_COMPARE or on a season invariant violation; otherwise reports only. `resume` requires
//           TD_PM2_COMPARE, and it must lie outside the run's own TD_PM2_DIR (v1.2).
//           PM-2 requires "save mid-season → quit → resume is byte-identical to the uninterrupted run"
//           with the managed fixture engine-simulated. Existing locks cover the Career Home path only in
//           QuickSimAll, and the engine path only in a four-club league inside one process. This probe
//           runs the production default (ManagedThroughEngine) through CareerSession in SEPARATE
//           processes, so process-static state cannot carry over a "quit".
//             straight — StartNew, play TD_PM2_ROUNDS rounds, save to Manual2
//             save     — StartNew, play TD_PM2_SAVE_AT rounds, save to Manual1, exit
//             resume   — Resume(Manual1) in a fresh process, play on to TD_PM2_ROUNDS, save to Manual2
//           Each phase writes one line per round (managed score, SHA-256 of the season snapshot) and the
//           final save file's SHA-256 to TD_PM2_OUT. Compare the files externally.

using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

using NUnit.Framework;

using TacticalDirector.SeasonSave;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    internal class PilotPm2ResumeProbeTests
    {
        [Test]
        [Category("Calibration")]
        public void Pm2ResumeProbe_Run()
        {
            string phase = Environment.GetEnvironmentVariable("TD_PM2_PROBE");
            if (string.IsNullOrEmpty(phase))
            {
                Assert.Ignore("Set TD_PM2_PROBE=straight|save|resume.");
            }

            string dir = Environment.GetEnvironmentVariable("TD_PM2_DIR");
            string comparePath = Environment.GetEnvironmentVariable("TD_PM2_COMPARE");
            // v1.2: a resume run proves nothing without a baseline, and a baseline inside this run's own
            // slot directory is (or can be overwritten by) this run's own final save, which always matches.
            // Checked before any round is played and before the LogAssert flag is touched.
            if (phase == "resume" && string.IsNullOrEmpty(comparePath))
            {
                Assert.Fail("resume needs TD_PM2_COMPARE: the final save of a separate uninterrupted run.");
            }
            if (!string.IsNullOrEmpty(comparePath) && IsInside(comparePath, dir))
            {
                Assert.Fail($"TD_PM2_COMPARE ({comparePath}) is inside this run's TD_PM2_DIR ({dir}); " +
                            "use the final save of a run with its own slot directory.");
            }

            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            string outPath = Environment.GetEnvironmentVariable("TD_PM2_OUT");
            int rounds = int.Parse(Environment.GetEnvironmentVariable("TD_PM2_ROUNDS") ?? "6");
            int saveAt = int.Parse(Environment.GetEnvironmentVariable("TD_PM2_SAVE_AT") ?? "3");
            Directory.CreateDirectory(dir);
            var slots = new CareerSaveSlots(dir);
            var log = new StringBuilder();

            // v1.2: the mode is not in the save, so Resume must be given it too; before v1.2 a QUICK
            // resume silently ran ManagedThroughEngine against a QuickSimAll baseline.
            RoundResolutionMode mode = Environment.GetEnvironmentVariable("TD_PM2_QUICK") == "1"
                ? RoundResolutionMode.QuickSimAll : RoundResolutionMode.ManagedThroughEngine;
            CareerSession session;
            int played;
            if (phase == "resume")
            {
                session = CareerSession.Resume(slots, CareerSaveSlot.Manual1, mode);
                played = saveAt;
                log.AppendLine($"resumed day={session.Loop.CurrentWorldDay} snapshot={Sha(session.Loop.Snapshot())}");
            }
            else
            {
                session = CareerSession.StartNew(
                    CareerTestSupport.WORLD_SEED, CareerTestSupport.MANAGED_CLUB, slots, mode);
                played = 0;
            }

            if (phase == "season")
            {
                int violations = RunSeason(session, log);
                File.WriteAllText(outPath, log.ToString());
                UnityEngine.TestTools.LogAssert.ignoreFailingMessages = false;
                // v1.1: the report is written first, then a nonzero count fails the run.
                Assert.AreEqual(0, violations, "season invariants violated; see " + outPath);
                return;
            }

            int target = phase == "save" ? saveAt : rounds;
            while (played < target)
            {
                CareerTestSupport.ProgressUntil(session, CareerProgressAction.PlayMatchday);
                session.Progress();
                played++;
                string score = session.LastChange.HasManagedResult
                    ? $"{session.LastChange.ManagedResult.HomeGoals}-{session.LastChange.ManagedResult.AwayGoals}"
                    : "none";
                log.AppendLine($"round {played} day={session.Loop.CurrentWorldDay} managed={score} " +
                               $"enginePlayed={session.Loop.EnginePlayedFixtures} snapshot={Sha(session.Loop.Snapshot())}");
            }

            CareerSaveSlot finalSlot = phase == "save" ? CareerSaveSlot.Manual1 : CareerSaveSlot.Manual2;
            session.SaveTo(finalSlot);
            byte[] finalSave = File.ReadAllBytes(slots.SavePath(finalSlot));
            log.AppendLine($"final day={session.Loop.CurrentWorldDay} saveBytes={finalSave.Length} save={Sha(finalSave)}");

            // v1.1: a direct byte comparison against another process's final save (TD_PM2_COMPARE),
            // so a divergence fails the run instead of relying on matching digests.
            bool? identical = null;
            if (!string.IsNullOrEmpty(comparePath))
            {
                byte[] other = File.ReadAllBytes(comparePath);
                identical = other.Length == finalSave.Length && other.AsSpan().SequenceEqual(finalSave);
                log.AppendLine($"compare {comparePath} bytes={other.Length} identical={identical}");
            }

            File.WriteAllText(outPath, log.ToString());
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = false;
            if (identical == false)
            {
                Assert.Fail("final save differs byte-for-byte from " + comparePath);
            }
        }

        /// <summary>PM-2 criterion 1: a whole season from Career Home with the managed fixture through the
        /// engine. Checks per-round and end-of-season table invariants, FR-SN-007 ordering, the engine
        /// split, and the board objective at the roll. Reports violations; asserts nothing.</summary>
        private static int RunSeason(CareerSession session, StringBuilder log)
        {
            int violations = 0;
            void Bad(string m) { violations++; log.AppendLine("VIOLATION " + m); }

            int[] clubs = session.Loop.State.TableRowsInClubIdOrder().Select(r => r.ClubId).ToArray();
            int n = clubs.Length;
            var prev = session.Loop.State.TableRowsInClubIdOrder().ToArray();
            int rounds = 0;
            int steps = 0;
            while (session.NextAction != CareerProgressAction.StartNextSeason)
            {
                if (session.NextAction == CareerProgressAction.None) { Bad("NextAction None before season end"); break; }
                if (++steps > 4000) { Bad("season never reached StartNextSeason"); break; }
                if (session.NextAction != CareerProgressAction.PlayMatchday)
                {
                    // Advance days one at a time and re-check, so the season roll is never stepped over.
                    session.Progress();
                    continue;
                }
                session.Progress();
                rounds++;
                var now = session.Loop.State.TableRowsInClubIdOrder().ToArray();
                int dW = 0, dL = 0, dD = 0, dGF = 0, dGA = 0;
                for (int i = 0; i < n; i++)
                {
                    int dp = now[i].Played - prev[i].Played;
                    int dpts = now[i].Points - prev[i].Points;
                    if (dp != 1) Bad($"round {rounds} club {now[i].ClubId} played +{dp}");
                    if (dpts != 0 && dpts != 1 && dpts != 3) Bad($"round {rounds} club {now[i].ClubId} points +{dpts}");
                    dW += now[i].Won - prev[i].Won; dL += now[i].Lost - prev[i].Lost; dD += now[i].Drawn - prev[i].Drawn;
                    dGF += now[i].GoalsFor - prev[i].GoalsFor; dGA += now[i].GoalsAgainst - prev[i].GoalsAgainst;
                }
                if (dW != dL || dD % 2 != 0 || dGF != dGA || dW + dL + dD != n)
                    Bad($"round {rounds} totals W{dW} L{dL} D{dD} GF{dGF} GA{dGA}");
                prev = now;
                if (rounds > 2 * (n - 1) + 2) { Bad("too many rounds"); break; }
            }

            var rows = session.Loop.State.TableRowsInClubIdOrder().ToArray();
            int expected = 2 * (n - 1);
            foreach (var r in rows)
            {
                if (r.Played != expected) Bad($"club {r.ClubId} played {r.Played} != {expected}");
                if (r.Points != 3 * r.Won + r.Drawn) Bad($"club {r.ClubId} points {r.Points} != 3W+D");
                if (r.GoalDifference != r.GoalsFor - r.GoalsAgainst) Bad($"club {r.ClubId} GD");
            }
            var ordered = session.Loop.State.TableOrdered().ToArray();
            for (int i = 1; i < ordered.Length; i++)
            {
                var a = ordered[i - 1]; var b = ordered[i];
                bool ok = a.Points > b.Points
                    || (a.Points == b.Points && (a.GoalDifference > b.GoalDifference
                    || (a.GoalDifference == b.GoalDifference && (a.GoalsFor > b.GoalsFor
                    || (a.GoalsFor == b.GoalsFor && a.ClubId < b.ClubId)))));
                if (!ok) Bad($"order at {i}: club {a.ClubId} before {b.ClubId}");
            }

            int managed = CareerTestSupport.MANAGED_CLUB;
            int managedPos = session.Loop.State.PositionOf(managed);
            var mrow = session.Loop.State.TableRow(managed);
            log.AppendLine($"rounds={rounds} clubs={n} enginePlayed={session.Loop.EnginePlayedFixtures} complete={session.Loop.IsSeasonComplete}");
            log.AppendLine($"managed club {managed} pos={managedPos} P{mrow.Played} W{mrow.Won} D{mrow.Drawn} L{mrow.Lost} GF{mrow.GoalsFor} GA{mrow.GoalsAgainst} Pts{mrow.Points}");
            int totalGoals = rows.Sum(r => r.GoalsFor);
            int matches = rows.Sum(r => r.Played) / 2;
            int nonManagedGoals = totalGoals - mrow.GoalsFor - mrow.GoalsAgainst;
            log.AppendLine($"league goals/match={(double)totalGoals / matches:F2}  non-managed goals/match={(double)nonManagedGoals / (matches - mrow.Played):F2}  managed goals/match={(double)(mrow.GoalsFor + mrow.GoalsAgainst) / mrow.Played:F2}");
            foreach (var r in ordered) log.AppendLine($"  {r.ClubId,2} P{r.Played} W{r.Won} D{r.Drawn} L{r.Lost} {r.GoalsFor}-{r.GoalsAgainst} Pts{r.Points}");
            if (Environment.GetEnvironmentVariable("TD_PM2_QUICK") != "1" && session.Loop.EnginePlayedFixtures != expected) Bad($"enginePlayed {session.Loop.EnginePlayedFixtures} != {expected}");

            session.Progress(); // StartNextSeason
            if (session.LastChange.Kind == CareerChangeKind.SeasonRolled)
            {
                var roll = session.LastChange.Roll;
                log.AppendLine($"roll: season {roll.CompletedSeasonNumber} finalPos={roll.FinalPosition} target={roll.TargetPosition} met={roll.ObjectiveMet} security {roll.JobSecurityBeforePerMille}->{roll.JobSecurityAfterPerMille}");
                if (roll.FinalPosition != managedPos) Bad($"roll finalPos {roll.FinalPosition} != table pos {managedPos}");
                if (roll.ObjectiveMet != (roll.FinalPosition <= roll.TargetPosition)) Bad("objectiveMet inconsistent");
            }
            else Bad("StartNextSeason did not roll: " + session.LastChange.Kind);
            log.AppendLine($"violations={violations}");
            return violations;
        }

        /// <summary>True when <paramref name="path"/> is <paramref name="dir"/> or lies under it. Case is
        /// ignored on every platform: a false positive only refuses a run, a false negative passes one.</summary>
        private static bool IsInside(string path, string dir)
        {
            string full = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string root = Path.GetFullPath(dir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return string.Equals(full, root, StringComparison.OrdinalIgnoreCase)
                || full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                || full.StartsWith(root + Path.AltDirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        }

        private static string Sha(byte[] bytes)
        {
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                                 |
// | 1.0     | 2026-12-10 | —      | PM-2 review probe: cross-process engine-managed save/resume and a     |
// |         |            |        | full-season invariant check through CareerSession. Asserts nothing.  |
// | 1.1     | 2026-12-10 | —      | Codex review of 4d5f886: full SHA-256; TD_PM2_COMPARE compares the   |
// |         |            |        | final save byte-for-byte and fails on divergence; the season phase   |
// |         |            |        | fails after writing its report when any invariant is violated.        |
// | 1.2     | 2026-12-10 | —      | Review of 3073a57: `resume` fails without TD_PM2_COMPARE, and any     |
// |         |            |        | phase fails when TD_PM2_COMPARE lies inside its own TD_PM2_DIR (a     |
// |         |            |        | self-comparison always passed). Checked before any round is played.   |
// |         |            |        | TD_PM2_QUICK now reaches Resume too (it was ignored on resume).        |
#endregion
