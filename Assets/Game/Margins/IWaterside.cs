using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Margins
{
    public interface IWaterside
    {
        IEnumerable<double> WildAlongs(double stepMetres, double clearOfCrossingsMetres);

        WorldPoint PointAt(double along, double fromTheWaterMetres);

        WorldPoint TreeFootAt(double along, double fromTheWaterMetres);

        double BearingToTheWater(double along);
    }
}
