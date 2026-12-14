using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Bloom
{
    public class BeetleMovement : IMovementStrategy
    {
        private Vector2 velocity;

        public BeetleMovement(float speed)
        {
            velocity = Vector2.Normalize(
                new Vector2(1, 1)) * speed;
        }

        public Vector2 Move(
            Vector2 position,
            Vector2 playerPosition,
            float deltaTime,
            Rectangle boundaries,
            int size)
        {
            position += velocity * deltaTime;

            if (position.X <= boundaries.Left ||
                position.X >= boundaries.Right - size)
            {
                velocity.X *= -1;
            }

            if (position.Y <= boundaries.Top ||
                position.Y >= boundaries.Bottom - size)
            {
                velocity.Y *= -1;
            }

            position = Vector2.Clamp(
                position,
                new Vector2(
                    boundaries.Left,
                    boundaries.Top),
                new Vector2(
                    boundaries.Right - size,
                    boundaries.Bottom - size));

            return position;
        }
    }
}