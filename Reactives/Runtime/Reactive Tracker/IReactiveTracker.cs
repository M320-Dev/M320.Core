namespace M320.Core.Reactives
{
    public interface IReactiveTracker<TValue> : IReadOnlyReactiveTracker<TValue>, IReactive<TValue>
    {
        IReadOnlyReactive<TValue> IReadOnlyReactiveTracker<TValue>.Reactive => Reactive;
        new IReactive<TValue> Reactive { get; }
    }
    public interface IReactiveTracker<TValue, out TReactive> : IReactiveTracker<TValue>
        where TReactive : IReactive<TValue>
    {
        IReactive<TValue> IReactiveTracker<TValue>.Reactive => Reactive;
        new TReactive Reactive { get; }
    }
}
