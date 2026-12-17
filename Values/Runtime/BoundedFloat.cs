namespace M320.Core.Values
{
    public struct BoundedFloat
    {
        private float _value;
        public readonly float Value => _value; 
        public float Min { get; }
        public float Max { get; }

        public BoundedFloat(float value, float min, float max)
        {
            BoundedValueUtility.ThrowIfRangeNotValid(min, max);
            BoundedValueUtility.ThrowIfValueOutOfRange(value, min, max);

            _value = value;
            Min = min;
            Max = max;
        }

        public bool Change(float amount, out float changed)
        {
            return BoundedValueUtility.Change(ref _value, amount, Min, Max, out changed);
        }
        public bool Add(float amount, out float added)
        {
            return BoundedValueUtility.Add(ref _value, amount, Max, out added);
        }
        public bool Subtract(float amount, out float subtracted)
        {
            return BoundedValueUtility.Subtract(ref _value, amount, Min, out subtracted);
        }

        public float Change(float amount)
        {
            return BoundedValueUtility.Change(ref _value, amount, Min, Max);
        }
        public float Add(float amount) 
        {
            return BoundedValueUtility.Add(ref _value, amount, Max);
        }
        public float Subtract(float amount)
        {
            return BoundedValueUtility.Subtract(ref _value, amount, Min);
        }
    }
}
