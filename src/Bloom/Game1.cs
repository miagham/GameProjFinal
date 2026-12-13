using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Bloom
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private Player player;
        private FlowerManager flowerManager;
        private EnemyManager enemyManager;

        private float timeRemaining = 60f;

        private enum GameState
        {
            Playing,
            Won,
            Lost
        }

        private GameState currentState = GameState.Playing;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);

            graphics.PreferredBackBufferWidth = 1280;
            graphics.PreferredBackBufferHeight = 720;

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.Title = "Bloom";
        }

        protected override void Initialize()
        {
            player = new Player(this);
            Components.Add(player);

            flowerManager = new FlowerManager(this, player);
            Components.Add(flowerManager);

            enemyManager = new EnemyManager(this, player);
            Components.Add(enemyManager);

            base.Initialize();
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState keyboard = Keyboard.GetState();

            if (keyboard.IsKeyDown(Keys.Escape))
                Exit();

            if (currentState == GameState.Playing)
            {
                timeRemaining -=
                    (float)gameTime.ElapsedGameTime.TotalSeconds;

                base.Update(gameTime);

                if (enemyManager.Lives <= 0 || timeRemaining <= 0)
                {
                    currentState = GameState.Lost;
                }
                else if (flowerManager.FlowersCollected >= 5)
                {
                    currentState = GameState.Won;
                }
            }
            else if (keyboard.IsKeyDown(Keys.R))
            {
                RestartGame();
            }

            UpdateTitle();
        }

        private void RestartGame()
        {
            player.Reset();
            flowerManager.Reset();
            enemyManager.Reset();

            timeRemaining = 60f;
            currentState = GameState.Playing;
        }

        private void UpdateTitle()
        {
            if (currentState == GameState.Won)
            {
                Window.Title = "Bloom | YOU WIN! | Press R to Restart";
            }
            else if (currentState == GameState.Lost)
            {
                Window.Title = "Bloom | GAME OVER | Press R to Restart";
            }
            else
            {
                Window.Title =
                    $"Bloom | Lives: {enemyManager.Lives} | " +
                    $"Flowers: {flowerManager.FlowersCollected}/5 | " +
                    $"Score: {flowerManager.Score} | " +
                    $"Time: {Math.Ceiling(timeRemaining)}";
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(164, 202, 132));

            base.Draw(gameTime);
        }
    }
}