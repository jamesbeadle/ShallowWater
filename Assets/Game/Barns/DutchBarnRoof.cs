using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public sealed class DutchBarnRoof
    {
        public const double RiseMetres = 1.7;
        private const double OverhangMetres = 0.25;
        private const int Sheets = 14;
        private const double Half = 0.5;
        private const double ViewingHeightMetres = 30;
        private const double ViewingDistanceMetres = 1;

        private readonly Plot plot;
        private readonly double eavesMetres;
        private readonly double halfChordMetres;
        private readonly double radiusMetres;
        private readonly double halfSweepRadians;

        public DutchBarnRoof(Plot plot, double eavesMetres)
        {
            this.plot = plot;
            this.eavesMetres = eavesMetres;
            halfChordMetres = plot.DepthMetres * Half + OverhangMetres;
            radiusMetres = (halfChordMetres * halfChordMetres + RiseMetres * RiseMetres) / (2 * RiseMetres);
            halfSweepRadians = Math.Asin(halfChordMetres / radiusMetres);
        }

        public double CrownMetres => eavesMetres + RiseMetres;

        public void Lay(SurfaceShapes surfaces)
        {
            var length = plot.LengthMetres;
            for (var sheet = 0; sheet < Sheets; sheet++) LaySheet(surfaces, sheet, -OverhangMetres, length + OverhangMetres);
            CloseAnEnd(surfaces, 0, -ViewingDistanceMetres);
            CloseAnEnd(surfaces, length, ViewingDistanceMetres);
        }

        public IReadOnlyList<WorldPoint> Arch(double along, double belowTheSheetsMetres)
        {
            return Enumerable.Range(0, Sheets + 1).Select(step => OnTheArc(along, step, belowTheSheetsMetres)).ToList();
        }

        private void LaySheet(SurfaceShapes surfaces, int sheet, double from, double to)
        {
            var corners = new[] { OnTheArc(from, sheet, 0), OnTheArc(to, sheet, 0), OnTheArc(to, sheet + 1, 0), OnTheArc(from, sheet + 1, 0) };
            var lower = sheet * ArcStepMetres;
            var upper = lower + ArcStepMetres;
            var places = new[] { new SurfacePlace(from, lower), new SurfacePlace(to, lower), new SurfacePlace(to, upper), new SurfacePlace(from, upper) };
            var middle = (from + to) * Half;
            var sky = plot.Point(middle, plot.DepthMetres * Half, CrownMetres + ViewingHeightMetres);
            var floor = plot.Point(middle, plot.DepthMetres * Half, eavesMetres - ViewingHeightMetres);
            var weathered = new Shape();
            var underside = new Shape();
            Facet.Add(weathered, corners, places, sky);
            Facet.Add(underside, corners, places, floor);
            surfaces.Add(Surface.CorrugatedIron, weathered);
            surfaces.Add(Surface.CorrugatedIron, underside);
        }

        private void CloseAnEnd(SurfaceShapes surfaces, double along, double outward)
        {
            var arch = Arch(along, 0);
            var places = arch.Select((point, step) => new SurfacePlace(step * ArcStepMetres, point.Height - eavesMetres)).ToList();
            var middle = plot.DepthMetres * Half;
            foreach (var side in new[] { outward, -outward })
            {
                var sheeting = new Shape();
                Facet.Add(sheeting, arch, places, plot.Point(along + side, middle, eavesMetres));
                surfaces.Add(Surface.CorrugatedIron, sheeting);
            }
        }

        private double ArcStepMetres => 2 * halfSweepRadians * radiusMetres / Sheets;

        private WorldPoint OnTheArc(double along, int step, double belowTheSheetsMetres)
        {
            var swept = -halfSweepRadians + 2 * halfSweepRadians * step / Sheets;
            var radius = radiusMetres - belowTheSheetsMetres;
            var back = plot.DepthMetres * Half + Math.Sin(swept) * radius;
            var height = CrownMetres - radiusMetres + Math.Cos(swept) * radius;
            return plot.Point(along, back, height);
        }
    }
}
