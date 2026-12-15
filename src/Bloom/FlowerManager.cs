using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Bloom
{
    public class FlowerManager : DrawableGameComponent
    {
        private SpriteBatch spriteBatch;
        private Texture2D flowerTexture;
        private Texture2D goldenFlowerTexture;
        private Texture2D shieldTexture;

        private readonly Player player;
        private readonly Random random = new Random();

        private readonly List<Rectangle> flowers =
            new List<Rectangle>();

        private Rectangle goldenFlower;
        private Rectangle shield;

        private bool goldenAvailable;
        private bool shieldAvailable;

        private const int Size = 32;

        public int FlowersCollected { get; private set; }
        public int Score { get; private set; }

        public float ShieldTimer { get; private set; }

        public bool HasShield => ShieldTimer > 0;

        public FlowerManager(Game game, Player player)
           : base(game)
        {
            this.player = player;
        }

        public void Reset(Func<Rectangle, bool> isBlocked)
        {
            Score = 0;
            LoadLevel(5, isBlocked);
        }

        public void LoadLevel(
          int flowerCount,
          Func<Rectangle, bool> isBlocked)
        {
            flowers.Clear();
            FlowersCollected = 0;
            ShieldTimer = 0;

            List<Rectangle> positions = GeneratePositions();

            // Remove positions too close to enemies
            positions.RemoveAll(position => isBlocked(position));

            if (positions.Count < flowerCount + 2)
            {
                throw new InvalidOperationException(
                    "Not enough safe collectible positions.");
            }

            for (int i = 0; i < flowerCount; i++)
            {
                flowers.Add(TakePosition(positions));
            }

            goldenFlower = TakePosition(positions);
            shield = TakePosition(positions);

            goldenAvailable = true;
            shieldAvailable = true;
        }

        private List<Rectangle> GeneratePositions()
        {
            List<Rectangle> positions = new List<Rectangle>();

            Rectangle safeArea = player.Bounds;
            safeArea.Inflate(60, 60);

            for (int x = 60; x <= 1190; x += 90)
            {
                for (int y = 120; y <= 640; y += 80)
                {
                    Rectangle position =
                        new Rectangle(x, y, Size, Size);

                    if (!position.Intersects(safeArea))
                    {
                        positions.Add(position);
                    }
                }
            }

            return positions;
        }

        private Rectangle TakePosition(
            List<Rectangle> positions)
        {
            int index = random.Next(positions.Count);

            Rectangle position = positions[index];

            positions.RemoveAt(index);

            return position;
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            flowerTexture = Game.Content.Load<Texture2D>("Flower");

            goldenFlowerTexture =
                Game.Content.Load<Texture2D>("GoldenFlower");

            shieldTexture =
                Game.Content.Load<Texture2D>("Shield");

            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {
            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (ShieldTimer > 0)
            {
                ShieldTimer = Math.Max(0f,
                    ShieldTimer - deltaTime);
            }

            // Collect regular flowers
            for (int i = flowers.Count - 1; i >= 0; i--)
            {
                if (player.Bounds.Intersects(flowers[i]))
                {
                    flowers.RemoveAt(i);
                    FlowersCollected++;
                    Score += 10;
                }
            }

            // Collect golden flower
            if (goldenAvailable &&
                player.Bounds.Intersects(goldenFlower))
            {
                goldenAvailable = false;
                Score += 50;
            }

            // Collect shield
            if (shieldAvailable &&
                player.Bounds.Intersects(shield))
            {
                shieldAvailable = false;
                ShieldTimer = 5f;
            }

            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin(
                samplerState: SamplerState.PointClamp);

            foreach (Rectangle flower in flowers)
            {
                spriteBatch.Draw(
                    flowerTexture,
                    flower,
                    Color.White);
            }

            if (goldenAvailable)
            {
                spriteBatch.Draw(
                    goldenFlowerTexture,
                    goldenFlower,
                    Color.White);
            }

            if (shieldAvailable)
            {
                spriteBatch.Draw(
                    shieldTexture,
                    shield,
                    Color.White);
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
} 