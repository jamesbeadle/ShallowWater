using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Bridges
{
    public sealed class BridgeFrame
    {
        private readonly CanalPound pound;
        private readonly double along;

        public BridgeFrame(CanalPound pound, double along)
        {
            this.pound = pound;
            this.along = along;
        }

        public GroundPoint Downstream => GroundPoint.Facing(pound.BearingAt(along));
        public GroundPoint Across => Downstream.RightAngleClockwise;

        public GroundPoint On(double downstreamMetres, double acrossMetres)
        {
            return pound.GroundPointAt(new WaterPosition(along + downstreamMetres, acrossMetres));
        }

        public WorldPoint At(double downstreamMetres, double acrossMetres, double heightMetres)
        {
            var place = On(downstreamMetres, acrossMetres);
            return new WorldPoint(place.East, heightMetres, place.North);
        }

        public WorldPoint At(double downstreamMetres, ArchPoint point)
        {
            return At(downstreamMetres, point.AcrossMetres, point.HeightMetres);
        }
    }
}
