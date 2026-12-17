using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace Bloom
{
    public class AudioManager : IDisposable
    {
        private readonly SoundEffectInstance music;

        private readonly SoundEffect pickFlower;
        private readonly SoundEffect pickGold;
        private readonly SoundEffect shieldOn;
        private readonly SoundEffect damage;
        private readonly SoundEffect levelClear;
        private readonly SoundEffect victory;
        private readonly SoundEffect gameOver;

        public AudioSettings Settings { get; }

        public AudioManager(Game game)
        {
            Settings = AudioSettings.Load();

            SoundEffect backgroundMusic =
                game.Content.Load<SoundEffect>("GardenLoop");

            music = backgroundMusic.CreateInstance();
            music.IsLooped = true;

            pickFlower = game.Content.Load<SoundEffect>("PickFlower");
            pickGold = game.Content.Load<SoundEffect>("PickGold");
            shieldOn = game.Content.Load<SoundEffect>("ShieldOn");
            damage = game.Content.Load<SoundEffect>("Damage");
            levelClear = game.Content.Load<SoundEffect>("LevelClear");
            victory = game.Content.Load<SoundEffect>("Victory");
            gameOver = game.Content.Load<SoundEffect>("GameOver");

            ApplySettings();
        }

        // Updates music volume immediately.
        public void ApplySettings()
        {
            music.Volume = Settings.MusicMuted
                ? 0f
                : Settings.MusicVolume / 100f;
        }

        // Controls all sound effect volumes independently.
        private void PlayEffect(SoundEffect effect)
        {
            if (!Settings.EffectsMuted)
            {
                float volume = Settings.EffectsVolume / 100f;
                effect.Play(volume, 0f, 0f);
            }
        }

        public void PlayMusic()
        {
            if (music.State == SoundState.Stopped)
                music.Play();
            else if (music.State == SoundState.Paused)
                music.Resume();
        }

        public void PauseMusic()
        {
            if (music.State == SoundState.Playing)
                music.Pause();
        }

        public void StopMusic()
        {
            music.Stop();
        }

        public void PlayFlower()
        {
            PlayEffect(pickFlower);
        }

        public void PlayGoldenFlower()
        {
            PlayEffect(pickGold);
        }

        public void PlayShield()
        {
            PlayEffect(shieldOn);
        }

        public void PlayDamage()
        {
            PlayEffect(damage);
        }

        public void PlayLevelComplete()
        {
            PlayEffect(levelClear);
        }

        public void PlayVictory()
        {
            PlayEffect(victory);
        }

        public void PlayGameOver()
        {
            PlayEffect(gameOver);
        }

        public void Dispose()
        {
            music.Dispose();
        }
    }
}