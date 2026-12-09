using System;
using System.Collections.Generic;

namespace M320.Inventories
{
    public interface IReadOnlyInventory<TKey, TValue>
    {
        event Action<TKey, TValue> Registered;
        event Action<TKey, TValue> Unregistered;
        event Action<TKey, TValue, TValue> Changed;

        IReadOnlyDictionary<TKey, TValue> Entries { get; }

        TValue this[TKey key] { get; }
    }
}
