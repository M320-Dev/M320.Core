using System;
using System.Collections.Generic;

namespace M320.Core.Inventories
{
    public interface IReadOnlyInstanceSlot<TDefinition, TInstance> : 
        
        IReadOnlySlot<TDefinition>, 
        IReadOnlyList<TInstance>

        where TInstance : IInstance<TDefinition>
        where TDefinition : IDefinition
    {
        bool Contains(TInstance instance);

        TInstance GetInstanceAt(int index);
        public bool TryGetInstanceAt(int index, out TInstance instance);

        event Action<TInstance> InstanceAdded;
        event Action<TInstance, int> InstanceRemoved;
    }
    public interface IReadOnlySlot<out TDefinition>
        where TDefinition : IDefinition
    {
        TDefinition Definition { get; }

        int CurrentStack { get; }
        int MaxStack { get; }

        bool IsEmpty { get; }
        bool IsFull { get; }
    }
}
