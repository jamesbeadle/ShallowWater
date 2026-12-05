namespace ShallowWater.Game.Boat
{
    public readonly struct EngineState
    {
        public EngineState(double turns, bool isStopped)
        {
            Turns = turns;
            IsStopped = isStopped;
        }

        public double Turns { get; }
        public bool IsStopped { get; }
    }
}
