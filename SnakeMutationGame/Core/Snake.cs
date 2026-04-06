using System.Collections.Generic;
using SnakeMutationGame.Enums;
using SnakeMutationGame.Models;

namespace SnakeMutationGame.Core
{
    public class Snake
    {
        private readonly List<Position> _body = new List<Position>();
        private int _pendingGrowth;

        public Direction Direction { get; private set; }
        public Position Head => _body[0];
        public IReadOnlyList<Position> Body => _body;

        public Snake()
        {
            Reset();
        }

        public void Reset()
        {
            _body.Clear();
            _pendingGrowth = 0;
            Direction = GameConfig.StartDirection;

            int startX = GameConfig.GridColumns / 2;
            int startY = GameConfig.GridRows / 2;

            // Head first, then body segments trailing to the left
            for (int i = 0; i < GameConfig.StartLength; i++)
                _body.Add(new Position(startX - i, startY));
        }

        // Returns false if the move results in a collision (game over).
        public bool Move(IReadOnlyList<Position> walls = null)
        {
            var newHead = NextHeadPosition();

            // Bounds check
            if (newHead.X < 0 || newHead.X >= GameConfig.GridColumns ||
                newHead.Y < 0 || newHead.Y >= GameConfig.GridRows)
                return false;

            // Wall check
            if (walls != null)
            {
                foreach (var w in walls)
                    if (w == newHead) return false;
            }

            // Self-collision check — exclude the tail only if it will move away this tick
            int checkLength = _pendingGrowth > 0 ? _body.Count : _body.Count - 1;
            for (int i = 0; i < checkLength; i++)
                if (_body[i] == newHead) return false;

            _body.Insert(0, newHead);

            if (_pendingGrowth > 0)
                _pendingGrowth--;
            else
                _body.RemoveAt(_body.Count - 1);

            return true;
        }

        // Queue one extra segment to be added on the next move tick.
        public void Grow() => _pendingGrowth++;

        // Applies a direction change; silently ignores direct reversals.
        public void SetDirection(Direction requested)
        {
            if (requested != Opposite(Direction))
                Direction = requested;
        }

        private Position NextHeadPosition()
        {
            return Direction switch
            {
                Direction.Up    => new Position(Head.X,     Head.Y - 1),
                Direction.Down  => new Position(Head.X,     Head.Y + 1),
                Direction.Left  => new Position(Head.X - 1, Head.Y),
                Direction.Right => new Position(Head.X + 1, Head.Y),
                _               => Head
            };
        }

        public static Direction Opposite(Direction d) => d switch
        {
            Direction.Up    => Direction.Down,
            Direction.Down  => Direction.Up,
            Direction.Left  => Direction.Right,
            Direction.Right => Direction.Left,
            _               => d
        };
    }
}
