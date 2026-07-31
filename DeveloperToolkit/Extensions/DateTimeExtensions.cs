using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Extensions
{
    public static class DateTimeExtensions
    {
        public static bool IsPast(this DateTime date)
            => date < DateTime.Now;

        public static bool IsFuture(this DateTime date)
            => date > DateTime.Now;

        public static bool IsToday(this DateTime date)
            => date.Date == DateTime.Today;

        public static int Age(this DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
