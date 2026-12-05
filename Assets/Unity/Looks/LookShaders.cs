using UnityEngine;

namespace ShallowWater.Unity.Looks
{
    public static class LookShaders
    {
        public const string Weathered = "Shallow Water/Weathered";
        public const string Cloth = "Shallow Water/Cloth";
        public const string Stone = "Shallow Water/Stone";
        public const string Brick = "Shallow Water/Brick";
        public const string Arch = "Shallow Water/Arch";
        public const string Slate = "Shallow Water/Slate";
        public const string Window = "Shallow Water/Window";
        public const string Door = "Shallow Water/Door";
        public const string Hedge = "Shallow Water/Hedge";
        public const string Foliage = "Shallow Water/Foliage";
        public const string Bark = "Shallow Water/Bark";
        public const string Reeds = "Shallow Water/Reeds";
        public const string Paintwork = "Shallow Water/Paintwork";
        public const string HullPlates = "Shallow Water/Hull Plates";
        public const string Rope = "Shallow Water/Rope";
        public const string Smoke = "Shallow Water/Smoke";
        public const string Drizzle = "Shallow Water/Drizzle";
        public const string Railway = "Shallow Water/Railway";
        public const string Fields = "Shallow Water/Fields";
        public const string Crops = "Shallow Water/Crops";
        public const string Water = "Shallow Water/Water";
        public const string River = "Shallow Water/River";
        public const string GroundOpening = "Shallow Water/Ground Opening";
        public const string Sky = "Shallow Water/Sky";
        public const string Grade = "Hidden/Shallow Water/Grade";
        public const string Radar = "Hidden/Shallow Water/Radar";
        public const string TitleBackdrop = "Hidden/Shallow Water/Title Backdrop";

        public static Material Made(string lookName)
        {
            var shader = Shader.Find(lookName);
            var isMissing = shader == null;
            if (isMissing) throw new MissingReferenceException($"The {lookName} shader is missing: it lives in Assets/Unity/Resources/Shaders.");
            return new Material(shader);
        }
    }
}
