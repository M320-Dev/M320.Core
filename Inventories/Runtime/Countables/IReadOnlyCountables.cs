using M320.Core.Delegates;

namespace M320.Core.Inventories
{
    public interface IReadOnlyCountables<T> : IReadOnlyInventory<T, int>
    {
        event ChangeHandler<T, int> Added;
        event ChangeHandler<T, int> Subtracted;

        bool RetainEmptyEntries { get; }
    }
}
