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

        public bool FacingRight { get; private set; }

        public float Rotation { get; private set; }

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
            Vector2 previousPosition = Position;

            Position = movementStrategy.Move(
                Position,
                playerPosition,
                deltaTime,
                boundaries,
                Size);

            Vector2 movement = Position - previousPosition;

            // Track horizontal movement
            if (movement.X > 0)
                FacingRight = true;
            else if (movement.X < 0)
                FacingRight = false;

            // Rotate beetles toward their movement
            if (Type == EnemyType.Beetle &&
                movement != Vector2.Zero)
            {
                Rotation = (float)Math.Atan2(
                    movement.Y, movement.X)
                    + MathHelper.PiOver2;
            }
        }
    }
}