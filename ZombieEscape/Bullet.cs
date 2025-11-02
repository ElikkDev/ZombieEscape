
  class Bullet
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public char Symbol { get; } = '*';
        public bool IsActive { get; private set; } = true;

        private int dx;
        private int dy;

        public Bullet(int startX, int startY, ConsoleKey direction)
        {
            X = startX;
            Y = startY;

            switch (direction)
            {
                case ConsoleKey.UpArrow: dx = 0; dy = -1; break;
                case ConsoleKey.DownArrow: dx = 0; dy = 1; break;
                case ConsoleKey.LeftArrow: dx = -1; dy = 0; break;
                case ConsoleKey.RightArrow: dx = 1; dy = 0; break;
            }
        }

        public void Update(int maxWidth, int maxHeight)
        {
            X += dx;
            Y += dy;

            if (X < 0 || X >= maxWidth || Y < 0 || Y >= maxHeight)
                IsActive = false;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }


