namespace ShallowWater.Game.Railways
{
    public readonly struct Overbridge
    {
        public Overbridge(Crossing crossing)
        {
            var reach = crossing.Reach;
            Near = new ArcadeEdge(reach.From, crossing.Skew);
            Far = new ArcadeEdge(reach.To, crossing.Skew);
            Along = crossing.Along;
        }

        public ArcadeEdge Near { get; }
        public ArcadeEdge Far { get; }
        public double Along { get; }
    }
}
