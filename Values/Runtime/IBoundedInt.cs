namespace M320.Core.Values
{
    public interface IBoundedInt
    {
        int Value { get; }
        int Min { get; }
        int Max { get; }

        bool Change(int amount, out int changed);
        bool Add(int amount, out int added);
        bool Subtract(int amount, out int subtracted);

        int Change(int amount);
        int Add(int amount);
        int Subtract(int amount);
    }
}
