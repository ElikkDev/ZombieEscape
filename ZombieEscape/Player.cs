using System;

class Player
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public char Symbol { get; } = '@';
    public int HP { get; private set; } = 100;
    public ConsoleKey LastDirection { get; private set; } = ConsoleKey.RightArrow;

    public void Move(ConsoleKey key, int maxWidth, int maxHeight)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                if (Y > 0) Y--;
                LastDirection = ConsoleKey.UpArrow;
                break;
            case ConsoleKey.DownArrow:
                if (Y < maxHeight - 1) Y++;
                LastDirection = ConsoleKey.DownArrow;
                break;
            case ConsoleKey.LeftArrow:
                if (X > 0) X--;
                LastDirection = ConsoleKey.LeftArrow;
                break;
            case ConsoleKey.RightArrow:
                if (X < maxWidth - 1) X++;
                LastDirection = ConsoleKey.RightArrow;
                break;
        }
    }



    public Player(int startX, int startY)
    {
        X = startX;
        Y = startY;
    }

    public void TakeDamage(int amount)
    {
        HP -= amount;
        if (HP < 0) HP = 0;
    }

    public void Heal(int amount)
    {
        HP += amount;
        if (HP > 100) HP = 100;
    }
}
