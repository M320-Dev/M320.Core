using System;

namespace M320.Core.Inventories
{
    public class Unlockables<T> : Inventory<T, bool>, IUnlockables<T>
    {
        public event Action<T> Unlocked;
        public event Action<T> Locked;

        public Unlockables()
        {
            Changed += (u, p, c) => {

                if (c) Unlocked?.Invoke(u);
                else Locked?.Invoke(u);
            };
        }

        public bool Unlock(T unlockable)
        {
            return SetIsUnlocked(unlockable, true);
        }
        public bool Lock(T unlockable)
        {
            return SetIsUnlocked(unlockable, false);
        }
        public bool SetIsUnlocked(T unlockable, bool isUnlocked)
        {
            if (!_entries.TryGetValue(unlockable, out var _isUnlocked)) return false;
            if (_isUnlocked == isUnlocked) return false;

            _entries[unlockable] = isUnlocked;

            InvokeChanged(unlockable, !isUnlocked, isUnlocked);

            return true;
        }
    }
}
