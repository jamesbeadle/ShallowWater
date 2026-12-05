using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class FigureHips
    {
        private const int Rings = 6;
        private static readonly WorldPoint Hips = new WorldPoint(0, 0, 0);

        private static readonly BodyForm SeatForm = new BodyForm(new[]
        {
            new BodySection(-0.1, 0.05, 0.07, 0.06), new BodySection(-0.06, 0.092, 0.132, 0.106), new BodySection(0, 0.112, 0.166, 0.126),
            new BodySection(0.1, 0.114, 0.16, 0.12), new BodySection(AskewForm.WaistAboveTheHipsMetres, 0.112, 0.154, 0.112)
        });

        public static SurfaceShapes Seat(Outfit outfit)
        {
            var hips = new SurfaceShapes();
            hips.Add(outfit.Trousers, SeatForm.Skin(Hips, AskewForm.RoundSides, Rings));
            return hips;
        }
    }
}
