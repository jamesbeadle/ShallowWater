using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public sealed class JoinedWater
    {
        private const double MeetsWithinMetres = 2;

        private JoinedWater(Watercourse traced, Watercourse shortened, IReadOnlyList<Meeting> meetings)
        {
            Traced = traced;
            Shortened = shortened;
            Meetings = meetings;
        }

        public Watercourse Traced { get; }
        public Watercourse Shortened { get; }
        public IReadOnlyList<Meeting> Meetings { get; }
        public bool IsDrawable => Shortened.IsDrawable;

        public static JoinedWater Of(Watercourse traced, IReadOnlyList<Watercourse> all)
        {
            var line = traced.Line;
            var others = all.Where(other => other != traced).ToList();
            var meetings = new List<Meeting>();
            line = Meet(line, others, true, meetings);
            line = Meet(line, others, false, meetings);
            return new JoinedWater(traced, traced.Along(line), meetings);
        }

        public IEnumerable<Arrival> ArrivalsAt(Watercourse joined)
        {
            var arriving = Meetings.Where(meeting => meeting.Joined == joined);
            return arriving.Select(meeting => new Arrival(meeting.Place, Shortened.ReachMetres));
        }

        private static GroundLine Meet(GroundLine line, List<Watercourse> others, bool isAtTheMouth, List<Meeting> meetings)
        {
            var end = isAtTheMouth ? line.Start : line.End;
            var joined = others.FirstOrDefault(other => IsMeeting(other, end));
            var joinsNothing = joined == null;
            if (joinsNothing) return line;
            var shortened = Shortening.ClearOf(line, joined, isAtTheMouth);
            meetings.Add(new Meeting(joined, isAtTheMouth, isAtTheMouth ? shortened.Start : shortened.End));
            return shortened;
        }

        private static bool IsMeeting(Watercourse other, GroundPoint end)
        {
            var line = other.Line;
            return line.DistanceTo(end) < MeetsWithinMetres;
        }
    }
}
