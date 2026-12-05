using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;

namespace ShallowWater.Game.Locks
{
    public readonly struct Lockside
    {
        private const double TowpathEdgeMetres = 9.3;
        private const double OffsideEdgeMetres = 7.5;
        private const double OffsidePavedToMetres = 3.4;

        public static readonly Lockside Towpath = new Lockside(PoundLimits.TowpathSide, TowpathEdgeMetres, TowpathEdgeMetres);
        public static readonly Lockside Offside = new Lockside(-PoundLimits.TowpathSide, OffsideEdgeMetres, OffsidePavedToMetres);
        public static readonly Lockside[] Both = { Towpath, Offside };

        private readonly double side;

        private Lockside(double side, double edgeMetres, double pavedToMetres)
        {
            this.side = side;
            EdgeMetres = edgeMetres;
            PavedToMetres = pavedToMetres;
        }

        public double EdgeMetres { get; }
        public double PavedToMetres { get; }
        public bool HasGrass => PavedToMetres < EdgeMetres;
        public double BatterFootMetres => BatterFootFrom(LockMeasures.PavingMetres);

        public double BatterFootFrom(double heightMetres)
        {
            return EdgeMetres + (heightMetres - Heights.BankTopMetres) * LockMeasures.BatterRunPerMetre;
        }

        public double At(double fromTheCentreMetres)
        {
            return side * fromTheCentreMetres;
        }

        public Span Across(double fromMetres, double toMetres)
        {
            return new Span(At(fromMetres), At(toMetres));
        }
    }
}
