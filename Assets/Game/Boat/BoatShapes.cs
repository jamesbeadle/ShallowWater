using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Boat
{
    public static class BoatShapes
    {
        public static SurfaceShapes MooredAtTheOrigin(BoatForm form)
        {
            var surfaces = new SurfaceShapes();
            HullShapes.Build(surfaces, form.Lines);
            CabinShapes.Build(surfaces, form);
            Stovepipes.Build(surfaces, form);
            RoofStowage.Build(surfaces, form);
            HoldShapes.Build(surfaces, form);
            ForeEnd.Build(surfaces);
            Dollies.Build(surfaces, form.Lines);
            CentreStud.Build(surfaces);
            return surfaces;
        }

        public static SurfaceShapes SternGearOf(BoatForm form)
        {
            return form.HasEngine ? SternGear.AboutTheStock() : Ellum.AboutTheStock();
        }
    }
}
