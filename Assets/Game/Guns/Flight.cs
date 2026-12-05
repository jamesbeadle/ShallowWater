using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Guns
{
    public readonly struct Flight
    {
        private const double AtTheStart = 0;

        public Flight(WorldPoint from, WorldPoint to)
        {
            From = from;
            To = to;
        }

        public WorldPoint From { get; }
        public WorldPoint To { get; }
        public Offset Stretch => Offset.Between(From, To);
        public double LengthMetres => Stretch.Length;

        public double AlongTo(WorldPoint point)
        {
            var length = LengthMetres;
            if (length <= AtTheStart) return AtTheStart;
            var along = Offset.Between(From, point).Dot(Stretch) / length;
            return Math.Max(AtTheStart, Math.Min(length, along));
        }

        public double MissMetres(WorldPoint point)
        {
            var nearest = Reaching(AlongTo(point));
            return Offset.Between(nearest.To, point).Length;
        }

        public Flight Reaching(double alongMetres)
        {
            var length = LengthMetres;
            if (length <= AtTheStart) return this;
            var reached = Stretch * (alongMetres / length);
            return new Flight(From, reached.From(From));
        }
    }
}
