using System.Collections.Generic;
using SnakeMutationGame.Models;

namespace SnakeMutationGame.Core
{
    public class MapLayout
    {
        private readonly List<Position> _wallList;
        private readonly HashSet<Position> _wallSet;

        public string Name { get; }

        // IReadOnlyList so it can be passed directly to Snake.Move and Food.Spawn
        public IReadOnlyList<Position> Walls => _wallList;

        public MapLayout(string name, IEnumerable<Position> walls)
        {
            Name = name;
            _wallList = new List<Position>(walls);
            _wallSet  = new HashSet<Position>(_wallList);
        }

        // O(1) membership test — used by MapManager fairness checks
        public bool IsWall(Position pos) => _wallSet.Contains(pos);
    }
}
