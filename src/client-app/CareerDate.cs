// File:     src/client-app/CareerDate.cs
// Created:  2026-12-30
// Modified: 2026-12-30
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

        private CareerDate(int year, int month, int dayOfMonth)
        {
            Year = year;
            Month = month;
            DayOfMonth = dayOfMonth;
        }

        /// <summary>
        /// The date of <paramref name="worldDay"/>. Every value is valid: whole 400-year cycles are counted apart, so a
        /// day beyond the year 9999 does not overflow <see cref="DateTime"/>.
        /// </summary>
        public static CareerDate FromWorldDay(uint worldDay)
        {
            uint cycles = worldDay / ClientAppConstants.CALENDAR_CYCLE_DAYS;
            DateTime date = new DateTime(ClientAppConstants.CAREER_START_YEAR, ClientAppConstants.CAREER_START_MONTH,
                ClientAppConstants.CAREER_START_DAY).AddDays(worldDay % ClientAppConstants.CALENDAR_CYCLE_DAYS);
            return new CareerDate(date.Year + (int)cycles * ClientAppConstants.CALENDAR_CYCLE_YEARS, date.Month, date.Day);
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-30 | —      | Owner request: career screens show dates instead of day numbers. |
#endregion
