using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bloom
{
    public class LevelManager
    {
        public int CurrentLevel { get; private set; } = 1;

        public const int MaxLevel = 3;

        public int RequiredFlowers => CurrentLevel switch
        {
            1 => 5,
            2 => 8,
            3 => 10,
            _ => 5
        };

        public int BeeCount => 2;

        public int WaspCount => CurrentLevel >= 2 ? 1 : 0;

        public int BeetleCount => CurrentLevel >= 3 ? 1 : 0;

        public float TimeLimit => 60f;

        public bool IsFinalLevel => CurrentLevel == MaxLevel;

        public void NextLevel()
        {
            if (CurrentLevel < MaxLevel)
            {
                CurrentLevel++;
            }
        }

        public void Reset()
        {
            CurrentLevel = 1;
        }
    }
}