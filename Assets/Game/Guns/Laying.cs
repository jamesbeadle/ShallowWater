using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Guns
{
    public sealed class Laying
    {
        private readonly Round round;
        private readonly double sightsAboveTheBoreMetres;
        private readonly double elevationRadians;
        private readonly double carryMetres;

        public Laying(Round round, double sightsAboveTheBoreMetres, double zeroMetres, double carryMetres)
        {
            this.round = round;
            this.sightsAboveTheBoreMetres = sightsAboveTheBoreMetres;
            this.carryMetres = carryMetres;
            ZeroMetres = zeroMetres;
            elevationRadians = Zero.ElevationRadians(round, sightsAboveTheBoreMetres, zeroMetres);
        }

        public double ZeroMetres { get; }

        public Bullet Fired(WorldPoint eye, Offset sightLine)
        {
            var along = sightLine.Normalised;
            var above = AboveTheSightLine(along);
            var muzzle = (above * -sightsAboveTheBoreMetres).From(eye);
            var bore = along * Math.Cos(elevationRadians) + above * Math.Sin(elevationRadians);
            return new Bullet(round, muzzle, bore, carryMetres);
        }

        private static Offset AboveTheSightLine(Offset along)
        {
            var upright = Offset.Up - along * Offset.Up.Dot(along);
            return upright.Normalised;
        }
    }
}
