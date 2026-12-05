using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public readonly struct NeckSection
    {
        private const double PathUnderTheArchMetres = BridgeForm.TowpathUnderTheArchMetres - CanalSection.CopingWidthMetres;
        private const double HardEdgeReachMetres = PoundLimits.ChannelHalfWidthMetres + CanalSection.CopingWidthMetres;
        private const double Offside = -PoundLimits.TowpathSide;

        private readonly double halfWidth;
        private readonly double opening;
        private readonly bool isPaved;

        public NeckSection(ChannelNeck neck, double along, bool isPaved)
        {
            Along = along;
            halfWidth = neck.HalfWidthAt(along);
            opening = neck.OpeningAt(along);
            this.isPaved = isPaved;
        }

        public static IReadOnlyList<Surface> Bands(bool isPaved)
        {
            var path = isPaved ? Surface.PavedTowpath : Surface.Towpath;
            return new[]
            {
                Surface.Grass, Surface.Bank, Surface.Grass, path, Surface.Grass, Surface.Coping, Surface.Coping,
                Surface.Water, Surface.Coping, Surface.Coping, Surface.Grass, Surface.Bank, Surface.Grass,
            };
        }

        public double Along { get; }
        private double PathStartsMetres => isPaved ? HardEdgeReachMetres : CanalSection.DirtPathFromCentreMetres;
        private double PathWidthMetres => isPaved ? CanalSection.PavedPathWidthMetres : CanalSection.DirtPathWidthMetres;
        private double CopingEndsMetres => halfWidth + CanalSection.CopingWidthMetres;
        private double PathInnerMetres => CopingEndsMetres + (PathStartsMetres - HardEdgeReachMetres) * opening;
        private double PathOuterMetres => PathInnerMetres + Easing.Between(PathUnderTheArchMetres, PathWidthMetres, opening);

        public IReadOnlyList<Kerb> Kerbs => new[]
        {
            KerbOn(PoundLimits.TowpathSide, CanalSection.FarmlandReachMetres, Heights.GroundMetres),
            KerbOn(PoundLimits.TowpathSide, CanalSection.OuterReachMetres, Heights.GroundMetres),
            KerbOn(PoundLimits.TowpathSide, CanalSection.BankTopReachMetres, Heights.BankTopMetres),
            KerbOn(PoundLimits.TowpathSide, PathOuterMetres, Heights.BankTopMetres),
            KerbOn(PoundLimits.TowpathSide, PathInnerMetres, Heights.BankTopMetres),
            KerbOn(PoundLimits.TowpathSide, CopingEndsMetres, Heights.BankTopMetres),
            KerbOn(PoundLimits.TowpathSide, halfWidth, Heights.BankTopMetres),
            KerbOn(PoundLimits.TowpathSide, halfWidth, Heights.WaterMetres),
            KerbOn(Offside, halfWidth, Heights.WaterMetres),
            KerbOn(Offside, halfWidth, Heights.BankTopMetres),
            KerbOn(Offside, CopingEndsMetres, Heights.BankTopMetres),
            KerbOn(Offside, CanalSection.BankTopReachMetres, Heights.BankTopMetres),
            KerbOn(Offside, CanalSection.OuterReachMetres, Heights.GroundMetres),
            KerbOn(Offside, CanalSection.FarmlandReachMetres, Heights.GroundMetres),
        };

        private static Kerb KerbOn(double side, double fromTheCentreMetres, double heightMetres)
        {
            return new Kerb(side * fromTheCentreMetres, heightMetres);
        }
    }
}
