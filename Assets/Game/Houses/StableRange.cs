using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Houses
{
    public sealed class StableRange : HouseStyle
    {
        public const double LowEavesMetres = 2.7;
        private const int OneRange = 1;
        private const double DoorWidthMetres = 1.15;
        private const double DoorHeadMetres = 2.1;
        private const double WindowWidthMetres = 0.7;
        private const double WindowSillMetres = 1.25;
        private const double WindowHeadMetres = 1.95;
        private static readonly double[] DoorsAlongTheRange = { 0.14, 0.5, 0.86 };
        private static readonly double[] WindowsAlongTheRange = { 0.32, 0.68 };
        private static readonly IReadOnlyList<Joinery> Blank = new List<Joinery>();

        public override double DepthMetres => 4.5;
        public override double RoofRisePerMetre => 0.6;
        public override double VergeMetres => 0.15;
        public override double StackAboveTheRidgeMetres => 0;
        public override Lintel Lintel => Lintel.CambredArch;
        public override bool StandsAlone => true;

        public override double FrontageMetres(Random random)
        {
            return 0;
        }

        public override int HousesInARun(Random random)
        {
            return OneRange;
        }

        public override double EavesMetres(Random random)
        {
            return LowEavesMetres;
        }

        public override Surface Walls(Random random)
        {
            return Surface.Wall;
        }

        public override Surface Roof(Random random)
        {
            return Surface.RoofTiles;
        }

        public override Extras ExtrasFor(Random random)
        {
            return new Extras(false, false, false);
        }

        public override IReadOnlyList<Joinery> FrontOf(House house, double eavesMetres)
        {
            var paintwork = house.Paintwork;
            var doors = DoorsAlongTheRange.Select(share => Joinery.Door(new Opening(house.WidthMetres * share, DoorWidthMetres, 0, DoorHeadMetres), Glazing.LedgedDoor, paintwork));
            var windows = WindowsAlongTheRange.Select(share => Joinery.Window(new Opening(house.WidthMetres * share, WindowWidthMetres, WindowSillMetres, WindowHeadMetres), Glazing.FourPanes, paintwork));
            return doors.Concat(windows).ToList();
        }

        public override IReadOnlyList<Joinery> BackOf(House house, double eavesMetres)
        {
            return Blank;
        }
    }
}
