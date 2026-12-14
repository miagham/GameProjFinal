using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Bloom
{
    public enum EnemyType
    {
        Bee,
        Wasp,
        Beetle
    }

    public class Enemy
    {
        private readonly IMovementStrategy movementStrategy;

        public Vector2 Position { get; private set; }

        public EnemyType Type { get; }

        public int Size { get; } = 40;

        public Rectangle Bounds => new Rectangle(
            (int)Position.X,
            (int)Position.Y,
            Size,
            Size);

        public Enemy(
            Vector2 position,
            EnemyType type,
            IMovementStrategy movementStrategy)
        {
            Position = position;
            Type = type;
            this.movementStrategy = movementStrategy;
        }

        public void Update(
            Vector2 playerPosition,
            float deltaTime,
            Rectangle boundaries)
        {
            Position = movementStrategy.Move(
                Position,
                playerPosition,
                deltaTime,
                boundaries,
                Size);
        }
    }
}