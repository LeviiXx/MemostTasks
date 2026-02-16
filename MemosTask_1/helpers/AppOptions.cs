namespace Helpers
{
    public sealed class AppOptions
    {
        public int ArraySize { get; }
        public int RandomMin { get; }
        public int RandomMax { get; }

        private AppOptions(int arraySize, int randomMin, int randomMax)
        {
            ArraySize = arraySize;
            RandomMin = randomMin;
            RandomMax = randomMax;
        }

        public static AppOptions CreateDefault()
        {
            // smaller range => higher duplicates count, larger range => mostly 2-3.
            int randomMax = Random.Shared.Next(1000, 75000);

            return new AppOptions(
                arraySize: 1000000,
                randomMin: 0,
                randomMax: randomMax);
        }
    }
}
