// File:     src/client-app/CareerMatchCoverage.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client §5-P7 (Fixtures); provisional until Media #35 and News #46 have an assembly
// Purpose:  Headlines about one played match, made only from saved facts: the score, the table and the run of results.

using System;
using System.Collections.Generic;

using TacticalDirector.SeasonSave;

namespace TacticalDirector.ClientApp
{
    /// <summary>
    /// Three headlines for a played match: the result, the club's move in the table and its run of results. They are
    /// display text only: nothing is stored, no random choice is made, and the same match always reads the same.
    /// </summary>
    public static class CareerMatchCoverage
    {
        /// <summary>The number of headlines <see cref="Write"/> fills.</summary>
        public const int HEADLINE_COUNT = 3;

        /// <summary>
        /// Writes the headlines for the match at <paramref name="index"/> of one season's
        /// <paramref name="fixtures"/>, which are the club's matches in chronological order.
        /// </summary>
        /// <exception cref="ArgumentException">The match is not played, or <paramref name="headlines"/> is too short.</exception>
        public static void Write(CareerScreenText text, string clubName, IReadOnlyList<CareerFixtureView> fixtures, int index,
            string[] headlines)
        {
            if (!fixtures[index].IsPlayed) throw new ArgumentException("Only a played match has headlines.", nameof(index));
            if (headlines.Length < HEADLINE_COUNT) throw new ArgumentException("Too few places for headlines.", nameof(headlines));
            CareerFixtureView match = fixtures[index];
            headlines[0] = Result(text, clubName, in match);
            headlines[1] = Table(text, clubName, match.PlaceAfter, index > 0 ? fixtures[index - 1].PlaceAfter : 0);
            headlines[2] = Run(text, clubName, fixtures, index);
        }

        private static string Result(CareerScreenText text, string clubName, in CareerFixtureView match)
        {
            // The winner's goals come first, as in a sentence.
            int own = match.IsHome ? match.Result.HomeGoals : match.Result.AwayGoals;
            int other = match.IsHome ? match.Result.AwayGoals : match.Result.HomeGoals;
            const string CELL = "media.result";
            if (own == other)
                return own == 0
                    ? text.Text.Format(CELL, "media.goalless", clubName, match.OpponentName)
                    : text.Text.Format(CELL, "media.draw", clubName, match.OpponentName, own, other);
            bool isBig = Math.Abs(own - other) >= ClientAppConstants.BIG_WIN_GOALS;
            return own > other
                ? text.Text.Format(CELL, isBig ? "media.win.big" : "media.win", clubName, match.OpponentName, own, other)
                : text.Text.Format(CELL, isBig ? "media.loss.big" : "media.loss", clubName, match.OpponentName, other, own);
        }

        private static string Table(CareerScreenText text, string clubName, int after, int before)
        {
            const string CELL = "media.table";
            if (after == 1)
                return text.Text.Format(CELL, before == 1 ? "media.table.stay_top" : "media.table.top", clubName);
            string place = text.Place(CELL + ".place", after);
            return text.Text.Format(CELL, before == 0 ? "media.table.first" : after < before ? "media.table.up" :
                after > before ? "media.table.down" : "media.table.same", clubName, place);
        }

        private static string Run(CareerScreenText text, string clubName, IReadOnlyList<CareerFixtureView> fixtures, int index)
        {
            const string CELL = "media.run";
            CareerFixtureView match = fixtures[index];
            int outcome = Outcome(in match);
            int same = Count(fixtures, index, o => o == outcome);
            if (outcome != 0 && same > 1)
                return text.Text.Format(CELL, outcome > 0 ? "media.run.wins" : "media.run.losses", clubName, same);

            // This result ended a run the other way.
            int before = outcome == 0 ? 0 : Count(fixtures, index - 1, o => o != outcome);
            if (outcome != 0 && before >= ClientAppConstants.MEDIA_RUN_MATCHES)
                return text.Text.Format(CELL, outcome > 0 ? "media.run.first_win" : "media.run.first_loss", clubName, before);
            int unbeaten = Count(fixtures, index, o => o >= 0), winless = Count(fixtures, index, o => o <= 0);
            if (Math.Max(unbeaten, winless) >= ClientAppConstants.MEDIA_RUN_MATCHES)
                return unbeaten >= winless
                    ? text.Text.Format(CELL, "media.run.unbeaten", clubName, unbeaten)
                    : text.Text.Format(CELL, "media.run.winless", clubName, winless);
            string venue = match.IsHome ? ".home" : ".away";
            return text.Text.Format(CELL, (outcome > 0 ? "media.won" : outcome < 0 ? "media.lost" : "media.drew") + venue, clubName);
        }

        private static int Count(IReadOnlyList<CareerFixtureView> fixtures, int last, Func<int, bool> isInRun)
        {
            int count = 0;
            for (int i = last; i >= 0; i--)
            {
                CareerFixtureView match = fixtures[i];
                if (!match.IsPlayed || !isInRun(Outcome(in match))) break;
                count++;
            }

            return count;
        }

        // 1 for a win, 0 for a draw and -1 for a loss of the managed club.
        private static int Outcome(in CareerFixtureView match)
        {
            MatchResult result = match.Result;
            int home = result.HomeGoals.CompareTo(result.AwayGoals);
            return match.IsHome ? home : -home;
        }
    }
}

#region VersionHistory
// | Version | Date | Author | Notes |
// | 1.0 | 2026-12-31 | — | Match headlines on Fixtures (owner request). |
#endregion
