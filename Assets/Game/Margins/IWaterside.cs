using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Margins
{
    public interface IWaterside
    {
        IReadOnlyList<MarginHabit> Habits { get; }

        IEnumerable<double> WildAlongs(double stepMetres, double clearOfCrossingsMetres);

        MarginGrowth GrowthAt(double along);

        WorldPoint PointAt(double along, double fromTheWaterMetres);

        WorldPoint TreeFootAt(double along, double fromTheWaterMetres);

        double BearingToTheWater(double along);
    }
}
