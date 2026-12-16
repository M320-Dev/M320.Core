namespace M320.Core.Stats
{
    public readonly struct StatModifier
    {
        public StatModifierType Type { get; }
        public float Value { get; }

        public StatModifier(StatModifierType type, float value) 
        {
            Type = type;
            Value = value;
        }
    }
}
