using NUnit.Framework;

namespace M320.Core.Stats.Tests.Editor
{
    public sealed class StatTests
    {
        [TestCase(0f), TestCase(100f), TestCase(123f)]
        public void DefineStat(float baseValue)
        {
            Stat stat = baseValue;

            Assert.That(stat.BaseValue, Is.EqualTo(baseValue));
            Assert.That(stat.Value, Is.EqualTo(baseValue));
        }

        [TestCase(100f, 20f), TestCase(25f, 5f), TestCase(70f, 15f)]
        public void ApplyFlatModifier(float baseValue, float modifierValue)
        {
            Stat stat = baseValue;

            Assert.That(stat.BaseValue, Is.EqualTo(baseValue));
            Assert.That(stat.Value, Is.EqualTo(baseValue));

            StatModifier modifier = new(StatModifierType.Flat, modifierValue);
            stat.AddModifier(modifier);

            Assert.That(stat.Modifiers[0], Is.EqualTo(modifier));

            Assert.That(stat.BaseValue, Is.EqualTo(baseValue));
            Assert.That(stat.Value, Is.EqualTo(baseValue + modifierValue));
        }

        [TestCase(100f, 0.2f), TestCase(25f, 1f), TestCase(70f, 0.5f)]
        public void ApplyPercentModifier(float baseValue, float modifierValue)
        {
            Stat stat = baseValue;

            Assert.That(stat.BaseValue, Is.EqualTo(baseValue));
            Assert.That(stat.Value, Is.EqualTo(baseValue));

            StatModifier modifier = new(StatModifierType.Percent, modifierValue);
            stat.AddModifier(modifier);

            Assert.That(stat.Modifiers[0], Is.EqualTo(modifier));

            Assert.That(stat.BaseValue, Is.EqualTo(baseValue));
            Assert.That(stat.Value, Is.EqualTo(baseValue * (1f + modifierValue)));
        }

        [TestCase(100f, 20f), TestCase(25f, 5f), TestCase(70f, 15f)]
        public void PreloadedFlatModifier(float baseValue, float modifierValue)
        {
            StatModifier modifier = new(StatModifierType.Flat, modifierValue);

            var stat = new Stat(baseValue, modifier);

            Assert.That(stat.Modifiers[0], Is.EqualTo(modifier));

            Assert.That(stat.BaseValue, Is.EqualTo(baseValue));
            Assert.That(stat.Value, Is.EqualTo(baseValue + modifierValue));
        }

        [TestCase(100f, 0.2f), TestCase(25f, 1f), TestCase(70f, 0.5f)]
        public void PreloadedPrecentModifier(float baseValue, float modifierValue)
        {
            StatModifier modifier = new(StatModifierType.Percent, modifierValue);

            var stat = new Stat(baseValue, modifier);

            Assert.That(stat.Modifiers[0], Is.EqualTo(modifier));

            Assert.That(stat.BaseValue, Is.EqualTo(baseValue));
            Assert.That(stat.Value, Is.EqualTo(baseValue * (1f + modifierValue)));
        }
    }
}
