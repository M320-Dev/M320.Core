using M320.Core.Delegates;

namespace M320.Core.Reactives
{
    public interface IReadOnlyReactive<out T>
    {
        T Value { get; }

        event ChangeHandler<T> Changed;
    }
}
