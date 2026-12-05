using System;
using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Houses
{
    public sealed class InnHouse : HouseStyle
    {
        private const int OneHouse = 1;
        private readonly InnLook look;

        public InnHouse(InnLook look)
        {
            this.look = look;
        }

        public override double DepthMetres => 9.0;
        public override double RoofRisePerMetre => 0.62;
        public override double VergeMetres => 0.25;
        public override double StackAboveTheRidgeMetres => 1.1;
        public override Lintel Lintel => Lintel.CambredArch;
        public override bool StandsAlone => true;

        public override double FrontageMetres(Random random)
        {
            return look.FrontageMetres;
        }

        public override int HousesInARun(Random random)
        {
            return OneHouse;
        }

        public override double EavesMetres(Random random)
        {
            return look.EavesMetres;
        }

        public override Surface Walls(Random random)
        {
            return look.Walls;
        }

        public override Surface Roof(Random random)
        {
            return look.Roof;
        }

        public override Extras ExtrasFor(Random random)
        {
            return new Extras(false, false, false);
        }

        public override IReadOnlyList<Joinery> FrontOf(House house, double eavesMetres)
        {
            return GeorgianElevations.FrontOf(house);
        }

        public override IReadOnlyList<Joinery> BackOf(House house, double eavesMetres)
        {
            return GeorgianElevations.BackOf(house);
        }
    }
}
