namespace ShallowWater.Game.Rivers
{
    public readonly struct BankShares
    {
        public BankShares(double edgeShare, double marginShare, double slopeShare, double marginRise)
        {
            EdgeShare = edgeShare;
            MarginShare = marginShare;
            SlopeShare = slopeShare;
            MarginRise = marginRise;
        }

        public double EdgeShare { get; }
        public double MarginShare { get; }
        public double SlopeShare { get; }
        public double MarginRise { get; }
        public double ReachShare => EdgeShare + MarginShare + SlopeShare;

        public BankShares Towards(BankShares outsideOfABend, BankShares insideOfABend, double outside)
        {
            var isOutside = outside >= 0;
            return isOutside ? BlendedWith(outsideOfABend, outside) : BlendedWith(insideOfABend, -outside);
        }

        private BankShares BlendedWith(BankShares other, double fraction)
        {
            return new BankShares(
                Blend(EdgeShare, other.EdgeShare, fraction),
                Blend(MarginShare, other.MarginShare, fraction),
                Blend(SlopeShare, other.SlopeShare, fraction),
                Blend(MarginRise, other.MarginRise, fraction));
        }

        private static double Blend(double from, double to, double fraction)
        {
            return from + (to - from) * fraction;
        }
    }
}
