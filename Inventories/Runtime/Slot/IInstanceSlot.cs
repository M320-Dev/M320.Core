using System.Collections.Generic;

namespace M320.Core.Inventories
{
    public interface IInstanceSlot<TDefinition, TInstance> :
        
        ISlot<TDefinition>, 
        IReadOnlyInstanceSlot<TDefinition, TInstance>, 
        IReadOnlyList<TInstance>

        where TInstance : IInstance<TDefinition>
        where TDefinition : IDefinition
    {
        bool Add(TInstance instance);

        bool RemoveAt(int index, out TInstance instance);
        bool RemoveAt(int index);
    }
    public interface ISlot<TDefinition> : IReadOnlySlot<TDefinition> 
        where TDefinition : IDefinition
    {
        
    }
}
