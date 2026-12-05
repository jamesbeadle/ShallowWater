using System;

namespace ShallowWater.Game.Boat
{
    public readonly struct HullLines
    {
        private const double BowFullness = 1.1;
        private const double StemRakeMetres = 0.3;
        private const double CounterNarrowing = 0.4;
        private const double CounterFullness = 2;
        private const double CounterRakeMetres = 0.2;
        private const double ButtySternNarrowing = 0.95;
        private const double ButtySternFullness = 3;
        private const double UprightSternPost = 0;
        private const double Whole = 1;

        public static readonly HullLines OfAMotor = new HullLines(CounterNarrowing, CounterFullness, CounterRakeMetres);
        public static readonly HullLines OfAButty = new HullLines(ButtySternNarrowing, ButtySternFullness, UprightSternPost);

        private readonly double sternNarrowing;
        private readonly double sternFullness;
        private readonly double sternRakeMetres;

        private HullLines(double sternNarrowing, double sternFullness, double sternRakeMetres)
        {
            this.sternNarrowing = sternNarrowing;
            this.sternFullness = sternFullness;
            this.sternRakeMetres = sternRakeMetres;
        }

        public double HalfBeamAt(double along)
        {
            var intoTheBow = Hull.IntoTheBow(along);
            var intoTheStern = Hull.IntoTheStern(along);
            var bowShare = Math.Pow(Whole - intoTheBow * intoTheBow, BowFullness);
            var sternShare = Whole - sternNarrowing * Math.Pow(intoTheStern, sternFullness);
            return Hull.HalfBeamMetres * bowShare * sternShare;
        }

        public double RakeAt(double along)
        {
            var intoTheBow = Hull.IntoTheBow(along);
            var intoTheStern = Hull.IntoTheStern(along);
            return StemRakeMetres * intoTheBow * intoTheBow - sternRakeMetres * intoTheStern * intoTheStern;
        }

        public double RakeAt(double along, double heightMetres)
        {
            var upTheSide = (heightMetres - Hull.KeelMetres) / (Hull.GunwaleAt(along) - Hull.KeelMetres);
            return RakeAt(along) * upTheSide;
        }
    }
}
