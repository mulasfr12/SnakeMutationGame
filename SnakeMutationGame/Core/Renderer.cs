using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SnakeMutationGame.Models;

namespace SnakeMutationGame.Core
{
    public class Renderer
    {
        private readonly Texture2D _pixel;
        private readonly SpriteFont _font;

        // Pixel dimensions of the full grid area (excludes HUD)
        private static readonly int GridPixelWidth  = GameConfig.GridColumns * GameConfig.CellSize;
        private static readonly int GridPixelHeight = GameConfig.GridRows    * GameConfig.CellSize;

        public Renderer(GraphicsDevice gd, SpriteFont font)
        {
            _font = font;
            _pixel = new Texture2D(gd, 1, 1);
            _pixel.SetData(new[] { Color.White });
        }

        // -----------------------------------------------------------------------
        // Main entry point — called from Game1.Draw
        // -----------------------------------------------------------------------
        public void Draw(
            SpriteBatch sb,
            GameState state,
            Snake snake,
            Food food,
            ScoreManager score,
            IReadOnlyList<Position> walls,
            float mutationTimer,
            int mutationCount,
            string mapName,
            bool mapNameFlash = false)
        {
            DrawHud(sb, score, mutationTimer, mutationCount, mapName, mapNameFlash, state);
            DrawGrid(sb);

            if (walls != null)
                DrawWalls(sb, walls);

            DrawFood(sb, food);
            DrawSnake(sb, snake);

            // Overlay screens sit on top of everything
            switch (state)
            {
                case GameState.Start:
                    DrawStartScreen(sb);
                    break;
                case GameState.Paused:
                    DrawPauseScreen(sb);
                    break;
                case GameState.GameOver:
                    DrawGameOverScreen(sb, score);
                    break;
                case GameState.MutationWarning:
                    DrawMutationWarning(sb, mutationTimer);
                    break;
            }
        }

        // -----------------------------------------------------------------------
        // HUD bar
        // -----------------------------------------------------------------------
        private void DrawHud(SpriteBatch sb, ScoreManager score, float mutationTimer,
                             int mutationCount, string mapName, bool mapNameFlash, GameState state)
        {
            // HUD background
            DrawRect(sb, 0, 0, GameConfig.ScreenWidth, GameConfig.HudHeight, GameConfig.ColorHud);

            // Bottom border line
            DrawRect(sb, 0, GameConfig.HudHeight - 1, GameConfig.ScreenWidth, 1, GameConfig.ColorHudBorder);

            // Left — Score
            string scoreText = $"SCORE  {score.Score:D5}";
            DrawText(sb, scoreText, 12, 12, GameConfig.ColorText);

            // Center — Map name (flashes bright for 2s after a mutation)
            string centerText = string.IsNullOrEmpty(mapName) ? "SNAKE MUTATION" : mapName.ToUpper();
            Color centerColor = mapNameFlash ? GameConfig.ColorMutationTimer : GameConfig.ColorTextDim;
            DrawTextCentered(sb, centerText, GameConfig.ScreenWidth / 2, 12, centerColor);

            // Right — Mutation countdown
            Color timerColor = state == GameState.MutationWarning
                ? GameConfig.ColorMutationTimer
                : GameConfig.ColorTextDim;

            string timerText = mutationTimer <= 0
                ? "NEXT MAP  --"
                : $"NEXT MAP  {(int)mutationTimer + 1:D2}s";

            DrawTextRight(sb, timerText, GameConfig.ScreenWidth - 12, 12, timerColor);
        }

        // -----------------------------------------------------------------------
        // Grid
        // -----------------------------------------------------------------------
        private void DrawGrid(SpriteBatch sb)
        {
            // Grid background
            DrawRect(sb, 0, GameConfig.HudHeight, GridPixelWidth, GridPixelHeight, GameConfig.ColorBackground);

            // Horizontal lines
            for (int row = 0; row <= GameConfig.GridRows; row++)
            {
                int y = GameConfig.HudHeight + row * GameConfig.CellSize;
                DrawRect(sb, 0, y, GridPixelWidth, 1, GameConfig.ColorGrid);
            }

            // Vertical lines
            for (int col = 0; col <= GameConfig.GridColumns; col++)
            {
                int x = col * GameConfig.CellSize;
                DrawRect(sb, x, GameConfig.HudHeight, 1, GridPixelHeight, GameConfig.ColorGrid);
            }
        }

        // -----------------------------------------------------------------------
        // Game objects
        // -----------------------------------------------------------------------
        private void DrawSnake(SpriteBatch sb, Snake snake)
        {
            for (int i = 0; i < snake.Body.Count; i++)
            {
                bool isHead = i == 0;
                Color color = isHead ? GameConfig.ColorSnakeHead : GameConfig.ColorSnakeBody;
                int padding = isHead ? 1 : GameConfig.CellPadding;
                DrawCell(sb, snake.Body[i], color, padding);
            }
        }

        private void DrawFood(SpriteBatch sb, Food food)
        {
            // Draw food as a slightly smaller square, centred in the cell
            DrawCell(sb, food.Position, GameConfig.ColorFood, GameConfig.CellPadding + 2);
        }

        private void DrawWalls(SpriteBatch sb, IReadOnlyList<Position> walls)
        {
            foreach (var w in walls)
                DrawCell(sb, w, GameConfig.ColorWall, 0);
        }

        // -----------------------------------------------------------------------
        // Overlay screens
        // -----------------------------------------------------------------------
        private void DrawStartScreen(SpriteBatch sb)
        {
            DrawOverlay(sb);

            int cx = GameConfig.ScreenWidth / 2;
            int cy = GameConfig.ScreenHeight / 2;

            DrawTextCentered(sb, "SNAKE MUTATION", cx, cy - 60, GameConfig.ColorSnakeHead, 2f);
            DrawTextCentered(sb, "A snake game where the map fights back", cx, cy - 14, GameConfig.ColorTextDim, 0.9f);
            DrawTextCentered(sb, "ARROW KEYS / WASD   Move", cx, cy + 28, GameConfig.ColorText);
            DrawTextCentered(sb, "P / ESC              Pause", cx, cy + 52, GameConfig.ColorText);
            DrawTextCentered(sb, "Press ENTER to start", cx, cy + 94, GameConfig.ColorHighScore);
        }

        private void DrawPauseScreen(SpriteBatch sb)
        {
            DrawOverlay(sb);

            int cx = GameConfig.ScreenWidth / 2;
            int cy = GameConfig.ScreenHeight / 2;

            DrawTextCentered(sb, "PAUSED", cx, cy - 30, GameConfig.ColorText, 2f);
            DrawTextCentered(sb, "Press P or ESC to resume", cx, cy + 20, GameConfig.ColorTextDim);
        }

        private void DrawGameOverScreen(SpriteBatch sb, ScoreManager score)
        {
            DrawOverlay(sb);

            int cx = GameConfig.ScreenWidth / 2;
            int cy = GameConfig.ScreenHeight / 2;

            DrawTextCentered(sb, "GAME OVER", cx, cy - 60, GameConfig.ColorGameOverTitle, 2f);
            DrawTextCentered(sb, $"SCORE  {score.Score:D5}", cx, cy - 2, GameConfig.ColorText, 1.4f);

            if (score.HighScore > 0)
                DrawTextCentered(sb, $"BEST   {score.HighScore:D5}", cx, cy + 36, GameConfig.ColorHighScore, 1.1f);

            DrawTextCentered(sb, "Press ENTER to play again", cx, cy + 78, GameConfig.ColorTextDim);
            DrawTextCentered(sb, "Press ESC to quit", cx, cy + 102, GameConfig.ColorTextDim);
        }

        private void DrawMutationWarning(SpriteBatch sb, float mutationTimer)
        {
            // Subtle tinted overlay — not full dark, keeps game visible
            DrawRect(sb, 0, GameConfig.HudHeight,
                     GameConfig.ScreenWidth, GridPixelHeight,
                     new Color(230, 140, 20, 18));

            int cx = GameConfig.ScreenWidth / 2;
            int cy = GameConfig.HudHeight + GridPixelHeight / 2 - 20;

            DrawTextCentered(sb, "MAP MUTATION INCOMING", cx, cy - 30, GameConfig.ColorMutationTimer, 1.2f);
            int seconds = (int)mutationTimer + 1;
            DrawTextCentered(sb, seconds.ToString(), cx, cy + 8, GameConfig.ColorMutationTimer, 3f);
        }

        // -----------------------------------------------------------------------
        // Helpers
        // -----------------------------------------------------------------------
        private void DrawCell(SpriteBatch sb, Position pos, Color color, int padding)
        {
            int x    = pos.X * GameConfig.CellSize + padding;
            int y    = pos.Y * GameConfig.CellSize + GameConfig.HudHeight + padding;
            int size = GameConfig.CellSize - padding * 2;
            DrawRect(sb, x, y, size, size, color);
        }

        private void DrawRect(SpriteBatch sb, int x, int y, int w, int h, Color color)
        {
            sb.Draw(_pixel, new Rectangle(x, y, w, h), color);
        }

        private void DrawText(SpriteBatch sb, string text, int x, int y, Color color, float scale = 1f)
        {
            sb.DrawString(_font, text, new Vector2(x, y), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        private void DrawTextCentered(SpriteBatch sb, string text, int cx, int y, Color color, float scale = 1f)
        {
            Vector2 size = _font.MeasureString(text) * scale;
            sb.DrawString(_font, text, new Vector2(cx - size.X / 2, y), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        private void DrawTextRight(SpriteBatch sb, string text, int rightX, int y, Color color, float scale = 1f)
        {
            Vector2 size = _font.MeasureString(text) * scale;
            sb.DrawString(_font, text, new Vector2(rightX - size.X, y), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        private void DrawOverlay(SpriteBatch sb)
        {
            DrawRect(sb, 0, 0, GameConfig.ScreenWidth, GameConfig.ScreenHeight, GameConfig.ColorOverlay);
        }
    }
}
