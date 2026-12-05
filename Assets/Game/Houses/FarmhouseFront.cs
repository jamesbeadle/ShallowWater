using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Houses
{
    public static class FarmhouseFront
    {
        private const double BaysShareOfTheFrontage = 0.87;
        private const double DoorWidthMetres = 1.0;
        private const double DoorstepMetres = 0.2;
        private const double DoorHeadMetres = 2.75;
        private const double WindowWidthMetres = 1.05;
        private const double GroundSillMetres = 0.8;
        private const double GroundHeadMetres = 2.5;
        private const double UpperSillMetres = 3.55;
        private const double UpperHeadMetres = 5.05;
        private const double StairWindowSillMetres = 2.3;
        private const double StairWindowHeadMetres = 4.3;
        private const double DormerWindowWidthMetres = 0.85;
        private const double DormerSillAboveTheEavesMetres = 0.1;
        private const double DormerHeadAboveTheEavesMetres = 0.95;
        private const double DormerSpacingShareOfTheFrontage = 0.174;
        private const double Half = 0.5;
        private const int EveryOther = 2;
        private static readonly int[] DormerBays = { -1, 0, 1 };
        private static readonly IReadOnlyList<Joinery> NoDormers = new List<Joinery>();

        public static IReadOnlyList<Joinery> Of(House house, int bays)
        {
            var paintwork = house.Paintwork;
            var doorway = new Opening(house.MiddleMetres, DoorWidthMetres, DoorstepMetres, DoorHeadMetres);
            var front = new List<Joinery> { Joinery.Door(doorway, Glazing.SixPanelDoor, paintwork) };
            front.AddRange(BesideTheMiddle(house, bays).Select(bay => Sash(bay, GroundSillMetres, GroundHeadMetres, paintwork)));
            front.AddRange(BayCentres(house, bays).Select(bay => Sash(bay, UpperSillMetres, UpperHeadMetres, paintwork)));
            return front;
        }

        public static IReadOnlyList<Joinery> BackOf(House house, int bays)
        {
            var paintwork = house.Paintwork;
            var beside = BesideTheMiddle(house, bays).ToList();
            var back = beside.Select(bay => Sash(bay, GroundSillMetres, GroundHeadMetres, paintwork)).ToList();
            back.AddRange(beside.Select(bay => Sash(bay, UpperSillMetres, UpperHeadMetres, paintwork)));
            back.Add(Sash(house.MiddleMetres, StairWindowSillMetres, StairWindowHeadMetres, paintwork));
            return back;
        }

        public static IReadOnlyList<Joinery> DormersOf(House house, double eavesMetres)
        {
            var extras = house.Extras;
            if (!extras.HasDormer) return NoDormers;
            var paintwork = house.Paintwork;
            var spacing = house.WidthMetres * DormerSpacingShareOfTheFrontage;
            var sill = eavesMetres + DormerSillAboveTheEavesMetres;
            var head = eavesMetres + DormerHeadAboveTheEavesMetres;
            var openings = DormerBays.Select(bay => new Opening(house.MiddleMetres + bay * spacing, DormerWindowWidthMetres, sill, head));
            return openings.Select(opening => Joinery.Window(opening, Glazing.Casement, paintwork)).ToList();
        }

        public static IEnumerable<double> BayCentres(House house, int bays)
        {
            var spacing = house.WidthMetres * BaysShareOfTheFrontage / bays;
            var first = house.MiddleMetres - spacing * (bays - 1) * Half;
            return Enumerable.Range(0, bays).Select(bay => first + bay * spacing);
        }

        private static IEnumerable<double> BesideTheMiddle(House house, int bays)
        {
            var middle = bays / EveryOther;
            return BayCentres(house, bays).Where((centre, bay) => bay != middle);
        }

        private static Joinery Sash(double along, double sillMetres, double headMetres, Paintwork paintwork)
        {
            return Joinery.Window(new Opening(along, WindowWidthMetres, sillMetres, headMetres), Glazing.SixOverSixSash, paintwork);
        }
    }
}
