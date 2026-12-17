using M320.Core.Delegates;
using M320.Core.Values;
using System;

namespace M320.Core.Inventories
{
    public class Countables<T> : Inventory<T, int>, ICountables<T>
    {
        public bool RetainEmptyEntries { get; }

        public event ChangeHandler<T, int> Added;
        public event ChangeHandler<T, int> Subtracted;

        public Countables(bool retainEmptyEntries)
        {
            RetainEmptyEntries = retainEmptyEntries;

            Added += InvokeChanged;
            Subtracted += InvokeChanged;
        }

        public int Change(T countable, int amount)
        {
            if (amount == 0) return 0;

            if (amount > 0) return Add(countable, amount);

            amount = amount == int.MinValue ? int.MaxValue : -amount;
            return -Subtract(countable, amount);
        }
        public int Add(T countable, int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));

            if (amount == 0) return 0;

            if (_entries.TryGetValue(countable, out int count))
            {
                int previousCount = count;

                if (!BoundedValueUtility.Add(ref count, amount, int.MaxValue, out int added)) return 0;

                _entries[countable] = count;

                Added?.Invoke(countable, previousCount, count);

                return added;
            }

            Register(countable, amount);

            return amount;
        }
        public int Subtract(T countable, int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));

            if (amount == 0) return 0;
            if (!_entries.TryGetValue(countable, out int count)) return 0;
            if (count == 0) return 0;

            int previousCount = count;

            if (!BoundedValueUtility.Subtract(ref count, amount, 0, out int subtracted)) return 0;

            if (count == 0 && !RetainEmptyEntries) Unregister(countable);
            else 
            {
                _entries[countable] = count;

                Subtracted?.Invoke(countable, previousCount, count);
            }

            return subtracted;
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
