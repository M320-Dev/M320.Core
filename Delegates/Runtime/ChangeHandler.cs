namespace M320.Core.Delegates
{
    public delegate void ChangeHandler<in T>(T previous, T current);
}
