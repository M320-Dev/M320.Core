using System;

namespace M320.Core.Inventories
{
    public class Countables<T> : Inventory<T, int>, ICountables<T>
    {
        public bool RetainEmptyEntries { get; }

        public event Action<T, int, int> Added;
        public event Action<T, int, int> Subtracted;

        public Countables(bool retainEmptyEntries)
        {
            RetainEmptyEntries = retainEmptyEntries;

            Added += InvokeChanged;
            Subtracted += InvokeChanged;
        }

        public int Change(T countable, int amount)
        {
            if (amount == 0) return 0;
            else if (amount > 0) return Add(countable, amount);

            amount = amount == int.MinValue ? int.MaxValue : -amount;
            return -Subtract(countable, amount);
        }
        public int Add(T countable, int amount)
        {
            if (amount <= 0) return 0;

            if (_entries.TryGetValue(countable, out int count))
            {
                amount = Math.Min(amount, int.MaxValue - count);
                if (amount == 0) return 0;

                int desiredCount = count + amount;
                _entries[countable] = desiredCount;

                Added?.Invoke(countable, count, desiredCount);
            }
            else Register(countable, amount);

            return amount;
        }
        public int Subtract(T countable, int amount)
        {
            if (amount <= 0) return 0;
            if (!_entries.TryGetValue(countable, out int count)) return 0;
            if (count == 0) return 0;

            amount = Math.Min(amount, count);
            int desiredCount = count - amount;

            if (desiredCount == 0 && !RetainEmptyEntries) Unregister(countable);
            else
            {
                _entries[countable] = desiredCount;

                Subtracted?.Invoke(countable, count, desiredCount);
            }

            return amount;
        }

        public override bool Register(T countable, int count)
        {
            if (count < 0 || (count == 0 && !RetainEmptyEntries)) return false;
            if (!base.Register(countable, count)) return false;

            if (count > 0) Added?.Invoke(countable, 0, count);
            return true;
        }
        public override bool Unregister(T countable, out int count)
        {
            if (!base.Unregister(countable, out count)) return false;

            if (count > 0) Subtracted?.Invoke(countable, count, 0);
            return true;
        }
    }
}
