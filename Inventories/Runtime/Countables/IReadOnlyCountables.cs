using System;

namespace M320.Core.Inventories
{
    public interface IReadOnlyCountables<T> : IReadOnlyInventory<T, int>
    {
        event Action<T, int, int> Added;
        event Action<T, int, int> Subtracted;

        bool RetainEmptyEntries { get; }
    }
}
