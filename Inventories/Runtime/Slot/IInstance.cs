namespace M320.Core.Inventories
{
    public interface IInstance<out TDefinition> 
        where TDefinition : IDefinition
    {
        TDefinition Definition { get; }
    }
}
