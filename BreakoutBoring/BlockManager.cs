using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BreakoutBoring
{
    class BlockManager : DrawableGameComponent
    {
        private readonly List<MonogameBlock> blocks = new();
        private readonly Ball ball;
        private SpriteBatch batch;
        private Texture2D pixel;
        private int remaining;

        public bool AllBlocksCleared => remaining == 0;

        public BlockManager(Game game, Ball ball) : base(game)
        {
            this.ball = ball;
        }

        protected override void LoadContent()
        {
            batch = new SpriteBatch(GraphicsDevice);
            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });

            const int columns = 24;
            const int rows = 2;
            const int gap = 3;
            int width = (GraphicsDevice.Viewport.Width - 24 - (columns - 1) * gap) / columns;
            const int height = 19;
            int left = (GraphicsDevice.Viewport.Width - (columns * width + (columns - 1) * gap)) / 2;
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    var bounds = new Rectangle(
                        left + column * (width + gap), 62 + row * (height + gap), width, height);
                    int hitsRequired = row == 0 && column % 2 == 0 ? 3 : 2;
                    blocks.Add(new MonogameBlock(bounds, hitsRequired));
                }
            }
            ResetBoard();
            base.LoadContent();
        }

        public void ResetBoard()
        {
            foreach (var block in blocks)
                block.Reset();

            remaining = blocks.Count;
        }

        public void ResolveCollision(GameTime gameTime)
        {
            MonogameBlock firstBlock = null;
            float firstContact = float.PositiveInfinity;
            bool horizontal = false;
            foreach (var block in blocks)
            {
                if (block.IsBroken || !ball.TryGetContact(block.Bounds, out float contact, out bool side))
                    continue;

                if (contact < firstContact)
                {
                    firstBlock = block;
                    firstContact = contact;
                    horizontal = side;
                }
            }

            if (firstBlock == null)
                return;

            ball.Reflect(firstBlock.Bounds, horizontal, gameTime);
            firstBlock.HitByBall();
            if (firstBlock.IsBroken)
            {
                remaining--;
                ScoreManager.Score++;
            }
        }

        public override void Draw(GameTime gameTime)
        {
            batch.Begin();
            foreach (var block in blocks)
            {
                if (block.IsBroken)
                    continue;

                Rectangle bounds = block.Bounds;
                batch.Draw(pixel, bounds, block.DrawColor);
                batch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, bounds.Width, 2), Color.White * 0.55f);
            }
            batch.End();
        }

        protected override void UnloadContent()
        {
            pixel.Dispose();
            batch.Dispose();
            base.UnloadContent();
        }
    }
}
