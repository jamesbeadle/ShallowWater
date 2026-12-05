using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Woods
{
    public readonly struct Tree
    {
        public GroundPoint Position { get; }
        public double Scale { get; }
        public double TurnRadians { get; }
        public int Form { get; }
        public double FootMetres { get; }
        public double East => Position.East;
        public double North => Position.North;

        public Tree(GroundPoint position, double scale, double turnRadians, int form)
            : this(position, scale, turnRadians, form, Heights.GroundMetres)
        {
        }

        private Tree(GroundPoint position, double scale, double turnRadians, int form, double footMetres)
        {
            Position = position;
            Scale = scale;
            TurnRadians = turnRadians;
            Form = form;
            FootMetres = footMetres;
        }

        public Tree StandingAt(double footMetres)
        {
            return new Tree(Position, Scale, TurnRadians, Form, footMetres);
        }
    }
}
