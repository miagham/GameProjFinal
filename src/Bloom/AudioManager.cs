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

        public AudioManager(Game game)
        {
            SoundEffect backgroundMusic =
                game.Content.Load<SoundEffect>("GardenLoop");

            music = backgroundMusic.CreateInstance();
            music.IsLooped = true;
            music.Volume = 0.20f;

            pickFlower = game.Content.Load<SoundEffect>("PickFlower");
            pickGold = game.Content.Load<SoundEffect>("PickGold");
            shieldOn = game.Content.Load<SoundEffect>("ShieldOn");
            damage = game.Content.Load<SoundEffect>("Damage");
            levelClear = game.Content.Load<SoundEffect>("LevelClear");
            victory = game.Content.Load<SoundEffect>("Victory");
            gameOver = game.Content.Load<SoundEffect>("GameOver");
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
            pickFlower.Play(0.45f, 0f, 0f);
        }

        public void PlayGoldenFlower()
        {
            pickGold.Play(0.50f, 0f, 0f);
        }

        public void PlayShield()
        {
            shieldOn.Play(0.50f, 0f, 0f);
        }

        public void PlayDamage()
        {
            damage.Play(0.50f, 0f, 0f);
        }

        public void PlayLevelComplete()
        {
            levelClear.Play(0.55f, 0f, 0f);
        }

        public void PlayVictory()
        {
            victory.Play(0.60f, 0f, 0f);
        }

        public void PlayGameOver()
        {
            gameOver.Play(0.55f, 0f, 0f);
        }

        public void Dispose()
        {
            music.Dispose();
        }
    }
}