using UnityEngine;

namespace ShallowWater.Unity.World
{
    public sealed class TrailedPivot
    {
        private const float CatchUpPerSecond = 10f;
        private const int FramesBeforeItIsStale = 1;

        private Vector3 place;
        private int trailedInFrame = int.MinValue;

        public Vector3 Towards(Vector3 pivot)
        {
            var isStale = Time.frameCount - trailedInFrame > FramesBeforeItIsStale;
            var caughtUp = isStale ? 1f : 1 - Mathf.Exp(-CatchUpPerSecond * Time.deltaTime);
            place = Vector3.Lerp(place, pivot, caughtUp);
            trailedInFrame = Time.frameCount;
            return place;
        }
    }
}
