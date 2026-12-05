using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public sealed class BodyForm
    {
        private const double OnTheSkin = 0;
        private readonly IReadOnlyList<BodySection> sections;
        private readonly IReadOnlyList<Swelling> swellings;

        public BodyForm(IReadOnlyList<BodySection> sections, params Swelling[] swellings)
        {
            this.sections = sections;
            this.swellings = swellings;
        }

        public double BottomMetres => sections[0].HeightMetres;
        public double TopMetres => sections[sections.Count - 1].HeightMetres;

        public double RadiusAt(double heightMetres, double around)
        {
            var section = SectionAt(heightMetres);
            var swollen = swellings.Sum(swelling => swelling.At(heightMetres, around));
            return section.RadiusTowards(around) + swollen;
        }

        public WorldPoint PlaceAt(double heightMetres, double around, double proudMetres)
        {
            var radius = RadiusAt(heightMetres, around) + proudMetres;
            return new WorldPoint(radius * Math.Cos(around), heightMetres, radius * Math.Sin(around));
        }

        public Shape Skin(WorldPoint foot, int sides, int rings)
        {
            return Layer(foot, Turn.Whole(sides), new BodyReach(BottomMetres, TopMetres, rings), OnTheSkin);
        }

        public Shape Layer(WorldPoint foot, Turn turn, BodyReach reach, double proudMetres)
        {
            var heights = Enumerable.Range(0, reach.Rings + 1).Select(reach.HeightOf).ToArray();
            return Sculpt.Rings(foot, heights, turn, (ring, around) => Math.Max(OnTheSkin, RadiusAt(heights[ring], around) + proudMetres));
        }

        private BodySection SectionAt(double heightMetres)
        {
            var below = Enumerable.Range(0, sections.Count - 1).LastOrDefault(section => sections[section].HeightMetres <= heightMetres);
            var front = Eased(section => section.FrontMetres, below, heightMetres);
            var side = Eased(section => section.SideMetres, below, heightMetres);
            var back = Eased(section => section.BackMetres, below, heightMetres);
            return new BodySection(heightMetres, front, side, back);
        }

        private double Eased(Func<BodySection, double> radiusOf, int below, double heightMetres)
        {
            var lower = sections[below];
            var upper = sections[below + 1];
            var rise = upper.HeightMetres - lower.HeightMetres;
            var along = Math.Clamp((heightMetres - lower.HeightMetres) / rise, 0, 1);
            return Hermite.Between(radiusOf(lower), radiusOf(upper), SlopeAt(radiusOf, below) * rise, SlopeAt(radiusOf, below + 1) * rise, along);
        }

        private double SlopeAt(Func<BodySection, double> radiusOf, int section)
        {
            var before = sections[Math.Max(section - 1, 0)];
            var after = sections[Math.Min(section + 1, sections.Count - 1)];
            return (radiusOf(after) - radiusOf(before)) / (after.HeightMetres - before.HeightMetres);
        }
    }
}
