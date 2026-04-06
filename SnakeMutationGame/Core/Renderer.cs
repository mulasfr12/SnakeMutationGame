using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SnakeMutationGame.Models;

namespace SnakeMutationGame.Core
{
    public class Renderer
    {
        private readonly Texture2D  _pixel;
        private readonly SpriteFont _font;

        private static readonly int GridPixelWidth  = GameConfig.GridColumns * GameConfig.CellSize;
        private static readonly int GridPixelHeight = GameConfig.GridRows    * GameConfig.CellSize;

        public Renderer(GraphicsDevice gd, SpriteFont font)
        {
            _font  = font;
            _pixel = new Texture2D(gd, 1, 1);
            _pixel.SetData(new[] { Color.White });
        }

        // -----------------------------------------------------------------------
        // Main entry point
        // -----------------------------------------------------------------------
        public void Draw(
            SpriteBatch     sb,
            GameState       state,
            Snake           snake,
            Food            food,
            SpecialFood     specialFood,
            ScoreManager    score,
            MapManager      mapManager,
            ThemeManager    theme,
            float           mutationTimer,
            int             mutationCount,
            bool            mapNameFlash,
            float           wallFlashPhase,     // 0..1 oscillating value for pending-wall blink
            float           speedUpTimer,
            bool            isMuted)
        {
            var t = theme.Current;

            DrawHud(sb, t, score, mutationTimer, mutationCount,
                    mapManager.Current.Name, mapNameFlash, speedUpTimer, isMuted, state);
            DrawGrid(sb, t);
            DrawWalls(sb, t, mapManager.Current.Walls, mapManager, wallFlashPhase);
            DrawFood(sb, t, food);

            if (specialFood.IsActive)
                DrawSpecialFood(sb, t, specialFood);

            DrawSnake(sb, t, snake);

            switch (state)
            {
                case GameState.Start:
                    DrawStartScreen(sb, t, score.HighScore);
                    break;
                case GameState.Paused:
                    DrawPauseScreen(sb, t);
                    break;
                case GameState.GameOver:
                    DrawGameOverScreen(sb, t, score);
                    break;
                case GameState.MutationWarning:
                    DrawMutationWarning(sb, t, mutationTimer);
                    break;
            }
        }

        // -----------------------------------------------------------------------
        // HUD
        // -----------------------------------------------------------------------
        private void DrawHud(
            SpriteBatch sb, ColorTheme t, ScoreManager score,
            float mutationTimer, int mutationCount,
            string mapName, bool mapNameFlash,
            float speedUpTimer, bool isMuted, GameState state)
        {
            DrawRect(sb, 0, 0, GameConfig.ScreenWidth, GameConfig.HudHeight, t.Hud);
            DrawRect(sb, 0, GameConfig.HudHeight - 1, GameConfig.ScreenWidth, 1, t.HudBorder);

            // Left column — score + survival time
            string scoreText = $"SCORE  {score.Score:D5}";
            DrawText(sb, scoreText, 12, 8, t.Text);

            string timeText = FormatTime(score.SurvivalTime);
            DrawText(sb, timeText, 12, 26, t.TextDim, 0.85f);

            // Centre — map name
            Color nameColor = mapNameFlash ? t.Accent : t.TextDim;
            string centerText = string.IsNullOrEmpty(mapName) ? "SNAKE MUTATION" : mapName;
            DrawTextCentered(sb, centerText, GameConfig.ScreenWidth / 2, 17, nameColor);

            // Right column — mutation countdown + mute indicator
            Color timerColor = state == GameState.MutationWarning ? t.Accent : t.TextDim;
            string timerText = mutationTimer <= 0
                ? "NEXT MAP  --"
                : $"NEXT MAP  {(int)mutationTimer + 1:D2}s";
            DrawTextRight(sb, timerText, GameConfig.ScreenWidth - 12, 8, timerColor);

            if (isMuted)
                DrawTextRight(sb, "MUTE", GameConfig.ScreenWidth - 12, 26, t.TextDim, 0.85f);

            // Speed-up flash
            if (speedUpTimer > 0f)
                DrawTextCentered(sb, "SPEED UP!", GameConfig.ScreenWidth / 2, 28, t.SpeedUp, 0.9f);
        }

        // -----------------------------------------------------------------------
        // Grid
        // -----------------------------------------------------------------------
        private void DrawGrid(SpriteBatch sb, ColorTheme t)
        {
            DrawRect(sb, 0, GameConfig.HudHeight, GridPixelWidth, GridPixelHeight, t.Background);

            for (int row = 0; row <= GameConfig.GridRows; row++)
                DrawRect(sb, 0, GameConfig.HudHeight + row * GameConfig.CellSize, GridPixelWidth, 1, t.Grid);

            for (int col = 0; col <= GameConfig.GridColumns; col++)
                DrawRect(sb, col * GameConfig.CellSize, GameConfig.HudHeight, 1, GridPixelHeight, t.Grid);
        }

        // -----------------------------------------------------------------------
        // Walls — current walls solid, pending walls flashing
        // -----------------------------------------------------------------------
        private void DrawWalls(
            SpriteBatch sb, ColorTheme t,
            IReadOnlyList<Position> walls,
            MapManager mapManager,
            float wallFlashPhase)
        {
            // Current map walls
            foreach (var w in walls)
                DrawCell(sb, w, t.Wall, 0);

            // Pending walls (not already a wall on current map) — blink
            var pending = mapManager.Pending;
            if (pending == null) return;

            bool flashOn = wallFlashPhase < 0.5f;
            if (!flashOn) return;

            Color flashColor = new Color(t.Accent.R, t.Accent.G, t.Accent.B, (byte)160);
            foreach (var w in pending.Walls)
            {
                if (!mapManager.Current.IsWall(w))
                    DrawCell(sb, w, flashColor, 3);
            }
        }

        // -----------------------------------------------------------------------
        // Food
        // -----------------------------------------------------------------------
        private void DrawFood(SpriteBatch sb, ColorTheme t, Food food)
        {
            DrawCell(sb, food.Position, t.Food, GameConfig.CellPadding + 2);
        }

        private void DrawSpecialFood(SpriteBatch sb, ColorTheme t, SpecialFood sf)
        {
            // Pulse size based on remaining lifetime (shrinks toward expiry)
            int pulse = (int)(sf.LifeFraction * 3);   // 0, 1, 2, or 3 extra pixels padding
            int padding = GameConfig.CellPadding + (3 - pulse);
            DrawCell(sb, sf.Position, t.SpecialFood, padding);

            // Small countdown bar underneath the cell
            int barX = sf.Position.X * GameConfig.CellSize + 2;
            int barY = sf.Position.Y * GameConfig.CellSize + GameConfig.HudHeight
                       + GameConfig.CellSize - 5;
            int barFullW = GameConfig.CellSize - 4;
            int barW = (int)(sf.LifeFraction * barFullW);
            DrawRect(sb, barX, barY, barFullW, 3, new Color(80, 80, 80));
            if (barW > 0)
                DrawRect(sb, barX, barY, barW, 3, t.SpecialFood);
        }

        // -----------------------------------------------------------------------
        // Snake
        // -----------------------------------------------------------------------
        private void DrawSnake(SpriteBatch sb, ColorTheme t, Snake snake)
        {
            for (int i = 0; i < snake.Body.Count; i++)
            {
                bool isHead = i == 0;
                Color color  = isHead ? t.SnakeHead : t.SnakeBody;
                int padding  = isHead ? 1 : GameConfig.CellPadding;
                DrawCell(sb, snake.Body[i], color, padding);
            }
        }

        // -----------------------------------------------------------------------
        // Overlay screens
        // -----------------------------------------------------------------------
        private void DrawStartScreen(SpriteBatch sb, ColorTheme t, int highScore)
        {
            DrawOverlay(sb, t);

            int cx = GameConfig.ScreenWidth / 2;
            int cy = GameConfig.ScreenHeight / 2;

            DrawTextCentered(sb, "SNAKE MUTATION", cx, cy - 70, t.SnakeHead, 2f);
            DrawTextCentered(sb, "A snake game where the map fights back", cx, cy - 22, t.TextDim, 0.9f);

            DrawTextCentered(sb, "ARROW KEYS / WASD   Move",    cx, cy + 18, t.Text);
            DrawTextCentered(sb, "P / ESC              Pause",   cx, cy + 38, t.Text);
            DrawTextCentered(sb, "T                    Theme",   cx, cy + 58, t.Text);
            DrawTextCentered(sb, "M                    Mute",    cx, cy + 78, t.Text);

            if (highScore > 0)
                DrawTextCentered(sb, $"BEST  {highScore:D5}", cx, cy + 108, t.HighScore, 1.1f);

            DrawTextCentered(sb, "Press ENTER to start", cx, cy + 136, t.Accent);
        }

        private void DrawPauseScreen(SpriteBatch sb, ColorTheme t)
        {
            DrawOverlay(sb, t);

            int cx = GameConfig.ScreenWidth / 2;
            int cy = GameConfig.ScreenHeight / 2;

            DrawTextCentered(sb, "PAUSED", cx, cy - 30, t.Text, 2f);
            DrawTextCentered(sb, "Press P or ESC to resume", cx, cy + 20, t.TextDim);
        }

        private void DrawGameOverScreen(SpriteBatch sb, ColorTheme t, ScoreManager score)
        {
            DrawOverlay(sb, t);

            int cx = GameConfig.ScreenWidth / 2;
            int cy = GameConfig.ScreenHeight / 2;

            DrawTextCentered(sb, "GAME OVER", cx, cy - 70, t.GameOverTitle, 2f);

            DrawTextCentered(sb, $"SCORE   {score.Score:D5}", cx, cy - 8,  t.Text, 1.4f);
            DrawTextCentered(sb, $"TIME    {FormatTime(score.SurvivalTime)}", cx, cy + 30, t.TextDim);

            if (score.IsNewHighScore)
                DrawTextCentered(sb, "NEW BEST!", cx, cy + 58, t.Accent, 1.2f);
            else if (score.HighScore > 0)
                DrawTextCentered(sb, $"BEST    {score.HighScore:D5}", cx, cy + 58, t.HighScore, 1.1f);

            DrawTextCentered(sb, "Press ENTER to play again", cx, cy + 94,  t.TextDim);
            DrawTextCentered(sb, "Press ESC to quit",         cx, cy + 116, t.TextDim);
        }

        private void DrawMutationWarning(SpriteBatch sb, ColorTheme t, float mutationTimer)
        {
            DrawRect(sb, 0, GameConfig.HudHeight,
                     GameConfig.ScreenWidth, GridPixelHeight,
                     new Color(t.Accent.R, t.Accent.G, t.Accent.B, (byte)18));

            int cx = GameConfig.ScreenWidth / 2;
            int cy = GameConfig.HudHeight + GridPixelHeight / 2 - 20;

            DrawTextCentered(sb, "MAP MUTATION INCOMING", cx, cy - 36, t.Accent, 1.2f);
            int seconds = (int)mutationTimer + 1;
            DrawTextCentered(sb, seconds.ToString(), cx, cy + 6, t.Accent, 3f);
        }

        // -----------------------------------------------------------------------
        // Helpers
        // -----------------------------------------------------------------------
        private void DrawCell(SpriteBatch sb, Position pos, Color color, int padding)
        {
            int x    = pos.X * GameConfig.CellSize + padding;
            int y    = pos.Y * GameConfig.CellSize + GameConfig.HudHeight + padding;
            int size = GameConfig.CellSize - padding * 2;
            if (size <= 0) return;
            DrawRect(sb, x, y, size, size, color);
        }

        private void DrawRect(SpriteBatch sb, int x, int y, int w, int h, Color color)
        {
            if (w <= 0 || h <= 0) return;
            sb.Draw(_pixel, new Rectangle(x, y, w, h), color);
        }

        private void DrawText(SpriteBatch sb, string text, int x, int y, Color color, float scale = 1f)
        {
            sb.DrawString(_font, text, new Vector2(x, y), color,
                          0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        private void DrawTextCentered(SpriteBatch sb, string text, int cx, int y, Color color, float scale = 1f)
        {
            Vector2 sz = _font.MeasureString(text) * scale;
            sb.DrawString(_font, text, new Vector2(cx - sz.X / 2, y), color,
                          0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        private void DrawTextRight(SpriteBatch sb, string text, int rightX, int y, Color color, float scale = 1f)
        {
            Vector2 sz = _font.MeasureString(text) * scale;
            sb.DrawString(_font, text, new Vector2(rightX - sz.X, y), color,
                          0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        private void DrawOverlay(SpriteBatch sb, ColorTheme t)
        {
            DrawRect(sb, 0, 0, GameConfig.ScreenWidth, GameConfig.ScreenHeight, t.Overlay);
        }

        private static string FormatTime(float seconds)
        {
            int m = (int)seconds / 60;
            int s = (int)seconds % 60;
            return $"{m:D2}:{s:D2}";
        }
    }
}
