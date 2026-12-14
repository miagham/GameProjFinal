using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Bloom
{
    public class BeeMovement : IMovementStrategy
    {
        private float speed;

        public BeeMovement(float speed)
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
            position.X += speed * deltaTime;

            if (position.X <= boundaries.Left ||
                position.X >= boundaries.Right - size)
            {
                position.X = MathHelper.Clamp(
                    position.X,
                    boundaries.Left,
                    boundaries.Right - size);

                speed *= -1;
            }

            return position;
        }
    }
}