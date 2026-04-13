using System.Collections.Generic;
using SnakeMutationGame.Models;

namespace SnakeMutationGame.Core
{
    public class MapLayout
    {
        private readonly List<Position> _wallList;
        private readonly HashSet<Position> _wallSet;

        public string Name { get; }
        public IReadOnlyList<Position> Walls => _wallList;

        public MapLayout(string name, IEnumerable<Position> walls)
        {
            Name = name;
            _wallList = new List<Position>(walls);
            _wallSet  = new HashSet<Position>(_wallList);
        }

        public bool IsWall(Position pos) => _wallSet.Contains(pos);
    }
}
