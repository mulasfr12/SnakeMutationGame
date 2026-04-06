using System;
using System.Collections.Generic;
using SnakeMutationGame.Models;

namespace SnakeMutationGame.Core
{
    // Golden food that appears with 20% chance after regular food is eaten.
    // Worth 50 points but expires after 8 seconds if not collected.
    public class SpecialFood
    {
        private static readonly Random _random = new Random();

        public const int Points         = 50;
        public const float SpawnChance  = 0.20f;
        public const float Lifetime     = 8f;

        public Position Position  { get; private set; }
        public bool IsActive      { get; private set; }
        public float TimeLeft     { get; private set; }

        // Fraction of lifetime remaining — used for pulsing render effect
        public float LifeFraction => IsActive ? TimeLeft / Lifetime : 0f;

        public void Update(float dt)
        {
            if (!IsActive) return;
            TimeLeft -= dt;
            if (TimeLeft <= 0f) Despawn();
        }

        // Called after the player eats regular food. Returns true if spawned.
        public bool TrySpawn(IReadOnlyList<Position> snakeBody, IReadOnlyList<Position> walls)
        {
            if (IsActive) return false;
            if (_random.NextDouble() > SpawnChance) return false;

            var pos = PickEmptyCell(snakeBody, walls);
            if (!pos.HasValue) return false;

            Position = pos.Value;
            IsActive = true;
            TimeLeft = Lifetime;
            return true;
        }

        // Forcibly despawn — called after a map mutation so it never sits on a wall
        public void Despawn()
        {
            IsActive = false;
            TimeLeft = 0f;
        }

        private static Position? PickEmptyCell(
            IReadOnlyList<Position> snakeBody,
            IReadOnlyList<Position> walls)
        {
            var occupied = new HashSet<Position>(snakeBody);
            if (walls != null)
                foreach (var w in walls) occupied.Add(w);

            var available = new List<Position>(GameConfig.GridColumns * GameConfig.GridRows);
            for (int x = 0; x < GameConfig.GridColumns; x++)
                for (int y = 0; y < GameConfig.GridRows; y++)
                {
                    var pos = new Position(x, y);
                    if (!occupied.Contains(pos))
                        available.Add(pos);
                }

            if (available.Count == 0) return null;
            return available[_random.Next(available.Count)];
        }
    }
}
