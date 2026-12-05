using System;
using NUnit.Framework;
using ShallowWater.Game.People;

namespace ShallowWater.Tests
{
    public sealed class BodyFormTests
    {
        private const double TowardsTheSide = 0;
        private const double TowardsTheFront = Math.PI / 2;
        private const double TowardsTheBack = 3 * Math.PI / 2;
        private const double WaistMetres = 0;
        private const double ChestMetres = 0.3;
        private const double WaistHalfWidthMetres = 0.17;
        private const double SwellingMetres = 0.01;
        private const double Exactly = 0.000001;
        private static readonly BodySection Waist = new BodySection(WaistMetres, 0.13, WaistHalfWidthMetres, 0.12);
        private static readonly BodySection Chest = new BodySection(ChestMetres, 0.15, 0.2, 0.14);

        private BodyForm plain;

        [SetUp]
        public void CutTheForm()
        {
            plain = new BodyForm(new[] { Waist, Chest });
        }

        [Test]
        public void KeepsEachSectionsWidth()
        {
            Assert.That(plain.RadiusAt(WaistMetres, TowardsTheSide), Is.EqualTo(WaistHalfWidthMetres).Within(Exactly));
        }

        [Test]
        public void IsDeeperInFront()
        {
            Assert.That(plain.RadiusAt(WaistMetres, TowardsTheFront), Is.GreaterThan(plain.RadiusAt(WaistMetres, TowardsTheBack)));
        }

        [Test]
        public void WidensTowardsTheChest()
        {
            var halfWayUp = (WaistMetres + ChestMetres) / 2;
            var between = plain.RadiusAt(halfWayUp, TowardsTheSide);
            Assert.That(between, Is.GreaterThan(Waist.SideMetres).And.LessThan(Chest.SideMetres));
        }

        [Test]
        public void SwellsWhereItIsTold()
        {
            var swollen = new BodyForm(new[] { Waist, Chest }, new Swelling(SwellingMetres, 0, ChestMetres, 0.3, 0.02));
            Assert.That(swollen.RadiusAt(ChestMetres, TowardsTheFront), Is.EqualTo(plain.RadiusAt(ChestMetres, TowardsTheFront) + SwellingMetres).Within(Exactly));
            Assert.That(swollen.RadiusAt(WaistMetres, TowardsTheBack), Is.EqualTo(plain.RadiusAt(WaistMetres, TowardsTheBack)).Within(Exactly));
        }
    }
}
