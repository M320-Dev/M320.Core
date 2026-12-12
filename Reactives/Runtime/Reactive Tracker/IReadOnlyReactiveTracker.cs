using System;

namespace M320.Core.Reactives
{
    public interface IReadOnlyReactiveTracker<out TValue> : IReadOnlyReactive<TValue>, IDisposable
    {
        IReadOnlyReactive<TValue> Reactive { get; }
        TValue PreviousValue { get; }
    }
    public interface IReadOnlyReactiveTracker<out TValue, out TReactive> : IReadOnlyReactiveTracker<TValue>
        where TReactive : IReadOnlyReactive<TValue>
    {
        IReadOnlyReactive<TValue> IReadOnlyReactiveTracker<TValue>.Reactive => Reactive;
        new TReactive Reactive { get; }
    }
}
