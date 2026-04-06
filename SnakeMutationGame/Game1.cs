using System;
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
        private MapManager _mapManager;
        private Renderer _renderer;

        // State machine
        private GameState _gameState = GameState.Start;

        // Movement
        private float _moveTimer;
        private float _currentMoveInterval;

        // Mutation
        private float _mutationTimer;
        private int   _mutationCount;

        // Map name flash — shows bright for 2s after a mutation, then dims
        private float _mapNameFlashTimer;
        private const float MapNameFlashDuration = 2f;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;
        }

        // -----------------------------------------------------------------------
        // Lifecycle
        // -----------------------------------------------------------------------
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
            _mapManager   = new MapManager();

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
            // --- Mutation countdown ---
            _mutationTimer -= dt;
            _mapNameFlashTimer = Math.Max(0f, _mapNameFlashTimer - dt);

            // Transition into warning window
            if (_mutationTimer <= GameConfig.MutationWarningDuration && _gameState == GameState.Playing)
                _gameState = GameState.MutationWarning;

            // Fire the mutation
            if (_mutationTimer <= 0f)
            {
                FireMutation();
                _mutationTimer = GameConfig.MutationInterval;
                _gameState = GameState.Playing;
            }

            // --- Movement tick ---
            _moveTimer += dt;
            if (_moveTimer < _currentMoveInterval) return;
            _moveTimer -= _currentMoveInterval;

            // Apply buffered direction
            var input = _inputManager.ConsumeInput();
            if (input.HasValue)
                _snake.SetDirection(input.Value);

            // Move — pass current map's walls (empty list for Open Arena)
            bool alive = _snake.Move(_mapManager.Current.Walls);
            if (!alive)
            {
                _scoreManager.RegisterGameOver();
                _gameState = GameState.GameOver;
                return;
            }

            // Food eaten
            if (_snake.Head == _food.Position)
            {
                _snake.Grow();
                _scoreManager.AddPoints(GameConfig.PointsPerFood);
                _food.Spawn(_snake.Body, _mapManager.Current.Walls);
            }
        }

        private void FireMutation()
        {
            bool switched = _mapManager.TrySwitchMap(_snake.Body, _food.Position);

            if (switched)
            {
                _mutationCount++;

                // Gradually increase speed each mutation
                _currentMoveInterval = Math.Max(
                    GameConfig.MinMoveInterval,
                    _currentMoveInterval - GameConfig.SpeedIncreasePerMutation);

                // If food landed under a new wall, respawn it
                if (_mapManager.Current.IsWall(_food.Position))
                    _food.Spawn(_snake.Body, _mapManager.Current.Walls);

                _mapNameFlashTimer = MapNameFlashDuration;
            }
        }

        private void StartGame()
        {
            _mapManager   = new MapManager(); // reset to Open Arena
            _snake.Reset();
            _food.Spawn(_snake.Body, _mapManager.Current.Walls);
            _scoreManager.Reset();

            _moveTimer         = 0f;
            _currentMoveInterval = GameConfig.MoveInterval;
            _mutationTimer     = GameConfig.MutationInterval;
            _mutationCount     = 0;
            _mapNameFlashTimer = 0f;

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
                walls:          _mapManager.Current.Walls,
                mutationTimer:  _mutationTimer,
                mutationCount:  _mutationCount,
                mapName:        _mapManager.Current.Name,
                mapNameFlash:   _mapNameFlashTimer > 0f);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
