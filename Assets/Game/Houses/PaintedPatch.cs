using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Houses
{
    public sealed class PaintedPatch
    {
        public PaintedPatch(Surface paint, int coat, IReadOnlyList<double> triangles)
        {
            Paint = paint;
            Coat = coat;
            Triangles = triangles;
        }

        public Surface Paint { get; }
        public int Coat { get; }
        public IReadOnlyList<double> Triangles { get; }
    }
}
