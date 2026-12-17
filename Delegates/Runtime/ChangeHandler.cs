namespace M320.Core.Delegates
{
    public delegate void ChangeHandler<in T>(T previous, T current);
    public delegate void ChangeHandler<in TItem, in TValue>(TItem item, TValue previous, TValue current);
}
