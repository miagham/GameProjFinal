using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Bloom
{
    public class WaspMovement : IMovementStrategy
    {
        private readonly float speed;

        public WaspMovement(float speed)
        {
            this.speed = speed;
        }

        public Vector2 Move(
            Vector2 position,
            Vector2 playerPosition,
            float deltaTime,
            Rectangle boundaries,
            int size)
        {
            Vector2 direction = playerPosition - position;

            float distance = direction.Length();

            if (distance > 0)
            {
                direction.Normalize();

                float movement = MathHelper.Min(
                    speed * deltaTime, distance);

                position += direction * movement;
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