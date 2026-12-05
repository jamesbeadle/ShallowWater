using System;
using System.Linq;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Unity.Map
{
    [Serializable]
    public sealed class InnSignsRecord
    {
        public InnSignRecord[] signs;
    }

    [Serializable]
    public sealed class InnSignRecord
    {
        public string name;
        public PaintedBoardRecord board;
        public PaintedBoardRecord fascia;

        public PaintedBoard HangingBoard()
        {
            return board.ToBoard();
        }

        public PaintedBoard NameBoard()
        {
            return fascia.ToBoard();
        }
    }

    [Serializable]
    public sealed class PaintedBoardRecord
    {
        public float widthMetres;
        public float heightMetres;
        public PaintedPatchRecord[] patches;

        public PaintedBoard ToBoard()
        {
            return new PaintedBoard(widthMetres, heightMetres, patches.Select(patch => patch.ToPatch()).ToList());
        }
    }

    [Serializable]
    public sealed class PaintedPatchRecord
    {
        public string paint;
        public int coat;
        public float[] triangles;

        public PaintedPatch ToPatch()
        {
            return new PaintedPatch(Enum.Parse<Surface>(paint), coat, triangles.Select(coordinate => (double)coordinate).ToList());
        }
    }
}
