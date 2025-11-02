using System;
using System.Collections.Generic;
using System.Threading;
using ZombieEscape;

using System;
using System.Collections.Generic;
using System.Threading;

class Game
{
    private bool _isRunning = true;

    private const int Width = 40;
    private const int Height = 20;

    private Player _player;
    private List<Bullet> _bullets = new List<Bullet>();
    private List<Zombie> _zombies = new List<Zombie>();
    private List<HealthPack> _healthPacks = new List<HealthPack>();
    private Random _random = new Random();

    private int _spawnTimer = 0;
    private int _score = 0;

    public Game()
    {
        _player = new Player(Width / 2, Height / 2);
    }

    public void Run()
    {
        Console.CursorVisible = false;

        while (_isRunning)
        {
            HandleInput();
            Update();
            Draw();
            Thread.Sleep(100);
        }
    }

    private void HandleInput()
    {
        if (Console.KeyAvailable)
        {
            ConsoleKey key = Console.ReadKey(true).Key;
            _player.Move(key, Width, Height);

            if (key == ConsoleKey.Spacebar)
            {
                _bullets.Add(new Bullet(_player.X, _player.Y, _player.LastDirection));
            }
        }
    }

    private void Update()
    {
        // Update bullets
        for (int i = 0; i < _bullets.Count; i++)
        {
            _bullets[i].Update(Width, Height);

            if (!_bullets[i].IsActive)
            {
                _bullets.RemoveAt(i);
                i--;
            }
        }

        // Spawn zombies
        _spawnTimer++;
        if (_spawnTimer >= 20)
        {
            SpawnZombie();
            _spawnTimer = 0;
        }

        // Spawn health packs случайно
        if (_random.Next(50) == 0)
        {
            int x = _random.Next(Width);
            int y = _random.Next(Height);
            _healthPacks.Add(new HealthPack(x, y));
        }

        // Move zombies
        foreach (var zombie in _zombies)
        {
            zombie.MoveTowards(_player.X, _player.Y);

            // Урон от зомби
            if (zombie.X == _player.X && zombie.Y == _player.Y)
            {
                _player.TakeDamage(20);
                if (_player.HP <= 0)
                {
                    _isRunning = false;
                    Console.Clear();
                    Console.WriteLine("💀 GAME OVER! Тебя съели зомби!");
                    return;
                }
            }
        }

        // Bullet → Zombie collision
        foreach (var bullet in _bullets)
        {
            foreach (var zombie in _zombies)
            {
                if (bullet.X == zombie.X && bullet.Y == zombie.Y)
                {
                    bullet.Deactivate();
                    zombie.Kill();
                    _score += 1;
                }
            }
        }

        _zombies.RemoveAll(z => !z.IsAlive);
        _bullets.RemoveAll(b => !b.IsActive);

        // Player → HealthPack collision
        foreach (var pack in _healthPacks)
        {
            if (pack.IsActive && pack.X == _player.X && pack.Y == _player.Y)
            {
                _player.Heal(20);
                pack.PickUp();
            }
        }
        _healthPacks.RemoveAll(p => !p.IsActive);
    }

    private void Draw()
    {
        Console.Clear();

        // Draw UI
        Console.SetCursorPosition(0, 0);
        Console.WriteLine($"HP: {_player.HP}   Score: {_score}");

        // Draw player
        Console.SetCursorPosition(_player.X, _player.Y);
        Console.Write(_player.Symbol);

        // Draw bullets
        foreach (var bullet in _bullets)
        {
            if (bullet.X >= 0 && bullet.X < Width && bullet.Y >= 0 && bullet.Y < Height)
            {
                Console.SetCursorPosition(bullet.X, bullet.Y);
                Console.Write(bullet.Symbol);
            }
        }

        // Draw zombies
        foreach (var zombie in _zombies)
        {
            if (zombie.X >= 0 && zombie.X < Width && zombie.Y >= 0 && zombie.Y < Height)
            {
                Console.SetCursorPosition(zombie.X, zombie.Y);
                Console.Write(zombie.Symbol);
            }
        }

        // Draw health packs
        foreach (var pack in _healthPacks)
        {
            Console.SetCursorPosition(pack.X, pack.Y);
            Console.Write(pack.Symbol);
        }
    }

    private void SpawnZombie()
    {
        int side = _random.Next(4);
        int x = 0, y = 0;

        switch (side)
        {
            case 0: x = 0; y = _random.Next(Height); break;
            case 1: x = Width - 1; y = _random.Next(Height); break;
            case 2: x = _random.Next(Width); y = 0; break;
            case 3: x = _random.Next(Width); y = Height - 1; break;
        }

        _zombies.Add(new Zombie(x, y));
    }
}

