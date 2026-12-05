using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public static class CulvertBore
    {
        private const double Half = 0.5;
        private const double OnTheSoffit = 0;
        private const double AtTheFoot = 0;
        private const double LeftEnd = 0;
        private const double RightEnd = 1;

        public static Shape Lining(WallFace face, Arch arch, double depthMetres)
        {
            var lining = new Shape();
            var back = face.Inset(depthMetres);
            var halfway = face.Inset(depthMetres * Half);
            var inside = halfway.Point(arch.CentreAlong, arch.SpringingUp);
            for (var step = 0; step < HeadwallFace.ArchSteps; step++)
            {
                var from = arch.Point(HeadwallFace.Fraction(step), OnTheSoffit);
                var to = arch.Point(HeadwallFace.Fraction(step + 1), OnTheSoffit);
                var ring = new[] { face.Point(from.along, from.up), face.Point(to.along, to.up), back.Point(to.along, to.up), back.Point(from.along, from.up) };
                var alongFrom = arch.LengthAt(HeadwallFace.Fraction(step), OnTheSoffit);
                var alongTo = arch.LengthAt(HeadwallFace.Fraction(step + 1), OnTheSoffit);
                var places = new[]
                {
                    new SurfacePlace(alongFrom, OnTheSoffit), new SurfacePlace(alongTo, OnTheSoffit),
                    new SurfacePlace(alongTo, depthMetres), new SurfacePlace(alongFrom, depthMetres),
                };
                Facet.Add(lining, ring, places, inside);
            }
            return lining;
        }

        public static Shape Darkness(WallFace face, Arch arch, double depthMetres)
        {
            var darkness = new Shape();
            var back = face.Inset(depthMetres);
            for (var step = 0; step < HeadwallFace.ArchSteps; step++)
            {
                var from = arch.Point(HeadwallFace.Fraction(step), OnTheSoffit);
                var to = arch.Point(HeadwallFace.Fraction(step + 1), OnTheSoffit);
                FacePanel.Add(darkness, back, (from.along, AtTheFoot), (to.along, AtTheFoot), to, from);
            }
            AddFloor(darkness, face, back, arch);
            return darkness;
        }

        private static void AddFloor(Shape darkness, WallFace face, WallFace back, Arch arch)
        {
            var left = arch.Point(LeftEnd, OnTheSoffit);
            var right = arch.Point(RightEnd, OnTheSoffit);
            var floor = new[]
            {
                face.Point(left.along, left.up), face.Point(right.along, right.up), back.Point(right.along, right.up), back.Point(left.along, left.up),
            };
            Facet.Add(darkness, floor, face.Point(arch.CentreAlong, arch.CrownUp));
        }
    }
}
