using M320.Core.Delegates;
using System;
using System.Collections;
using System.Collections.Generic;

namespace M320.Core.Inventories
{
    public class Inventory<TKey, TValue> : IInventory<TKey, TValue>
    {
        protected readonly Dictionary<TKey, TValue> _entries = new();

        #region Events

        public event Action<TKey, TValue> Registered;
        public event Action<TKey, TValue> Unregistered;
        public event ChangeHandler<TKey, TValue> Changed;

        #endregion

        #region Properties

        public IEnumerable<TKey> Keys => _entries.Keys;
        public IEnumerable<TValue> Values => _entries.Values;
        public int Count => _entries.Count;

        #endregion

        public TValue this[TKey key] => _entries[key];

        public virtual bool Register(TKey key, TValue value)
        {
            if (!_entries.TryAdd(key, value)) return false;

            Registered?.Invoke(key, value);

            return true;
        }
        public bool Unregister(TKey key)
        {
            return Unregister(key, out _);
        }
        public virtual bool Unregister(TKey key, out TValue value)
        {
            if (!_entries.Remove(key, out value)) return false;

            Unregistered?.Invoke(key, value);

            return true;
        }

        protected void InvokeChanged(TKey key, TValue previousValue, TValue currentValue)
        {
            Changed?.Invoke(key, previousValue, currentValue);
        }

        public bool ContainsKey(TKey key)
        {
            return _entries.ContainsKey(key);
        }
        public bool TryGetValue(TKey key, out TValue value)
        {
            return _entries.TryGetValue(key, out value);
        }

        #region Get Enumerator

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            return _entries.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion
    }
}
