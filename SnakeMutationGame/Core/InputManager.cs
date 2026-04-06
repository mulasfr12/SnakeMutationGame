using Microsoft.Xna.Framework.Input;
using SnakeMutationGame.Enums;

namespace SnakeMutationGame.Core
{
    public class InputManager
    {
        private KeyboardState _current;
        private KeyboardState _previous;

        // One direction buffered between movement ticks.
        private Direction? _buffered;

        // Call once per frame before any input queries.
        public void Update(Direction currentSnakeDirection)
        {
            _previous = _current;
            _current = Keyboard.GetState();

            Direction? input = null;

            if (WasKeyPressed(Keys.Up)    || WasKeyPressed(Keys.W)) input = Direction.Up;
            else if (WasKeyPressed(Keys.Down)  || WasKeyPressed(Keys.S)) input = Direction.Down;
            else if (WasKeyPressed(Keys.Left)  || WasKeyPressed(Keys.A)) input = Direction.Left;
            else if (WasKeyPressed(Keys.Right) || WasKeyPressed(Keys.D)) input = Direction.Right;

            // Only buffer if it's not a direct reversal
            if (input.HasValue && input.Value != Snake.Opposite(currentSnakeDirection))
                _buffered = input.Value;
        }

        // Returns the buffered direction and clears it. Returns null if none queued.
        public Direction? ConsumeInput()
        {
            var result = _buffered;
            _buffered = null;
            return result;
        }

        // True only on the frame the key transitioned from up → down.
        public bool WasKeyPressed(Keys key) =>
            _current.IsKeyDown(key) && !_previous.IsKeyDown(key);
    }
}
