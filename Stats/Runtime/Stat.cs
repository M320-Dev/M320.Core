using M320.Core.Delegates;
using M320.Core.Reactives;
using System;
using System.Collections.Generic;

namespace M320.Core.Stats
{
    public class Stat
    {
        private readonly Reactive<float> _baseValue;
        public float BaseValue 
        {
            get => _baseValue;
            set => _baseValue.Value = value;
        }

        private readonly List<StatModifier> _modifiers = new();
        public IReadOnlyList<StatModifier> Modifiers => _modifiers;

        #region Events

        public event ChangeHandler<float> BaseValueChanged;

        public event ChangeHandler<float> ValueRecaluated;

        public event Action<StatModifier> ModifierAdded;
        public event Action<StatModifier> ModifierRemoved;

        #endregion

        #region Constructors

        public Stat(float baseValue, params StatModifier[] modifiers)
            : this(baseValue, (IEnumerable<StatModifier>)modifiers) { }
        public Stat(float baseValue, IEnumerable<StatModifier> modifiers) 
        {
            InitializeBaseValue(_baseValue, baseValue);

            _modifiers = new(modifiers);

            IsDirty = true;
            RecalulateValue();
        }
        public Stat(float baseValue)
        {
            InitializeBaseValue(_baseValue, baseValue);

            _value = baseValue;
        }

        private void InitializeBaseValue(Reactive<float> baseValue, float value) 
        {
            baseValue = value;
            baseValue.Changed += (p, c) =>
            {
                IsDirty = true;

                BaseValueChanged?.Invoke(p, c);
            };
        }

        #endregion

        #region Value

        private float _value;
        public float Value => GetValue();
        private float GetValue() 
        {
            RecalulateValue();
            return _value;
        }

        #endregion

        public bool IsDirty { get; private set; }

        private void RecalulateValue()
        {
            if (!IsDirty) return;
            IsDirty = false;

            float flatSum = 0f;
            float percentSum = 0f;

            foreach (var modifier in _modifiers)
            {
                switch (modifier.Type)
                {
                    case StatModifierType.Flat:
                        flatSum += modifier.Value;
                        break;
                    case StatModifierType.Percent:
                        percentSum += modifier.Value;
                        break;
                }
            }

            var previous = _value;
            _value = BaseValue * (1f + percentSum) + flatSum;

            ValueRecaluated?.Invoke(previous, _value);
        }

        public void AddModifier(StatModifier modifier) 
        {
            _modifiers.Add(modifier);

            IsDirty = true;

            ModifierAdded?.Invoke(modifier);
        }
        public bool RemoveModifier(StatModifier modifier)
        {
            if (!_modifiers.Remove(modifier)) return false;

            IsDirty = true;

            ModifierRemoved?.Invoke(modifier);

            return true;
        }

        public static implicit operator Stat(float baseValue) => new(baseValue);
    }
}
