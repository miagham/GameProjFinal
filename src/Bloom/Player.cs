using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Bloom
{
    public class Player : DrawableGameComponent
    {
        private Texture2D texture;
        private Texture2D shieldTexture;
        private SpriteBatch spriteBatch;

        public Vector2 Position { get; private set; }

        private const float Speed = 250f;
        private const int Size = 48;

        private float animationTimer;
        private float flashTimer;

        private bool isMoving;
        private bool facingLeft;

        public bool HasShield { get; set; }
        public bool IsInvincible { get; set; }
        public Func<Rectangle, bool> IsBlocked { get; set; }

        public Rectangle Bounds => new Rectangle(
            (int)Position.X,
            (int)Position.Y,
            Size,
            Size);

        public Player(Game game) : base(game)
        {
            Reset();
        }

        public void Reset()
        {
            Position = new Vector2(616, 336);

            animationTimer = 0f;
            flashTimer = 0f;

            isMoving = false;
            facingLeft = false;
            HasShield = false;
            IsInvincible = false;
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            texture =
                Game.Content.Load<Texture2D>("Bunny");

            shieldTexture =
                Game.Content.Load<Texture2D>("Shield");

            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState keyboard = Keyboard.GetState();

            Vector2 movement = Vector2.Zero;

            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (keyboard.IsKeyDown(Keys.Left) ||
                keyboard.IsKeyDown(Keys.A))
            {
                movement.X -= 1;
                facingLeft = true;
            }

            if (keyboard.IsKeyDown(Keys.Right) ||
                keyboard.IsKeyDown(Keys.D))
            {
                movement.X += 1;
                facingLeft = false;
            }

            if (keyboard.IsKeyDown(Keys.Up) ||
                keyboard.IsKeyDown(Keys.W))
            {
                movement.Y -= 1;
            }

            if (keyboard.IsKeyDown(Keys.Down) ||
                keyboard.IsKeyDown(Keys.S))
            {
                movement.Y += 1;
            }

            isMoving = movement != Vector2.Zero;

            if (isMoving)
            {
                movement.Normalize();
                animationTimer += deltaTime;
            }
            else
            {
                animationTimer = 0f;
            }

            // Check horizontal and vertical movement separately
            // so the bunny can slide along obstacles.
            Vector2 distance = movement * Speed * deltaTime;

            Vector2 nextX = new Vector2(
                Position.X + distance.X, Position.Y);

            Rectangle boundsX = new Rectangle(
                (int)nextX.X, (int)nextX.Y, Size, Size);

            if (IsBlocked == null || !IsBlocked(boundsX))
            {
                Position = nextX;
            }

            Vector2 nextY = new Vector2(
                Position.X, Position.Y + distance.Y);

            Rectangle boundsY = new Rectangle(
                (int)nextY.X, (int)nextY.Y, Size, Size);

            if (IsBlocked == null || !IsBlocked(boundsY))
            {
                Position = nextY;
            }

            // Keep the bunny inside the garden
            Position = Vector2.Clamp(
                Position,
                new Vector2(10, 90),
                new Vector2(
                    GraphicsDevice.Viewport.Width - Size - 10,
                    GraphicsDevice.Viewport.Height - Size - 10));

            flashTimer += deltaTime;

            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin(
                samplerState: SamplerState.PointClamp);

            // Hopping animation
            float hop = 0f;

            if (isMoving)
            {
                hop = Math.Abs(
                    (float)Math.Sin(animationTimer * 12f)) * 6f;
            }

            Rectangle drawBounds = new Rectangle(
                (int)Position.X - 4,
                (int)Position.Y - 12 - (int)hop,
                56,
                64);

            // Shield protection effect
            if (HasShield)
            {
                spriteBatch.Draw(
                    shieldTexture,
                    new Rectangle(
                        (int)Position.X - 16,
                        (int)Position.Y - 22,
                        80,
                        80),
                    Color.White * 0.55f);
            }

            Color playerColor = Color.White;

            // Flash after taking damage
            if (IsInvincible && !HasShield)
            {
                if ((int)(flashTimer * 6) % 2 == 0)
                {
                    playerColor = Color.White * 0.4f;
                }
            }

            SpriteEffects direction = facingLeft
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;

            spriteBatch.Draw(
                texture,
                drawBounds,
                null,
                playerColor,
                0f,
                Vector2.Zero,
                direction,
                0f);

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}