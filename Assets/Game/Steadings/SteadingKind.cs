using System;
using ShallowWater.Game.Barns;
using ShallowWater.Game.Houses;

namespace ShallowWater.Game.Steadings
{
    public readonly struct SteadingKind
    {
        public SteadingKind(YardPlan yard, BarnWalling barn, FarmhouseKind house, bool hasDutchBarn)
        {
            Yard = yard;
            Barn = barn;
            House = house;
            HasDutchBarn = hasDutchBarn;
        }

        public YardPlan Yard { get; }
        public BarnWalling Barn { get; }
        public FarmhouseKind House { get; }
        public bool HasDutchBarn { get; }

        public static SteadingKind Read(string yard, string barn, string house, bool hasDutchBarn)
        {
            return new SteadingKind(Word<YardPlan>(yard), Word<BarnWalling>(barn), Word<FarmhouseKind>(house), hasDutchBarn);
        }

        private static TKind Word<TKind>(string word) where TKind : struct, Enum
        {
            var isKnown = Enum.TryParse<TKind>(word, out var kind) && Enum.IsDefined(typeof(TKind), kind);
            if (isKnown) return kind;
            var known = string.Join(", ", Enum.GetNames(typeof(TKind)));
            throw new ArgumentException($"'{word}' is not a {typeof(TKind).Name} the farms tracing may say: it knows {known}.");
        }
    }
}
