using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Bloom
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private Texture2D background;
        private HUD hud;
        private MenuManager menuManager;
        private AudioManager audioManager;
        private Burrow burrow;
        private Player player;
        private FlowerManager flowerManager;
        private EnemyManager enemyManager;
        private LevelManager levelManager;
        private ObstacleManager obstacleManager;
        private readonly HighScoreManager highScoreManager =
        new HighScoreManager();

        private float timeRemaining;
        private KeyboardState previousKeyboard;

        private enum GameState
        {
            MainMenu,
            Playing,
            Paused,
            LevelComplete,
            Won,
            Lost
        }

        private GameState currentState = GameState.MainMenu;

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
            levelManager = new LevelManager();

            player = new Player(this);
            Components.Add(player);

            flowerManager = new FlowerManager(this, player);
            Components.Add(flowerManager);

            enemyManager = new EnemyManager(
                this,
                player,
                flowerManager,
                levelManager);

            Components.Add(enemyManager);

            obstacleManager = new ObstacleManager(this);
            Components.Add(obstacleManager);
            player.IsBlocked = obstacleManager.IsBlocked;

            burrow = new Burrow(this);
            Components.Add(burrow);

            ResetBurrow();

            flowerManager.Reset(IsCollectibleBlocked);

            timeRemaining = levelManager.TimeLimit;

            base.Initialize();
        }
        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            background = Content.Load<Texture2D>("GardenBackground");

            hud = new HUD(this);
            menuManager = new MenuManager(this);

            audioManager = new AudioManager(this);
            audioManager.PlayMusic();

            base.LoadContent();
        }
        protected override void Update(GameTime gameTime)
        {
            KeyboardState keyboard = Keyboard.GetState();

            if (keyboard.IsKeyDown(Keys.Escape))
                Exit();

            switch (currentState)
            {
                case GameState.MainMenu:

                    if (KeyPressed(keyboard, Keys.Enter))
                    {
                        RestartGame();
                        audioManager.PlayMusic();
                    }

                    break;

                case GameState.Playing:

                    if (KeyPressed(keyboard, Keys.P))
                    {
                        currentState = GameState.Paused;
                        audioManager.PauseMusic();
                        break;
                    }

                    // Store previous values to detect gameplay events
                    int previousFlowers = flowerManager.FlowersCollected;
                    int previousScore = flowerManager.Score;
                    int previousLives = enemyManager.Lives;
                    bool previousShield = flowerManager.HasShield;

                    timeRemaining -=
                        (float)gameTime.ElapsedGameTime.TotalSeconds;

                    base.Update(gameTime);

                    // Collect regular flowers
                    if (flowerManager.FlowersCollected > previousFlowers)
                        audioManager.PlayFlower();

                    // Collect golden flowers
                    if (flowerManager.Score - previousScore >= 50)
                        audioManager.PlayGoldenFlower();

                    // Activate shield
                    if (flowerManager.HasShield && !previousShield)
                        audioManager.PlayShield();

                    // Take damage
                    if (enemyManager.Lives < previousLives)
                        audioManager.PlayDamage();

                    CheckGameConditions();

                    // Play sounds when entering a new game state
                    if (currentState == GameState.LevelComplete)
                    {
                        audioManager.PauseMusic();
                        audioManager.PlayLevelComplete();
                    }
                    else if (currentState == GameState.Won)
                    {
                        audioManager.StopMusic();
                        audioManager.PlayVictory();
                    }
                    else if (currentState == GameState.Lost)
                    {
                        audioManager.StopMusic();
                        audioManager.PlayGameOver();
                    }

                    break;

                case GameState.Paused:

                    if (KeyPressed(keyboard, Keys.P))
                    {
                        currentState = GameState.Playing;
                        audioManager.PlayMusic();
                    }

                    break;

                case GameState.LevelComplete:

                    if (KeyPressed(keyboard, Keys.Enter))
                    {
                        StartNextLevel();
                        audioManager.PlayMusic();
                    }

                    break;

                case GameState.Won:
                case GameState.Lost:

                    if (KeyPressed(keyboard, Keys.R))
                    {
                        RestartGame();
                        audioManager.PlayMusic();
                    }
                    else if (KeyPressed(keyboard, Keys.M))
                    {
                        currentState = GameState.MainMenu;
                        audioManager.PlayMusic();
                    }

                    break;
            }

            UpdateTitle();

            previousKeyboard = keyboard;
        }
        private bool KeyPressed(
            KeyboardState keyboard, Keys key)
        {
            return keyboard.IsKeyDown(key) &&
                   previousKeyboard.IsKeyUp(key);
        }
        private void ResetBurrow()
        {
            obstacleManager.LoadLevel(levelManager.CurrentLevel);

            Rectangle safeArea = player.Bounds;
            safeArea.Inflate(120, 120);

            burrow.Reset(position =>
                position.Intersects(safeArea) ||
                enemyManager.IsSpawnBlocked(position) ||
                obstacleManager.IsSpawnBlocked(position));
        }

        private bool IsCollectibleBlocked(Rectangle position)
        {
            Rectangle burrowArea = burrow.Bounds;
            burrowArea.Inflate(30, 30);

            return position.Intersects(burrowArea) ||
                   enemyManager.IsSpawnBlocked(position) ||
                   obstacleManager.IsSpawnBlocked(position);
        }
        private void CheckGameConditions()
        {
            // Lose if time or lives run out
            if (enemyManager.Lives <= 0 || timeRemaining <= 0)
            {
                highScoreManager.UpdateHighScore(
                    flowerManager.Score);

                currentState = GameState.Lost;
                return;
            }

            // Unlock the burrow after collecting all flowers
            if (flowerManager.FlowersCollected >=
                levelManager.RequiredFlowers)
            {
                burrow.Unlock();
            }

            // Complete the level only after entering the burrow
            if (burrow.PlayerEntered(player.Bounds))
            {
                if (levelManager.IsFinalLevel)
                {
                    highScoreManager.UpdateHighScore(
                        flowerManager.Score);

                    currentState = GameState.Won;
                }
                else
                {
                    currentState = GameState.LevelComplete;
                }
            }
        }
        private void StartNextLevel()
        {
            levelManager.NextLevel();

            player.Reset();

            enemyManager.LoadLevel();

            ResetBurrow();

            flowerManager.LoadLevel(
                levelManager.RequiredFlowers,
                IsCollectibleBlocked);

            timeRemaining = levelManager.TimeLimit;

            currentState = GameState.Playing;
        }

        private void RestartGame()
        {
            levelManager.Reset();

            player.Reset();

            enemyManager.Reset();

            ResetBurrow();

            flowerManager.Reset(IsCollectibleBlocked);

            timeRemaining = levelManager.TimeLimit;

            currentState = GameState.Playing;
        }

        private void UpdateTitle()
        {
            switch (currentState)
            {
                case GameState.MainMenu:
                    Window.Title =
                        $"Bloom | High Score: {highScoreManager.HighScore} " +
                        "| Press ENTER to Start";
                    break;

                case GameState.Playing:
                    Window.Title =
                        $"Bloom | Level {levelManager.CurrentLevel} | " +
                        $"Lives: {enemyManager.Lives} | " +
                        $"Flowers: {flowerManager.FlowersCollected}/" +
                        $"{levelManager.RequiredFlowers} | " +
                        $"Score: {flowerManager.Score} | " +
                        $"Best: {highScoreManager.HighScore} | " +
                        $"Time: {Math.Ceiling(timeRemaining)} | " +
                        $"Shield: {Math.Ceiling(flowerManager.ShieldTimer)}";
                    break;

                case GameState.Paused:
                    Window.Title =
                        "Bloom | PAUSED | Press P to Resume";
                    break;

                case GameState.LevelComplete:
                    Window.Title =
                        "Bloom | Level Complete! | Press ENTER";
                    break;

                case GameState.Won:
                    Window.Title =
                        $"Bloom | YOU WIN! | Score: {flowerManager.Score} " +
                        $"| Best: {highScoreManager.HighScore} " +
                        "| R to Restart | M for Menu";
                    break;

                case GameState.Lost:
                    Window.Title =
                        $"Bloom | GAME OVER | Score: {flowerManager.Score} " +
                        $"| Best: {highScoreManager.HighScore} " +
                        "| R to Restart | M for Menu";
                    break;
            }
        }
        protected override void UnloadContent()
        {
            audioManager?.Dispose();

            base.UnloadContent();
        }
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(255, 240, 220));

            spriteBatch.Begin(
                samplerState: SamplerState.PointClamp);

            spriteBatch.Draw(
                background,
                new Rectangle(0, 70, 1280, 650),
                Color.White);

            spriteBatch.End();

            player.HasShield = flowerManager.HasShield;
            player.IsInvincible = enemyManager.IsInvincible;
            base.Draw(gameTime);

            spriteBatch.Begin();

            // the scoreboard
            hud.Draw(
                spriteBatch,
                enemyManager,
                flowerManager,
                levelManager,
                highScoreManager,
                timeRemaining);

            // the game screen
            switch (currentState)
            {
                case GameState.MainMenu:
                    menuManager.DrawMainMenu(
                        spriteBatch,
                        gameTime,
                        highScoreManager.HighScore);
                    break;

                case GameState.Paused:
                    menuManager.DrawPaused(spriteBatch);
                    break;

                case GameState.LevelComplete:
                    menuManager.DrawLevelComplete(
                        spriteBatch,
                        levelManager.CurrentLevel,
                        flowerManager.Score);
                    break;

                case GameState.Won:
                    menuManager.DrawEndScreen(
                        spriteBatch,
                        true,
                        flowerManager.Score,
                        highScoreManager.HighScore);
                    break;

                case GameState.Lost:
                    menuManager.DrawEndScreen(
                        spriteBatch,
                        false,
                        flowerManager.Score,
                        highScoreManager.HighScore);
                    break;
            }

            spriteBatch.End();
        }
    }
}