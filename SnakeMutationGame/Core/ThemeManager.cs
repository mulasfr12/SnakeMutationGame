using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SnakeMutationGame.Models;

namespace SnakeMutationGame.Core
{
    public class ThemeManager
    {
        private readonly List<ColorTheme> _themes;
        private int _index = 0;

        public ColorTheme Current => _themes[_index];

        public void CycleNext() => _index = (_index + 1) % _themes.Count;

        public ThemeManager()
        {
            _themes = new List<ColorTheme>
            {
                BuildClassic(),
                BuildOcean(),
                BuildNeon(),
                BuildDesert(),
            };
        }

        // 1 — Classic: dark background, green snake
        private static ColorTheme BuildClassic() => new ColorTheme
        {
            Name         = "CLASSIC",
            Background   = new Color( 15,  15,  20),
            Hud          = new Color( 10,  10,  15),
            HudBorder    = new Color( 40,  40,  55),
            Grid         = new Color( 28,  28,  38),
            SnakeHead    = new Color(100, 230, 100),
            SnakeBody    = new Color( 55, 160,  60),
            Food         = new Color(230,  70,  70),
            SpecialFood  = new Color(255, 210,  50),
            Wall         = new Color( 90,  90, 110),
            Text         = new Color(220, 220, 220),
            TextDim      = new Color(130, 130, 140),
            Accent       = new Color(230, 180,  50),
            Overlay      = new Color(  0,   0,   0, 160),
            GameOverTitle= new Color(230,  70,  70),
            HighScore    = new Color(255, 210,  80),
            SpeedUp      = new Color(100, 230, 255),
        };

        // 2 — Ocean: deep blue, cyan snake
        private static ColorTheme BuildOcean() => new ColorTheme
        {
            Name         = "OCEAN",
            Background   = new Color(  8,  20,  38),
            Hud          = new Color(  5,  14,  28),
            HudBorder    = new Color( 20,  50,  80),
            Grid         = new Color( 14,  30,  52),
            SnakeHead    = new Color( 80, 220, 230),
            SnakeBody    = new Color( 35, 140, 180),
            Food         = new Color(230,  80,  80),
            SpecialFood  = new Color(240, 200,  60),
            Wall         = new Color( 55, 100, 145),
            Text         = new Color(200, 230, 240),
            TextDim      = new Color(100, 140, 160),
            Accent       = new Color( 80, 200, 255),
            Overlay      = new Color(  0,   5,  20, 170),
            GameOverTitle= new Color(220,  80,  80),
            HighScore    = new Color(100, 230, 255),
            SpeedUp      = new Color(200, 255, 160),
        };

        // 3 — Neon: pitch black, vivid colours
        private static ColorTheme BuildNeon() => new ColorTheme
        {
            Name         = "NEON",
            Background   = new Color(  4,   4,   6),
            Hud          = new Color(  0,   0,   0),
            HudBorder    = new Color( 60,   0,  80),
            Grid         = new Color( 16,  16,  22),
            SnakeHead    = new Color(  0, 255, 180),
            SnakeBody    = new Color(  0, 180, 100),
            Food         = new Color(255,  30, 120),
            SpecialFood  = new Color(255, 230,   0),
            Wall         = new Color( 80,  80, 220),
            Text         = new Color(230, 230, 255),
            TextDim      = new Color(120, 120, 150),
            Accent       = new Color(255, 160,   0),
            Overlay      = new Color(  0,   0,   0, 180),
            GameOverTitle= new Color(255,  30, 120),
            HighScore    = new Color(255, 230,   0),
            SpeedUp      = new Color(200,  80, 255),
        };

        // 4 — Desert: warm earth tones, orange snake
        private static ColorTheme BuildDesert() => new ColorTheme
        {
            Name         = "DESERT",
            Background   = new Color( 24,  16,   8),
            Hud          = new Color( 16,  10,   4),
            HudBorder    = new Color( 70,  48,  24),
            Grid         = new Color( 38,  26,  12),
            SnakeHead    = new Color(240, 160,  40),
            SnakeBody    = new Color(175,  95,  28),
            Food         = new Color(190,  55,  55),
            SpecialFood  = new Color(240, 210,  80),
            Wall         = new Color(120,  88,  55),
            Text         = new Color(240, 220, 190),
            TextDim      = new Color(150, 120,  90),
            Accent       = new Color(255, 190,  40),
            Overlay      = new Color( 10,   5,   0, 170),
            GameOverTitle= new Color(210,  70,  50),
            HighScore    = new Color(255, 210,  80),
            SpeedUp      = new Color(200, 230, 100),
        };
    }
}
