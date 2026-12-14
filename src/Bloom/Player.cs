using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Bloom
{
    public class Player : DrawableGameComponent
    {
        private Texture2D texture;
        private SpriteBatch spriteBatch;

        public Vector2 Position { get; private set; }

        private const float Speed = 250f;
        private const int Size = 48;

        public Rectangle Bounds => new Rectangle(
            (int)Position.X,
            (int)Position.Y,
            Size,
            Size);

        public Player(Game game) : base(game)
        {
            Position = new Vector2(616, 336);
        }
        public void Reset()
        {
            Position = new Vector2(616, 336);
        }
        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            texture = Game.Content.Load<Texture2D>("Bunny");

            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState keyboard = Keyboard.GetState();
            Vector2 movement = Vector2.Zero;

            if (keyboard.IsKeyDown(Keys.Left) ||
                keyboard.IsKeyDown(Keys.A))
                movement.X -= 1;

            if (keyboard.IsKeyDown(Keys.Right) ||
                keyboard.IsKeyDown(Keys.D))
                movement.X += 1;

            if (keyboard.IsKeyDown(Keys.Up) ||
                keyboard.IsKeyDown(Keys.W))
                movement.Y -= 1;

            if (keyboard.IsKeyDown(Keys.Down) ||
                keyboard.IsKeyDown(Keys.S))
                movement.Y += 1;

            if (movement != Vector2.Zero)
                movement.Normalize();

            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            Position += movement * Speed * deltaTime;

            Position = Vector2.Clamp(
                Position,
                new Vector2(0, 70),
                new Vector2(
                    GraphicsDevice.Viewport.Width - Size,
                    GraphicsDevice.Viewport.Height - Size));

            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin(
                samplerState: SamplerState.PointClamp);

            spriteBatch.Draw(
                texture,
                Bounds,
                Color.White);

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
