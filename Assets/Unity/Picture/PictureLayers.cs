using ShallowWater.Game.Shapes;

namespace ShallowWater.Unity.Picture
{
    public static class PictureLayers
    {
        public const int Land = 0;
        public const int Weather = 1;
        public const int Water = 4;
        public const int KeptOutOfTheMirror = (1 << Weather) | (1 << Water);

        public static int Of(Surface surface)
        {
            var isWater = surface == Surface.Water || surface == Surface.River;
            return isWater ? Water : Land;
        }
    }
}
