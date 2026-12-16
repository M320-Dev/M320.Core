using System.Collections;
using System.Collections.Generic;

namespace M320.Core.Stats
{
    public sealed class Stats<TKey> : IReadOnlyDictionary<TKey, Stat>
    {
        private readonly Dictionary<TKey, Stat> _entries = new();

        public Stat this[TKey key] => _entries[key];

        public IEnumerable<TKey> Keys => _entries.Keys;
        public IEnumerable<Stat> Values => _entries.Values;

        public int Count => _entries.Count;

        public void Add(TKey key, Stat stat) 
        {
            _entries.Add(key, stat);
        }

        public bool ContainsKey(TKey key)
        {
            return _entries.ContainsKey(key);
        }

        public bool TryGetValue(TKey key, out Stat value)
        {
            return _entries.TryGetValue(key, out value);
        }

        public IEnumerator<KeyValuePair<TKey, Stat>> GetEnumerator()
        {
            return _entries.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
