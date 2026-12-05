using System;
using System.Collections.Generic;
using ShallowWater.Game.Shapes;
using UnityEngine;

namespace ShallowWater.Unity.Looks
{
    public static class SurfaceLooks
    {
        private const float WornIn = 0.15f;
        private const float Clean = 0;

        private static readonly Dictionary<Surface, Func<Material>> BySurface = new Dictionary<Surface, Func<Material>>
        {
            { Surface.Water, WaterLook.Canal },
            { Surface.River, RiverLook.Tame },
            { Surface.Brook, RiverLook.Brook },
            { Surface.RiverShoal, () => WeatheredLook.Of(RiverPalette.Shoal, Weathering.Gravel) },
            { Surface.Grass, () => WeatheredLook.Of(CountryPalette.Grass, Weathering.Turf) },
            { Surface.Bank, () => WeatheredLook.Of(CountryPalette.Bank, Weathering.Mud) },
            { Surface.Towpath, () => WeatheredLook.Of(CountryPalette.Towpath, Weathering.Dirt) },
            { Surface.PavedTowpath, () => StoneLook.Of(StonePalette.Paviors, StoneLook.PaviorMetres) },
            { Surface.Coping, () => StoneLook.Of(StonePalette.Coping, StoneLook.CopingMetres) },
            { Surface.Kerb, () => StoneLook.Of(StonePalette.Kerb, StoneLook.KerbMetres) },
            { Surface.Pavement, () => StoneLook.Of(StonePalette.Flagstones, StoneLook.FlagstoneMetres) },
            { Surface.Bollard, () => WeatheredLook.Of(BuildingPalette.Iron, Weathering.CastIron) },
            { Surface.Iron, () => WeatheredLook.Of(BuildingPalette.Iron, Weathering.CastIron) },
            { Surface.Railway, RailwayLook.Track },
            { Surface.MainRoad, () => WeatheredLook.Of(RoadPalette.MainRoad, Weathering.Tar) },
            { Surface.Road, () => WeatheredLook.Of(RoadPalette.Road, Weathering.Tar) },
            { Surface.Lane, () => WeatheredLook.Of(RoadPalette.Lane, Weathering.Gravel) },
            { Surface.RoadLine, () => WeatheredLook.Of(RoadPalette.RoadLine, Weathering.Enamel) },
            { Surface.Hedge, () => HedgeLook.Of(CountryPalette.Hedge, HedgeLook.Haws) },
            { Surface.GardenHedge, () => HedgeLook.Of(CountryPalette.GardenHedge, HedgeLook.NoBerries) },
            { Surface.TelegraphPole, () => WeatheredLook.Of(RoadPalette.TelegraphPole, Weathering.Timber) },
            { Surface.Wall, BrickLook.Walls },
            { Surface.Limewash, BrickLook.Limewashed },
            { Surface.Brickwork, BrickLook.Plain },
            { Surface.Voussoirs, BrickLook.Arches },
            { Surface.ArchRing, ArchLook.Ring },
            { Surface.ArchSoffit, ArchLook.Soffit },
            { Surface.Dressing, () => StoneLook.Of(StonePalette.Dressing, StoneLook.DressingMetres) },
            { Surface.Window, JoineryLook.Windows },
            { Surface.Door, JoineryLook.Doors },
            { Surface.Roof, () => SlateLook.Of(BuildingPalette.Slate, RoofCourses.Slates) },
            { Surface.RoofTiles, () => SlateLook.Of(BuildingPalette.ClayTiles, RoofCourses.PlainTiles) },
            { Surface.RidgeTiles, () => WeatheredLook.Of(BuildingPalette.RidgeTiles, Weathering.Terracotta) },
            { Surface.ChimneyPot, () => WeatheredLook.Of(BuildingPalette.ChimneyPot, Weathering.Terracotta) },
            { Surface.Timber, () => WeatheredLook.Of(BuildingPalette.Timber, Weathering.Timber) },
            { Surface.WhiteLead, () => WeatheredLook.Of(BuildingPalette.WhiteLead, Weathering.Enamel) },
            { Surface.SignBoard, () => WeatheredLook.Of(BuildingPalette.SignBoard, Weathering.Timber) },
            { Surface.SignBlack, () => WeatheredLook.Of(BuildingPalette.SignBlack, Weathering.Enamel) },
            { Surface.SignCream, () => WeatheredLook.Of(BuildingPalette.SignCream, Weathering.Enamel) },
            { Surface.SignGold, () => WeatheredLook.Of(BuildingPalette.SignGold, Weathering.Enamel) },
            { Surface.SignRed, () => WeatheredLook.Of(BuildingPalette.SignRed, Weathering.Enamel) },
            { Surface.SignGreen, () => WeatheredLook.Of(BuildingPalette.SignGreen, Weathering.Enamel) },
            { Surface.SignBlue, () => WeatheredLook.Of(BuildingPalette.SignBlue, Weathering.Enamel) },
            { Surface.Hull, HullLook.Plates },
            { Surface.RubbingStrake, () => WeatheredLook.Aboard(BoatPalette.Strakes, Weathering.Tarred, BoatSoot.Light) },
            { Surface.Deck, () => WeatheredLook.Aboard(BoatPalette.Deck, Weathering.Timber, BoatSoot.Heavy) },
            { Surface.Cabin, PaintworkLook.CabinSides },
            { Surface.PlainCabin, PaintworkLook.PlainCabinSides },
            { Surface.BackDoors, PaintworkLook.BackDoors },
            { Surface.CabinRoof, () => WeatheredLook.Aboard(BoatPalette.CabinRoof, Weathering.Gloss, BoatSoot.Heavy) },
            { Surface.Cloths, () => WeatheredLook.Aboard(BoatPalette.Cloths, Weathering.Tarpaulin, BoatSoot.Light) },
            { Surface.Cratch, PaintworkLook.Diamonds },
            { Surface.Can, PaintworkLook.Cans },
            { Surface.Brass, () => WeatheredLook.Aboard(BoatPalette.Brass, Weathering.Tarnished, BoatSoot.Light) },
            { Surface.BoatIron, () => WeatheredLook.Aboard(BoatPalette.Iron, Weathering.CastIron, BoatSoot.Light) },
            { Surface.LampGlass, () => WeatheredLook.Aboard(BoatPalette.LampGlass, Weathering.Glass, BoatSoot.Light) },
            { Surface.Rope, RopeLook.Cotton },
            { Surface.TarredRope, RopeLook.TarredHemp },
            { Surface.HorseTail, RopeLook.HorseHair },
            { Surface.Coat, PeopleLooks.Coat },
            { Surface.Trousers, PeopleLooks.Trousers },
            { Surface.Shirt, PeopleLooks.Shirt },
            { Surface.Scarf, PeopleLooks.Scarf },
            { Surface.Buttons, PeopleLooks.Buttons },
            { Surface.Skin, PeopleLooks.Skin },
            { Surface.Stubble, PeopleLooks.Stubble },
            { Surface.Hair, PeopleLooks.Hair },
            { Surface.Eyes, PeopleLooks.Eyes },
            { Surface.Cap, PeopleLooks.Cap },
            { Surface.Boots, PeopleLooks.Boots },
            { Surface.Lips, PeopleLooks.Lips },
            { Surface.EyeWhites, PeopleLooks.EyeWhites },
            { Surface.GreyHair, PeopleLooks.GreyHair },
            { Surface.BootSoles, PeopleLooks.BootSoles },
            { Surface.Laces, PeopleLooks.Laces },
            { Surface.WoodlandFloor, () => WeatheredLook.Of(WoodsPalette.LeafLitter, Weathering.LeafLitter) },
        };

        public static Material Made(Surface surface)
        {
            var isKnown = BySurface.TryGetValue(surface, out var look);
            if (isKnown) return look();
            return TreeLooks.Made(surface);
        }
    }
}
