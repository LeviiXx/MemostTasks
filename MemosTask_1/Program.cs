using System.Collections.Generic;
using Helpers;

internal class Program
{
    private static void Main()
    {
        AppOptions options = AppOptions.CreateDefault();

        // generate random input data
        int[] numbers = ArrayHelper.CreateRandomArray(
            options.ArraySize,
            options.RandomMin,
            options.RandomMax);

        // analyze input and keep only duplicated values with duplicates count
        List<DuplicateRow> duplicates = DuplicateHelper.GetDuplicateRows(numbers);

        OutputHelper.PrintDuplicates(duplicates);
    }
}
