using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class AskewFace
    {
        private const int NoseSides = 10;
        private const int BrowSides = 6;
        private const double Mirrored = -1;
        public static readonly Offset RightEyeFromTheNeck = new Offset(0.031, 0.155, 0.087);
        private static readonly Offset[] Sides = { new Offset(1, 1, 1), new Offset(Mirrored, 1, 1) };
        private static readonly WorldPoint EyeWhite = new WorldPoint(0.031, 0.155, 0.081);
        private static readonly Offset EyeWhiteShape = new Offset(0.0125, 0.0082, 0.008);
        private static readonly Offset IrisShape = new Offset(0.0052, 0.0052, 0.0028);
        private static readonly WorldPoint UpperLid = new WorldPoint(0.031, 0.1612, 0.0825);
        private static readonly Offset UpperLidShape = new Offset(0.0148, 0.0058, 0.0092);
        private static readonly WorldPoint LowerLid = new WorldPoint(0.031, 0.1487, 0.0815);
        private static readonly Offset LowerLidShape = new Offset(0.0138, 0.0036, 0.0082);
        private static readonly WorldPoint[] Brow = { new WorldPoint(0.011, 0.1705, 0.1035), new WorldPoint(0.03, 0.1748, 0.1), new WorldPoint(0.05, 0.1705, 0.087) };
        private static readonly double[] BrowRadiiMetres = { 0.0038, 0.0042, 0.0024 };
        private static readonly WorldPoint[] Nose = { new WorldPoint(0, 0.166, 0.097), new WorldPoint(0, 0.148, 0.107), new WorldPoint(0, 0.13, 0.117) };
        private static readonly double[] NoseRadiiMetres = { 0.0065, 0.008, 0.0095 };
        private static readonly WorldPoint NoseTip = new WorldPoint(0, 0.1265, 0.1175);
        private static readonly Offset NoseTipShape = new Offset(0.0098, 0.0092, 0.0105);
        private static readonly WorldPoint Nostril = new WorldPoint(0.0108, 0.1228, 0.1065);
        private static readonly Offset NostrilShape = new Offset(0.0068, 0.006, 0.0085);
        private static readonly WorldPoint UpperLip = new WorldPoint(0, 0.0952, 0.0995);
        private static readonly Offset UpperLipShape = new Offset(0.022, 0.0034, 0.006);
        private static readonly WorldPoint LowerLip = new WorldPoint(0, 0.0888, 0.0985);
        private static readonly Offset LowerLipShape = new Offset(0.0185, 0.0044, 0.0066);

        public static void Feature(SurfaceShapes head)
        {
            foreach (var side in Sides) Eye(head, side);
            head.Add(Surface.Skin, TaperedTube.Along(Nose, NoseRadiiMetres, NoseSides));
            head.Add(Surface.Skin, Ball.Shaped(NoseTip, NoseTipShape, NoseSides));
            head.Add(Surface.Lips, Ball.Shaped(UpperLip, UpperLipShape, NoseSides));
            head.Add(Surface.Lips, Ball.Shaped(LowerLip, LowerLipShape, NoseSides));
        }

        private static void Eye(SurfaceShapes head, Offset side)
        {
            head.Add(Surface.EyeWhites, Ball.Shaped(On(side, EyeWhite), EyeWhiteShape, NoseSides));
            head.Add(Surface.Eyes, Ball.Shaped(On(side, RightEyeFromTheNeck.From(new WorldPoint(0, 0, 0))), IrisShape, NoseSides));
            head.Add(Surface.Skin, Ball.Shaped(On(side, UpperLid), UpperLidShape, NoseSides));
            head.Add(Surface.Skin, Ball.Shaped(On(side, LowerLid), LowerLidShape, NoseSides));
            head.Add(Surface.Skin, Ball.Shaped(On(side, Nostril), NostrilShape, NoseSides));
            var brow = Array.ConvertAll(Brow, point => On(side, point));
            head.Add(Surface.Hair, TaperedTube.Along(brow, BrowRadiiMetres, BrowSides));
        }

        private static WorldPoint On(Offset side, WorldPoint onTheRight)
        {
            return new WorldPoint(onTheRight.East * side.Eastward, onTheRight.Height, onTheRight.North);
        }
    }
}
