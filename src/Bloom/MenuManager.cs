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
        // Displays the audio settings menu.
        public void DrawSettings(
     SpriteBatch spriteBatch,
     AudioSettings settings,
     int selectedOption)
        {
            DrawPanel(spriteBatch);

            DrawTitle(spriteBatch, "Settings", 215, 1f);

            DrawVolumeBar(
                spriteBatch,
                "Music",
                settings.MusicVolume,
                settings.MusicMuted,
                290,
                selectedOption == 0);

            DrawVolumeBar(
                spriteBatch,
                "Sound Effects",
                settings.EffectsVolume,
                settings.EffectsMuted,
                385,
                selectedOption == 1);

            // Music mute button
            DrawSettingsButton(
                spriteBatch,
                new Rectangle(850, 308, 80, 32),
                settings.MusicMuted ? "Unmute" : "Mute");

            // Sound effects mute button
            DrawSettingsButton(
                spriteBatch,
                new Rectangle(850, 403, 80, 32),
                settings.EffectsMuted ? "Unmute" : "Mute");

            DrawCenteredText(spriteBatch,
                "Click or drag the bars to adjust volume",
                470, 1f, brown);

            // Save and close button
            DrawSettingsButton(
                spriteBatch,
                new Rectangle(560, 500, 160, 42),
                "Save & Close");
        }
        private void DrawSettingsButton(
           SpriteBatch spriteBatch,
           Rectangle bounds,
           string text)
        {
            var mouse = Microsoft.Xna.Framework.Input.Mouse.GetState();

            bool hovering = bounds.Contains(mouse.Position);

            Color buttonColor = hovering
                ? new Color(255, 160, 185)
                : new Color(255, 205, 215);

            // Button border
            spriteBatch.Draw(pixel, bounds, brown);

            // Button background
            Rectangle inside = bounds;
            inside.Inflate(-2, -2);

            spriteBatch.Draw(pixel, inside, buttonColor);

            // Center the button text
            Vector2 textSize = font.MeasureString(text);

            spriteBatch.DrawString(
                font,
                text,
                bounds.Center.ToVector2(),
                brown,
                0f,
                textSize / 2,
                1f,
                SpriteEffects.None,
                0f);
        }
        // Draws an individual volume bar.
        private void DrawVolumeBar(
            SpriteBatch spriteBatch,
            string label,
            int volume,
            bool muted,
            int y,
            bool selected)
        {
            Color labelColor = selected ? pink : brown;

            string displayValue = muted ? "Muted" : volume + "%";

            string text = selected
                ? "> " + label + "   " + displayValue + " <"
                : label + "   " + displayValue;

            DrawCenteredText(spriteBatch,
                text, y, 1.2f, labelColor);

            // Volume bar border
            spriteBatch.Draw(pixel,
                new Rectangle(437, y + 20, 406, 26),
                selected ? pink : brown);

            // Empty volume bar
            spriteBatch.Draw(pixel,
                new Rectangle(440, y + 23, 400, 20),
                new Color(235, 215, 200));

            // Filled volume bar
            int fillWidth = muted ? 0 : volume * 4;

            if (fillWidth > 0)
            {
                spriteBatch.Draw(pixel,
                    new Rectangle(440, y + 23, fillWidth, 20),
                    new Color(255, 145, 175));
            }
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