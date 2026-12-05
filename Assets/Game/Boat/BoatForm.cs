namespace ShallowWater.Game.Boat
{
    public readonly struct BoatForm
    {
        public static readonly BoatForm OfSparrow = new BoatForm(BoatKind.Motor, CabinDoors.PinnedBack);

        private const int ButtyClothSpans = 14;

        private readonly BoatKind kind;
        private readonly CabinDoors doors;

        public BoatForm(BoatKind kind, CabinDoors doors)
        {
            this.kind = kind;
            this.doors = doors;
        }

        public bool HasEngine => kind == BoatKind.Motor;
        public bool IsShutUp => doors == CabinDoors.Shut;
        public HullLines Lines => HasEngine ? HullLines.OfAMotor : HullLines.OfAButty;
        public double CabinFrontAlong => HasEngine ? SparrowForm.CabinFrontAlong : SparrowForm.EngineRoomAlong;
        public int ClothSpans => HasEngine ? SparrowForm.ClothSpans : ButtyClothSpans;
        public double ClothSpanMetres => (SparrowForm.HoldFrontAlong - CabinFrontAlong) / ClothSpans;
    }
}
