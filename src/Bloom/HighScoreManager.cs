using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace Bloom
{
    public class HighScoreManager
    {
        private readonly string filePath;

        public int HighScore { get; private set; }

        public HighScoreManager()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "Bloom");

            filePath = Path.Combine(folder, "highscore.txt");

            LoadHighScore();
        }

        private void LoadHighScore()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string data = File.ReadAllText(filePath);

                    if (int.TryParse(data, out int score))
                    {
                        HighScore = Math.Max(0, score);
                    }
                }
            }
            catch (IOException)
            {
                HighScore = 0;
            }
            catch (UnauthorizedAccessException)
            {
                HighScore = 0;
            }
        }

        public void UpdateHighScore(int score)
        {
            if (score <= HighScore)
                return;

            HighScore = score;

            try
            {
                Directory.CreateDirectory(
                    Path.GetDirectoryName(filePath)!);

                File.WriteAllText(
                    filePath, HighScore.ToString());
            }
            catch (IOException)
            {
                // Keep the score for the current session.
            }
            catch (UnauthorizedAccessException)
            {
                // Keep the score for the current session.
            }
        }
    }
}
