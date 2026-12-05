using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class CoatHalfBelt
    {
        private const double HalfBeltRadians = 0.75;
        private const double BeltButtonRadians = 0.6;
        private const double BeltBottomMetres = 0.005;
        private const double BeltTopMetres = 0.05;
        private const double BeltProudMetres = 0.011;
        private const double BeltButtonProudMetres = 0.014;
        private const double BeltButtonRadiusMetres = 0.011;
        private const int Columns = 8;

        public static void Fasten(SurfaceShapes torso, Outfit outfit)
        {
            if (!outfit.IsDoubleBreasted) return;
            var from = CoatCut.FaceBack - HalfBeltRadians;
            var to = CoatCut.FaceBack + HalfBeltRadians;
            var belt = new[] { new DrapeRow(BeltBottomMetres, from, to), new DrapeRow(BeltTopMetres, from, to) };
            torso.Add(outfit.Coat, Drape.Over(CoatCut.Form, belt, BeltProudMetres, Columns));
            var height = (BeltBottomMetres + BeltTopMetres) / 2;
            foreach (var around in new[] { CoatCut.FaceBack - BeltButtonRadians, CoatCut.FaceBack + BeltButtonRadians })
            {
                var place = CoatCut.Form.PlaceAt(height, around, BeltButtonProudMetres);
                torso.Add(Surface.Buttons, CoatButton.At(place, BeltButtonRadiusMetres));
            }
        }
    }
}
