using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Houses
{
    public sealed class InnSite
    {
        public InnSite(string name, GroundRing footprint, InnLook look, bool hasYard, PaintedBoard hangingBoard, PaintedBoard nameBoard)
        {
            Name = name;
            Footprint = footprint;
            Look = look;
            HasYard = hasYard;
            HangingBoard = hangingBoard;
            NameBoard = nameBoard;
        }

        public string Name { get; }
        public GroundRing Footprint { get; }
        public InnLook Look { get; }
        public bool HasYard { get; }
        public PaintedBoard HangingBoard { get; }
        public PaintedBoard NameBoard { get; }
    }
}
