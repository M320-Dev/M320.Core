using System;
using System.Collections.Generic;

namespace M320.Inventories
{
    public class Inventory<TKey, TValue> : IInventory<TKey, TValue>
    {
        public event Action<TKey, TValue> Registered;
        public event Action<TKey, TValue> Unregistered;
        public event Action<TKey, TValue, TValue> Changed;

        protected readonly Dictionary<TKey, TValue> _entries = new();
        public IReadOnlyDictionary<TKey, TValue> Entries => _entries;

        public TValue this[TKey key] => _entries[key];

        public virtual bool Register(TKey key, TValue value)
        {
            if (!_entries.TryAdd(key, value)) return false;

            Registered?.Invoke(key, value);

            return true;
        }
        public bool Unregister(TKey key)
        {
            if (!_entries.Remove(key, out var value)) return false;

            Unregistered?.Invoke(key, value);

            return true;
        }

        protected void InvokeChanged(TKey key, TValue previousValue, TValue currentValue)
        {
            Changed?.Invoke(key, previousValue, currentValue);
        }
    }
}