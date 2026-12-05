using System;
using NUnit.Framework;
using ShallowWater.Game.Barns;
using ShallowWater.Game.Steadings;

namespace ShallowWater.Tests
{
    public sealed class SteadingKindTests
    {
        private const string Yard = "Courtyard";
        private const string Barn = "TimberFramed";
        private const string House = "BrickHipped";
        private const string NotAYard = "Octagon";
        private const string ANumber = "7";

        [Test]
        public void ReadsTheTracedWords()
        {
            var kind = SteadingKind.Read(Yard, Barn, House, true);
            Assert.That(kind.Yard, Is.EqualTo(YardPlan.Courtyard));
            Assert.That(kind.Barn, Is.EqualTo(BarnWalling.TimberFramed));
        }

        [TestCase(NotAYard)]
        [TestCase(ANumber)]
        public void RefusesAnUnknownWord(string word)
        {
            Action reading = () => SteadingKind.Read(word, Barn, House, true);
            var refusal = Assert.Throws<ArgumentException>(reading);
            Assert.That(refusal.Message, Does.Contain(word).And.Contain(Yard));
        }
    }
}
