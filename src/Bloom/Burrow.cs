using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Bloom
{
    public class Burrow : DrawableGameComponent
    {
        private SpriteBatch spriteBatch;
        private Texture2D texture;
        private Texture2D glowTexture;

        private readonly Random random = new Random();

        private const int Size = 85;

        private float animationTimer;

        public bool IsUnlocked { get; private set; }

        public Rectangle Bounds { get; private set; }

        public Burrow(Game game) : base(game)
        {
            DrawOrder = -1;
        }

        public void Reset(Func<Rectangle, bool> isBlocked)
        {
            IsUnlocked = false;
            animationTimer = 0f;

            List<Rectangle> positions = new List<Rectangle>();

            for (int x = 70; x <= 1120; x += 105)
            {
                for (int y = 120; y <= 600; y += 95)
                {
                    Rectangle position =
                        new Rectangle(x, y, Size, Size);

                    if (!isBlocked(position))
                    {
                        positions.Add(position);
                    }
                }
            }

            if (positions.Count == 0)
            {
                throw new InvalidOperationException(
                    "No safe burrow locations available.");
            }

            Bounds = positions[random.Next(positions.Count)];
        }

        public void Unlock()
        {
            IsUnlocked = true;
        }

        public bool PlayerEntered(Rectangle playerBounds)
        {
            Rectangle entrance = new Rectangle(
                Bounds.X + 12,
                Bounds.Y + 40,
                Bounds.Width - 24,
                32);

            return IsUnlocked &&
                entrance.Contains(playerBounds.Center);
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            texture = Game.Content.Load<Texture2D>("Burrow");

            CreateGlowTexture();

            base.LoadContent();
        }

        private void CreateGlowTexture()
        {
            const int diameter = 160;

            glowTexture = new Texture2D(
                GraphicsDevice, diameter, diameter);

            Color[] pixels = new Color[diameter * diameter];

            Vector2 center = new Vector2(
                diameter / 2f, diameter / 2f);

            for (int y = 0; y < diameter; y++)
            {
                for (int x = 0; x < diameter; x++)
                {
                    float distance = Vector2.Distance(
                        new Vector2(x, y), center);

                    float intensity = MathHelper.Clamp(
                        1f - distance / (diameter / 2f),
                        0f,
                        1f);

                    pixels[y * diameter + x] =
                        Color.White * intensity;
                }
            }

            glowTexture.SetData(pixels);
        }

        public override void Update(GameTime gameTime)
        {
            if (IsUnlocked)
            {
                animationTimer +=
                    (float)gameTime.ElapsedGameTime.TotalSeconds;
            }

            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();

            if (IsUnlocked)
            {
                // Pulsing golden glow
                float pulse = 0.8f + 0.2f *
                    (float)Math.Sin(animationTimer * 4f);

                Rectangle glowBounds = new Rectangle(
                    Bounds.Center.X - 80,
                    Bounds.Center.Y - 80,
                    160,
                    160);

                spriteBatch.Draw(
                    glowTexture,
                    glowBounds,
                    new Color(255, 225, 80) * pulse);

                spriteBatch.Draw(
                    texture,
                    Bounds,
                    Color.White);
            }
            else
            {
                // Dim the burrow while locked
                spriteBatch.Draw(
                    texture,
                    Bounds,
                    new Color(130, 130, 130));
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }

        protected override void UnloadContent()
        {
            glowTexture?.Dispose();
            spriteBatch?.Dispose();

            base.UnloadContent();
        }
    }
}