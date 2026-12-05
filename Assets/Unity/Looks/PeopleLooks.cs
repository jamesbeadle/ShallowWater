using UnityEngine;

namespace ShallowWater.Unity.Looks
{
    public static class PeopleLooks
    {
        private const float Sooted = 0.25f;
        private const float WornIn = 0.15f;
        private const float Clean = 0;

        public static Material Coat() => ClothLook.Worn(PeoplePalette.Coat, Weave.Melton, Sooted);
        public static Material Trousers() => ClothLook.Worn(PeoplePalette.Trousers, Weave.Corduroy, Sooted);
        public static Material Shirt() => ClothLook.Worn(PeoplePalette.Shirt, Weave.Flannel, WornIn);
        public static Material Buttons() => WeatheredLook.Aboard(PeoplePalette.Buttons, Weathering.Leather, Clean);
        public static Material Scarf() => ClothLook.Worn(PeoplePalette.Scarf, Weave.Knitted, WornIn);
        public static Material Skin() => WeatheredLook.Aboard(PeoplePalette.Skin, Weathering.Complexion, Clean);
        public static Material Stubble() => WeatheredLook.Aboard(PeoplePalette.Stubble, Weathering.Cloth, Clean);
        public static Material Hair() => WeatheredLook.Aboard(PeoplePalette.Hair, Weathering.Cloth, Clean);
        public static Material Eyes() => WeatheredLook.Aboard(PeoplePalette.Eyes, Weathering.Glass, Clean);
        public static Material Cap() => ClothLook.Worn(PeoplePalette.Cap, Weave.Herringbone, Sooted);
        public static Material Lips() => WeatheredLook.Aboard(PeoplePalette.Lips, Weathering.Complexion, Clean);
        public static Material EyeWhites() => WeatheredLook.Aboard(PeoplePalette.EyeWhites, Weathering.Glass, Clean);
        public static Material GreyHair() => WeatheredLook.Aboard(PeoplePalette.GreyHair, Weathering.Cloth, Clean);
        public static Material BootSoles() => WeatheredLook.Aboard(PeoplePalette.BootSoles, Weathering.Leather, Sooted);
        public static Material Laces() => WeatheredLook.Aboard(PeoplePalette.Laces, Weathering.Cloth, WornIn);
        public static Material Boots() => WeatheredLook.Aboard(PeoplePalette.Boots, Weathering.Leather, WornIn);
    }
}
