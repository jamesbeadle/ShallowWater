using System;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Railways
{
    public static class TrackBed
    {
        public const double OnTheGroundMetres = 0;
        public const double SunkBelowMetres = -0.15;
        public const double FormationAboveTheGroundMetres = 0.15;
        public const double BallastDepthMetres = 0.3;
        public const double TrackCentreMetres = 1.7;
        public const double TrackHalfWidthMetres = 1.45;
        public const double BallastTopEdgeMetres = TrackCentreMetres + TrackHalfWidthMetres;
        public const double BallastFootMetres = 3.75;
        public const double CessEdgeMetres = 4.5;
        public const double BatterRunPerMetre = 1.5;
        public const double BallastOnlyPlaceMetres = 1.5;

        public static double CessMetresFor(double levelMetres)
        {
            return Heights.GroundMetres + FormationAboveTheGroundMetres + levelMetres;
        }

        public static double ToeMetresFor(double levelMetres)
        {
            var rise = Math.Abs(CessMetresFor(levelMetres) - Heights.GroundMetres);
            return CessEdgeMetres + rise * BatterRunPerMetre;
        }
    }
}
