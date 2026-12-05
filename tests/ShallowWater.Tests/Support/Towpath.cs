using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Walking;

namespace ShallowWater.Tests
{
    public static class Towpath
    {
        public const double BankTopEastMetres = 9;
        public const double FootOfTheBankEastMetres = 14.4;
        public const double MeadowEastMetres = 40;
        public const double AlongMetres = 150;
        public const double FacingNorth = 0;
        public static readonly GroundPoint North = new GroundPoint(0, 1);
        public static readonly GroundPoint East = new GroundPoint(1, 0);
        public static readonly GroundPoint West = new GroundPoint(-1, 0);
        public static readonly GroundPoint NoWish = new GroundPoint(0, 0);

        public static Land BesideTheCut()
        {
            return Behind(new GroundRing[0]);
        }

        public static Land Behind(IEnumerable<GroundRing> walls)
        {
            var pound = StraightCut.HeadingNorth();
            var water = new WaterLines();
            PoundWater.AddTo(water, pound);
            var obstacles = new Obstacles();
            obstacles.AddFootprints(walls);
            var relief = new Relief(new Area[0], new Area[0], new Floors());
            return new Land(pound, water, obstacles, relief);
        }

        public static Walker WalkerAt(double eastMetres, double bearing)
        {
            return new Walker(new GroundPoint(eastMetres, AlongMetres), bearing);
        }
    }
}
