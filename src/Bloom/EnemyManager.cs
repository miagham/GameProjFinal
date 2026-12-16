using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Bloom
{
    public class EnemyManager : DrawableGameComponent
    {
        private SpriteBatch spriteBatch;
        private Texture2D beeTexture;
        private Texture2D waspTexture;
        private Texture2D beetleTexture;

        private readonly Player player;
        private readonly FlowerManager flowerManager;
        private readonly LevelManager levelManager;

        private readonly List<Enemy> enemies =
            new List<Enemy>();

        private float invincibilityTimer;

        public int Lives { get; private set; }

        public bool IsInvincible =>
            invincibilityTimer > 0 || flowerManager.HasShield;

        public EnemyManager(
            Game game,
            Player player,
            FlowerManager flowerManager,
            LevelManager levelManager) : base(game)
        {
            this.player = player;
            this.flowerManager = flowerManager;
            this.levelManager = levelManager;

            Reset();
        }

        public void Reset()
        {
            Lives = 3;
            LoadLevel();
        }

        public void LoadLevel()
        {
            enemies.Clear();
            invincibilityTimer = 0f;

            // Bees patrol horizontally
            for (int i = 0; i < levelManager.BeeCount; i++)
            {
                enemies.Add(new Enemy(
                    new Vector2(150 + i * 800, 250 + i * 200),
                    EnemyType.Bee,
                    new BeeMovement(i % 2 == 0 ? 180f : -220f)));
            }

            // Wasps chase the player
            for (int i = 0; i < levelManager.WaspCount; i++)
            {
                enemies.Add(new Enemy(
                    new Vector2(100, 120 + i * 100),
                    EnemyType.Wasp,
                    new WaspMovement(110f)));
            }

            // Beetles bounce diagonally
            for (int i = 0; i < levelManager.BeetleCount; i++)
            {
                enemies.Add(new Enemy(
                    new Vector2(900, 150 + i * 100),
                    EnemyType.Beetle,
                    new BeetleMovement(200f)));
            }
        }
        public bool IsSpawnBlocked(Rectangle position)
        {
            foreach (Enemy enemy in enemies)
            {
                Rectangle safeArea = enemy.Bounds;

                // Leave extra space around each enemy
                safeArea.Inflate(40, 40);

                if (position.Intersects(safeArea))
                {
                    return true;
                }
            }

            return false;
        }
        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            beeTexture = Game.Content.Load<Texture2D>("Bee");

            waspTexture = Game.Content.Load<Texture2D>("Wasp");

            beetleTexture = Game.Content.Load<Texture2D>("Beetle");

            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {
            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (invincibilityTimer > 0)
            {
                invincibilityTimer -= deltaTime;
            }

            Rectangle boundaries = new Rectangle(
                0,
                70,
                GraphicsDevice.Viewport.Width,
                GraphicsDevice.Viewport.Height - 70);

            foreach (Enemy enemy in enemies)
            {
                enemy.Update(
                    player.Position,
                    deltaTime,
                    boundaries);

                // Check for collisions with the player
                if (!IsInvincible &&
                    Lives > 0 &&
                    player.Bounds.Intersects(enemy.Bounds))
                {
                    Lives--;
                    invincibilityTimer = 2f;
                }
            }

            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin(
                samplerState: SamplerState.PointClamp);

            foreach (Enemy enemy in enemies)
            {
                Texture2D enemyTexture = enemy.Type switch
                {
                    EnemyType.Bee => beeTexture,
                    EnemyType.Wasp => waspTexture,
                    EnemyType.Beetle => beetleTexture,
                    _ => beeTexture
                };

                SpriteEffects direction = SpriteEffects.None;

                // Flip bees and wasps horizontally
                if (enemy.Type != EnemyType.Beetle &&
                    enemy.FacingRight)
                {
                    direction = SpriteEffects.FlipHorizontally;
                }

                // Rotate around the center of the sprite
                Vector2 origin = new Vector2(
                    enemyTexture.Width / 2f,
                    enemyTexture.Height / 2f);

                Rectangle destination = new Rectangle(
                    (int)enemy.Position.X + enemy.Size / 2,
                    (int)enemy.Position.Y + enemy.Size / 2,
                    enemy.Size,
                    enemy.Size);

                spriteBatch.Draw(
                    enemyTexture,
                    destination,
                    null,
                    Color.White,
                    enemy.Rotation,
                    origin,
                    direction,
                    0f);
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}