using M320.Core.Delegates;
using M320.Core.Values;
using System;

namespace M320.Core.Stats
{
    public sealed class StatResource : IBoundedFloat, IBoundedEvents<float>
    {
        public readonly Stat Stat;
        private float _value;

        #region Properties

        public float Value => _value;
        public float Min => 0;
        public float Max => Stat.Value;

        #endregion

        #region Events

        public event ChangeHandler<float> Added;
        public event ChangeHandler<float> Subtracted;
        public event ChangeHandler<float> Changed;
        public event ChangeHandler<float> SurplusLost;

        #endregion

        public StatResource(Stat stat, float value) 
        {
            Stat = stat;
            _value = value;

            Stat.ValueRecaluated += (p, c) =>
            {
                if (_value <= c) return;

                float previousValue = _value;
                _value = c;

                SurplusLost?.Invoke(previousValue, value);
                Subtracted?.Invoke(previousValue, value);
                Changed?.Invoke(previousValue, value);
            };
        }

        public bool Change(float amount, out float changed)
        {
            float previousValue = _value;

            if (!BoundedValueUtility.Change(ref _value, amount, Min, Max, out changed)) return false;

            Changed?.Invoke(previousValue, _value);

            if (changed > 0) Added?.Invoke(previousValue, _value);
            else Subtracted?.Invoke(previousValue, _value);

            return true;
        }
        public bool Add(float amount, out float added)
        {
            float previousValue = _value;

            if (!BoundedValueUtility.Add(ref _value, amount, Max, out added)) return false;

            Added?.Invoke(previousValue, _value);
            Changed?.Invoke(previousValue, _value);

            return true;
        }
        public bool Subtract(float amount, out float subtracted)
        {
            float previousValue = _value;

            if (!BoundedValueUtility.Subtract(ref _value, amount, Min, out subtracted)) return false;

            Subtracted?.Invoke(previousValue, _value);
            Changed?.Invoke(previousValue, _value);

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
