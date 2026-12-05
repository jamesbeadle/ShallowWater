using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public static class ThreshingBarn
    {
        public const double DepthMetres = 6.6;
        private const double AboutABayMetres = 4.2;
        private const double DoorWidthMetres = 3.1;
        private const double DoorHeadMetres = 4.0;
        private const double Threshold = 0;
        private const double BreatherWidthMetres = 0.11;
        private const double BreatherBesideTheBayCentreMetres = 0.9;
        private const double LowBreatherSillMetres = 1.3;
        private const double LowBreatherHeadMetres = 2.3;
        private const double HighBreatherSillMetres = 2.9;
        private const double HighBreatherHeadMetres = 3.9;
        private static readonly double[] LowBreatherSides = { -1, 1 };
        private static readonly Fabric BrickAndTile = new Fabric(4.7, 0.95, Surface.Wall, Surface.RoofTiles);

        public static void Raise(SurfaceShapes surfaces, Plot plot, BarnWalling walling)
        {
            var range = new FarmRange(plot, BrickAndTile);
            var storey = range.Storey;
            RaiseSide(surfaces, range, plot.Front(storey), walling);
            RaiseSide(surfaces, range, plot.Back(storey), walling);
            RangeWalls.RaiseEnds(surfaces, range);
            RangeRoof.Lay(surfaces, range);
            if (walling == BarnWalling.Brick) return;
            TimberFrame.CladAnEnd(surfaces, plot.LeftEnd(storey), range.RidgeMetres);
            TimberFrame.CladAnEnd(surfaces, plot.RightEnd(storey), range.RidgeMetres);
        }

        public static Opening GreatDoorway(double lengthMetres)
        {
            var bays = Bays.WithAMiddleBay(lengthMetres, AboutABayMetres);
            return new Opening(bays.CentreOf(bays.Middle), DoorWidthMetres, Threshold, DoorHeadMetres);
        }

        public static IReadOnlyList<Opening> BreathersAlong(double lengthMetres)
        {
            var bays = Bays.WithAMiddleBay(lengthMetres, AboutABayMetres);
            return bays.AllButTheMiddle().Select(bays.CentreOf).SelectMany(BreathersAbout).ToList();
        }

        private static void RaiseSide(SurfaceShapes surfaces, FarmRange range, WallFace side, BarnWalling walling)
        {
            var doorway = GreatDoorway(range.LengthMetres);
            var isTimberFramed = walling == BarnWalling.TimberFramed;
            var breathers = isTimberFramed ? RangeWalls.Unbroken : BreathersAlong(range.LengthMetres);
            RangeWalls.Pierce(surfaces, range, side, breathers.Append(doorway).ToList());
            Breathers.Open(surfaces, range.Walls, side, breathers);
            BoardedDoor.HangAPair(surfaces, range.Walls, side, doorway);
            if (isTimberFramed) TimberFrame.Clad(surfaces, side, doorway);
        }

        private static IEnumerable<Opening> BreathersAbout(double bayCentre)
        {
            foreach (var side in LowBreatherSides)
            {
                var along = bayCentre + side * BreatherBesideTheBayCentreMetres;
                yield return new Opening(along, BreatherWidthMetres, LowBreatherSillMetres, LowBreatherHeadMetres);
            }
            yield return new Opening(bayCentre, BreatherWidthMetres, HighBreatherSillMetres, HighBreatherHeadMetres);
        }
    }
}
