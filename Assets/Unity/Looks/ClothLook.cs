using UnityEngine;

namespace ShallowWater.Unity.Looks
{
    public static class ClothLook
    {
        private static readonly int ThreadMetres = Shader.PropertyToID("_ThreadMetres");
        private static readonly int WeaveLean = Shader.PropertyToID("_WeaveLean");
        private static readonly int WeaveBand = Shader.PropertyToID("_WeaveBand");
        private static readonly int WeaveAmount = Shader.PropertyToID("_WeaveAmount");
        private static readonly int WeaveRelief = Shader.PropertyToID("_WeaveRelief");
        private static readonly int Nap = Shader.PropertyToID("_Nap");

        public static Material Worn(Tones tones, Weave weave, float soot)
        {
            var cloth = LookShaders.Made(LookShaders.Cloth);
            cloth.CopyPropertiesFromMaterial(WeatheredLook.Aboard(tones, Weathering.Cloth, soot));
            cloth.SetFloat(ThreadMetres, weave.ThreadMetres);
            cloth.SetFloat(WeaveLean, weave.Lean);
            cloth.SetFloat(WeaveBand, weave.RibsToABand);
            cloth.SetFloat(WeaveAmount, weave.Amount);
            cloth.SetFloat(WeaveRelief, weave.ReliefMetres);
            cloth.SetFloat(Nap, weave.Nap);
            cloth.enableInstancing = true;
            return cloth;
        }
    }
}
