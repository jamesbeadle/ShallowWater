using NUnit.Framework;
using ShallowWater.Game.Kit;

namespace ShallowWater.Tests
{
    public sealed class OldMoneyTests
    {
        private const int SeventeenAndSixInPence = 210;
        private const string SeventeenAndSix = "17s 6d";

        [TestCase(0, "Not a penny")]
        [TestCase(-5, "Not a penny")]
        [TestCase(1, "1d")]
        [TestCase(12, "1s")]
        [TestCase(210, "17s 6d")]
        [TestCase(240, "£1")]
        [TestCase(246, "£1 6d")]
        [TestCase(253, "£1 1s 1d")]
        [TestCase(599, "£2 9s 11d")]
        public void PenceReadAsOldMoney(int pence, string words)
        {
            Assert.That(OldMoney.Words(pence), Is.EqualTo(words));
        }

        [Test]
        public void APurseReadsItsPence()
        {
            var purse = new Purse(SeventeenAndSixInPence);
            Assert.That(purse.Words, Is.EqualTo(SeventeenAndSix));
        }
    }
}
