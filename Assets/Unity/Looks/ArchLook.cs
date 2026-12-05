using ShallowWater.Game.Bridges;
using UnityEngine;

namespace ShallowWater.Unity.Looks
{
    public static class ArchLook
    {
        private const float Yes = 1;
        private const float No = 0;
        private static readonly int Soot = Shader.PropertyToID("_Soot");
        private static readonly int Damp = Shader.PropertyToID("_Damp");
        private static readonly int Lime = Shader.PropertyToID("_Lime");
        private static readonly int IsSoffit = Shader.PropertyToID("_IsSoffit");
        private static readonly int ArcLength = Shader.PropertyToID("_ArcLength");

        public static Material Ring()
        {
            return Bricks(BuildingPalette.RubbedBrick, No);
        }

        public static Material Soffit()
        {
            return Bricks(BuildingPalette.BrickFace, Yes);
        }

        private static Material Bricks(Color face, float isSoffit)
        {
            var material = LookShaders.Made(LookShaders.Arch);
            var brick = BuildingPalette.Brick;
            var bank = CountryPalette.Bank;
            material.SetColor(LookProperties.Colour, face);
            material.SetColor(LookProperties.Variation, brick.Worn);
            material.SetColor(LookProperties.Mortar, brick.Accent);
            material.SetColor(Soot, BuildingPalette.Soot);
            material.SetColor(Damp, bank.Accent);
            material.SetColor(Lime, BuildingPalette.Limewash);
            material.SetFloat(IsSoffit, isSoffit);
            material.SetFloat(ArcLength, (float)ArchCurve.LengthMetres);
            return material;
        }
    }
}
