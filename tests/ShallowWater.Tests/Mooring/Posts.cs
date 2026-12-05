using ShallowWater.Game.Ground;
using ShallowWater.Game.Mooring;

namespace ShallowWater.Tests
{
    public static class Posts
    {
        private const double TieMetres = 0.5;
        private const double RadiusMetres = 0.1;
        private const bool IsAPin = false;

        public static MooringPost At(GroundPoint place)
        {
            return new MooringPost(place, TieMetres, RadiusMetres, IsAPin);
        }

        public static LaidLine LineTo(GroundPoint place, double lengthMetres)
        {
            return new LaidLine(At(place), lengthMetres);
        }
    }
}
