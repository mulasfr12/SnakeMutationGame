using SnakeMutationGame.Enums;

namespace SnakeMutationGame
{
    public static class GameConfig
    {
        public const int GridColumns = 25;
        public const int GridRows    = 18;
        public const int CellSize    = 32;
        public const int CellPadding = 2;

        public const int HudHeight    = 48;
        public const int ScreenWidth  = GridColumns * CellSize;
        public const int ScreenHeight = GridRows    * CellSize + HudHeight;

        public const int StartLength = 3;
        public static readonly Direction StartDirection = Direction.Right;

        public const float MoveInterval             = 0.15f;
        public const float MinMoveInterval          = 0.08f;
        public const float SpeedIncreasePerMutation = 0.008f;
        public const float MutationInterval         = 20f;
        public const float MutationWarningDuration  = 3f;

        public const float MapNameFlashDuration = 2f;
        public const float WallFlashPeriod      = 0.45f;
        public const float SpeedUpTextDuration  = 1.5f;

        public const int PointsPerFood = 10;
    }
}
