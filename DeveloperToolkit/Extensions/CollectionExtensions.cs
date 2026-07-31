using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Extensions
{
    public static class CollectionExtensions
    {
        public static bool IsNullOrEmpty<T>(this IEnumerable<T>? collection)
            => collection is null || !collection.Any();

        public static IEnumerable<T> OrEmpty<T>(this IEnumerable<T>? collection)
            => collection ?? Enumerable.Empty<T>();
    }
}
