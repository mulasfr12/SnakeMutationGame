using System;
using System.Collections.Generic;
using SnakeMutationGame.Models;

namespace SnakeMutationGame.Core
{
    public class MapManager
    {
        private static readonly Random _random = new Random();

        private readonly List<MapLayout> _layouts;
        private int _currentIndex = 0;
        private int _pendingIndex = -1;

        public MapLayout Current => _layouts[_currentIndex];
        public MapLayout Pending => _pendingIndex >= 0 ? _layouts[_pendingIndex] : null;

        public MapManager()
        {
            _layouts = BuildLayouts();
        }

        public bool PrepareNextMap(IReadOnlyList<Position> snakeBody, Position foodPos)
        {
            var candidates = new List<int>(_layouts.Count - 1);
            for (int i = 0; i < _layouts.Count; i++)
                if (i != _currentIndex) candidates.Add(i);

            Shuffle(candidates);

            foreach (int idx in candidates)
            {
                if (IsSafe(_layouts[idx], snakeBody, foodPos))
                {
                    _pendingIndex = idx;
                    return true;
                }
            }

            _pendingIndex = -1;
            return false;
        }

        public bool CommitMutation()
        {
            if (_pendingIndex < 0) return false;
            _currentIndex = _pendingIndex;
            _pendingIndex = -1;
            return true;
        }

        public bool IsPendingWall(Position pos) =>
            _pendingIndex >= 0 && _layouts[_pendingIndex].IsWall(pos);

        private static bool IsSafe(MapLayout layout, IReadOnlyList<Position> snakeBody, Position foodPos)
        {
            if (layout.IsWall(foodPos)) return false;
            foreach (var seg in snakeBody)
                if (layout.IsWall(seg)) return false;
            return true;
        }

        private static List<MapLayout> BuildLayouts()
        {
            return new List<MapLayout>
            {
                BuildOpenArena(),
                BuildCenterBox(),
                BuildSidePillars(),
                BuildCrossMap(),
                BuildCorridors(),
                BuildFourCorners(),
            };
        }

        private static MapLayout BuildOpenArena() =>
            new MapLayout("OPEN ARENA", Array.Empty<Position>());

        private static MapLayout BuildCenterBox()
        {
            var walls = new List<Position>();
            for (int x = 10; x <= 14; x++)
            {
                walls.Add(new Position(x, 7));
                walls.Add(new Position(x, 11));
            }
            for (int y = 8; y <= 10; y++)
            {
                walls.Add(new Position(10, y));
                walls.Add(new Position(14, y));
            }
            return new MapLayout("CENTER BOX", walls);
        }

        private static MapLayout BuildSidePillars()
        {
            var walls = new List<Position>();
            int[] pillarCols = { 6, 18 };
            foreach (int x in pillarCols)
            {
                for (int y = 2;  y <= 7;  y++) walls.Add(new Position(x, y));
                for (int y = 11; y <= 16; y++) walls.Add(new Position(x, y));
            }
            return new MapLayout("SIDE PILLARS", walls);
        }

        private static MapLayout BuildCrossMap()
        {
            var walls = new List<Position>();
            for (int x = 4;  x <= 8;  x++) walls.Add(new Position(x, 9));
            for (int x = 16; x <= 20; x++) walls.Add(new Position(x, 9));
            for (int y = 2;  y <= 6;  y++) walls.Add(new Position(12, y));
            for (int y = 12; y <= 16; y++) walls.Add(new Position(12, y));
            return new MapLayout("CROSS MAP", walls);
        }

        private static MapLayout BuildCorridors()
        {
            var walls = new List<Position>();
            int[] dividerRows = { 5, 13 };
            foreach (int y in dividerRows)
            {
                for (int x = 2;  x <= 9;  x++) walls.Add(new Position(x, y));
                for (int x = 15; x <= 22; x++) walls.Add(new Position(x, y));
            }
            return new MapLayout("CORRIDORS", walls);
        }

        private static MapLayout BuildFourCorners()
        {
            var walls = new List<Position>();
            AddBlock(walls,  1,  1, 3, 4);
            AddBlock(walls, 21,  1, 3, 4);
            AddBlock(walls,  1, 13, 3, 4);
            AddBlock(walls, 21, 13, 3, 4);
            return new MapLayout("FOUR CORNERS", walls);
        }

        private static void AddBlock(List<Position> walls, int ox, int oy, int w, int h)
        {
            for (int x = ox; x < ox + w; x++)
                for (int y = oy; y < oy + h; y++)
                    walls.Add(new Position(x, y));
        }

        private static void Shuffle(List<int> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
