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
        private Snake        _snake;
        private Food         _food;
        private SpecialFood  _specialFood;
        private InputManager _inputManager;
        private ScoreManager _scoreManager;
        private MapManager   _mapManager;
        private ThemeManager _themeManager;
        private AudioManager _audioManager;
        private Renderer     _renderer;

        // State
        private GameState _gameState = GameState.Start;

        // Movement
        private float _moveTimer;
        private float _currentMoveInterval;

        // Mutation
        private float _mutationTimer;
        private int   _mutationCount;
        private bool  _mutationPrepared;     // true once PrepareNextMap has been called this cycle

        // Visual timers
        private float _mapNameFlashTimer;
        private float _wallFlashPhase;       // 0..WallFlashPeriod, loops — drives blink
        private float _speedUpTimer;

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
            _specialFood  = new SpecialFood();
            _inputManager = new InputManager();
            _scoreManager = new ScoreManager();
            _mapManager   = new MapManager();
            _themeManager = new ThemeManager();
            _audioManager = new AudioManager();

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

            // Theme toggle available from any state
            if (_inputManager.WasKeyPressed(Keys.T))
                _themeManager.CycleNext();

            // Mute toggle available from any state
            if (_inputManager.WasKeyPressed(Keys.M))
                _audioManager.ToggleMute();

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
            _scoreManager.UpdateSurvivalTime(dt);

            // --- Visual timers ---
            _mapNameFlashTimer = Math.Max(0f, _mapNameFlashTimer - dt);
            _speedUpTimer      = Math.Max(0f, _speedUpTimer - dt);
            _wallFlashPhase    = (_wallFlashPhase + dt) % GameConfig.WallFlashPeriod;

            // --- Mutation timer ---
            _mutationTimer -= dt;

            // Enter warning window: pick the next map now so walls can start flashing
            if (_mutationTimer <= GameConfig.MutationWarningDuration && !_mutationPrepared)
            {
                _mapManager.PrepareNextMap(_snake.Body, _food.Position);
                _mutationPrepared = true;
                _gameState = GameState.MutationWarning;
                _audioManager.PlayWarningTick();
            }

            // Tick the warning sounds on each whole second (3, 2, 1)
            // We detect crossing a whole-second boundary
            if (_gameState == GameState.MutationWarning)
            {
                float prev = _mutationTimer + dt;
                float curr = _mutationTimer;
                for (int s = 1; s <= (int)GameConfig.MutationWarningDuration; s++)
                {
                    if (prev > s && curr <= s)
                    {
                        _audioManager.PlayWarningTick();
                        break;
                    }
                }
            }

            // Fire mutation
            if (_mutationTimer <= 0f)
            {
                FireMutation();
                _mutationTimer    = GameConfig.MutationInterval;
                _mutationPrepared = false;
                _gameState        = GameState.Playing;
            }

            // --- Special food timer ---
            _specialFood.Update(dt);

            // --- Movement tick ---
            _moveTimer += dt;
            if (_moveTimer < _currentMoveInterval) return;
            _moveTimer -= _currentMoveInterval;

            var input = _inputManager.ConsumeInput();
            if (input.HasValue)
                _snake.SetDirection(input.Value);

            bool alive = _snake.Move(_mapManager.Current.Walls);
            if (!alive)
            {
                _audioManager.PlayGameOver();
                _scoreManager.RegisterGameOver();
                _gameState = GameState.GameOver;
                return;
            }

            // Regular food eaten
            if (_snake.Head == _food.Position)
            {
                _snake.Grow();
                _scoreManager.AddPoints(GameConfig.PointsPerFood);
                _audioManager.PlayEat();
                _food.Spawn(_snake.Body, _mapManager.Current.Walls);

                // Possibly spawn special food
                _specialFood.TrySpawn(_snake.Body, _mapManager.Current.Walls);
            }

            // Special food eaten
            if (_specialFood.IsActive && _snake.Head == _specialFood.Position)
            {
                _scoreManager.AddPoints(SpecialFood.Points);
                _audioManager.PlayEatSpecial();
                _specialFood.Despawn();
            }
        }

        private void FireMutation()
        {
            bool switched = _mapManager.CommitMutation();

            if (switched)
            {
                _mutationCount++;

                _currentMoveInterval = Math.Max(
                    GameConfig.MinMoveInterval,
                    _currentMoveInterval - GameConfig.SpeedIncreasePerMutation);

                _speedUpTimer = GameConfig.SpeedUpTextDuration;

                // Despawn special food — it may now be on a wall
                if (_specialFood.IsActive && _mapManager.Current.IsWall(_specialFood.Position))
                    _specialFood.Despawn();

                // Respawn regular food if it landed on a new wall
                if (_mapManager.Current.IsWall(_food.Position))
                    _food.Spawn(_snake.Body, _mapManager.Current.Walls);

                _mapNameFlashTimer = GameConfig.MapNameFlashDuration;
                _audioManager.PlayMutation();
            }
        }

        private void StartGame()
        {
            _mapManager   = new MapManager();
            _snake.Reset();
            _food.Spawn(_snake.Body, _mapManager.Current.Walls);
            _specialFood.Despawn();
            _scoreManager.Reset();

            _moveTimer           = 0f;
            _currentMoveInterval = GameConfig.MoveInterval;
            _mutationTimer       = GameConfig.MutationInterval;
            _mutationCount       = 0;
            _mutationPrepared    = false;
            _mapNameFlashTimer   = 0f;
            _wallFlashPhase      = 0f;
            _speedUpTimer        = 0f;

            _gameState = GameState.Playing;
        }

        // -----------------------------------------------------------------------
        // Draw
        // -----------------------------------------------------------------------
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(_themeManager.Current.Background);

            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            _renderer.Draw(
                _spriteBatch,
                _gameState,
                _snake,
                _food,
                _specialFood,
                _scoreManager,
                _mapManager,
                _themeManager,
                mutationTimer:  _mutationTimer,
                mutationCount:  _mutationCount,
                mapNameFlash:   _mapNameFlashTimer > 0f,
                wallFlashPhase: _wallFlashPhase / GameConfig.WallFlashPeriod,
                speedUpTimer:   _speedUpTimer,
                isMuted:        _audioManager.IsMuted);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
