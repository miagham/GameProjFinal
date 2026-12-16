using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace Bloom
{
    public class MenuManager
    {
        private readonly SpriteFont titleFont;
        private readonly SpriteFont font;
        private readonly Texture2D pixel;
        private readonly Texture2D flower;
        private readonly Texture2D bunny;

        private readonly Color cream = new Color(255, 240, 220);
        private readonly Color brown = new Color(87, 55, 42);
        private readonly Color pink = new Color(210, 75, 120);

        public MenuManager(Game game)
        {
            titleFont = game.Content.Load<SpriteFont>("TitleFont");
            font = game.Content.Load<SpriteFont>("GameFont");
            flower = game.Content.Load<Texture2D>("Flower");
            bunny = game.Content.Load<Texture2D>("Bunny");

            pixel = new Texture2D(game.GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });
        }

        private void DrawPanel(SpriteBatch spriteBatch)
        {
            // Dim the garden
            spriteBatch.Draw(
                pixel,
                new Rectangle(0, 0, 1280, 720),
                Color.Black * 0.35f);

            // Panel shadow
            spriteBatch.Draw(
                pixel,
                new Rectangle(350, 160, 600, 420),
                Color.Black * 0.25f);

            // Brown border
            spriteBatch.Draw(
                pixel,
                new Rectangle(340, 150, 600, 420),
                brown);

            // Cream background
            spriteBatch.Draw(
                pixel,
                new Rectangle(346, 156, 588, 408),
                cream);

            // Decorative flowers
            spriteBatch.Draw(
                flower,
                new Rectangle(380, 185, 50, 60),
                Color.White);

            spriteBatch.Draw(
                flower,
                new Rectangle(850, 185, 50, 60),
                Color.White);
        }

        private void DrawCenteredText(
            SpriteBatch spriteBatch,
            string text,
            float y,
            float scale,
            Color color)
        {
            Vector2 size = font.MeasureString(text);

            Vector2 origin = size / 2;

            spriteBatch.DrawString(
                font,
                text,
                new Vector2(640, y),
                color,
                0f,
                origin,
                scale,
                SpriteEffects.None,
                0f);
        }
            private void DrawTitle(
             SpriteBatch spriteBatch,
               string text,
               float y,
               float scale)
            {
            Vector2 size = titleFont.MeasureString(text);
            Vector2 origin = size / 2;

            // Soft title shadow
            spriteBatch.DrawString(
                titleFont,
                text,
                new Vector2(642, y + 3),
                brown * 0.25f,
                0f,
                origin,
                scale,
                SpriteEffects.None,
                0f);

            // Main title
            spriteBatch.DrawString(
                titleFont,
                text,
                new Vector2(640, y),
                pink,
                0f,
                origin,
                scale,
                SpriteEffects.None,
                0f);
            }
        public void DrawMainMenu(
           SpriteBatch spriteBatch,
           GameTime gameTime,
           int highScore)
        {
            DrawPanel(spriteBatch);

            float pulse = 1f + 0.04f *
                (float)Math.Sin(
                    gameTime.TotalGameTime.TotalSeconds * 3);

            DrawTitle(spriteBatch, "Bloom", 215, pulse);

            spriteBatch.Draw(
                bunny,
                new Rectangle(600, 260, 80, 95),
                Color.White);

            DrawCenteredText(spriteBatch,
              "Collect flowers, avoid bugs and get home!",
                390, 1f, brown);

            DrawCenteredText(spriteBatch,
                $"High Score: {highScore}",
                435, 1f, brown);

            DrawCenteredText(spriteBatch,
                "Press ENTER to Play",
                485, 1.2f, pink);

            DrawCenteredText(spriteBatch,
                "WASD / Arrow Keys to Move | P to Pause",
                530, 0.85f, brown);
        }

        public void DrawPaused(SpriteBatch spriteBatch)
        {
            DrawPanel(spriteBatch);

            DrawTitle(spriteBatch, "Paused", 230, 1f);

            DrawCenteredText(spriteBatch,
                "Press P to Resume",
                350, 1.5f, brown);

            DrawCenteredText(spriteBatch,
                "Press ESC to Exit",
                420, 1.2f, brown);
        }

        public void DrawLevelComplete(
            SpriteBatch spriteBatch,
            int level,
            int score)
        {
            DrawPanel(spriteBatch);

            DrawTitle(spriteBatch, "Level Complete!", 225, 0.75f); ;

            DrawCenteredText(spriteBatch,
                $"Garden {level} Restored!",
                320, 1.5f, brown);

            DrawCenteredText(spriteBatch,
                $"Score: {score}",
                380, 1.4f, brown);

            DrawCenteredText(spriteBatch,
                "Press ENTER to Continue",
                480, 1.4f, pink);
        }

        public void DrawEndScreen(
            SpriteBatch spriteBatch,
            bool won,
            int score,
            int highScore)
        {
            DrawPanel(spriteBatch);

            string title = won ? "You Win!" : "Game Over";

            string message = won
                ? "All three gardens have been restored!"
                : "Better luck next time!";

            DrawTitle(spriteBatch, title, 220, 0.9f);

            DrawCenteredText(spriteBatch,
                message, 295, 1.2f, brown);

            DrawCenteredText(spriteBatch,
                $"Final Score: {score}",
                350, 1.4f, brown);

            DrawCenteredText(spriteBatch,
                $"High Score: {highScore}",
                395, 1.4f, brown);

            DrawCenteredText(spriteBatch,
                "Press R to Play Again",
                465, 1.4f, pink);

            DrawCenteredText(spriteBatch,
                "Press M for Main Menu",
                515, 1.2f, brown);
        }
    }
}