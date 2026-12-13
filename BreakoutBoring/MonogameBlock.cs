using Microsoft.Xna.Framework;

namespace BreakoutBoring
{
    public class MonogameBlock
    {
        private readonly int hitsRequired;
        private Block block;

        public Rectangle Bounds { get; }
        public bool IsBroken => block.BlockState == BlockState.Broken;
        public Color DrawColor => block.HitsRemaining switch
        {
            3 => Color.Violet,
            2 => Color.Cyan,
            _ => Color.Orange
        };

        public MonogameBlock(Rectangle bounds, int hitsRequired)
        {
            Bounds = bounds;
            this.hitsRequired = hitsRequired;
            Reset();
        }

        public void Reset() => block = new Block(hitsRequired);

        public void HitByBall() => block.Hit();
    }
}
