using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZombieEscape
{
    class HealthPack
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; } = '+';
        public bool IsActive { get; private set; } = true;

        public HealthPack(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void PickUp()
        {
            IsActive = false;
        }
    }

}
