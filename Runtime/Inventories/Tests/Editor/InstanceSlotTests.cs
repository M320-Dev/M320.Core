using NUnit.Framework;
using System;

namespace M320.Inventories.Tests.Editor
{
    public sealed class InstanceSlotTests 
    {
        [Test]
        public void TestSlot_Empty()
        {
            var slot = new InstanceSlot<Definition, Instance>();

            Assert.That(slot.IsEmpty, Is.True);
        }
        [Test]
        public void TestSlot_Add()
        {
            var slot = new InstanceSlot<Definition, Instance>();

            var definition = new Definition();
            var instance = new Instance(definition);

            Assert.That(slot.Add(instance), Is.True);
            Assert.That(slot[0], Is.EqualTo(instance));
            Assert.That(slot.IsFull, Is.True);
        }
        [Test]
        public void TestSlot_Remove()
        {
            var slot = new InstanceSlot<Definition, Instance>();

            var definition = new Definition();
            var instance = new Instance(definition);

            Assert.That(slot.Add(instance), Is.True);
            Assert.That(slot[0], Is.EqualTo(instance));
            Assert.That(slot.IsFull, Is.True);

            var removed = slot[0];
            Assert.That(slot.RemoveAt(0), Is.True);
            Assert.That(slot.IsEmpty, Is.True);
            Assert.That(removed, Is.EqualTo(instance));
        }

        private class Instance : IInstance<Definition>
        {
            public Definition Definition { get; }

            public Instance(Definition definition)
            {
                Definition = definition;
            }
        }
        private class Definition : IDefinition
        {
            public int MaxStack { get; }

            public bool IsStackable => MaxStack > 1;

            public Definition(int maxStack = 1)
            {
                if (maxStack < 1) throw new ArgumentOutOfRangeException(nameof(maxStack), maxStack, "MaxStack must be positive.");

                MaxStack = maxStack;
            }
        }
    }
}
