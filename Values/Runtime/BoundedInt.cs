namespace M320.Core.Values
{
    public struct BoundedInt
    {
        private int _value;
        public readonly int Value => _value; 
        public int Min { get; }
        public int Max { get; }

        public BoundedInt(int value, int min, int max)
        {
            BoundedValueUtility.ThrowIfRangeNotValid(min, max);
            BoundedValueUtility.ThrowIfValueOutOfRange(value, min, max);

            _value = value;
            Min = min;
            Max = max;
        }

        public bool Change(int amount, out int changed)
        {
            return BoundedValueUtility.Change(ref _value, amount, Min, Max, out changed);
        }
        public bool Add(int amount, out int added)
        {
            return BoundedValueUtility.Add(ref _value, amount, Max, out added);
        }
        public bool Subtract(int amount, out int subtracted)
        {
            return BoundedValueUtility.Subtract(ref _value, amount, Min, out subtracted);
        }

        public int Change(int amount)
        {
            return BoundedValueUtility.Change(ref _value, amount, Min, Max);
        }
        public int Add(int amount) 
        {
            return BoundedValueUtility.Add(ref _value, amount, Max);
        }
        public int Subtract(int amount)
        {
            return BoundedValueUtility.Subtract(ref _value, amount, Min);
        }
    }
}
