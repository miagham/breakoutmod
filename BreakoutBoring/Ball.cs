using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Sprite;

namespace BreakoutBoring
{
    public enum BallState { OnPaddleStart, Playing }

    public class Ball : DrawableSprite
    {
        public BallState State { get; private set; }
        public Vector2 PreviousLocation { get; private set; }

        public Ball(Game game) : base(game) { }

        public void LaunchBall(GameTime gameTime)
        {
            Speed = 320f;
            Direction = Vector2.Normalize(new Vector2(0.65f, -1f));
            State = BallState.Playing;
        }

        protected override void LoadContent()
        {
            spriteTexture = Game.Content.Load<Texture2D>("ballSmall");
            base.LoadContent();
        }

        public void Reset()
        {
            Speed = 0;
            Direction = Vector2.Zero;
            State = BallState.OnPaddleStart;
        }

        public override void Update(GameTime gameTime)
        {
            PreviousLocation = Location;
            if (State == BallState.Playing)
            {
                Location += Direction * (Speed * (float)gameTime.ElapsedGameTime.TotalSeconds);
                var viewport = Game.GraphicsDevice.Viewport;
                float right = viewport.Width - spriteTexture.Width;
                if (Location.X < 0 || Location.X > right)
                {
                    Location.X = MathHelper.Clamp(Location.X, 0, right);
                    Direction.X = Location.X == 0 ? Math.Abs(Direction.X) : -Math.Abs(Direction.X);
                }

                if (Location.Y < 0)
                {
                    Location.Y = 0;
                    Direction.Y = Math.Abs(Direction.Y);
                }

                if (Location.Y + spriteTexture.Height >= viewport.Height)
                {
                    ScoreManager.Lives--;
                    Reset();
                }
            }

            base.Update(gameTime);
        }

        internal void RefreshSprite(GameTime gameTime) => base.Update(gameTime);

        internal bool TryGetContact(Rectangle block, out float contact, out bool horizontal)
        {
            contact = 0;
            horizontal = false;
            if (State != BallState.Playing || !LocationRect.Intersects(block))
                return false;

            Vector2 movement = Location - PreviousLocation;
            float x = float.NegativeInfinity;
            float y = float.NegativeInfinity;
            if (movement.X > 0 && PreviousLocation.X + spriteTexture.Width <= block.Left)
                x = (block.Left - PreviousLocation.X - spriteTexture.Width) / movement.X;
            else if (movement.X < 0 && PreviousLocation.X >= block.Right)
                x = (block.Right - PreviousLocation.X) / movement.X;
            if (movement.Y > 0 && PreviousLocation.Y + spriteTexture.Height <= block.Top)
                y = (block.Top - PreviousLocation.Y - spriteTexture.Height) / movement.Y;
            else if (movement.Y < 0 && PreviousLocation.Y >= block.Bottom)
                y = (block.Bottom - PreviousLocation.Y) / movement.Y;

            if (float.IsNegativeInfinity(x) && float.IsNegativeInfinity(y))
                return false;

            horizontal = x > y;
            contact = Math.Max(x, y);
            return true;
        }

        internal void Reflect(Rectangle block, bool horizontal, GameTime gameTime)
        {
            if (horizontal)
            {
                bool movingRight = Location.X > PreviousLocation.X;
                Location.X = movingRight ? block.Left - spriteTexture.Width : block.Right;
                Direction.X = movingRight ? -Math.Abs(Direction.X) : Math.Abs(Direction.X);
            }
            else
            {
                bool movingDown = Location.Y > PreviousLocation.Y;
                Location.Y = movingDown ? block.Top - spriteTexture.Height : block.Bottom;
                Direction.Y = movingDown ? -Math.Abs(Direction.Y) : Math.Abs(Direction.Y);
            }
            RefreshSprite(gameTime);
        }
    }
}
