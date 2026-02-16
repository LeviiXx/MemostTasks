using System.Collections.Generic;

namespace Helpers
{
    public static class DuplicateHelper
    {
        public static Dictionary<int, int> GetDuplicates(int[] numbers)
        {
            // count all values and filter  duplicates
            Dictionary<int, int> counts = CountDuplicates(numbers);
            return ExtractDuplicates(counts);
        }

        private static Dictionary<int, int> CountDuplicates(int[] numbers)
        {
            Dictionary<int, int> counts = new Dictionary<int, int>();

            foreach (int number in numbers)
            {
                if (counts.ContainsKey(number))
                {
                    counts[number]++;
                }
                else
                {
                    counts[number] = 1;
                }
            }

            return counts;
        }

        private static Dictionary<int, int> ExtractDuplicates(Dictionary<int, int> counts)
        {
            Dictionary<int, int> duplicateCounts = new Dictionary<int, int>();

            foreach (KeyValuePair<int, int> pair in counts)
            {
                // value is a duplicate if it appears at least twice.
                if (pair.Value > 1)
                {
                    duplicateCounts[pair.Key] = pair.Value;
                }
            }

            return duplicateCounts;
        }
    }
}
