using System;

namespace ShallowWater.Game.Bridges
{
    public readonly struct DeckProfile
    {
        private const double CrestMetres = 9;
        private const double SagMetres = 8;
        private const double Half = 0.5;

        private readonly double footMetres;
        private readonly double gradient;

        public DeckProfile(double lengthMetres, double footMetres)
        {
            LengthMetres = lengthMetres;
            this.footMetres = footMetres;
            gradient = (BridgeForm.CrownMetres - footMetres) / (lengthMetres - (CrestMetres + SagMetres) * Half);
        }

        public double LengthMetres { get; }

        public double HeightAt(double fromTheCrownMetres)
        {
            var distance = Math.Min(Math.Abs(fromTheCrownMetres), LengthMetres);
            var isOnTheCrest = distance <= CrestMetres;
            if (isOnTheCrest) return BridgeForm.CrownMetres - gradient * distance * distance * Half / CrestMetres;
            var toTheFoot = LengthMetres - distance;
            var isInTheSag = toTheFoot <= SagMetres;
            if (isInTheSag) return footMetres + gradient * toTheFoot * toTheFoot * Half / SagMetres;
            return BridgeForm.CrownMetres - gradient * (distance - CrestMetres * Half);
        }
    }
}
