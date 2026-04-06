using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SnakeMutationGame.Core;
using SnakeMutationGame.Models;

namespace SnakeMutationGame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        // Core systems
        private Snake _snake;
        private Food _food;
        private InputManager _inputManager;
        private ScoreManager _scoreManager;
        private Renderer _renderer;

        // Game state
        private GameState _gameState = GameState.Start;

        // Movement
        private float _moveTimer;
        private float _currentMoveInterval;

        // Mutation (wired up but not active in Phase 1 — Phase 3 will drive these)
        private float _mutationTimer;
        private int _mutationCount;
        private string _currentMapName = string.Empty;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth  = GameConfig.ScreenWidth;
            _graphics.PreferredBackBufferHeight = GameConfig.ScreenHeight;
            _graphics.IsFullScreen = false;
            _graphics.ApplyChanges();

            _snake        = new Snake();
            _food         = new Food();
            _inputManager = new InputManager();
            _scoreManager = new ScoreManager();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            var font = Content.Load<SpriteFont>("DefaultFont");
            _renderer = new Renderer(GraphicsDevice, font);
        }

        // -----------------------------------------------------------------------
        // Update
        // -----------------------------------------------------------------------
        protected override void Update(GameTime gameTime)
        {
            _inputManager.Update(_snake.Direction);

            switch (_gameState)
            {
                case GameState.Start:
                    if (_inputManager.WasKeyPressed(Keys.Enter))
                        StartGame();
                    break;

                case GameState.Playing:
                case GameState.MutationWarning:
                    UpdatePlaying((float)gameTime.ElapsedGameTime.TotalSeconds);
                    if (_inputManager.WasKeyPressed(Keys.P) || _inputManager.WasKeyPressed(Keys.Escape))
                        _gameState = GameState.Paused;
                    break;

                case GameState.Paused:
                    if (_inputManager.WasKeyPressed(Keys.P) || _inputManager.WasKeyPressed(Keys.Escape))
                        _gameState = GameState.Playing;
                    break;

                case GameState.GameOver:
                    if (_inputManager.WasKeyPressed(Keys.Enter))
                        StartGame();
                    if (_inputManager.WasKeyPressed(Keys.Escape))
                        Exit();
                    break;
            }

            base.Update(gameTime);
        }

        private void UpdatePlaying(float dt)
        {
            // --- Mutation timer (Phase 3 will act on this; here we just track it) ---
            _mutationTimer -= dt;
            if (_mutationTimer <= GameConfig.MutationWarningDuration && _gameState == GameState.Playing)
                _gameState = GameState.MutationWarning;

            // --- Movement tick ---
            _moveTimer += dt;
            if (_moveTimer < _currentMoveInterval) return;
            _moveTimer -= _currentMoveInterval;

            // Apply buffered direction input
            var input = _inputManager.ConsumeInput();
            if (input.HasValue)
                _snake.SetDirection(input.Value);

            // Move snake — no walls in Phase 1
            bool alive = _snake.Move(walls: null);
            if (!alive)
            {
                _scoreManager.RegisterGameOver();
                _gameState = GameState.GameOver;
                return;
            }

            // Food eaten?
            if (_snake.Head == _food.Position)
            {
                _snake.Grow();
                _scoreManager.AddPoints(GameConfig.PointsPerFood);
                _food.Spawn(_snake.Body, walls: null);
            }
        }

        private void StartGame()
        {
            _snake.Reset();
            _food.Spawn(_snake.Body, walls: null);
            _scoreManager.Reset();

            _moveTimer            = 0f;
            _currentMoveInterval  = GameConfig.MoveInterval;
            _mutationTimer        = GameConfig.MutationInterval;
            _mutationCount        = 0;
            _currentMapName       = string.Empty;

            _gameState = GameState.Playing;
        }

        // -----------------------------------------------------------------------
        // Draw
        // -----------------------------------------------------------------------
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(GameConfig.ColorBackground);

            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            _renderer.Draw(
                _spriteBatch,
                _gameState,
                _snake,
                _food,
                _scoreManager,
                walls: null,
                mutationTimer: _mutationTimer,
                mutationCount: _mutationCount,
                mapName: _currentMapName);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
