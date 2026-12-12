using System;

namespace M320.Core.Reactives
{
    public interface IReadOnlyReactive<out T>
    {
        T Value { get; }

        event Action<T, T> Changed;
    }
}
