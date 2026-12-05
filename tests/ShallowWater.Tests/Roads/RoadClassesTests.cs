using System;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Roads;

namespace ShallowWater.Tests
{
    public sealed class RoadClassesTests
    {
        private const string UnknownKind = "motorway";

        private static readonly RoadClass Court = RoadClasses.Court;
        private static readonly RoadClass Lane = RoadClasses.Lane;
        private static readonly RoadClass Minor = RoadClasses.Minor;

        [Test]
        public void KnowsACourt()
        {
            var court = RoadClasses.For(LineKinds.Court);
            Assert.That(court.WidthMetres, Is.EqualTo(Court.WidthMetres));
        }

        [Test]
        public void CourtIsTheNarrowest()
        {
            Assert.That(Court.WidthMetres, Is.LessThan(Lane.WidthMetres));
        }

        [Test]
        public void CourtLiesUnderEveryRoad()
        {
            Assert.That(Court.HeightMetres, Is.LessThan(Lane.HeightMetres));
        }

        [Test]
        public void OnlyCourtsLackVerges()
        {
            Assert.That(Court.HasVerges, Is.False);
            Assert.That(Lane.HasVerges, Is.True);
            Assert.That(Minor.HasVerges, Is.True);
        }

        [Test]
        public void RefusesAnUnknownKind()
        {
            Action asking = () => RoadClasses.For(UnknownKind);
            Assert.That(asking, Throws.InstanceOf<ArgumentException>());
        }
    }
}
