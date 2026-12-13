using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Sprite;

namespace BreakoutBoring
{
    class Paddle : DrawableSprite
    {
        private readonly PaddleController controller;
        private readonly Ball ball;

        public Paddle(Game game, Ball ball) : base(game)
        {
            Speed = 390f;
            this.ball = ball;
            controller = new PaddleController(game, ball);
        }

        protected override void LoadContent()
        {
            spriteTexture = Game.Content.Load<Texture2D>("paddleSmall");
            CenterPaddle();
            base.LoadContent();
        }

        public void CenterPaddle()
        {
            var viewport = Game.GraphicsDevice.Viewport;
            Location = new Vector2((viewport.Width - spriteTexture.Width) / 2f, viewport.Height - 42);
        }

        public override void Update(GameTime gameTime)
        {
            bool wasOnPaddle = ball.State == BallState.OnPaddleStart;
            controller.HandleInput(gameTime);
            Location += controller.Direction * (Speed * (float)gameTime.ElapsedGameTime.TotalSeconds);
            Location.X = MathHelper.Clamp(Location.X, 0, Game.GraphicsDevice.Viewport.Width - spriteTexture.Width);
            base.Update(gameTime);

            if (wasOnPaddle)
            {
                if (ScoreManager.Lives > 0)
                    PlaceBall(gameTime);
                return;
            }

            int ballWidth = ball.SpriteTexture.Width;
            int ballHeight = ball.SpriteTexture.Height;
            if (ball.Direction.Y > 0 &&
                ball.PreviousLocation.Y + ballHeight <= Location.Y &&
                ball.Location.Y + ballHeight >= Location.Y &&
                ball.Location.X + ballWidth > Location.X &&
                ball.Location.X < Location.X + spriteTexture.Width)
            {
                float halfWidth = spriteTexture.Width / 2f;
                float offset = MathHelper.Clamp(
                    (ball.Location.X + ballWidth / 2f - Location.X - halfWidth) / halfWidth, -1f, 1f);
                if (Math.Abs(offset) < 0.12f)
                    offset = ball.Direction.X < 0 ? -0.12f : 0.12f;

                ball.Direction = Vector2.Normalize(new Vector2(offset, -1f));
                ball.Location.Y = Location.Y - ballHeight;
                ball.RefreshSprite(gameTime);
            }
        }

        public void PlaceBall(GameTime gameTime)
        {
            ball.Location = new Vector2(
                Location.X + (spriteTexture.Width - ball.SpriteTexture.Width) / 2f,
                Location.Y - ball.SpriteTexture.Height);
            ball.RefreshSprite(gameTime);
        }
    }
}
