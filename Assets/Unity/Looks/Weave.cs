namespace ShallowWater.Unity.Looks
{
    public readonly struct Weave
    {
        private const float Upright = 0;
        private const float Diagonal = 1;
        private const float Unbroken = 0;

        public static readonly Weave Melton = new Weave(0.0016f, Diagonal, Unbroken, 0.18f, 0.0002f, 0.45f);
        public static readonly Weave Serge = new Weave(0.002f, Diagonal, Unbroken, 0.3f, 0.0003f, 0.25f);
        public static readonly Weave Herringbone = new Weave(0.0022f, Diagonal, 6f, 0.45f, 0.0004f, 0.35f);
        public static readonly Weave Corduroy = new Weave(0.0042f, Upright, Unbroken, 0.55f, 0.0012f, 0.4f);
        public static readonly Weave Flannel = new Weave(0.0011f, Upright, Unbroken, 0.15f, 0.0001f, 0.3f);
        public static readonly Weave Knitted = new Weave(0.0045f, Diagonal, 1f, 0.5f, 0.0012f, 0.5f);

        private Weave(float threadMetres, float lean, float ribsToABand, float amount, float reliefMetres, float nap)
        {
            ThreadMetres = threadMetres;
            Lean = lean;
            RibsToABand = ribsToABand;
            Amount = amount;
            ReliefMetres = reliefMetres;
            Nap = nap;
        }

        public float ThreadMetres { get; }
        public float Lean { get; }
        public float RibsToABand { get; }
        public float Amount { get; }
        public float ReliefMetres { get; }
        public float Nap { get; }
    }
}
