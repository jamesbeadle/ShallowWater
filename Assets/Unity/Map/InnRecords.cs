using System;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Unity.Map
{
    [Serializable]
    public sealed class InnsRecord
    {
        public InnRecord[] areas;
    }

    [Serializable]
    public sealed class InnRecord
    {
        public float[] outline;
        public string name;
        public bool hasYard;
        public string walls;
        public string roof;
        public float frontage;
        public float eaves;

        public InnSite ToSite(InnSignRecord sign)
        {
            var footprint = new GroundRing(FlatPoints.Read(outline));
            var look = new InnLook(Enum.Parse<Surface>(walls), Enum.Parse<Surface>(roof), frontage, eaves);
            return new InnSite(name, footprint, look, hasYard, sign.HangingBoard(), sign.NameBoard());
        }
    }
}
