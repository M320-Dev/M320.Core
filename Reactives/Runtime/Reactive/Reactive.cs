using M320.Core.Delegates;
using System;
using System.Collections.Generic;

namespace M320.Core.Reactives
{
    public class Reactive<T> : IReactive<T>
    {
        private T _value;
        public T Value
        {
            get => _value;
            set => SetValue(value);
        }
        public bool SetValue(T value)
        {
            if (EqualityComparer<T>.Default.Equals(_value, value)) return false;

            T previous = _value;
            _value = value;

            Changed?.Invoke(previous, value);

            return true;
        }

        public event ChangeHandler<T> Changed;

        public Reactive(T value)
        {
            _value = value;
        }

        #region Object Overrides

        public override string ToString()
        {
            return _value.ToString();
        }

        public override bool Equals(object o)
        {
            return o is Reactive<T> r && r == this;
        }
        public override int GetHashCode()
        {
            return _value.GetHashCode();
        }

        #endregion

        #region Operator Overloads

        public static implicit operator T(Reactive<T> reactive)
        {
            return reactive.Value;
        }
        public static implicit operator Reactive<T>(T value)
        {
            return new Reactive<T>(value);
        }

        public static bool operator ==(Reactive<T> a, Reactive<T> b)
        {
            return EqualityComparer<T>.Default.Equals(a._value, b._value);
        }
        public static bool operator !=(Reactive<T> a, Reactive<T> b)
        {
            return !(a == b);
        }

        #endregion
    }
}
