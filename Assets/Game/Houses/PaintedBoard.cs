using System.Collections.Generic;

namespace ShallowWater.Game.Houses
{
    public sealed class PaintedBoard
    {
        public PaintedBoard(double widthMetres, double heightMetres, IReadOnlyList<PaintedPatch> patches)
        {
            WidthMetres = widthMetres;
            HeightMetres = heightMetres;
            Patches = patches;
        }

        public double WidthMetres { get; }
        public double HeightMetres { get; }
        public IReadOnlyList<PaintedPatch> Patches { get; }
    }
}
