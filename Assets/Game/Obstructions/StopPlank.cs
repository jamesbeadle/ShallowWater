using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Obstructions
{
    public static class StopPlank
    {
        public const double DepthMetres = 0.26;
        private const double ThicknessMetres = 0.11;
        private const double EveryOtherIsThickerMetres = 0.014;
        private const double StapleFromTheEndMetres = 0.45;
        private const double StapleHalfWidthMetres = 0.07;
        private const double StapleStandsMetres = 0.06;
        private const double StapleRadiusMetres = 0.011;
        private const int StapleSides = 5;
        private const int EveryOther = 2;
        private const double Half = 0.5;

        public static void Stack(SurfaceShapes surfaces, WorldPoint from, WorldPoint to, int count)
        {
            for (var plank = 0; plank < count; plank++)
            {
                var lift = Offset.Up * (DepthMetres * (plank + Half));
                var section = new Scantling(ThicknessMetres + plank % EveryOther * EveryOtherIsThickerMetres, DepthMetres);
                surfaces.Add(Surface.Timber, Baulk.Squared(lift.From(from), lift.From(to), section));
            }
            var onTop = Offset.Up * (DepthMetres * count);
            var length = Offset.Between(from, to);
            var inFromTheEnd = length.Normalised * StapleFromTheEndMetres;
            Staple(surfaces, (onTop + inFromTheEnd).From(from), length.Normalised);
            Staple(surfaces, (onTop - inFromTheEnd).From(to), length.Normalised);
        }

        private static void Staple(SurfaceShapes surfaces, WorldPoint middle, Offset lengthways)
        {
            var reach = lengthways * StapleHalfWidthMetres;
            var sunk = Offset.Up * -StapleStandsMetres;
            var proud = Offset.Up * StapleStandsMetres;
            var staple = new[]
            {
                (sunk - reach).From(middle), (proud - reach).From(middle), (proud + reach).From(middle), (sunk + reach).From(middle),
            };
            surfaces.Add(Surface.Iron, Tube.Along(staple, StapleRadiusMetres, StapleSides));
        }
    }
}
