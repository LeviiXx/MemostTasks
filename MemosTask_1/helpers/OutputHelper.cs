using System;
using System.Collections.Generic;

namespace Helpers
{
    public static class OutputHelper
    {
        public static void PrintDuplicates(List<DuplicateRow> duplicateRows)
        {
            foreach (DuplicateRow row in duplicateRows)
            {
                Console.WriteLine($"{row.StartIndex}-{row.EndIndex} Hodnota: {row.Value} Pocet duplicit: {row.DuplicateCount}");
            }

            Console.WriteLine();
            Console.WriteLine($"Počet duplicitnich hodnot: {duplicateRows.Count}");
        }
    }
}
