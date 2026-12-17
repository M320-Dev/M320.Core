using M320.Core.Delegates;
using M320.Core.Values;

namespace M320.Core.Stats
{
    public sealed class StatResource : IBoundedFloat, IBoundedEvents<float>
    {
        public readonly Stat Stat;
        private BoundedFloat _bounded;

        public StatResource(Stat stat, float value) 
        {
            Stat = stat;
            _bounded = new(value, 0, stat.Value);
        }

        public event ChangeHandler<float> Added;
        public event ChangeHandler<float> Subtracted;
        public event ChangeHandler<float> Changed;

        public float Value => _bounded.Value;

        public float Min => 0;
        public float Max => Stat.Value;

        public bool Change(float amount, out float changed)
        {
            float previousValue = _bounded.Value;

            if (!_bounded.Change(amount, out changed)) return false;

            Changed?.Invoke(previousValue, Value);

            if (changed > 0) Added?.Invoke(previousValue, Value);
            else Subtracted?.Invoke(previousValue, Value);

            return true;
        }
        public bool Add(float amount, out float added)
        {
            float previousValue = _bounded.Value;

            if (!_bounded.Add(amount, out added)) return false;

            Added?.Invoke(previousValue, Value);
            Changed?.Invoke(previousValue, Value);

            return true;
        }
        public bool Subtract(float amount, out float subtracted)
        {
            float previousValue = _bounded.Value;

            if (!_bounded.Subtract(amount, out subtracted)) return false;

            Subtracted?.Invoke(previousValue, Value);
            Changed?.Invoke(previousValue, Value);

            return true;
        }

        public float Change(float amount)
        {
            Change(amount, out float changed);
            return changed;
        }
        public float Add(float amount)
        {
            Add(amount, out float added);
            return added;
        }
        public float Subtract(float amount)
        {
            Subtract(amount, out float subtracted);
            return subtracted;
        }
    }
}
