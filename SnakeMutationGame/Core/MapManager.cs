using System;
using System.Collections.Generic;
using SnakeMutationGame.Models;

namespace SnakeMutationGame.Core
{
    // Grid reference: 25 columns (0-24), 18 rows (0-17).
    // Snake spawns at (12, 9) facing right — all layouts are safe there on their own.
    public class MapManager
    {
        private static readonly Random _random = new Random();

        private readonly List<MapLayout> _layouts;
        private int _currentIndex = 0;  // starts on Open Arena
        private int _pendingIndex = -1; // chosen during warning window, -1 = not yet picked

        public MapLayout Current => _layouts[_currentIndex];

        // The layout that will be applied at mutation time — available during warning window
        // so the renderer can flash the incoming walls.
        public MapLayout Pending => _pendingIndex >= 0 ? _layouts[_pendingIndex] : null;

        public MapManager()
        {
            _layouts = BuildLayouts();
        }

        // Call at the start of the warning window to pick the next map.
        // Returns true if a valid candidate was found; false means we stay on current.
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

            _pendingIndex = -1; // no safe map found — stay on current
            return false;
        }

        // Apply the pending map. Call when the mutation timer hits zero.
        // Returns true if the map actually changed.
        public bool CommitMutation()
        {
            if (_pendingIndex < 0) return false;
            _currentIndex = _pendingIndex;
            _pendingIndex = -1;
            return true;
        }

        // Convenience: tells renderer whether an incoming wall cell should flash.
        public bool IsPendingWall(Position pos) =>
            _pendingIndex >= 0 && _layouts[_pendingIndex].IsWall(pos);

        // -----------------------------------------------------------------------
        // Fairness check
        // -----------------------------------------------------------------------
        private static bool IsSafe(MapLayout layout, IReadOnlyList<Position> snakeBody, Position foodPos)
        {
            if (layout.IsWall(foodPos)) return false;
            foreach (var seg in snakeBody)
                if (layout.IsWall(seg)) return false;
            return true;
        }

        // -----------------------------------------------------------------------
        // Preset map definitions
        // -----------------------------------------------------------------------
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

        // 1. Open Arena — no obstacles; guaranteed-safe fallback
        private static MapLayout BuildOpenArena() =>
            new MapLayout("OPEN ARENA", Array.Empty<Position>());

        // 2. Center Box — hollow 5×5 rectangle centred at (12, 9)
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

        // 3. Side Pillars — vertical walls with a passage gap through rows 8-10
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

        // 4. Cross Map — plus sign with open centre passage
        private static MapLayout BuildCrossMap()
        {
            var walls = new List<Position>();
            for (int x = 4;  x <= 8;  x++) walls.Add(new Position(x, 9));
            for (int x = 16; x <= 20; x++) walls.Add(new Position(x, 9));
            for (int y = 2;  y <= 6;  y++) walls.Add(new Position(12, y));
            for (int y = 12; y <= 16; y++) walls.Add(new Position(12, y));
            return new MapLayout("CROSS MAP", walls);
        }

        // 5. Corridors — two horizontal dividers, each with a centre gap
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

        // 6. Four Corners — solid blocks in each corner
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
