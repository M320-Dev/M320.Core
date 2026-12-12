using System;

namespace M320.Core.Inventories
{
    public interface IUnlockables<T> : IReadOnlyUnlockables<T>, IInventory<T, bool>
    {
        bool Unlock(T unlockable);
        bool Lock(T unlockable);
        bool SetIsUnlocked(T unlockable, bool isUnlocked);
    }
}
