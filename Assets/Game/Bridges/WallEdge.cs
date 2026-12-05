using System;

namespace ShallowWater.Game.Bridges
{
    public readonly struct WallEdge
    {
        private readonly Func<double, double> heightAt;
        private readonly double raisedMetres;

        public WallEdge(double beyondTheDeckEdgeMetres, Func<double, double> heightAt) : this(beyondTheDeckEdgeMetres, heightAt, 0)
        {
        }

        private WallEdge(double beyondTheDeckEdgeMetres, Func<double, double> heightAt, double raisedMetres)
        {
            BeyondTheDeckEdgeMetres = beyondTheDeckEdgeMetres;
            this.heightAt = heightAt;
            this.raisedMetres = raisedMetres;
        }

        public double BeyondTheDeckEdgeMetres { get; }

        public double HeightAt(double fromTheCrownMetres)
        {
            return heightAt(fromTheCrownMetres) + raisedMetres;
        }

        public WallEdge Raised(double metres)
        {
            return new WallEdge(BeyondTheDeckEdgeMetres, heightAt, raisedMetres + metres);
        }
    }
}
