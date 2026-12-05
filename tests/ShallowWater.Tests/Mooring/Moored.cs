using ShallowWater.Game.Ground;
using ShallowWater.Game.Mooring;

namespace ShallowWater.Tests
{
    public static class Moored
    {
        public const double LongEnoughForAJob = 10;
        public const double LineMetres = 3;
        public static readonly GroundPoint Towpath = new GroundPoint(-3, 0);

        public static Mooring WithTheLineInHand()
        {
            var mooring = new Mooring();
            mooring.TakeAshore(Towpath);
            return mooring;
        }

        public static Mooring ByTheCentreLine()
        {
            var mooring = WithTheLineInHand();
            MakeFast(mooring, MooringLine.Centre);
            return mooring;
        }

        public static Mooring Fast()
        {
            var mooring = ByTheCentreLine();
            MakeFast(mooring, MooringLine.Bow);
            MakeFast(mooring, MooringLine.Stern);
            return mooring;
        }

        public static void MakeFast(Mooring mooring, MooringLine line)
        {
            mooring.MakeFast(line, Posts.LineTo(Towpath, LineMetres));
            mooring.WorkOn(LongEnoughForAJob);
        }

        public static void LetGo(Mooring mooring, MooringLine line)
        {
            mooring.LetGo(line);
            mooring.WorkOn(LongEnoughForAJob);
        }
    }
}
