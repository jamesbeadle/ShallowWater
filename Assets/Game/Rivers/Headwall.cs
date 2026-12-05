using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public static class Headwall
    {
        private const double OpeningShareOfTheWater = 0.8;
        private const double WingBeyondTheBankMetres = 0.6;
        private const double FootBelowTheWaterMetres = 0.25;
        private const double SpringingAboveTheWaterMetres = 0.02;
        private const double ArchRiseShare = 0.6;
        private const double RingMetres = 0.225;
        private const double BrickOverTheRingMetres = 0.08;
        private const double ParapetMetres = 0.45;
        private const double ThicknessMetres = 0.35;
        private const double BoreDepthMetres = 0.9;
        private const double CopingOversailsMetres = 0.03;
        private const double CopingMetres = 0.075;
        private const double AtTheFace = 0;

        public static void AddTo(SurfaceShapes surfaces, CulvertMouth mouth)
        {
            var water = mouth.Water;
            var station = mouth.Station;
            var waterMetres = station.WaterMetres;
            var halfLength = water.ReachMetres + WingBeyondTheBankMetres;
            var rise = (RiverHeights.MeadowMetres - waterMetres) * ArchRiseShare;
            var springing = FootBelowTheWaterMetres + SpringingAboveTheWaterMetres;
            var arch = new Arch(halfLength, water.WidthMetres * OpeningShareOfTheWater, springing, rise);
            var foot = waterMetres - FootBelowTheWaterMetres;
            var top = Math.Max(RiverHeights.MeadowMetres, foot + arch.CrownUp + RingMetres + BrickOverTheRingMetres);
            var face = mouth.Face(halfLength, new Rise(foot, top));
            surfaces.Add(Surface.Brickwork, HeadwallFace.Brickwork(face, arch, RingMetres));
            surfaces.Add(Surface.Voussoirs, HeadwallFace.Ring(face, arch, RingMetres));
            surfaces.Add(Surface.Brickwork, CulvertBore.Lining(face, arch, BoreDepthMetres));
            surfaces.Add(Surface.CulvertShadow, CulvertBore.Darkness(face, arch, BoreDepthMetres));
            AddParapet(surfaces, face, top);
        }

        private static void AddParapet(SurfaceShapes surfaces, WallFace face, double footMetres)
        {
            var top = RiverHeights.MeadowMetres + ParapetMetres;
            var length = face.LengthMetres;
            var wall = face.Slab(AtTheFace, length, -ThicknessMetres, AtTheFace);
            var coping = face.Slab(-CopingOversailsMetres, length + CopingOversailsMetres, -ThicknessMetres - CopingOversailsMetres, CopingOversailsMetres);
            surfaces.AddSolid(Surface.Brickwork, wall, footMetres, top);
            surfaces.AddBlock(Surface.Coping, coping, top, top + CopingMetres);
        }
    }
}
