using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Obstructions
{
    public static class Padlock
    {
        private const double HangsBelowMetres = 0.05;
        private const double BodyHeightMetres = 0.09;
        private const double BodyHalfWidthMetres = 0.04;
        private const double BodyHalfThicknessMetres = 0.016;
        private const double ShackleHalfWidthMetres = 0.024;
        private const double ShackleStandsMetres = 0.065;
        private const double ShackleRadiusMetres = 0.007;
        private const int ShackleSides = 5;

        public static void Hang(SurfaceShapes surfaces, WorldPoint from, GroundPoint lengthways)
        {
            var top = from.Height - HangsBelowMetres;
            var body = Footprints.Oblong(from.Place, lengthways, BodyHalfWidthMetres, BodyHalfThicknessMetres);
            surfaces.AddBlock(Surface.Iron, body, top - BodyHeightMetres, top);
            var reach = new Offset(lengthways.East, 0, lengthways.North) * ShackleHalfWidthMetres;
            var foot = new WorldPoint(from.East, top, from.North);
            var crown = Offset.Up * ShackleStandsMetres;
            var shackle = new[] { (reach * -1).From(foot), (crown - reach).From(foot), (crown + reach).From(foot), reach.From(foot) };
            surfaces.Add(Surface.Iron, Tube.Along(RoundedCorners.Of(shackle, ShackleHalfWidthMetres), ShackleRadiusMetres, ShackleSides));
        }
    }
}
