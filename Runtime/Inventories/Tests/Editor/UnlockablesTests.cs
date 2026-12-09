using NUnit.Framework;

namespace M320.Inventories.Tests.Editor
{
    public sealed class UnlockablesTests
    {
        [Test]
        public void TestUnlockables_Register()
        {
            var unlockables = new Unlockables<string>();

            Assert.That(unlockables.Register("Sceret", false), Is.True);
            Assert.That(unlockables["Sceret"], Is.False);
        }

        [Test]
        public void TestUnlockables_Unlocked()
        {
            var unlockables = new Unlockables<string>();

            Assert.That(unlockables.Register("Sceret", false), Is.True);
            Assert.That(unlockables["Sceret"], Is.False);

            Assert.That(unlockables.Unlock("Sceret"), Is.True);
            Assert.That(unlockables["Sceret"], Is.True);
        }

        [Test]
        public void TestUnlockables_Locked()
        {
            var unlockables = new Unlockables<string>();

            Assert.That(unlockables.Register("Sceret", true), Is.True);
            Assert.That(unlockables["Sceret"], Is.True);

            Assert.That(unlockables.Lock("Sceret"), Is.True);
            Assert.That(unlockables["Sceret"], Is.False);
        }
    }
}
