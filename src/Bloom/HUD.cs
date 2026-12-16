using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace Bloom
{
    public class HUD
    {
        private readonly SpriteFont font;
        private readonly Texture2D heartTexture;
        private readonly Texture2D flowerTexture;
        private readonly Texture2D clockTexture;
        private readonly Texture2D shieldTexture;

        private readonly Color textColor =
            new Color(87, 55, 42);

        public HUD(Game game)
        {
            font = game.Content.Load<SpriteFont>("GameFont");

            heartTexture =
                game.Content.Load<Texture2D>("Heart");

            flowerTexture =
                game.Content.Load<Texture2D>("Flower");

            clockTexture =
                game.Content.Load<Texture2D>("Clock");

            shieldTexture =
                game.Content.Load<Texture2D>("Shield");
        }

        public void Draw(
            SpriteBatch spriteBatch,
            EnemyManager enemyManager,
            FlowerManager flowerManager,
            LevelManager levelManager,
            HighScoreManager highScoreManager,
            float timeRemaining)
        {
            // Player lives
            for (int i = 0; i < 3; i++)
            {
                Color color = i < enemyManager.Lives
                    ? Color.White
                    : Color.White * 0.25f;

                spriteBatch.Draw(
                    heartTexture,
                    new Rectangle(25 + i * 44, 16, 38, 38),
                    color);
            }

            // Current level
            DrawText(spriteBatch,
                $"Level {levelManager.CurrentLevel}", 190);

            // Flower counter
            spriteBatch.Draw(
                flowerTexture,
                new Rectangle(335, 14, 36, 42),
                Color.White);

            DrawText(spriteBatch,
                $"{flowerManager.FlowersCollected}/" +
                $"{levelManager.RequiredFlowers}", 385);

            // Countdown timer
            spriteBatch.Draw(
                clockTexture,
                new Rectangle(490, 14, 42, 42),
                Color.White);

            int seconds = Math.Max(
                0, (int)Math.Ceiling(timeRemaining));

            string timer =
                $"{seconds / 60}:{seconds % 60:00}";

            DrawText(spriteBatch, timer, 545);

            // Current score
            DrawText(spriteBatch,
                $"Score: {flowerManager.Score}", 680);

            // Display the current objective or high score
            if (flowerManager.FlowersCollected >=
                levelManager.RequiredFlowers)
            {
                string message = "Find your way home!";

                float scale = 0.95f;

                float y = (70 - font.MeasureString(message).Y
                    * scale) / 2;

                spriteBatch.DrawString(
                    font,
                    message,
                    new Vector2(875, y),
                    new Color(185, 55, 110),
                    0f,
                    Vector2.Zero,
                    scale,
                    SpriteEffects.None,
                    0f);
            }
            else
            {
                DrawText(spriteBatch,
                    $"Best: {highScoreManager.HighScore}", 890);
            }

            // Active shield
            if (flowerManager.HasShield)
            {
                spriteBatch.Draw(
                    shieldTexture,
                    new Rectangle(1120, 15, 40, 40),
                    Color.White);

                DrawText(spriteBatch,
                    $"{Math.Ceiling(flowerManager.ShieldTimer)}s",
                    1170);
            }
        }

        private void DrawText(
            SpriteBatch spriteBatch,
            string text,
            int x)
        {
            float scale = 1.2f;

            float y = (70 - font.MeasureString(text).Y
                * scale) / 2;

            spriteBatch.DrawString(
                font,
                text,
                new Vector2(x, y),
                textColor,
                0f,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0f);
        }
    }
}