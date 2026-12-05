using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class AskewHead
    {
        public static SurfaceShapes Shape(Outfit outfit)
        {
            var head = new SurfaceShapes();
            head.Add(Surface.Skin, AskewSkull.Skin());
            AskewHair.Shadow(head);
            AskewHair.Grow(head);
            AskewFace.Feature(head);
            AskewEars.Hang(head);
            AskewCap.Wear(head);
            return head;
        }
    }
}
