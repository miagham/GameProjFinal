using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Bloom
{
    // Stores and saves the player's audio preferences.
    public class AudioSettings
    {
        public int MusicVolume { get; set; } = 20;
        public int EffectsVolume { get; set; } = 50;

        public bool MusicMuted { get; set; } = false;
        public bool EffectsMuted { get; set; } = false;

        private static readonly string filePath = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "Bloom",
            "AudioSettings.json");

        // Saves preferences between game sessions.
        public void Save()
        {
            try
            {
                Directory.CreateDirectory(
                    Path.GetDirectoryName(filePath)!);

                string json = JsonSerializer.Serialize(this);

                File.WriteAllText(filePath, json);
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is UnauthorizedAccessException)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        // Loads saved settings or uses the default values.
        public static AudioSettings Load()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);

                    AudioSettings settings =
                        JsonSerializer.Deserialize<AudioSettings>(json)
                        ?? new AudioSettings();

                    settings.MusicVolume =
                        Math.Clamp(settings.MusicVolume, 0, 100);

                    settings.EffectsVolume =
                        Math.Clamp(settings.EffectsVolume, 0, 100);

                    return settings;
                }
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is UnauthorizedAccessException ||
                ex is JsonException)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return new AudioSettings();
        }
    }
}