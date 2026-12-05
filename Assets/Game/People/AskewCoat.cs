using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class AskewCoat
    {
        private const double AtTheWaist = 0;
        private const double OnTheCloth = 0;
        private const double TuckedBelowTheWaistMetres = -0.07;
        private const double InsideTheSkirtMetres = -0.006;
        private const int TuckRings = 2;
        private const int Rings = 16;
        private const double NeckRadiusMetres = 0.058;
        private const double ShirtBandRadiusMetres = 0.064;
        private static readonly WorldPoint Waist = new WorldPoint(0, 0, 0);
        private static readonly ProfilePoint[] Neck = { new ProfilePoint(NeckRadiusMetres, 0.35), new ProfilePoint(NeckRadiusMetres, 0.43) };
        private static readonly ProfilePoint[] ShirtBand = { new ProfilePoint(ShirtBandRadiusMetres, 0.36), new ProfilePoint(ShirtBandRadiusMetres, 0.418) };

        public static SurfaceShapes Dress(Outfit outfit)
        {
            var torso = new SurfaceShapes();
            var whole = new BodyReach(AtTheWaist, CoatCut.CollarMetres, Rings);
            torso.Add(outfit.Coat, CoatCut.Form.Layer(Waist, Turn.Whole(CoatCut.Sides), whole, OnTheCloth));
            var tuck = new BodyReach(TuckedBelowTheWaistMetres, AtTheWaist, TuckRings);
            torso.Add(outfit.Coat, CoatCut.Form.Layer(Waist, Turn.Whole(CoatCut.Sides), tuck, InsideTheSkirtMetres));
            torso.Add(Surface.Skin, Lathe.Turned(Waist, Neck, AskewForm.LimbSides));
            torso.Add(Surface.Shirt, Lathe.Turned(Waist, ShirtBand, AskewForm.LimbSides));
            CoatBreast.Close(torso, outfit);
            CoatCollar.Fold(torso, outfit);
            CoatHalfBelt.Fasten(torso, outfit);
            if (outfit.HasAScarf) AskewScarf.Wrap(torso);
            return torso;
        }
    }
}
