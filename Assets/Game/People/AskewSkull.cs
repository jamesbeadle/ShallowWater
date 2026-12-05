using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class AskewSkull
    {
        public const double FaceForward = Math.PI / 2;
        private const int Sides = 36;
        private const int Rings = 48;

        public static readonly BodyForm Form = new BodyForm(new[]
        {
            new BodySection(-0.05, 0.056, 0.056, 0.056), new BodySection(0, 0.058, 0.057, 0.058), new BodySection(0.03, 0.06, 0.058, 0.06),
            new BodySection(0.045, 0.078, 0.062, 0.062), new BodySection(0.06, 0.096, 0.066, 0.064), new BodySection(0.08, 0.1, 0.07, 0.068),
            new BodySection(0.1, 0.1, 0.074, 0.074), new BodySection(0.12, 0.098, 0.076, 0.08), new BodySection(0.14, 0.096, 0.0765, 0.086),
            new BodySection(0.155, 0.094, 0.077, 0.09), new BodySection(0.172, 0.102, 0.077, 0.093), new BodySection(0.2, 0.103, 0.077, 0.095),
            new BodySection(0.225, 0.098, 0.075, 0.093), new BodySection(0.245, 0.078, 0.062, 0.076), new BodySection(0.256, 0.05, 0.042, 0.05),
            new BodySection(0.262, 0, 0, 0)
        }, SkullRelief.Swellings);

        private static readonly WorldPoint Neck = new WorldPoint(0, 0, 0);

        public static Shape Skin()
        {
            return Form.Skin(Neck, Sides, Rings);
        }
    }
}
