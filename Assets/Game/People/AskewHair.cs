using System;
using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class AskewHair
    {
        private const double Front = AskewSkull.FaceForward;
        private const double FullTurnRadians = 2 * Math.PI;
        private const double TempleFromTheFrontRadians = 1.28;
        private const double BackFromTheFrontRadians = 1.78;
        private const double JawFromTheFrontRadians = 1.8;
        private const double HairProudMetres = 0.0035;
        private const double StubbleProudMetres = 0.0012;
        private const double CrownMetres = 0.244;
        private const double NapeMetres = 0.085;
        private const double SideburnMetres = 0.12;
        private const double JawMetres = 0.03;
        private const double MouthMetres = 0.1;
        private const int Sides = 10;
        private const int Rings = 14;
        private const int Columns = 5;
        private static readonly WorldPoint Neck = new WorldPoint(0, 0, 0);
        private static readonly DrapeRow[] Moustache = { new DrapeRow(MouthMetres, Front - 0.33, Front + 0.33), new DrapeRow(0.116, Front - 0.2, Front + 0.2) };

        private static readonly DrapeRow[] Cheek =
        {
            new DrapeRow(MouthMetres, Front + 0.5, Front + JawFromTheFrontRadians), new DrapeRow(0.118, Front + 1.2, Front + 1.75), new DrapeRow(0.135, Front + 1.45, Front + 1.7)
        };

        public static void Grow(SurfaceShapes head)
        {
            var back = Turn.Through(Front + BackFromTheFrontRadians, Front + FullTurnRadians - BackFromTheFrontRadians, Sides);
            head.Add(Surface.Hair, AskewSkull.Form.Layer(Neck, back, new BodyReach(NapeMetres, CrownMetres, Rings), HairProudMetres));
            var temple = new BodyReach(SideburnMetres, CrownMetres, Rings);
            var left = Turn.Through(Front + TempleFromTheFrontRadians, Front + BackFromTheFrontRadians, Sides);
            var right = Turn.Through(Front - BackFromTheFrontRadians, Front - TempleFromTheFrontRadians, Sides);
            head.Add(Surface.GreyHair, AskewSkull.Form.Layer(Neck, left, temple, HairProudMetres));
            head.Add(Surface.GreyHair, AskewSkull.Form.Layer(Neck, right, temple, HairProudMetres));
        }

        public static void Shadow(SurfaceShapes head)
        {
            var jaw = Turn.Through(Front - JawFromTheFrontRadians, Front + JawFromTheFrontRadians, Sides * 2);
            head.Add(Surface.Stubble, AskewSkull.Form.Layer(Neck, jaw, new BodyReach(JawMetres, MouthMetres, Rings), StubbleProudMetres));
            head.Add(Surface.Stubble, Drape.Over(AskewSkull.Form, Moustache, StubbleProudMetres, Columns));
            head.Add(Surface.Stubble, Drape.Over(AskewSkull.Form, Cheek, StubbleProudMetres, Columns));
            var otherCheek = Cheek.Select(row => row.Mirrored(Front)).ToArray();
            head.Add(Surface.Stubble, Drape.Over(AskewSkull.Form, otherCheek, StubbleProudMetres, Columns));
        }
    }
}
