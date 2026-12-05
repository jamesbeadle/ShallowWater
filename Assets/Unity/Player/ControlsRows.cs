using ShallowWater.Unity.Overlay;

namespace ShallowWater.Unity.Player
{
    public static class ControlsRows
    {
        private const string Space = "Space";
        private const string SaveKey = "F5";
        private const string SaveWords = "Save the game";

        public static readonly HudPrompt[] AtTheHelm =
        {
            new HudPrompt("W|S", "Lever ahead and astern"), new HudPrompt("A|D", "Tiller"), new HudPrompt(Space, "Stop"),
            new HudPrompt("E", "Step ashore, by the bank"), new HudPrompt("M", "The 1900 map"),
            new HudPrompt("Tab", "The pocket book: kit, job and boat"), new HudPrompt(SaveKey, SaveWords),
            new HudPrompt(KeyGlyphs.RightMouse, "Look round"), new HudPrompt(KeyGlyphs.Wheel, "Zoom"),
        };

        public static readonly HudPrompt[] Ashore =
        {
            new HudPrompt("W|A|S|D", "Walk"), new HudPrompt("Shift", "Run"), new HudPrompt("E", "Step aboard, by the stern"),
            new HudPrompt("T", "Tie her up, then the bow and stern lines"), new HudPrompt("R", "Let go a line, at its post"),
            new HudPrompt("E", "Talk, by the farmer"),
            new HudPrompt("Z", "Shoulder the rifle, or lower it"), new HudPrompt("X", "Change rifle: the other is slung on his back"),
            new HudPrompt(KeyGlyphs.Mouse, "Lay the aim, shouldered"),
            new HudPrompt(KeyGlyphs.Either(Space, KeyGlyphs.LeftMouse), "Fire, shouldered"),
            new HudPrompt("Shift", "Hold his breath to steady the aim, shouldered"),
            new HudPrompt("M", "The 1900 map"), new HudPrompt("Tab", "The pocket book: kit, job and boat"),
            new HudPrompt(SaveKey, SaveWords),
            new HudPrompt(KeyGlyphs.RightMouse, "Look round"), new HudPrompt(KeyGlyphs.Wheel, "Zoom"),
        };

        public static readonly HudPrompt Open = new HudPrompt("H", "Controls");
        public static readonly HudPrompt Close = new HudPrompt("H", "Close");
        public static readonly HudPrompt Book = new HudPrompt("Tab", "Pocket book");
        public static readonly HudPrompt PutAway = new HudPrompt("Tab", "Put the book away");
    }
}
