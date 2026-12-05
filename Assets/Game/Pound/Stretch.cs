using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Pound
{
    public readonly struct Stretch
    {
        public Stretch(Span span, bool isVillage, bool isMooring, bool isAtAnArmMouth) : this(span, isVillage, isMooring, isAtAnArmMouth, false)
        {
        }

        private Stretch(Span span, bool isVillage, bool isMooring, bool isAtAnArmMouth, bool isBridgeHole)
        {
            Span = span;
            IsVillage = isVillage;
            IsMooring = isMooring;
            IsAtAnArmMouth = isAtAnArmMouth;
            IsBridgeHole = isBridgeHole;
        }

        public Span Span { get; }
        public bool IsVillage { get; }
        public bool IsMooring { get; }
        public bool IsAtAnArmMouth { get; }
        public bool IsBridgeHole { get; }
        public bool HasHardEdge => IsVillage || IsMooring || IsBridgeHole;

        public Stretch ThroughABridgeHole()
        {
            return new Stretch(Span, IsVillage, false, IsAtAnArmMouth, true);
        }

        public bool IsAround(double along)
        {
            return Span.IsAround(along);
        }
    }
}
