namespace ShallowWater.Game.Guns
{
    public sealed class Round
    {
        private const double Half = 0.5;
        private const double GasLeavesFasterThanTheBullet = 1.75;

        public Round(string calibre, double bulletKilograms, double chargeKilograms, double muzzleMetresPerSecond, double dragPerMetre)
        {
            Calibre = calibre;
            BulletKilograms = bulletKilograms;
            ChargeKilograms = chargeKilograms;
            MuzzleMetresPerSecond = muzzleMetresPerSecond;
            DragPerMetre = dragPerMetre;
        }

        public string Calibre { get; }
        public double BulletKilograms { get; }
        public double ChargeKilograms { get; }
        public double MuzzleMetresPerSecond { get; }
        public double DragPerMetre { get; }
        public double MuzzleEnergyJoules => Half * BulletKilograms * MuzzleMetresPerSecond * MuzzleMetresPerSecond;
        public double RecoilKilogramMetresPerSecond => (BulletKilograms + ChargeKilograms * GasLeavesFasterThanTheBullet) * MuzzleMetresPerSecond;
    }
}
