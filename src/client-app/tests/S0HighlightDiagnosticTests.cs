// File:     src/client-app/tests/S0HighlightDiagnosticTests.cs
// Created:  2026-12-24
// Modified: 2026-12-24
// Author:   —
// Spec:     Match highlights draft §§3, 4, 7 and Appendix A (docs/design/ux-match-highlights.md); Code Standards #20
// Purpose:  Repeatable form of the draft's Appendix A measurement: highlights and drawn time per level, and how
//           often its "Save" rule can be proved from published events. Env-gated and assertion-free.
//
//             TD_HIGHLIGHT_DIAGNOSTIC=all bash tools/dotnet-ci/run-gate.sh --fast \
//               --test-filter "FullyQualifiedName~S0HighlightDiagnostic"
//
//           "all" runs the draft's four seeds. A comma-separated list of hexadecimal seeds runs those instead,
//           so seeds can be spread over separate processes (EventBus is process-static).

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

using NUnit.Framework;

using TacticalDirector.EventSystem;
using TacticalDirector.GoalkeeperMechanics;
using TacticalDirector.HeadingMechanics;
using TacticalDirector.MatchClientCore;
using TacticalDirector.MatchEngine;
using TacticalDirector.PassMechanics;
using TacticalDirector.ShotMechanics;
using TacticalDirector.TacticalInstructions;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    internal sealed class S0HighlightDiagnosticTests
    {
        private const string ENV_SEEDS = "TD_HIGHLIGHT_DIAGNOSTIC";
        private const string DRAFT_SEEDS = "9E3779B97F4A7C15,5A5A5A5A,11,22";
        private const long TICKS_PER_SECOND = 60;

        // Draft §4 start values and §3 trigger definitions; change them here and there together.
        private const long PRE = 10 * TICKS_PER_SECOND;
        private const long POST = 4 * TICKS_PER_SECOND;
        private const long BRIDGE = 5 * TICKS_PER_SECOND;
        private const long SHOT_WINDOW = 3 * TICKS_PER_SECOND;
        private const long RAW_WINDOW = 10 * TICKS_PER_SECOND;
        private const float NEAR_SHOT_M = 16.5f;

        [Test]
        [Category("Calibration")]
        [Timeout(7200000)]
        public void S0HighlightDiagnostic_ReportsLevelsAndSaveProvenance()
        {
            string seeds = Environment.GetEnvironmentVariable(ENV_SEEDS);
            if (string.IsNullOrEmpty(seeds))
                Assert.Ignore("Set " + ENV_SEEDS + "=all to run the match-highlights measurement.");
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var report = new StringBuilder();
            foreach (string seed in (seeds == "all" ? DRAFT_SEEDS : seeds).Split(','))
                Run(report, ulong.Parse(seed.Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = false;
            TestContext.WriteLine(report.ToString());
            Assert.Pass("Diagnostic only — see the run output.");
        }

        private static void Run(StringBuilder report, ulong seed)
        {
            MatchSetup approved = S0DemoFixture.CreateApproved().BuildSetup(Mentality.Balanced);
            var session = new MatchSession(new MatchSetup(seed, approved.HomeSquad, approved.AwaySquad,
                approved.HomeTactic, approved.AwayTactic, approved.HomeManagerMode, approved.AwayManagerMode,
                approved.HomeManagerProfile, approved.AwayManagerProfile, approved.GkHeadingEnabled));
            var log = new MatchLog();
            try
            {
                session.AttachTickObserver(engine => log.Attach(engine));
                while (!session.MatchEnded)
                    session.TickOnce();
                session.TryGetLatestFrame(out var last);
                report.AppendLine(Inv($"--- seed {seed:X}: score {last.Score.Home}-{last.Score.Away}, shots {log.Shots.Count}, save attempts {log.Contacts.Count}, yellow {log.Yellows}, red {log.Reds.Count} ---"));
            }
            finally
            {
                session.Stop();
            }

            ReportRawTimings(report, log);
            ReportLevels(report, log);
            ReportContacts(report, log);
        }

        // Draft §3: why raw save attempts are not a trigger, and why a goal has to be one. Any team's shot counts.
        private static void ReportRawTimings(StringBuilder report, MatchLog log)
        {
            int noShot = 0, beforeGoal = 0, repeats = 0, goalsWithoutShot = 0;
            for (int i = 0; i < log.Contacts.Count; i++)
            {
                long t = log.Contacts[i].Tick;
                if (!log.HasAnyShot(t - RAW_WINDOW, t))
                    noShot++;
                if (log.Goals.Exists(g => g >= t && g - t <= TICKS_PER_SECOND))
                    beforeGoal++;
                if (i > 0 && t - log.Contacts[i - 1].Tick <= TICKS_PER_SECOND)
                    repeats++;
            }

            foreach (long g in log.Goals)
                if (!log.HasAnyShot(g - RAW_WINDOW, g))
                    goalsWithoutShot++;
            report.AppendLine(Inv($"  raw save attempts: {noShot} with no shot in the previous 10 s, {beforeGoal} within 1 s before a goal, {repeats} within 1 s of the last; goals with no shot in the previous 10 s: {goalsWithoutShot} of {log.Goals.Count}"));
        }

        private static void ReportLevels(StringBuilder report, MatchLog log)
        {
            var key = new List<long>(log.Goals);
            key.AddRange(log.Reds);
            var comprehensive = new List<long>(key);
            foreach (Contact c in log.Contacts)
                if (log.HasRecentShot(in c))
                    comprehensive.Add(c.Tick);
            var extended = new List<long>(comprehensive);
            foreach (Shot s in log.Shots)
            {
                comprehensive.Add(s.Tick);
                if (s.Distance <= NEAR_SHOT_M)
                    extended.Add(s.Tick);
            }

            Level(report, "Key", key);
            Level(report, "Extended", extended);
            Level(report, "Comprehensive", comprehensive);
        }

        // Draft §4 rule. A clip never leaves its trigger's half; neighbours within BRIDGE are one highlight.
        private static void Level(StringBuilder report, string name, List<long> triggers)
        {
            triggers.Sort();
            int count = 0;
            long drawn = 0, blockStart = 0, blockEnd = 0;
            foreach (long t in triggers)
            {
                bool second = t >= MatchEngineConstants.HALF_TIME_BOUNDARY_TICK;
                long start = Math.Max(t - PRE, second ? MatchEngineConstants.HALF_TIME_BOUNDARY_TICK : 1);
                long end = Math.Min(t + POST, second ? MatchEngineConstants.MATCH_TICKS_TOTAL : MatchEngineConstants.HALF_TIME_BOUNDARY_TICK - 1);
                if (count > 0 && start - blockEnd - 1 <= BRIDGE)
                {
                    blockEnd = Math.Max(blockEnd, end);
                    continue;
                }

                if (count > 0)
                    drawn += blockEnd - blockStart + 1;
                count++;
                blockStart = start;
                blockEnd = end;
            }

            if (count > 0)
                drawn += blockEnd - blockStart + 1;
            report.AppendLine(Inv($"  {name,-13} {count,3} highlights, {drawn / (60.0 * TICKS_PER_SECOND):F2} min drawn"));
        }

        private static void ReportContacts(StringBuilder report, MatchLog log)
        {
            int missed = 0, recent = 0, proved = 0, provedClaim = 0, provedSilent = 0, unproved = 0, unprovedClaim = 0;
            foreach (Contact c in log.Contacts)
            {
                if (c.Missed)
                {
                    missed++;
                    continue;
                }

                if (!log.HasRecentShot(in c))
                    continue;
                recent++;
                string breaker = log.BreakBetweenShotAnd(in c, out long shotTick);
                if (breaker == null)
                {
                    proved++;
                    if (c.ByClaim)
                        provedClaim++;
                }
                else
                {
                    unproved++;
                    if (c.ByClaim)
                        unprovedClaim++;
                }

                string silent = log.SilentTouches(shotTick, c.Tick);
                if (breaker == null && silent.Length > 0)
                    provedSilent++;
                report.AppendLine(Inv($"    contact {c.Tick}: shot {c.Tick - shotTick} ticks earlier, {(c.ByClaim ? "aerial claim" : "save")}, {(breaker == null ? "proved" : "not proved: " + breaker)}{(silent.Length > 0 ? ", unpublished touch:" + silent : "")}"));
            }

            report.AppendLine(Inv($"  contacts: {missed} missed; {recent} touched within 3 s of an opposing shot = {proved} proved ({provedClaim} by aerial claim, {provedSilent} with an unpublished touch) + {unproved} not proved ({unprovedClaim} by aerial claim)"));
        }

        private static string Inv(FormattableString s) => s.ToString(CultureInfo.InvariantCulture);

        private readonly struct Shot
        {
            internal readonly long Tick;
            internal readonly int Team;
            internal readonly float Distance;

            internal Shot(long tick, int team, float distance)
            {
                Tick = tick;
                Team = team;
                Distance = distance;
            }
        }

        private readonly struct Contact
        {
            internal readonly long Tick;
            internal readonly int Team;
            internal readonly bool Missed;
            internal readonly bool ByClaim;

            internal Contact(long tick, int team, bool missed, bool byClaim)
            {
                Tick = tick;
                Team = team;
                Missed = missed;
                ByClaim = byClaim;
            }
        }

        /// <summary>Reads the public tick ledger, plus two test-only seams used only to check the public rule.</summary>
        private sealed class MatchLog
        {
            internal readonly List<Shot> Shots = new List<Shot>();
            internal readonly List<Contact> Contacts = new List<Contact>();
            internal readonly List<long> Goals = new List<long>();
            internal readonly List<long> Reds = new List<long>();
            internal int Yellows;

            // Published evidence that somebody else had the ball or play stopped, by tick.
            private readonly List<KeyValuePair<long, string>> _breaks = new List<KeyValuePair<long, string>>();
            // Ground truth from the engine's touch trace: touches that publish no event of their own.
            private readonly List<KeyValuePair<long, string>> _silent = new List<KeyValuePair<long, string>>();
            private readonly bool[] _claimActive = new bool[MatchEngineConstants.TEAM_COUNT];
            private MatchEngine.MatchEngine _engine;

            internal Action Attach(MatchEngine.MatchEngine engine)
            {
                _engine = engine;
                engine.TestOnly_W8StageAObserver = e =>
                {
                    if (e.Kind == W8StageAKind.UnattributedDeflection || e.Kind == W8StageAKind.FirstTouch)
                        _silent.Add(new KeyValuePair<long, string>(e.Frame, e.Kind.ToString()));
                };
                return Observe;
            }

            private void Observe()
            {
                long tick = (long)_engine.CurrentTick;
                for (int i = 0; i < _engine.TickLedgerCount; i++)
                {
                    byte ordinal = _engine.TickLedgerOrdinal(i);
                    if (ordinal == EventRegistry.GetOrdinal<ShotExecutedEvent>())
                    {
                        ShotExecutedEvent e = _engine.TickLedgerRecord<ShotExecutedEvent>(i);
                        Shots.Add(new Shot(tick, e.TeamId, e.DistanceToGoal));
                    }
                    else if (ordinal == EventRegistry.GetOrdinal<SaveAttemptedEvent>())
                    {
                        SaveAttemptedEvent e = _engine.TickLedgerRecord<SaveAttemptedEvent>(i);
                        int team = _engine.AgentTeamId(e.AgentId);
                        bool missed = e.HandlingLabel == HandlingQualityLabel.Missed;
                        Contacts.Add(new Contact(tick, team, missed, _claimActive[team]));
                        if (!missed)
                            Break(tick, "keeper contact");
                    }
                    else if (ordinal == EventRegistry.GetOrdinal<GoalAwardedEvent>())
                    {
                        Goals.Add(tick);
                        Break(tick, "goal");
                    }
                    else if (ordinal == EventRegistry.GetOrdinal<CardIssuedEvent>())
                    {
                        if (_engine.TickLedgerRecord<CardIssuedEvent>(i).CardKind == MatchEngineConstants.CardKindYellow)
                            Yellows++;
                        else
                            Reds.Add(tick);
                    }
                    else if (ordinal == EventRegistry.GetOrdinal<PossessionChangedEvent>())
                    {
                        // A change to nobody is the shooter's own release, not a touch.
                        if (_engine.TickLedgerRecord<PossessionChangedEvent>(i).NewHolder >= 0)
                            Break(tick, "possession gained");
                    }
                    else if (ordinal == EventRegistry.GetOrdinal<PassAttemptEvent>())
                        Break(tick, "pass");
                    else if (ordinal == EventRegistry.GetOrdinal<HeaderExecutedEvent>())
                        Break(tick, "header");
                    else if (ordinal == EventRegistry.GetOrdinal<RestartAwardedEvent>())
                        Break(tick, "restart");
                    else if (ordinal == EventRegistry.GetOrdinal<MatchPhaseChangedEvent>())
                        Break(tick, "half-time");
                }

                // A contact consumes the claim, so the state after the previous tick says which path made it.
                bool[] active = _engine.TestOnly_GoalkeeperState.ClaimIntentActive;
                for (int team = 0; team < _claimActive.Length; team++)
                    _claimActive[team] = active[team];
            }

            private void Break(long tick, string what) => _breaks.Add(new KeyValuePair<long, string>(tick, what));

            // Keeper contacts resolve in Physics and shots later in the same tick, so an equal tick is not "after".
            private long LastShotBefore(in Contact c)
            {
                for (int i = Shots.Count - 1; i >= 0; i--)
                    if (Shots[i].Tick < c.Tick && Shots[i].Team != c.Team)
                        return Shots[i].Tick;
                return long.MinValue / 2;
            }

            internal bool HasAnyShot(long from, long to) => Shots.Exists(s => s.Tick >= from && s.Tick <= to);

            internal bool HasRecentShot(in Contact c) => c.Tick - LastShotBefore(in c) <= SHOT_WINDOW;

            /// <summary>Null when nothing published shows another touch or a stoppage between shot and contact.</summary>
            internal string BreakBetweenShotAnd(in Contact c, out long shotTick)
            {
                shotTick = LastShotBefore(in c);
                foreach (Shot s in Shots)
                    if (s.Tick > shotTick && s.Tick < c.Tick)
                        return "own team's shot";
                foreach (KeyValuePair<long, string> b in _breaks)
                {
                    // A header shares the contact's phase, so one on the contact tick may have come first. Other
                    // events on that tick follow the contact. On the shot tick only a possession gain follows it.
                    bool after = b.Key > shotTick || (b.Key == shotTick && b.Value == "possession gained");
                    if (after && (b.Key < c.Tick || (b.Key == c.Tick && b.Value == "header")))
                        return b.Value;
                }

                return null;
            }

            internal string SilentTouches(long from, long to)
            {
                var text = new StringBuilder();
                foreach (KeyValuePair<long, string> t in _silent)
                    if (t.Key >= from && t.Key < to)
                        text.Append(' ').Append(t.Value);
                return text.ToString();
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-24 | —      | Initial env-gated match-highlights measurement; replaces the uncommitted scratch program of Appendix A and adds the save-provenance check (PR #602 review). |
#endregion
