using System;

namespace M320.Core.Inventories
{
    public interface IReadOnlyUnlockables<T> : IReadOnlyInventory<T, bool>
    {
        event Action<T> Unlocked;
        event Action<T> Locked;
    }
}
