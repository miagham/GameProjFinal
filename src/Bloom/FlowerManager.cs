using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Bloom
{
    public class FlowerManager : DrawableGameComponent
    {
        private SpriteBatch spriteBatch;
        private Texture2D texture;
        private Player player;

        private List<Rectangle> flowers = new List<Rectangle>();

        public int FlowersCollected { get; private set; }
        public int Score { get; private set; }

        public FlowerManager(Game game, Player player) : base(game)
        {
            this.player = player;
            Reset();
        }

        public void Reset()
        {
            flowers.Clear();
            FlowersCollected = 0;
            Score = 0;

            flowers.Add(new Rectangle(150, 150, 32, 32));
            flowers.Add(new Rectangle(1050, 180, 32, 32));
            flowers.Add(new Rectangle(250, 550, 32, 32));
            flowers.Add(new Rectangle(950, 500, 32, 32));
            flowers.Add(new Rectangle(600, 580, 32, 32));
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            texture = new Texture2D(GraphicsDevice, 1, 1);
            texture.SetData(new[] { Color.White });

            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {
            for (int i = flowers.Count - 1; i >= 0; i--)
            {
                if (player.Bounds.Intersects(flowers[i]))
                {
                    flowers.RemoveAt(i);
                    FlowersCollected++;
                    Score += 10;
                }
            }

            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();

            foreach (Rectangle flower in flowers)
            {
                spriteBatch.Draw(texture, flower, Color.HotPink);
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}