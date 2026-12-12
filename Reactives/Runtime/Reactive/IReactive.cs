namespace M320.Core.Reactives
{
    public interface IReactive<T> : IReadOnlyReactive<T>
    {
        new T Value { get; set; }

        bool SetValue(T value);
    }
}
