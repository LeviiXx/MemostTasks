using System;
using System.Collections.Generic;
using System.Linq;

namespace Helpers
{
    public static class OutputHelper
    {
        public static void PrintDuplicates(Dictionary<int, int> duplicates)
        {
            // sorted by value so output is stable
            foreach (KeyValuePair<int, int> duplicate in duplicates.OrderBy(item => item.Key))
            {
                Console.WriteLine($"Hodnota : {duplicate.Key} Počet duplicit: {duplicate.Value}");
            }

            Console.WriteLine();
            Console.WriteLine($"Počet duplicitnich hodnot: {duplicates.Count:N0}");
        }
    }
}
