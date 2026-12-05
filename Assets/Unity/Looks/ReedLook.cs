using UnityEngine;

namespace ShallowWater.Unity.Looks
{
    public static class ReedLook
    {
        private static readonly int Head = Shader.PropertyToID("_Head");
        private static readonly int StillGreen = Shader.PropertyToID("_StillGreen");
        private static readonly int Plant = Shader.PropertyToID("_Plant");
        private const float Reed = 0;
        private const float ReedmacePlant = 1;
        private const float SedgePlant = 2;
        private const float RushPlant = 3;
        private const float ReedsStillGreen = 0.3f;
        private const float ReedmaceStillGreen = 0.45f;
        private const float SedgeStillGreen = 0.75f;
        private const float RushStillGreen = 0.85f;

        public static Material Reeds()
        {
            return Made(MarginPalette.Reeds, Reed, ReedsStillGreen);
        }

        public static Material Reedmace()
        {
            return Made(MarginPalette.Reedmace, ReedmacePlant, ReedmaceStillGreen);
        }

        public static Material Sedge()
        {
            return Made(MarginPalette.Sedge, SedgePlant, SedgeStillGreen);
        }

        public static Material Rush()
        {
            return Made(MarginPalette.Rush, RushPlant, RushStillGreen);
        }

        private static Material Made(Tones tones, float plant, float stillGreen)
        {
            var material = LookShaders.Made(LookShaders.Reeds);
            material.SetColor(LookProperties.Colour, tones.Main);
            material.SetColor(LookProperties.Worn, tones.Worn);
            material.SetColor(Head, tones.Accent);
            material.SetFloat(Plant, plant);
            material.SetFloat(StillGreen, stillGreen);
            return material;
        }
    }
}
