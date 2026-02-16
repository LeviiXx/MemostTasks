using System.Collections.Generic;
using System.Linq;

namespace Helpers
{
    public static class DuplicateHelper
    {
        public static List<DuplicateRow> GetDuplicateRows(int[] numbers)
        {
            Dictionary<int, int> counts = CountDuplicates(numbers);
            return BuildDuplicateRows(counts);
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

        private static List<DuplicateRow> BuildDuplicateRows(Dictionary<int, int> counts)
        {
            List<DuplicateRow> rows = new List<DuplicateRow>();
            int currentIndex = 1;

            foreach (KeyValuePair<int, int> pair in counts.OrderBy(item => item.Key))
            {
                int startIndex = currentIndex;
                int endIndex = currentIndex + pair.Value - 1;

                // value is a duplicate if it appears at least twice
                if (pair.Value > 1)
                {
                    rows.Add(new DuplicateRow(startIndex, endIndex, pair.Key, pair.Value));
                }

                currentIndex = endIndex + 1;
            }

            return rows;
        }
    }
}
