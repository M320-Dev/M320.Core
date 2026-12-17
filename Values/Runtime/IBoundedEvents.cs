using M320.Core.Delegates;

namespace M320.Core.Values
{
    public interface IBoundedEvents<T>
    {
        event ChangeHandler<T> Added;
        event ChangeHandler<T> Subtracted;
        event ChangeHandler<T> Changed;
    }
}
