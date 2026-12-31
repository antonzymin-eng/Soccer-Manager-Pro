// File:     src/client-app/CareerDate.cs
// Created:  2026-12-30
// Modified: 2026-12-31
// Modified (prior): 2026-12-30
// Author:   —
// Spec:     Interactive Unity client §5-P7; docs/tracking/youth-growth-facilities-design.md §3 (day 0 is July 1, 2026)
// Purpose:  The calendar date a career's world day stands for. Date arithmetic only: no clock is read, and the date
//           is never stored, because a save keeps the day number.

using System;

namespace TacticalDirector.ClientApp
{
    /// <summary>The calendar date of one world day.</summary>
    public readonly struct CareerDate
    {
        /// <summary>The calendar year.</summary>
        public readonly int Year;

        /// <summary>The month, 1 to 12.</summary>
        public readonly int Month;

        /// <summary>The day of the month, from 1.</summary>
        public readonly int DayOfMonth;

        /// <summary>The number of days in the month.</summary>
        public readonly int DaysInMonth;

        /// <summary>The day of the week, 0 (Sunday) to 6 (Saturday).</summary>
        public readonly int Weekday;

        private CareerDate(DateTime date, int laterYears)
        {
            Year = date.Year + laterYears;
            Month = date.Month;
            DayOfMonth = date.Day;
            DaysInMonth = DateTime.DaysInMonth(date.Year, date.Month);
            Weekday = (int)date.DayOfWeek;
        }

        /// <summary>
        /// The date of <paramref name="worldDay"/>. Every value is valid: whole 400-year cycles are counted apart, so a
        /// day beyond the year 9999 does not overflow <see cref="DateTime"/>. A cycle is a whole number of weeks, so the
        /// weekday repeats with it.
        /// </summary>
        public static CareerDate FromWorldDay(uint worldDay)
        {
            uint cycles = worldDay / ClientAppConstants.CALENDAR_CYCLE_DAYS;
            DateTime date = new DateTime(ClientAppConstants.CAREER_START_YEAR, ClientAppConstants.CAREER_START_MONTH,
                ClientAppConstants.CAREER_START_DAY).AddDays(worldDay % ClientAppConstants.CALENDAR_CYCLE_DAYS);
            return new CareerDate(date, (int)cycles * ClientAppConstants.CALENDAR_CYCLE_YEARS);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-30 | —      | Owner request: career screens show dates instead of day numbers. |
// | 1.1     | 2026-12-31 | —      | Days in the month and weekday, for the month calendar. |
#endregion
