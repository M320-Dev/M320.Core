namespace M320.Core.Inventories
{
    public interface ICountables<T> : IReadOnlyCountables<T>, IInventory<T, int>
    {
        int Change(T countable, int amount);
        int Add(T countable, int amount);
        int Subtract(T countable, int amount);
    }
}
