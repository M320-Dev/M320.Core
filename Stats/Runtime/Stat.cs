using M320.Core.Delegates;
using M320.Core.Reactives;
using System;
using System.Collections.Generic;

namespace M320.Core.Stats
{
    public class Stat
    {
        private readonly Reactive<float> _base;
        public float Base 
        {
            get => _base;
            set => _base.Value = value;
        }

        private readonly List<StatModifier> _modifiers = new();
        public IReadOnlyList<StatModifier> Modifiers => _modifiers;

        #region Events

        public event ChangeHandler<float> BaseChanged;

        public event ChangeHandler<float> ValueRecaluated;

        public event Action<StatModifier> ModifierAdded;
        public event Action<StatModifier> ModifierRemoved;

        #endregion

        #region Constructors

        public Stat(float baseValue, params StatModifier[] modifiers)
            : this(baseValue, (IEnumerable<StatModifier>)modifiers) { }
        public Stat(float baseValue, IEnumerable<StatModifier> modifiers) 
        {
            _base = InitializeBase(baseValue);

            _modifiers = new(modifiers);

            IsDirty = true;
            RecalulateValue();
        }
        public Stat(float baseValue)
        {
            _base = InitializeBase(baseValue);

            _value = baseValue;
        }

        private Reactive<float> InitializeBase(float baseValue) 
        {
            Reactive<float> reactive = baseValue;

            reactive.Changed += (p, c) =>
            {
                IsDirty = true;

                BaseChanged?.Invoke(p, c);
            };

            return reactive;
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
            _value = Base * (1f + percentSum) + flatSum;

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
