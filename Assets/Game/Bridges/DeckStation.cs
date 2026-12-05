using System;
using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public readonly struct DeckStation
    {
        private const double BatterRunForEachMetreOfRise = 1.1;
        public const double LeftFlank = -1;
        public const double RightFlank = 1;
        private const double NoRise = 0;

        public DeckStation(GroundPoint centre, GroundPoint rightwards, double fromTheCrownMetres, double heightMetres, DeckWidth width)
        {
            Centre = centre;
            Rightwards = rightwards;
            FromTheCrownMetres = fromTheCrownMetres;
            HeightMetres = heightMetres;
            HalfWidthMetres = width.HalfWidthMetres;
            ShoulderMetres = width.ShoulderMetres;
        }

        public GroundPoint Centre { get; }
        public GroundPoint Rightwards { get; }
        public double FromTheCrownMetres { get; }
        public double HeightMetres { get; }
        public double HalfWidthMetres { get; }
        public double ShoulderMetres { get; }
        public GroundPoint Onwards => Rightwards.RightAngleClockwise * -1;
        public double BatterMetres => ToeMetres - ShoulderMetres;
        public double ToeMetres => ShoulderMetres + BatterRunForEachMetreOfRise * Math.Max(NoRise, HeightMetres - Heights.GroundMetres);
        public IReadOnlyList<WorldPoint> Carriageway => new[] { Beside(-HalfWidthMetres, HeightMetres), Beside(HalfWidthMetres, HeightMetres) };

        public bool IsBeyond(double side, double fromTheCrownMetres)
        {
            return FromTheCrownMetres * side >= fromTheCrownMetres;
        }

        public WorldPoint Beside(double rightwardsMetres, double heightMetres)
        {
            var place = Centre + Rightwards * rightwardsMetres;
            return new WorldPoint(place.East, heightMetres, place.North);
        }

        public GroundPoint ToeOn(double flank)
        {
            return Centre + Rightwards * (flank * ToeMetres);
        }

        public IReadOnlyList<WorldPoint> Verge(double flank)
        {
            return LeftToRight(flank, Beside(flank * HalfWidthMetres, HeightMetres), Shoulder(flank));
        }

        public IReadOnlyList<WorldPoint> Batter(double flank)
        {
            return LeftToRight(flank, Shoulder(flank), Beside(flank * ToeMetres, Heights.GroundMetres));
        }

        public WorldPoint Shoulder(double flank)
        {
            return Beside(flank * ShoulderMetres, HeightMetres);
        }

        private static IReadOnlyList<WorldPoint> LeftToRight(double flank, WorldPoint inner, WorldPoint outer)
        {
            return flank == LeftFlank ? new[] { outer, inner } : new[] { inner, outer };
        }
    }
}
