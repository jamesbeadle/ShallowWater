using System;
using System.Collections.Generic;
using System.Linq;

namespace ShallowWater.Game.Barns
{
    public readonly struct Bays
    {
        private const int EveryOther = 2;
        private const int Odd = 1;
        private const double Half = 0.5;

        private Bays(double lengthMetres, int count)
        {
            BayMetres = lengthMetres / count;
            Count = count;
        }

        public int Count { get; }
        public double BayMetres { get; }
        public int Middle => Count / EveryOther;

        public static Bays Along(double lengthMetres, double aboutMetres)
        {
            var count = Math.Max(Odd, (int)Math.Round(lengthMetres / aboutMetres));
            return new Bays(lengthMetres, count);
        }

        public static Bays WithAMiddleBay(double lengthMetres, double aboutMetres)
        {
            var bays = Along(lengthMetres, aboutMetres);
            var hasAMiddleBay = bays.Count % EveryOther == Odd;
            return hasAMiddleBay ? bays : new Bays(lengthMetres, bays.Count + Odd);
        }

        public double StartOf(int bay)
        {
            return bay * BayMetres;
        }

        public double CentreOf(int bay)
        {
            return (bay + Half) * BayMetres;
        }

        public IEnumerable<int> All()
        {
            return Enumerable.Range(0, Count);
        }

        public IEnumerable<int> AllButTheMiddle()
        {
            var middle = Middle;
            return All().Where(bay => bay != middle);
        }
    }
}
