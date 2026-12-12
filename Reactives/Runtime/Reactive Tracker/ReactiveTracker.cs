using M320.Core.Delegates;
using System;
using System.Collections.Generic;

namespace M320.Core.Reactives
{
    public class ReactiveTracker<TValue> : IReactiveTracker<TValue>
    {
        public IReactive<TValue> Reactive { get; }
        public TValue PreviousValue { get; private set; }
        public TValue Value 
        {
            get => Reactive.Value;
            set => Reactive.Value = value;
        }
        public bool SetValue(TValue value)
        {
            return Reactive.SetValue(value);
        }

        public event ChangeHandler<TValue> Changed;

        public ReactiveTracker(TValue value) : this((IReactive<TValue>)new Reactive<TValue>(value)) { }
        public ReactiveTracker(IReactive<TValue> reactive)
        {
            Reactive = reactive;
            PreviousValue = Reactive.Value;

            Reactive.Changed += OnChanged;
        }

        public void Dispose()
        {
            Reactive.Changed -= OnChanged;
        }

        private void OnChanged(TValue previous, TValue current)
        {
            PreviousValue = previous;

            Changed?.Invoke(previous, current);
        }

        #region Object Overrides

        public override string ToString()
        {
            return EqualityComparer<TValue>.Default.Equals(PreviousValue, Value) 
                ? $"[{Value}]"
                : $"[{PreviousValue} => {Value}]";
        }

        public override bool Equals(object o)
        {
            return o is ReactiveTracker<TValue> rt && rt == this;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(PreviousValue, Reactive);
        }

        #endregion

        #region Operator Overloads

        public static implicit operator ReactiveTracker<TValue>(TValue value)
        {
            return new ReactiveTracker<TValue>(value);
        }
        public static implicit operator TValue(ReactiveTracker<TValue> tracker)
        {
            return tracker.Value;
        }

        public static bool operator ==(ReactiveTracker<TValue> a, ReactiveTracker<TValue> b)
        {
            return a.Reactive == b.Reactive 
                && EqualityComparer<TValue>.Default.Equals(a.PreviousValue, b.PreviousValue);
        }
        public static bool operator !=(ReactiveTracker<TValue> a, ReactiveTracker<TValue> b)
        {
            return !(a == b);
        }

        #endregion
    }
    public class ReactiveTracker<TValue, TReactive> : ReactiveTracker<TValue>, IReactiveTracker<TValue, TReactive>
        where TReactive : IReactive<TValue>
    {
        new public TReactive Reactive => (TReactive)base.Reactive;

        public ReactiveTracker(TValue value) : base(value) { }
        public ReactiveTracker(TReactive reactive) : base(reactive) { }

        #region Object Overrides

        public override bool Equals(object o)
        {
            return o is ReactiveTracker<TValue, TReactive> rt && rt == this;
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        #endregion

        #region Operator Overloads

        public static implicit operator ReactiveTracker<TValue, TReactive>(TValue value)
        {
            return new ReactiveTracker<TValue, TReactive>(value);
        }
        public static implicit operator ReactiveTracker<TValue, TReactive>(TReactive reactive)
        {
            return new ReactiveTracker<TValue, TReactive>(reactive);
        }
        public static implicit operator TValue(ReactiveTracker<TValue, TReactive> tracker)
        {
            return tracker.Value;
        }
        public static implicit operator TReactive(ReactiveTracker<TValue, TReactive> tracker)
        {
            return tracker.Reactive;
        }

        public static bool operator ==(ReactiveTracker<TValue, TReactive> a, ReactiveTracker<TValue, TReactive> b)
        {
            return (ReactiveTracker<TValue>)a == b;
        }
        public static bool operator !=(ReactiveTracker<TValue, TReactive> a, ReactiveTracker<TValue, TReactive> b)
        {
            return !(a == b);
        }

        #endregion
    }
}
