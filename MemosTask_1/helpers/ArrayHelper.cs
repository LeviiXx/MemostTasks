using System;

namespace Helpers
{
    public static class ArrayHelper
    {
        public static int[] CreateRandomArray(int size, int minInclusive, int maxExclusive)
        {
            if (size <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(size), "Size must be greater than zero.");
            }

            if (minInclusive >= maxExclusive)
            {
                throw new ArgumentException("minInclusive must be lower than maxExclusive.");
            }

            int[] values = new int[size];
            Random random = new Random();

            for (int index = 0; index < values.Length; index++)
            {
                values[index] = random.Next(minInclusive, maxExclusive);
            }

            return values;
        }
    }
}
