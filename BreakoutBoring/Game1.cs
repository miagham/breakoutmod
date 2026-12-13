using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary.Util;

namespace BreakoutBoring
{
    public class Game1 : Game
    {
        private enum RoundState { Playing, Won, Lost }

        private readonly GraphicsDeviceManager graphics;
        private readonly InputHandler input;
        private readonly BlockManager blocks;
        private readonly Paddle paddle;
        private readonly Ball ball;
        private SpriteBatch batch;
        private SpriteFont font;
        private Texture2D pixel;
        private RoundState state;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this)
            {
                PreferredBackBufferWidth = 800,
                PreferredBackBufferHeight = 480
            };
            Content.RootDirectory = "Content";
            Window.Title = "Breakout Modification";

            input = new InputHandler(this);
            Components.Add(input);

            var console = new GameConsole(this);
            console.ToggleConsole();
            Components.Add(console);

            ball = new Ball(this);
            paddle = new Paddle(this, ball);
            blocks = new BlockManager(this, ball);
            Components.Add(ball);
            Components.Add(paddle);
            Components.Add(blocks);
            Components.Add(new ScoreManager(this));
        }

        protected override void LoadContent()
        {
            batch = new SpriteBatch(GraphicsDevice);
            font = Content.Load<SpriteFont>("Arial");
            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (input.KeyboardState.IsKeyDown(Keys.Escape) ||
                GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
            {
                Exit();
                return;
            }

            if (state != RoundState.Playing)
            {
                if (input.KeyboardState.WasKeyPressed(Keys.R))
                    Restart(gameTime);
                return;
            }

            blocks.ResolveCollision(gameTime);
            if (blocks.AllBlocksCleared)
                EndRound(RoundState.Won);
            else if (ScoreManager.Lives == 0)
                EndRound(RoundState.Lost);
        }

        private void EndRound(RoundState result)
        {
            state = result;
            ball.Enabled = false;
            paddle.Enabled = false;
        }

        private void Restart(GameTime gameTime)
        {
            ScoreManager.SetupNewGame();
            blocks.ResetBoard();
            ball.Reset();
            paddle.CenterPaddle();
            paddle.PlaceBall(gameTime);
            ball.Enabled = true;
            paddle.Enabled = true;
            state = RoundState.Playing;
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(16, 23, 44));
            base.Draw(gameTime);

            var viewport = GraphicsDevice.Viewport;
            batch.Begin();
            if (state == RoundState.Playing)
            {
                DrawCentered("Cyan: 2 hits    Violet: 3 hits    Orange: 1 hit left", 39);
                DrawCentered("Left / Right to move   |   Up to launch", viewport.Height - 23);
            }
            else
            {
                batch.Draw(pixel, viewport.Bounds, Color.Black * 0.78f);
                DrawCentered(state == RoundState.Won ? "You Win!" : "Game Over", viewport.Height / 2 - 30);
                DrawCentered($"Score: {ScoreManager.Score}    |    Press R to restart", viewport.Height / 2 + 2);
            }
            batch.End();
        }

        private void DrawCentered(string message, int y)
        {
            float x = (GraphicsDevice.Viewport.Width - font.MeasureString(message).X) / 2f;
            batch.DrawString(font, message, new Vector2(x, y), Color.White);
        }
    }
}
