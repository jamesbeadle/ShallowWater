using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Barns;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Steadings;

namespace ShallowWater.Game.Farmyard
{
    public sealed class FarmyardShapes
    {
        private const double OnTheFloor = 0;

        private readonly PostAndRail fence;

        private FarmyardShapes(Farmyard yard)
        {
            Yard = yard;
            fence = new PostAndRail(yard);
            Steading = HomeFarm.Behind(yard);
        }

        public Farmyard Yard { get; }
        public Steading Steading { get; }
        public SurfaceShapes Shapes { get; } = new SurfaceShapes();
        public IEnumerable<GroundRing> Footings => fence.Footings.Concat(FarmyardPlan.Mounds(Yard)).Concat(SteadingFootings.Of(Steading));

        public IEnumerable<WorldPoint> Perches
        {
            get
            {
                var rickTops = FarmyardPlan.RickFeet(Yard).Select(foot => Yard.Raised(foot, FarmyardPlan.RickApexMetres));
                var heapTop = Yard.Raised(FarmyardPlan.MuckHeapFoot(Yard), FarmyardPlan.MuckHeapHeightMetres);
                return fence.PostTops.Concat(rickTops).Append(heapTop);
            }
        }

        public static FarmyardShapes Of(Farmyard yard)
        {
            var farmyard = new FarmyardShapes(yard);
            farmyard.Floor();
            farmyard.fence.Fence(farmyard.Shapes);
            foreach (var foot in FarmyardPlan.RickFeet(yard)) Hayrick.Stand(farmyard.Shapes, yard.Raised(foot, OnTheFloor));
            Midden.Heap(farmyard.Shapes, yard.Raised(FarmyardPlan.MuckHeapFoot(yard), OnTheFloor));
            SteadingShapes.Raise(farmyard.Shapes, farmyard.Steading);
            return farmyard;
        }

        private void Floor()
        {
            Shapes.Add(Surface.Lane, Extrusion.Roof(Yard.Outline, Yard.FloorMetres));
        }
    }
}
