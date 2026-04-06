using System;
using System.Collections.Generic;
using SnakeMutationGame.Models;

namespace SnakeMutationGame.Core
{
    // Grid reference: 25 columns (0-24), 18 rows (0-17).
    // Snake spawns at (12, 9) facing right — all layouts must be safe there on their own.
    public class MapManager
    {
        private static readonly Random _random = new Random();

        private readonly List<MapLayout> _layouts;
        private int _currentIndex = 0; // Starts on Open Arena

        public MapLayout Current => _layouts[_currentIndex];

        public MapManager()
        {
            _layouts = BuildLayouts();
        }

        // Tries to switch to a different map that does not conflict with the snake or food.
        // Returns true if a new map was selected, false if all options conflicted (stay on current).
        public bool TrySwitchMap(IReadOnlyList<Position> snakeBody, Position foodPos)
        {
            // Build shuffled list of candidate indices — all except the current one
            var candidates = new List<int>(_layouts.Count - 1);
            for (int i = 0; i < _layouts.Count; i++)
                if (i != _currentIndex) candidates.Add(i);

            Shuffle(candidates);

            foreach (int idx in candidates)
            {
                if (IsSafe(_layouts[idx], snakeBody, foodPos))
                {
                    _currentIndex = idx;
                    return true;
                }
            }

            // Fallback: stay on current map; no switch this cycle
            return false;
        }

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

        // 1. Open Arena — no obstacles; also used as the guaranteed-safe fallback
        private static MapLayout BuildOpenArena()
        {
            return new MapLayout("OPEN ARENA", System.Array.Empty<Position>());
        }

        // 2. Center Box — hollow 5×5 rectangle centered at (12, 9)
        //    Provides a box to navigate around in the middle of the arena
        private static MapLayout BuildCenterBox()
        {
            var walls = new List<Position>();

            // Top and bottom edges: cols 10-14, rows 7 and 11
            for (int x = 10; x <= 14; x++)
            {
                walls.Add(new Position(x, 7));
                walls.Add(new Position(x, 11));
            }
            // Left and right edges: rows 8-10, cols 10 and 14
            for (int y = 8; y <= 10; y++)
            {
                walls.Add(new Position(10, y));
                walls.Add(new Position(14, y));
            }

            return new MapLayout("CENTER BOX", walls);
        }

        // 3. Side Pillars — two vertical walls with a passage gap in the middle row
        //    Left pillar: col 6, rows 2-7 and 11-16
        //    Right pillar: col 18, rows 2-7 and 11-16
        private static MapLayout BuildSidePillars()
        {
            var walls = new List<Position>();

            int[] pillarCols = { 6, 18 };
            foreach (int x in pillarCols)
            {
                for (int y = 2; y <= 7; y++)  walls.Add(new Position(x, y));
                for (int y = 11; y <= 16; y++) walls.Add(new Position(x, y));
            }

            return new MapLayout("SIDE PILLARS", walls);
        }

        // 4. Cross Map — plus sign with a navigable gap at the centre
        //    Horizontal arm: row 9, cols 4-8 and 16-20
        //    Vertical arm:   col 12, rows 2-6 and 12-16
        private static MapLayout BuildCrossMap()
        {
            var walls = new List<Position>();

            // Horizontal arms (leave cols 9-15 open so the middle is navigable)
            for (int x = 4; x <= 8; x++)   walls.Add(new Position(x, 9));
            for (int x = 16; x <= 20; x++)  walls.Add(new Position(x, 9));

            // Vertical arms (leave rows 7-11 open)
            for (int y = 2; y <= 6; y++)   walls.Add(new Position(12, y));
            for (int y = 12; y <= 16; y++) walls.Add(new Position(12, y));

            return new MapLayout("CROSS MAP", walls);
        }

        // 5. Corridors — horizontal dividers that split the arena into three lanes
        //    Each wall has a passage gap in the centre (cols 11-13)
        //    Upper divider: row 5,  cols 2-9 and 15-22
        //    Lower divider: row 13, cols 2-9 and 15-22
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

        // 6. Four Corners — solid 2×4 blocks tucked into each corner of the arena
        //    Forces the snake to stay away from tight corners
        private static MapLayout BuildFourCorners()
        {
            var walls = new List<Position>();

            // Top-left
            AddBlock(walls, 1, 1, 3, 4);
            // Top-right
            AddBlock(walls, 21, 1, 3, 4);
            // Bottom-left
            AddBlock(walls, 1, 13, 3, 4);
            // Bottom-right
            AddBlock(walls, 21, 13, 3, 4);

            return new MapLayout("FOUR CORNERS", walls);
        }

        // Fills a rectangle of wall cells starting at (originX, originY) with given width/height
        private static void AddBlock(List<Position> walls, int originX, int originY, int w, int h)
        {
            for (int x = originX; x < originX + w; x++)
                for (int y = originY; y < originY + h; y++)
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
