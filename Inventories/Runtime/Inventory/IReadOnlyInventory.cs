using System;
using System.Collections.Generic;

namespace M320.Core.Inventories
{
    public interface IReadOnlyInventory<TKey, TValue> : IReadOnlyDictionary<TKey, TValue>
    {
        event Action<TKey, TValue> Registered;
        event Action<TKey, TValue> Unregistered;
        event Action<TKey, TValue, TValue> Changed;
    }
}
