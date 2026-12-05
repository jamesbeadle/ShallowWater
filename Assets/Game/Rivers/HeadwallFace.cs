using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public static class HeadwallFace
    {
        public const int ArchSteps = 12;
        private const double AtTheFoot = 0;
        private const double LeftEnd = 0;
        private const double RightEnd = 1;
        private const double OnTheSoffit = 0;

        public static Shape Brickwork(WallFace face, Arch arch, double ringMetres)
        {
            var wall = new Shape();
            var top = face.HeightMetres;
            foreach (var end in new[] { LeftEnd, RightEnd })
            {
                var inner = arch.Point(end, OnTheSoffit);
                var outer = arch.Point(end, ringMetres);
                var wallEnd = end * face.LengthMetres;
                FacePanel.Add(wall, face, (wallEnd, AtTheFoot), (outer.along, AtTheFoot), (outer.along, top), (wallEnd, top));
                FacePanel.Add(wall, face, (outer.along, AtTheFoot), (inner.along, AtTheFoot), inner, outer);
            }
            for (var step = 0; step < ArchSteps; step++)
            {
                var from = arch.Point(Fraction(step), ringMetres);
                var to = arch.Point(Fraction(step + 1), ringMetres);
                FacePanel.Add(wall, face, from, to, (to.along, top), (from.along, top));
            }
            return wall;
        }

        public static Shape Ring(WallFace face, Arch arch, double ringMetres)
        {
            var ring = new Shape();
            for (var step = 0; step < ArchSteps; step++)
            {
                var from = Fraction(step);
                var to = Fraction(step + 1);
                var corners = new[] { arch.Point(from, OnTheSoffit), arch.Point(to, OnTheSoffit), arch.Point(to, ringMetres), arch.Point(from, ringMetres) };
                var alongFrom = arch.LengthAt(from, OnTheSoffit);
                var alongTo = arch.LengthAt(to, OnTheSoffit);
                var places = new[]
                {
                    new SurfacePlace(alongFrom, OnTheSoffit), new SurfacePlace(alongTo, OnTheSoffit),
                    new SurfacePlace(alongTo, ringMetres), new SurfacePlace(alongFrom, ringMetres),
                };
                FacePanel.Add(ring, face, corners, places);
            }
            return ring;
        }

        public static double Fraction(int step)
        {
            return (double)step / ArchSteps;
        }
    }
}
