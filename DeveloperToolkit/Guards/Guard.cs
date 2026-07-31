using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Guards
{
    public static class Guard
    {
        public static void AgainstNull(object? value, string parameterName)
        {
            if (value is null)
                throw new ArgumentNullException(parameterName);
        }

        public static void AgainstNullOrEmpty(string? value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Value cannot be null or empty.", parameterName);
        }

        public static void AgainstNegative(int value, string parameterName)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(parameterName, "Value cannot be negative.");
        }

        public static void AgainstNegative(decimal value, string parameterName)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(parameterName, "Value cannot be negative.");
        }

        public static void AgainstZeroOrNegative(int value, string parameterName)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(parameterName, "Value must be greater than zero.");
        }

        public static void AgainstOutOfRange(int value, int min, int max, string parameterName)
        {
            if (value < min || value > max)
                throw new ArgumentOutOfRangeException(parameterName, $"Value must be between {min} and {max}.");
        }

        public static void AgainstNullOrEmptyCollection<T>(IEnumerable<T>? collection, string parameterName)
        {
            if (collection is null || !collection.Any())
                throw new ArgumentException("Collection cannot be null or empty.", parameterName);
        }
    }
}
