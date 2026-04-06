using Microsoft.Xna.Framework;

namespace SnakeMutationGame.Models
{
    public sealed class ColorTheme
    {
        public string Name         { get; init; }
        public Color Background    { get; init; }
        public Color Hud           { get; init; }
        public Color HudBorder     { get; init; }
        public Color Grid          { get; init; }
        public Color SnakeHead     { get; init; }
        public Color SnakeBody     { get; init; }
        public Color Food          { get; init; }
        public Color SpecialFood   { get; init; }
        public Color Wall          { get; init; }
        public Color Text          { get; init; }
        public Color TextDim       { get; init; }
        public Color Accent        { get; init; }   // mutation timer, flash, warnings
        public Color Overlay       { get; init; }
        public Color GameOverTitle { get; init; }
        public Color HighScore     { get; init; }
        public Color SpeedUp       { get; init; }
    }
}
