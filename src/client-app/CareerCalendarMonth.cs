// File:     src/client-app/CareerCalendarMonth.cs
// Created:  2026-12-31
// Modified: 2026-12-31
// Author:   —
// Spec:     Interactive Unity client §5-P7, Season & Competition Loop #30 §2.2, Code Standards #20
// Purpose:  One month of the career calendar, Sunday to Saturday, bounded to the days of the career's seasons.
//           It replaces the week paging of CareerCalendarWeek.cs.

using System;

using TacticalDirector.SeasonSave;

namespace TacticalDirector.ClientApp
{
    /// <summary>A calendar month whose days sit in cells of seven to a week, starting on Sunday.</summary>
    public readonly struct CareerCalendarMonth
    {
        /// <summary>[FIXED] Days in a week, so cells in a row.</summary>
        public const int DAYS_PER_WEEK = 7;

        /// <summary>[FIXED] The most weeks a month can touch.</summary>
        public const int MAX_WEEKS = 6;

        /// <summary>The calendar year.</summary>
        public readonly int Year;

        /// <summary>The month, 1 to 12.</summary>
        public readonly int Month;

        /// <summary>The world day of the month's first day.</summary>
        public readonly uint FirstDay;

        /// <summary>The world day of the month's last day.</summary>
        public readonly uint LastDay;

        /// <summary>The cell of the month's first day; earlier cells of that week are empty.</summary>
        public readonly int FirstCell;

        /// <summary>True when the career has days in an earlier month.</summary>
        public readonly bool HasPrevious;

        /// <summary>True when the career has days in a later month.</summary>
        public readonly bool HasNext;

        private CareerCalendarMonth(uint day, uint earliest, uint latest)
        {
            CareerDate date = CareerDate.FromWorldDay(day);
            Year = date.Year;
            Month = date.Month;
            FirstDay = day - (uint)(date.DayOfMonth - 1);
            LastDay = (uint)Math.Min(uint.MaxValue, (ulong)FirstDay + (ulong)date.DaysInMonth - 1);
            FirstCell = CareerDate.FromWorldDay(FirstDay).Weekday;
            HasPrevious = earliest < FirstDay;
            HasNext = latest > LastDay;
        }

        /// <summary>
        /// The month that holds <paramref name="day"/>. A day outside the career's seasons gives the nearest month that
        /// has one, from the first round of the oldest season to the last round of the current one or today.
        /// </summary>
        /// <exception cref="ArgumentException"><paramref name="home"/> has no active career.</exception>
        public static CareerCalendarMonth At(in CareerHomeViewModel home, uint day)
        {
            if (!home.HasCareer)
            {
                throw new ArgumentException("A calendar month requires an active career.", nameof(home));
            }

            SeasonCalendar calendar = home.Calendar;
            uint first = home.PastSeasons.Count > 0 ? home.PastSeasons[0].FirstDay : calendar.DayOfRound(0);
            uint earliest = Math.Min(home.WorldDay, first);
            uint latest = Math.Max(home.WorldDay, calendar.DayOfRound(calendar.RoundCount - 1));
            return new CareerCalendarMonth(Math.Max(earliest, Math.Min(latest, day)), earliest, latest);
        }

        /// <summary>Days in the month.</summary>
        public int DayCount => (int)(LastDay - FirstDay) + 1;

        /// <summary>Weeks that hold a day of the month.</summary>
        public int WeekCount => (FirstCell + DayCount + DAYS_PER_WEEK - 1) / DAYS_PER_WEEK;

        /// <summary>A day in the month before, or in this one when it is the first.</summary>
        public uint PreviousMonth => HasPrevious ? FirstDay - 1 : FirstDay;

        /// <summary>A day in the month after, or in this one when it is the last.</summary>
        public uint NextMonth => HasNext ? LastDay + 1 : FirstDay;

        /// <summary>The cell of <paramref name="worldDay"/>, or -1 when it is in another month.</summary>
        public int CellOf(uint worldDay) =>
            worldDay < FirstDay || worldDay > LastDay ? -1 : FirstCell + (int)(worldDay - FirstDay);

        /// <summary>The day of the month in <paramref name="cell"/>, or 0 when the cell is empty.</summary>
        public int DayOfMonthAt(int cell) => cell < FirstCell || cell >= FirstCell + DayCount ? 0 : cell - FirstCell + 1;
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-31 | —      | Owner request: the career calendar shows months, across finished seasons. |
#endregion
