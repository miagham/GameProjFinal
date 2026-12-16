using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Bloom
{
    public class ObstacleManager : DrawableGameComponent
    {
        private Texture2D hedge;
        private Texture2D rocks;
        private Texture2D log;
        private SpriteBatch spriteBatch;

        private readonly List<(string Type, Rectangle Bounds)> obstacles
            = new List<(string, Rectangle)>();

        public ObstacleManager(Game game) : base(game)
        {
            DrawOrder = -2;
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            hedge = Game.Content.Load<Texture2D>("Hedge");
            rocks = Game.Content.Load<Texture2D>("Rocks");
            log = Game.Content.Load<Texture2D>("Log");
        }

        // Adds more obstacles as the difficulty increases.
        public void LoadLevel(int level)
        {
            obstacles.Clear();

            obstacles.Add(("Hedge", new Rectangle(300, 220, 150, 85)));
            obstacles.Add(("Rocks", new Rectangle(800, 450, 120, 75)));

            if (level >= 2)
            {
                obstacles.Add(("Log", new Rectangle(770, 190, 155, 75)));
                obstacles.Add(("Hedge", new Rectangle(320, 480, 150, 85)));
            }

            if (level >= 3)
            {
                obstacles.Add(("Rocks", new Rectangle(150, 380, 120, 75)));
                obstacles.Add(("Log", new Rectangle(990, 320, 155, 75)));
            }
        }

        // Checks whether an object overlaps an obstacle.
        public bool IsBlocked(Rectangle bounds)
        {
            foreach (var obstacle in obstacles)
            {
                Rectangle collision = obstacle.Bounds;
                collision.Inflate(-8, -8);

                if (collision.Intersects(bounds))
                    return true;
            }

            return false;
        }

        // Keeps collectibles and the exit away from obstacles.
        public bool IsSpawnBlocked(Rectangle bounds)
        {
            foreach (var obstacle in obstacles)
            {
                Rectangle safeArea = obstacle.Bounds;
                safeArea.Inflate(25, 25);

                if (safeArea.Intersects(bounds))
                    return true;
            }

            return false;
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            foreach (var obstacle in obstacles)
            {
                Texture2D texture = obstacle.Type switch
                {
                    "Hedge" => hedge,
                    "Rocks" => rocks,
                    _ => log
                };

                spriteBatch.Draw(texture, obstacle.Bounds, Color.White);
            }

            spriteBatch.End();
        }

        protected override void UnloadContent()
        {
            spriteBatch?.Dispose();
            base.UnloadContent();
        }
    }
}