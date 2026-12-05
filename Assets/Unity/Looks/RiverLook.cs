using UnityEngine;

namespace ShallowWater.Unity.Looks
{
    public static class RiverLook
    {
        private const float TameMetresPerSecond = 0.35f;
        private const float BrookMetresPerSecond = 0.5f;
        private const float TameHalfWidthMetres = 10f;
        private const float BrookHalfWidthMetres = 1.4f;
        private const float TameScum = 0.05f;
        private const float NoScum = 0;
        private static readonly int Deep = Shader.PropertyToID("_Deep");
        private static readonly int Shallow = Shader.PropertyToID("_Shallow");
        private static readonly int BankReflection = Shader.PropertyToID("_BankReflection");
        private static readonly int Leaves = Shader.PropertyToID("_Leaves");
        private static readonly int Scum = Shader.PropertyToID("_Scum");
        private static readonly int ScumAmount = Shader.PropertyToID("_ScumAmount");
        private static readonly int HalfWidth = Shader.PropertyToID("_HalfWidth");
        private static readonly int Flow = Shader.PropertyToID("_Flow");

        public static Material Tame()
        {
            var material = Of(RiverPalette.TameDeep, RiverPalette.TameSilt);
            material.SetFloat(HalfWidth, TameHalfWidthMetres);
            material.SetFloat(Flow, TameMetresPerSecond);
            material.SetFloat(ScumAmount, TameScum);
            return material;
        }

        public static Material Brook()
        {
            var material = Of(RiverPalette.BrookDeep, RiverPalette.BrookGravel);
            material.SetFloat(HalfWidth, BrookHalfWidthMetres);
            material.SetFloat(Flow, BrookMetresPerSecond);
            material.SetFloat(ScumAmount, NoScum);
            return material;
        }

        private static Material Of(Color deep, Color shallow)
        {
            var material = LookShaders.Made(LookShaders.River);
            material.SetColor(Deep, deep);
            material.SetColor(Shallow, shallow);
            material.SetColor(BankReflection, RiverPalette.BanksInTheWater);
            material.SetColor(Leaves, RiverPalette.FallenLeaves);
            material.SetColor(Scum, RiverPalette.TameScum);
            return material;
        }
    }
}
