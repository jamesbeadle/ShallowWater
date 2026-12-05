using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public static class Breathers
    {
        public static void Open(SurfaceShapes surfaces, Surface walls, WallFace face, IEnumerable<Opening> breathers)
        {
            foreach (var breather in breathers)
            {
                surfaces.Add(walls, Recess.Reveals(face, breather, RangeWalls.ThicknessMetres));
                surfaces.Add(Surface.BarnShadow, Recess.Filling(face, breather, RangeWalls.ThicknessMetres, Fitting.None));
            }
        }
    }
}
