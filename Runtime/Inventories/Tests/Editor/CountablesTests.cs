using NUnit.Framework;

namespace M320.Inventories.Tests.Editor
{
    public sealed class CountablesTests
    {
        [Test]
        public void TestCountables_RegistersEmptyEntry()
        {
            var countables = new Countables<string>(true);

            Assert.That(countables.Register("Apple", 0), Is.True);
            Assert.That(countables["Apple"], Is.EqualTo(0));
        }
        [Test]
        public void TestCountables_RegisterEmptyEntry_Fail()
        {
            var countables = new Countables<string>(false);

            Assert.That(countables.Register("Apple", 0), Is.False);
        }

        [TestCase(1), TestCase(2), TestCase(3)]
        public void TestCountables_Add(int amount)
        {
            var countables = new Countables<string>(true);

            Assert.That(countables.Add("Apple", amount), Is.EqualTo(amount));
            Assert.That(countables["Apple"], Is.EqualTo(amount));
        }
        [TestCase(1, 2), TestCase(2, 3), TestCase(3, 4)]
        public void TestCountables_AddTwice(int amountA, int amountB)
        {
            var countables = new Countables<string>(true);

            Assert.That(countables.Add("Apple", amountA), Is.EqualTo(amountA));
            Assert.That(countables["Apple"], Is.EqualTo(amountA));

            Assert.That(countables.Add("Apple", amountB), Is.EqualTo(amountB));
            Assert.That(countables["Apple"], Is.EqualTo(amountA + amountB));
        }

        [TestCase(2, 1), TestCase(3, 2), TestCase(4, 3)]
        public void TestCountables_Subtract(int count, int subtract)
        {
            var countables = new Countables<string>(true);

            Assert.That(countables.Add("Apple", count), Is.EqualTo(count));
            Assert.That(countables["Apple"], Is.EqualTo(count));

            Assert.That(countables.Subtract("Apple", subtract), Is.EqualTo(subtract));
            Assert.That(countables["Apple"], Is.EqualTo(count - subtract));
        }
        [TestCase(1, 2), TestCase(2, 3), TestCase(3, 4)]
        public void TestCountables_Subtract_RetainsEmptyEntry(int count, int subtract)
        {
            var countables = new Countables<string>(true);

            Assert.That(countables.Add("Apple", count), Is.EqualTo(count));
            Assert.That(countables["Apple"], Is.EqualTo(count));

            Assert.That(countables.Subtract("Apple", subtract), Is.EqualTo(count));
            Assert.That(countables["Apple"], Is.EqualTo(0));
        }
        [TestCase(1, 2), TestCase(2, 3), TestCase(3, 4)]
        public void TestCountables_Subtract_DoesntRetainsEmptyEntry(int count, int subtract)
        {
            var countables = new Countables<string>(false);

            Assert.That(countables.Add("Apple", count), Is.EqualTo(count));
            Assert.That(countables["Apple"], Is.EqualTo(count));

            Assert.That(countables.Subtract("Apple", subtract), Is.EqualTo(count));
            Assert.That(countables.Entries.ContainsKey("Apple"), Is.False);
        }
    }
}
