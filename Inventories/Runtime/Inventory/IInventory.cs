namespace M320.Core.Inventories
{
    public interface IInventory<TKey, TValue> : IReadOnlyInventory<TKey, TValue>
    {
        bool Register(TKey key, TValue value);
        bool Unregister(TKey key);
        bool Unregister(TKey key, out TValue value);
    }
}
