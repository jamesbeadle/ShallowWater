using System;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Trapped;
using ShallowWater.Unity.Helm;
using UnityEngine;

namespace ShallowWater.Unity.Trapped
{
    public sealed class Ranging : MonoBehaviour
    {
        private const float RollDegrees = 0.4f;
        private const float RollPeriodSeconds = 4.7f;
        private const float HeaveMetres = 0.012f;
        private const float HeavePeriodSeconds = 3.9f;
        private const float RockDegreesPerMetrePerSecond = 5f;
        private const float LongestStepSeconds = 0.1f;
        private const float SecondsApartPerMetre = 0.37f;
        private const float RelayTheLinesAfterMetres = 0.003f;
        private const float FullTurnRadians = 2 * Mathf.PI;
        private const float Level = 0;
        private const int TheModel = 0;

        private MooredBoat boat;
        private BoatController passing;
        private Action relayTheLines;
        private Transform model;
        private float apartSeconds;
        private float linesLaidAtMetres;

        public void Tend(MooredBoat mooredBoat, BoatController passingHelm, Action relayHerLines)
        {
            boat = mooredBoat;
            passing = passingHelm;
            relayTheLines = relayHerLines;
            model = transform.GetChild(TheModel);
            Place();
            var berth = transform.position;
            apartSeconds = berth.x * SecondsApartPerMetre;
            relayTheLines();
        }

        private void Update()
        {
            if (boat == null) return;
            boat.Range(Mathf.Min(Time.deltaTime, LongestStepSeconds), passing.Motion);
            Ride();
            var ranged = (float)boat.RangedMetres;
            var hasRanged = Mathf.Abs(ranged - linesLaidAtMetres) > RelayTheLinesAfterMetres;
            if (!hasRanged) return;
            Place();
            relayTheLines();
            linesLaidAtMetres = ranged;
        }

        private void Place()
        {
            var hull = boat.Hull;
            var position = hull.Position;
            transform.position = new Vector3((float)position.East, (float)Heights.WaterMetres, (float)position.North);
            transform.rotation = Quaternion.Euler(Level, (float)hull.Bearing * Mathf.Rad2Deg, Level);
        }

        private void Ride()
        {
            var time = Time.time + apartSeconds;
            var rocked = (float)boat.RangingMetresPerSecond * RockDegreesPerMetrePerSecond;
            var roll = Swing(time, RollPeriodSeconds) * RollDegrees + rocked;
            model.localRotation = Quaternion.Euler(Level, Level, roll);
            model.localPosition = Vector3.up * (Swing(time, HeavePeriodSeconds) * HeaveMetres);
        }

        private static float Swing(float time, float periodSeconds)
        {
            return Mathf.Sin(time * FullTurnRadians / periodSeconds);
        }
    }
}
