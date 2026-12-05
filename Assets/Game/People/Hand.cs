using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class Hand
    {
        private const double WristRadiusMetres = 0.027;
        private const double ThumbRootRadiusMetres = 0.0115;
        private const double ThumbTipRadiusMetres = 0.0085;
        private const int FingerSides = 6;
        private const double TowardsTheRight = 1;
        private const double TowardsTheLeft = -1;
        private const double KnucklesBelowTheWristMetres = 0.1;
        private const double FirstJointShare = 0.48;
        private const double FirstJointCurl = 0.12;
        private const double TipCurl = 0.42;
        private const double TipTaper = 0.82;
        private static readonly WorldPoint Wrist = new WorldPoint(0, 0, 0);
        private static readonly WorldPoint Palm = new WorldPoint(0, -0.055, 0.003);
        private static readonly Offset PalmShape = new Offset(0.015, 0.05, 0.042);
        private static readonly Offset BallOfTheThumb = new Offset(0.008, -0.042, 0.022);
        private static readonly Offset BallOfTheThumbShape = new Offset(0.012, 0.024, 0.016);
        private static readonly Offset[] Thumb = { new Offset(-0.004, -0.04, 0.03), new Offset(0.006, -0.07, 0.05), new Offset(0.016, -0.096, 0.056) };
        private static readonly double[] FingersAcross = { -0.027, -0.01, 0.008, 0.026 };
        private static readonly double[] FingerMetres = { 0.058, 0.074, 0.08, 0.072 };
        private static readonly double[] FingerRadiiMetres = { 0.0075, 0.0085, 0.009, 0.0088 };

        public static SurfaceShapes Relaxed(FigureSide side)
        {
            var inward = side == FigureSide.Right ? TowardsTheLeft : TowardsTheRight;
            var hand = new SurfaceShapes();
            hand.Add(Surface.Skin, Ball.Of(Wrist, WristRadiusMetres, AskewForm.FeatureSides));
            hand.Add(Surface.Skin, Ball.Shaped(Palm, PalmShape, AskewForm.FeatureSides));
            hand.Add(Surface.Skin, Ball.Shaped(Inward(BallOfTheThumb, inward), BallOfTheThumbShape, AskewForm.FeatureSides));
            for (var finger = 0; finger < FingersAcross.Length; finger++) AddFinger(hand, finger, inward);
            var thumb = Array.ConvertAll(Thumb, joint => Inward(joint, inward));
            hand.Add(Surface.Skin, TaperedTube.Along(thumb, new[] { ThumbRootRadiusMetres, ThumbRootRadiusMetres, ThumbTipRadiusMetres }, FingerSides));
            return hand;
        }

        private static void AddFinger(SurfaceShapes hand, int finger, double inward)
        {
            var across = FingersAcross[finger];
            var length = FingerMetres[finger];
            var radius = FingerRadiiMetres[finger];
            var root = new WorldPoint(0, -KnucklesBelowTheWristMetres, across);
            var joint = new WorldPoint(inward * length * FirstJointCurl, root.Height - length * FirstJointShare, across);
            var tip = new WorldPoint(inward * length * TipCurl, root.Height - length * TipTaper, across);
            hand.Add(Surface.Skin, Ball.Of(root, radius, FingerSides));
            hand.Add(Surface.Skin, TaperedTube.Along(new[] { root, joint, tip }, new[] { radius, radius, radius * TipTaper }, FingerSides));
            hand.Add(Surface.Skin, Ball.Of(tip, radius * TipTaper, FingerSides));
        }

        private static WorldPoint Inward(Offset onTheLeft, double inward)
        {
            return new WorldPoint(onTheLeft.Eastward * inward, onTheLeft.Upward, onTheLeft.Northward);
        }
    }
}
