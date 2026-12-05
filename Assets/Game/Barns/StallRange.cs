using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public sealed class StallRange
    {
        public static readonly StallRange CowHouse = new StallRange(new Fabric(2.5, 0.8, Surface.Wall, Surface.RoofTiles), 3.2, 1.15, 2.0);
        public static readonly StallRange Stable = new StallRange(new Fabric(2.9, 0.8, Surface.Wall, Surface.RoofTiles), 3.5, 1.25, 2.2);

        private const int EveryOther = 2;
        private const int Even = 0;
        private const double Threshold = 0;
        private const double HatchWidthMetres = 0.9;
        private const double HatchSillMetres = 1.2;
        private const double HatchHeadMetres = 1.85;
        private const double SlitWidthMetres = 0.11;
        private const double SlitSillMetres = 1.1;
        private const double SlitHeadMetres = 1.8;

        private readonly Fabric fabric;
        private readonly double aboutABayMetres;
        private readonly double doorWidthMetres;
        private readonly double doorHeadMetres;

        private StallRange(Fabric fabric, double aboutABayMetres, double doorWidthMetres, double doorHeadMetres)
        {
            this.fabric = fabric;
            this.aboutABayMetres = aboutABayMetres;
            this.doorWidthMetres = doorWidthMetres;
            this.doorHeadMetres = doorHeadMetres;
        }

        public void Raise(SurfaceShapes surfaces, Plot plot)
        {
            var range = new FarmRange(plot, fabric);
            var storey = range.Storey;
            var doorways = DoorwaysAlong(range.LengthMetres);
            var hatches = Between(range.LengthMetres, bay => bay % EveryOther != Even, HatchWidthMetres, HatchSillMetres, HatchHeadMetres);
            var slits = Between(range.LengthMetres, bay => true, SlitWidthMetres, SlitSillMetres, SlitHeadMetres);
            var front = plot.Front(storey);
            var back = plot.Back(storey);
            RangeWalls.Pierce(surfaces, range, front, doorways.Concat(hatches).ToList());
            foreach (var doorway in doorways) BoardedDoor.Hang(surfaces, range.Walls, front, doorway);
            Breathers.Open(surfaces, range.Walls, front, hatches);
            RangeWalls.Pierce(surfaces, range, back, slits);
            Breathers.Open(surfaces, range.Walls, back, slits);
            RangeWalls.RaiseEnds(surfaces, range);
            RangeRoof.Lay(surfaces, range);
        }

        public IReadOnlyList<Opening> DoorwaysAlong(double lengthMetres)
        {
            return Between(lengthMetres, bay => bay % EveryOther == Even, doorWidthMetres, Threshold, doorHeadMetres);
        }

        private List<Opening> Between(double lengthMetres, Func<int, bool> isChosen, double widthMetres, double sillMetres, double headMetres)
        {
            var bays = Bays.Along(lengthMetres, aboutABayMetres);
            return bays.All().Where(isChosen).Select(bay => new Opening(bays.CentreOf(bay), widthMetres, sillMetres, headMetres)).ToList();
        }
    }
}
