using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Bridges
{
    public sealed class BridgeNeck
    {
        private const double StationSpacingMetres = 1;
        private const double WellAboveMetres = 200;
        private const double MidChannel = 0;
        private const int FirstStation = 0;

        private readonly CanalPound pound;
        private readonly Span reach;
        private readonly List<NeckSection> sections;
        private readonly bool isPaved;

        public BridgeNeck(CanalPound pound, ChannelNeck neck, bool isPaved)
        {
            this.pound = pound;
            this.isPaved = isPaved;
            var hole = neck.Reach;
            reach = new Span(Math.Max(hole.From, MidChannel), Math.Min(hole.To, pound.LengthMetres));
            var steps = (int)Math.Ceiling(reach.Length / StationSpacingMetres);
            var alongs = Enumerable.Range(FirstStation, steps + 1).Select(step => reach.From + reach.Length * step / steps);
            sections = alongs.Select(along => new NeckSection(neck, along, isPaved)).ToList();
        }

        public Span Reach => reach;

        public void Dig(SurfaceShapes surfaces)
        {
            var bands = NeckSection.Bands(isPaved);
            for (var band = 0; band < bands.Count; band++) surfaces.Add(bands[band], Band(band, bands[band] == Surface.Water));
        }

        public WorldPoint At(double along, Kerb kerb)
        {
            var place = pound.GroundPointAt(new WaterPosition(along, kerb.AcrossMetres));
            return new WorldPoint(place.East, kerb.HeightMetres, place.North);
        }

        private Shape Band(int band, bool isWater)
        {
            var rows = new List<IReadOnlyList<WorldPoint>>();
            var places = new List<IReadOnlyList<SurfacePlace>>();
            foreach (var section in sections)
            {
                var kerbs = section.Kerbs;
                rows.Add(new[] { At(section.Along, kerbs[band]), At(section.Along, kerbs[band + 1]) });
                places.Add(isWater ? BankToBank(section.Along) : Across(section.Along, kerbs[band], kerbs[band + 1]));
            }
            return Loft.Over(rows, places, At(reach.From, new Kerb(MidChannel, WellAboveMetres)));
        }

        private IReadOnlyList<SurfacePlace> BankToBank(double along)
        {
            var fromTheStart = along - reach.From;
            var bank = PoundLimits.ChannelHalfWidthMetres;
            return new[] { new SurfacePlace(fromTheStart, -bank), new SurfacePlace(fromTheStart, bank) };
        }

        private static IReadOnlyList<SurfacePlace> Across(double along, Kerb left, Kerb right)
        {
            return new[] { new SurfacePlace(along, left.AcrossMetres), new SurfacePlace(along, right.AcrossMetres) };
        }
    }
}
