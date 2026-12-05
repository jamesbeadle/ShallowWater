using System;
using System.Collections.Generic;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Walking
{
    public static class Sidestep
    {
        private const double FinestTurnRadians = Math.PI / 12;
        private const int Turns = 4;
        private const double TheOtherWay = -1;

        public static IEnumerable<GroundPoint> Ways(GroundPoint step)
        {
            yield return step;
            for (var turn = 1; turn <= Turns; turn++)
            {
                yield return Glancing(step, turn * FinestTurnRadians);
                yield return Glancing(step, turn * FinestTurnRadians * TheOtherWay);
            }
        }

        private static GroundPoint Glancing(GroundPoint step, double turnRadians)
        {
            var along = GroundPoint.Facing(step.Bearing + turnRadians);
            return along * (step.Length * Math.Cos(turnRadians));
        }
    }
}
