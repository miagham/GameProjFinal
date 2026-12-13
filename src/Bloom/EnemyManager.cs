using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Bloom
{
    public class EnemyManager : DrawableGameComponent
    {
        private SpriteBatch spriteBatch;
        private Texture2D texture;
        private Player player;

        private Vector2 bee1;
        private Vector2 bee2;

        private float speed1;
        private float speed2;

        private const int Size = 40;
        private float invincibilityTimer;

        public int Lives { get; private set; }

        public EnemyManager(Game game, Player player) : base(game)
        {
            this.player = player;
            Reset();
        }

        public void Reset()
        {
            bee1 = new Vector2(150, 250);
            bee2 = new Vector2(1000, 450);

            speed1 = 180f;
            speed2 = -220f;

            Lives = 3;
            invincibilityTimer = 0f;
        }

        public override void Update(GameTime gameTime)
        {
            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (invincibilityTimer > 0)
                invincibilityTimer -= deltaTime;

            MoveBee(ref bee1, ref speed1, deltaTime);
            MoveBee(ref bee2, ref speed2, deltaTime);

            Rectangle bounds1 = new Rectangle(
                (int)bee1.X, (int)bee1.Y, Size, Size);

            Rectangle bounds2 = new Rectangle(
                (int)bee2.X, (int)bee2.Y, Size, Size);

            if (invincibilityTimer <= 0 && Lives > 0)
            {
                if (player.Bounds.Intersects(bounds1) ||
                    player.Bounds.Intersects(bounds2))
                {
                    Lives--;
                    invincibilityTimer = 2f;
                }
            }

            base.Update(gameTime);
        }

        private void MoveBee(ref Vector2 position,
            ref float speed, float deltaTime)
        {
            position.X += speed * deltaTime;

            int maxX = GraphicsDevice.Viewport.Width - Size;

            if (position.X <= 0 || position.X >= maxX)
            {
                position.X = MathHelper.Clamp(position.X, 0, maxX);
                speed *= -1;
            }
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            texture = new Texture2D(GraphicsDevice, 1, 1);
            texture.SetData(new[] { Color.White });

            base.LoadContent();
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(texture,
                new Rectangle((int)bee1.X, (int)bee1.Y, Size, Size),
                Color.Gold);

            spriteBatch.Draw(texture,
                new Rectangle((int)bee2.X, (int)bee2.Y, Size, Size),
                Color.Gold);

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}