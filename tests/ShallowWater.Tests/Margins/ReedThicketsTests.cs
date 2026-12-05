using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Margins;
using ShallowWater.Game.Walking;

namespace ShallowWater.Tests
{
    public sealed class ReedThicketsTests
    {
        private const double BehindTheBedMetres = 3;
        private const double StepMetres = 2;
        private const double BothHalves = 2;
        private const double Slack = 1e-9;

        private static readonly MarginHabit Reed = MarginHabits.Reed;
        private static readonly Bank Offside = WindingCut.OffsideWith(WindingCut.RoadAcross);
        private static readonly IReadOnlyList<Hedge> Thickets = ReedThickets.Along(Offside).ToList();
        private static readonly IReadOnlyList<double> Alongs = Offside.WildAlongs(StepMetres, MarginPlanting.ClearOfCrossingsMetres).ToList();
        private static readonly double InABed = Alongs.First(along => ReedThickets.DepthAt(along) > 0);
        private static readonly double InTheOpen = Alongs.First(along => ReedThickets.DepthAt(along) <= 0);

        private static Obstacles Standing()
        {
            var obstacles = new Obstacles();
            obstacles.AddHedges(Thickets);
            return obstacles;
        }

        [Test]
        public void ThickBedsStopWalkers()
        {
            var inTheReeds = Offside.PointAt(InABed, ReedThickets.DepthAt(InABed) / BothHalves);
            Assert.That(Standing().IsBlocking(inTheReeds.Place), Is.True);
        }

        [Test]
        public void GrassBehindIsOpen()
        {
            var behind = Offside.PointAt(InABed, BehindTheBedMetres);
            Assert.That(Standing().IsBlocking(behind.Place), Is.False);
        }

        [Test]
        public void AThinMarginIsOpen()
        {
            var atTheEdge = Offside.PointAt(InTheOpen, Reed.FromTheWaterMetres);
            var place = atTheEdge.Place;
            var nearby = Thickets.Where(thicket => thicket.IsBlocking(place));
            Assert.That(nearby, Is.Empty);
        }

        [Test]
        public void ThicketsStayBelowBankTop()
        {
            var deepest = Thickets.Max(thicket => thicket.HalfWidthMetres) * BothHalves;
            var reedsReach = Reed.FromTheWaterMetres + Reed.BandMetres;
            Assert.That(deepest, Is.EqualTo(reedsReach).Within(Slack).Or.LessThan(reedsReach));
        }
    }
}
