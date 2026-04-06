using Microsoft.Xna.Framework;
using SnakeMutationGame.Enums;

namespace SnakeMutationGame
{
    public static class GameConfig
    {
        // Grid
        public const int GridColumns = 25;
        public const int GridRows = 18;
        public const int CellSize = 32;
        public const int CellPadding = 2;

        // Screen
        public const int HudHeight = 40;
        public const int ScreenWidth = GridColumns * CellSize;               // 800
        public const int ScreenHeight = GridRows * CellSize + HudHeight;     // 616

        // Snake
        public const int StartLength = 3;
        public static readonly Direction StartDirection = Direction.Right;

        // Timing (seconds)
        public const float MoveInterval = 0.15f;
        public const float MinMoveInterval = 0.08f;
        public const float SpeedIncreasePerMutation = 0.008f;
        public const float MutationInterval = 20f;
        public const float MutationWarningDuration = 3f;

        // Scoring
        public const int PointsPerFood = 10;

        // Colors
        public static readonly Color ColorBackground     = new Color(15,  15,  20);
        public static readonly Color ColorHud            = new Color(10,  10,  15);
        public static readonly Color ColorHudBorder      = new Color(40,  40,  55);
        public static readonly Color ColorGrid           = new Color(28,  28,  38);
        public static readonly Color ColorSnakeHead      = new Color(100, 230, 100);
        public static readonly Color ColorSnakeBody      = new Color(55,  160,  60);
        public static readonly Color ColorFood           = new Color(230,  70,  70);
        public static readonly Color ColorWall           = new Color( 90,  90, 110);
        public static readonly Color ColorText           = new Color(220, 220, 220);
        public static readonly Color ColorTextDim        = new Color(130, 130, 140);
        public static readonly Color ColorMutationTimer  = new Color(230, 180,  50);
        public static readonly Color ColorOverlay        = new Color(  0,   0,   0, 160);
        public static readonly Color ColorGameOverTitle  = new Color(230,  70,  70);
        public static readonly Color ColorHighScore      = new Color(255, 210,  80);
    }
}
