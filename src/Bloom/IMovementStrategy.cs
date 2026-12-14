using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Bloom
{
    public interface IMovementStrategy
    {
        Vector2 Move(
            Vector2 position,
            Vector2 playerPosition,
            float deltaTime,
            Rectangle boundaries,
            int size);
    }
}