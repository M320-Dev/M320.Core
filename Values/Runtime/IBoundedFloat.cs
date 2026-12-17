namespace M320.Core.Values
{
    public interface IBoundedFloat
    {
        float Value { get; }
        float Min { get; }
        float Max { get; }

        bool Change(float amount, out float changed);
        bool Add(float amount, out float added);
        bool Subtract(float amount, out float subtracted);

        float Change(float amount);
        float Add(float amount);
        float Subtract(float amount);
    }
}
