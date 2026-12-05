using UnityEngine;

namespace ShallowWater.Unity.Picture
{
    public sealed class MirrorPicture
    {
        private const string ColourName = "Water mirror";
        private const string DepthName = "Water mirror depth";
        private const int ShareOfTheHelmsPixels = 2;
        private const int FewestPixels = 4;
        private const int NoDepthBits = 0;
        private const int DepthBits = 24;
        private RenderTexture colour;
        private RenderTexture depth;

        public Texture Colour => colour;
        public Texture Depth => depth;

        public void SizeFor(Camera helm)
        {
            var width = Mathf.Max(helm.pixelWidth / ShareOfTheHelmsPixels, FewestPixels);
            var height = Mathf.Max(helm.pixelHeight / ShareOfTheHelmsPixels, FewestPixels);
            var isTheRightSize = colour != null && colour.width == width && colour.height == height;
            if (isTheRightSize) return;
            Release();
            colour = Made(ColourName, width, height, NoDepthBits, RenderTextureFormat.ARGBHalf, FilterMode.Bilinear);
            depth = Made(DepthName, width, height, DepthBits, RenderTextureFormat.Depth, FilterMode.Point);
        }

        public void Receive(Camera mirror)
        {
            mirror.SetTargetBuffers(colour.colorBuffer, depth.depthBuffer);
        }

        public void Release()
        {
            Released(colour);
            Released(depth);
            colour = null;
            depth = null;
        }

        private static RenderTexture Made(string name, int width, int height, int depthBits, RenderTextureFormat format, FilterMode filter)
        {
            return new RenderTexture(width, height, depthBits, format)
            {
                name = name,
                filterMode = filter,
                wrapMode = TextureWrapMode.Clamp,
                useMipMap = false
            };
        }

        private static void Released(RenderTexture texture)
        {
            var isMade = texture != null;
            if (!isMade) return;
            texture.Release();
            Object.Destroy(texture);
        }
    }
}
