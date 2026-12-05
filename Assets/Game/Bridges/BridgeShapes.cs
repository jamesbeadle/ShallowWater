using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Bridges
{
    public static class BridgeShapes
    {
        public static SurfaceShapes Of(CanalPound pound, IEnumerable<BridgeSite> sites)
        {
            var surfaces = new SurfaceShapes();
            var stretches = PoundStretches.Of(pound);
            foreach (var site in sites)
            {
                Build(surfaces, pound, site);
                Narrow(surfaces, pound, site, stretches);
            }
            return surfaces;
        }

        private static void Build(SurfaceShapes surfaces, CanalPound pound, BridgeSite site)
        {
            var frame = new BridgeFrame(pound, site.Along);
            var deck = DeckLine.Over(site, frame);
            DeckShapes.Lay(surfaces, site, deck);
            ArchBarrel.Turn(surfaces, site, frame);
            RopeGuards.Fix(surfaces, site, frame);
            foreach (var face in BridgeWall.Faces) Raise(surfaces, site, frame, new BridgeWall(site, frame, deck, face));
        }

        private static void Raise(SurfaceShapes surfaces, BridgeSite site, BridgeFrame frame, BridgeWall wall)
        {
            WallFaces.Raise(surfaces, wall);
            ArchRingFace.Turn(surfaces, wall);
            WallTrim.Lay(surfaces, wall);
            EndPiers.Stand(surfaces, site, frame, wall);
        }

        private static void Narrow(SurfaceShapes surfaces, CanalPound pound, BridgeSite site, IReadOnlyList<Stretch> stretches)
        {
            var throughTheHole = stretches.First(stretch => stretch.IsAround(site.Along));
            var neck = new BridgeNeck(pound, site.Neck, throughTheHole.IsVillage);
            neck.Dig(surfaces);
            NeckEnds.Close(surfaces, neck, stretches);
        }
    }
}
