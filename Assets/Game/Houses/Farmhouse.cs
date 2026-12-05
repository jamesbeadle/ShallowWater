using System;
using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Houses
{
    public sealed class Farmhouse : HouseStyle
    {
        private const int OneHouse = 1;
        private const int ThreeBays = 3;
        private const int FiveBays = 5;
        private static readonly Neighbours StandingAlone = new Neighbours(false, false);

        private static readonly Dictionary<FarmhouseKind, Farmhouse> Kinds = new Dictionary<FarmhouseKind, Farmhouse>
        {
            [FarmhouseKind.BrickGabled] = new Farmhouse(new FarmhouseSize(10.4, 7.2, ThreeBays), 0.85, Tiled(5.6, Surface.Wall, false)),
            [FarmhouseKind.BrickHipped] = new Farmhouse(new FarmhouseSize(10.8, 8.0, ThreeBays), 0.6, new Finish(5.9, Surface.Wall, Surface.Roof, true)),
            [FarmhouseKind.LimewashedHipped] = new Farmhouse(new FarmhouseSize(12.0, 8.0, ThreeBays), 0.7, Tiled(5.8, Surface.Limewash, true)),
            [FarmhouseKind.FiveBayWithAttic] = new Farmhouse(new FarmhouseSize(15.5, 8.0, FiveBays), 0.85, Tiled(6.2, Surface.Wall, true)),
        };

        private readonly FarmhouseSize size;
        private readonly Finish finish;

        private Farmhouse(FarmhouseSize size, double roofRisePerMetre, Finish finish)
        {
            this.size = size;
            this.finish = finish;
            RoofRisePerMetre = roofRisePerMetre;
        }

        public override double DepthMetres => size.DepthMetres;
        public override double RoofRisePerMetre { get; }
        public override double VergeMetres => 0.2;
        public override double StackAboveTheRidgeMetres => 1.1;
        public override Lintel Lintel => Lintel.CambredArch;
        public override bool CanBeHipped => finish.IsHipped;
        public override bool StandsAlone => true;
        public double LengthMetres => size.LengthMetres;
        private bool HasAnAttic => size.Bays == FiveBays;

        public static Farmhouse Of(FarmhouseKind kind)
        {
            return Kinds[kind];
        }

        private static Finish Tiled(double eavesMetres, Surface walls, bool isHipped)
        {
            return new Finish(eavesMetres, walls, Surface.RoofTiles, isHipped);
        }

        public Run StandingAt(GroundPoint frontCorner, GroundPoint lengthways)
        {
            var plot = new Plot(frontCorner, lengthways, LengthMetres, DepthMetres);
            var random = new Random(RowSeed.Of(plot));
            var house = new House(0, LengthMetres, false, Paintwork.Chosen(random), ExtrasFor(random));
            return new Run(plot, this, new List<House> { house }, finish, StandingAlone);
        }

        public override double FrontageMetres(Random random) => LengthMetres;
        public override int HousesInARun(Random random) => OneHouse;
        public override double EavesMetres(Random random) => finish.EavesMetres;
        public override Surface Walls(Random random) => finish.Walls;
        public override Surface Roof(Random random) => finish.Roof;
        public override Extras ExtrasFor(Random random) => new Extras(true, HasAnAttic, false);
        public override IReadOnlyList<Joinery> FrontOf(House house, double eavesMetres) => FarmhouseFront.Of(house, size.Bays);
        public override IReadOnlyList<Joinery> BackOf(House house, double eavesMetres) => FarmhouseFront.BackOf(house, size.Bays);
        public override IReadOnlyList<Joinery> DormersOf(House house, double eavesMetres) => FarmhouseFront.DormersOf(house, eavesMetres);
    }
}
