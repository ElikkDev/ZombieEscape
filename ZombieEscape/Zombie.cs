using ZombieEscape;
using System;
class Zombie
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public char Symbol { get; } = 'Z';
    public bool IsAlive { get; private set; } = true;

    public Zombie(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void MoveTowards(int targetX, int targetY)
    {
        if (X < targetX) X++;
        else if (X > targetX) X--;

        if (Y < targetY) Y++;
        else if (Y > targetY) Y--;
    }

    public void Kill()
    {
        IsAlive = false;
    }
}
