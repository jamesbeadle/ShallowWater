using ShallowWater.Game.People;
using ShallowWater.Unity.Helm;
using ShallowWater.Unity.Map;
using UnityEngine;

namespace ShallowWater.Unity.Player
{
    public sealed class HelmStand
    {
        private readonly FigureModel figure;
        private readonly Transform deck;
        private readonly BoatController boat;

        public HelmStand(FigureModel model, Transform boatDeck, BoatController helm)
        {
            figure = model;
            deck = boatDeck;
            boat = helm;
        }

        public void Take()
        {
            var askew = figure.Root;
            askew.SetParent(deck, false);
            askew.localPosition = WorldVectors.Of(HelmStance.Feet);
            askew.localRotation = Quaternion.identity;
            boat.TakeTheHelm();
            Hold();
        }

        public void Hold()
        {
            var holding = TillerHold.At(boat.RudderShare, Time.time);
            figure.Pose(holding);
        }
    }
}
