using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CPR.Model.Domain
{
    public sealed record CprPayrollDate(Cpr.Month Month, string Year) : IComparable<CprPayrollDate>, IEquatable<CprPayrollDate>
    {
        public static CprPayrollDate? GetDate(string dateString)
        {
            //Should be in format YYYYMM
            if (ValidDateString(dateString, out var validDateString))
            {
                return new(Enum.Parse<Cpr.Month>(validDateString.Item2), 
                           validDateString.Item1);
            }
            return null;
        }

        public static Cpr.Month GetMonth(string str)
        {
            return Enum.Parse<Cpr.Month>(str);
        }

        public static bool ValidDateString(string dateString)
        {
            return ValidDateString(dateString, out var _);
        }

        private static bool ValidDateString(string dateString, out (string, string) validDateString)
        {
            validDateString = (string.Empty, string.Empty);
            var date = dateString.Trim();
            if (date.Length != 6) return false;
            var yearMonth = GetYearAndMonth(date);
            var year = Convert.ToInt32(yearMonth.Item1);
            var month = Convert.ToInt32(yearMonth.Item2);
            if (year < Cpr.MinYear || year > Cpr.MaxYear
             || month < 1 || month > 12) return false;
            validDateString = (yearMonth);
            return true;
        }

        private static (string, string) GetYearAndMonth(string dateString)
        {
            return ((dateString[0..4]), (dateString[4..6]));
        }

        public override string ToString()
        {
            //Formats as YYYYMM
            var months = (int)Month;
            var years = Convert.ToInt32(Year);
            return Convert.ToString((years * 100) + months);
        }

        public bool Equals(CprPayrollDate? other)
        {
            return (other is not null && this.Month == other.Month && this.Year == other.Year);
        }

        public override int GetHashCode() => Year.GetHashCode() + Month.GetHashCode();

        public int CompareTo(CprPayrollDate? other)
        {
            //TODO: Needlessly complex. Can compare YYYYMM directly.
            if (this == other) return 0;

            int thisYear = Convert.ToInt32(this.Year);
            int thisMonth = Convert.ToInt32(this.Month);
            int otherYear = Convert.ToInt32(other?.Year);
            int otherMonth = Convert.ToInt32(other?.Month);

            if (thisYear == otherYear)
            {
                return thisMonth.CompareTo(otherMonth);
            }

            return thisYear.CompareTo(otherYear);
        }

        public static bool operator > (CprPayrollDate dateA, CprPayrollDate dateB)
        {
            return dateA.CompareTo(dateB) > 0;
        }

        public static bool operator < (CprPayrollDate dateA, CprPayrollDate dateB)
        {
            return dateA.CompareTo(dateB) < 0;
        }

        public static bool operator >= (CprPayrollDate dateA, CprPayrollDate dateB)
        {
            return dateA.CompareTo(dateB) >= 0;
        }

        public static bool operator <= (CprPayrollDate dateA, CprPayrollDate dateB)
        {
            return dateA.CompareTo(dateB) <= 0;
        }
    }
}
