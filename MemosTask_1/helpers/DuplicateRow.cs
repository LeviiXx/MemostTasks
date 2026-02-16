namespace Helpers
{
    public sealed class DuplicateRow
    {
        public DuplicateRow(int startIndex, int endIndex, int value, int duplicateCount)
        {
            StartIndex = startIndex;
            EndIndex = endIndex;
            Value = value;
            DuplicateCount = duplicateCount;
        }

        public int StartIndex { get; }
        public int EndIndex { get; }
        public int Value { get; }
        public int DuplicateCount { get; }
    }
}
