namespace M320.Core.Stats
{
    public sealed class StatResource
    {
        public readonly Stat Stat;
        public float Value { get; private set; }

        public StatResource(Stat stat, float value) 
        {
            Stat = stat;
            Value = value;
        }

        public float MaxValue => Stat.Value;
    }
}
