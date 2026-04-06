using System;
using System.Collections.Generic;
using SnakeMutationGame.Models;

namespace SnakeMutationGame.Core
{
    public class Food
    {
        private static readonly Random _random = new Random();

        public Position Position { get; private set; }

        public Food()
        {
            Position = new Position(0, 0);
        }

        // Picks a random empty cell that is not occupied by the snake or any wall.
        public void Spawn(IReadOnlyList<Position> snakeBody, IReadOnlyList<Position> walls)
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

            if (available.Count > 0)
                Position = available[_random.Next(available.Count)];
        }
    }
}
