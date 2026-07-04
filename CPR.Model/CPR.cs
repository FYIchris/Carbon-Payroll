using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model
{
    public static class Cpr
    {
        public enum Month //TODO: Can change this to use DateTime struct instead
        {
            None = 0,
            January = 1,
            February = 2,
            March = 3,
            April = 4,
            May = 5,
            June = 6,
            July = 7,
            August = 8,
            September = 9,
            October = 10,
            November = 11,
            December = 12,
        }

        public static int MinYear => 2000;
        public static int MaxYear => 2100;

        public static Month GetMonth(string month)
        {
            return (Month)Enum.Parse<Month>(month);
        }

        public static IEnumerable<Month> GetMonths()
        {
            return Enum.GetValues<Month>()[1..];
        }

        public static IEnumerable<string> GetMonthsAsString()
        {
            return GetMonths().Select(x => x.ToString());
        }

        public static IEnumerable<string> GetYears()
        {
            List<int> range = [.. Enumerable.Range(MinYear, MaxYear - MinYear)];
            return range.Select(x => x.ToString());
        }
    }
}
