using ShallowWater.Game.Boat;

namespace ShallowWater.Game.Trapped
{
    public readonly struct Craft
    {
        private readonly BoatKind kind;

        public Craft(string name, BoatKind kind, BoatOwner owner, Stove stove)
        {
            Name = name;
            this.kind = kind;
            Owner = owner;
            IsRangeLit = stove == Stove.Lit;
        }

        public string Name { get; }
        public BoatOwner Owner { get; }
        public bool IsRangeLit { get; }
        public BoatForm Form => new BoatForm(kind, IsRangeLit ? CabinDoors.PinnedBack : CabinDoors.Shut);
    }
}
