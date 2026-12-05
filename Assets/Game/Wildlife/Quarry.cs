using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Wildlife
{
    public sealed class Quarry
    {
        private readonly Roaming roaming;
        private readonly Calling calling;
        private readonly Alarm alarm = new Alarm();
        private readonly Wariness wariness = new Wariness();

        public Quarry(QuarryKind kind, Roaming roaming, Calling calling)
        {
            Kind = kind;
            this.roaming = roaming;
            this.calling = calling;
        }

        public QuarryKind Kind { get; }
        public bool IsAlive { get; private set; } = true;
        public WorldPoint Position => roaming.Position;
        public double Bearing => roaming.Bearing;
        public bool IsMoving => IsAlive && roaming.IsMoving;
        public bool IsCalling => IsAlive && calling.IsCalling;
        public double Wariness => wariness.Share;
        public double BodyRadiusMetres => QuarryHabits.Of(Kind).BodyRadiusMetres;

        public void Live(double seconds, Random random)
        {
            if (!IsAlive) return;
            wariness.Ease(seconds);
            var wasAtRest = !roaming.IsMoving;
            roaming.Work(seconds, random);
            calling.Work(seconds, random);
            var hasJustSettled = !wasAtRest && !roaming.IsMoving;
            if (hasJustSettled) roaming.Fidget(wariness.Share);
            if (alarm.IsDueAfter(seconds)) Flush(alarm.Danger, random);
        }

        public void Hear(WorldPoint shot, Random random)
        {
            if (!IsAlive) return;
            var heardAfterSeconds = Alarm.HeardAfterSeconds(shot, Position);
            alarm.Raise(shot, heardAfterSeconds + wariness.StartSeconds(random));
        }

        public void Flush(WorldPoint danger, Random random)
        {
            if (!IsAlive) return;
            wariness.Alarm();
            roaming.Flee(danger, random);
            calling.Alarm(random);
        }

        public void Kill()
        {
            IsAlive = false;
        }
    }
}
