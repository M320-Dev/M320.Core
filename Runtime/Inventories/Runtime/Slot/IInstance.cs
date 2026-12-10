namespace M320.Inventories
{
    public interface IInstance<out TDefinition> 
        where TDefinition : IDefinition
    {
        TDefinition Definition { get; }
    }
}
