using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using monogame_bevo_pacman.Core;
using monogame_bevo_pacman.Entities;
using monogame_bevo_pacman.UI;
using monogame_bevo_pacman.World;
using System;
using System.Collections.Generic;
using System.Linq;

namespace monogame_bevo_pacman;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;

    private Texture2D _pixel = null!;
    private Texture2D _bevoTexture = null!;
    private Texture2D _ponyRightTexture = null!;
    private Texture2D _ponyLeftTexture = null!;
    private Texture2D _dogRightTexture = null!;
    private Texture2D _dogLeftTexture = null!;
    private SpriteFont _font = null!;
    private SpriteFont _titleFont = null!;
    private SpriteFont _bodyFont = null!;

    private readonly GameState _gameState = new();

    private Maze _maze = null!;
    private Player _player = null!;
    private HUD _hud = null!;
    private List<Rectangle> _walls = null!;
    private List<Enemy> _enemies = null!;
    private List<Collectible> _collectibles = null!;
    private List<PowerUp> _powerUps = null!;

    private KeyboardState _previousKeyboard;
    private float _powerUpTimeRemaining;
    private float _playerHitCooldown;
    private float _elapsedRoundTime;
    private int _finalScore;
    private int _highScore;
    private SoundEffect _runSound = null!;
    private SoundEffectInstance _runInstance = null!;
    private SoundEffect _hitSound = null!;
    private SoundEffect _powerHitSound = null!;
    private SoundEffect _powerUpSound = null!;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        _graphics.PreferredBackBufferWidth = 720;
        _graphics.PreferredBackBufferHeight = 528;
    }

    protected override void Initialize()
    {
        BuildNewSession();
        base.Initialize();
    }

    // Loads textures, fonts, and sounds once before the game loop uses them.
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);

        _font = Content.Load<SpriteFont>("Font");
        _titleFont = Content.Load<SpriteFont>("Fonts/Mario Kart");
        _bodyFont = Content.Load<SpriteFont>("Fonts/Minecraft");
        _bevoTexture = Content.Load<Texture2D>("bevo");
        _ponyRightTexture = Content.Load<Texture2D>("pony_r");
        _ponyLeftTexture = Content.Load<Texture2D>("pony_l");
        _dogRightTexture = Content.Load<Texture2D>("dog_r");
        _dogLeftTexture = Content.Load<Texture2D>("dog_l");
        _hud = new HUD(_graphics.PreferredBackBufferWidth);
        _runSound = Content.Load<SoundEffect>("Sounds/running");
        _hitSound = Content.Load<SoundEffect>("Sounds/hit");
        _powerHitSound = Content.Load<SoundEffect>("Sounds/powerHit");
        _powerUpSound = Content.Load<SoundEffect>("Sounds/powerUp");

        _runInstance = _runSound.CreateInstance();
        _runInstance.IsLooped = true;
        _runInstance.Volume = 0.25f;
    }

    // Handles input, screen state, and gameplay updates once per frame.
    protected override void Update(GameTime gameTime)
    {
        KeyboardState keyboard = Keyboard.GetState();

        if (keyboard.IsKeyDown(Keys.Escape))
        {
            Exit();
        }

        HandleScreenInput(keyboard);

        if (_gameState.IsGameplayActive)
        {
            UpdateGameplay(gameTime);
        }
        else
        {
            UpdateHud();
        }

        _previousKeyboard = keyboard;
        base.Update(gameTime);
    }

    // Draws the playfield first, then draws any active menu/end overlay.
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.DarkGreen);

        _spriteBatch.Begin();

        DrawWorld();
        DrawOverlay();

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    // Builds a fresh maze, player, rivals, collectibles, timers, and score state.
    private void BuildNewSession()
    {
        _maze = new Maze();
        _walls = _maze.GetWallRectangles();
        _player = new Player(_maze.PlayerSpawn);

        List<Vector2> enemySpawns = _maze.GetEnemySpawnPositions();
        _enemies =
        [
            new Enemy(Enemy.RivalType.OU, enemySpawns[0]),
            new Enemy(Enemy.RivalType.OU, enemySpawns[1]),
            new Enemy(Enemy.RivalType.AM, enemySpawns[2]),
            new Enemy(Enemy.RivalType.AM, enemySpawns[3])
        ];

        _collectibles = _maze.CreateCollectibles();
        _powerUps = _maze.CreatePowerUps();

        _powerUpTimeRemaining = 0f;
        _playerHitCooldown = 0f;
        _elapsedRoundTime = 0f;
        _finalScore = 0;
    }

    // Routes keyboard input based on the current screen.
    private void HandleScreenInput(KeyboardState keyboard)
    {
        if (_gameState.CurrentScreen == ScreenType.Start && ConfirmPressed(keyboard))
        {
            _gameState.StartGameplay();
        }

        if ((_gameState.IsGameplayActive || _gameState.IsPaused) && Pressed(keyboard, Keys.P))
        {
            _gameState.TogglePause();

            if (_gameState.IsPaused)
            {
                _runInstance.Pause();
            }
        }

        if (_gameState.IsOnEndScreen && ConfirmPressed(keyboard))
        {
            RestartGame();
        }
    }

    // Runs the active gameplay systems in order for one frame.
    private void UpdateGameplay(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _elapsedRoundTime += dt;

        if (_playerHitCooldown > 0f)
        {
            _playerHitCooldown = Math.Max(0f, _playerHitCooldown - dt);
        }

        UpdatePowerUpTimer(dt);
        _player.Update(gameTime, _walls);

        foreach (Collectible collectible in _collectibles)
        {
            collectible.Update(gameTime);
        }

        foreach (PowerUp powerUp in _powerUps)
        {
            powerUp.Update(gameTime);
        }

        foreach (Enemy enemy in _enemies)
        {
            enemy.Update(gameTime, _walls, _player.Position, _player.MovementDirection, _maze.TileSize);
        }

        HandleCollectibleCollisions();
        HandlePowerUpCollisions();
        HandleEnemyCollisions();
        EvaluateWinLoseConditions();
        UpdateHud();

        if (!_gameState.IsGameplayActive)
        {
            return;
        }

        UpdateRunningSound();
    }

    // Starts or pauses the looping run sound based on player movement.
    private void UpdateRunningSound()
    {
        if (_player.MovementDirection != Vector2.Zero)
        {
            if (_runInstance.State != SoundState.Playing)
            {
                _runInstance.Play();
            }

            return;
        }

        if (_runInstance.State == SoundState.Playing)
        {
            _runInstance.Pause();
        }
    }

    // Collects footballs and awards points when Bevo touches them.
    private void HandleCollectibleCollisions()
    {
        for (int index = _collectibles.Count - 1; index >= 0; index--)
        {
            Collectible collectible = _collectibles[index];
            if (!_player.Bounds.Intersects(collectible.Bounds))
            {
                continue;
            }

            if (collectible.Collect())
            {
                _player.AddScore(collectible.Value);
                _collectibles.RemoveAt(index);
            }
        }
    }

    // Activates power-ups and makes all rivals vulnerable for the power-up duration.
    private void HandlePowerUpCollisions()
    {
        for (int index = _powerUps.Count - 1; index >= 0; index--)
        {
            PowerUp powerUp = _powerUps[index];
            if (!_player.Bounds.Intersects(powerUp.Bounds))
            {
                continue;
            }

            if (powerUp.Activate())
            {
                _powerUpTimeRemaining = powerUp.DurationSeconds;
                SetEnemiesVulnerable(true);
                _player.AddScore(50);
                _powerUpSound.Play(0.5f, 0f, 0f);
                _powerUps.RemoveAt(index);
            }
        }
    }

    // Resolves Bevo touching a rival, either scoring or losing a life.
    private void HandleEnemyCollisions()
    {
        foreach (Enemy enemy in _enemies)
        {
            if (!_player.Bounds.Intersects(enemy.Bounds))
            {
                continue;
            }

            if (!enemy.CanInteractWithPlayer)
            {
                continue;
            }

            if (enemy.IsVulnerable)
            {
                _player.AddScore(200);
                _powerHitSound.Play(0.6f, 0f, 0f);
                enemy.ResetPosition(_powerUpTimeRemaining > 0f);
                continue;
            }

            if (_playerHitCooldown > 0f)
            {
                continue;
            }

            _player.LoseLife();
            _hitSound.Play(0.6f, 0f, 0f);
            _player.ResetPosition(_maze.PlayerSpawn);
            _playerHitCooldown = 1.0f;

            foreach (Enemy otherEnemy in _enemies)
            {
                otherEnemy.ResetPosition(_powerUpTimeRemaining > 0f);
            }

            break;
        }
    }

    // Checks whether the round ended because Bevo won or ran out of lives.
    private void EvaluateWinLoseConditions()
    {
        if (_player.Lives <= 0)
        {
            SaveFinalScore();
            _gameState.ShowLose();
            return;
        }

        if (_collectibles.Count == 0)
        {
            SaveFinalScore();
            _gameState.ShowWin();
        }
    }

    // Stores the round score, updates the high score, and stops movement audio.
    private void SaveFinalScore()
    {
        _finalScore = _player.Score;
        if (_finalScore > _highScore)
        {
            _highScore = _finalScore;
        }

        _runInstance.Stop();
    }

    // Counts down the power-up and starts the warning flash near the end.
    private void UpdatePowerUpTimer(float dt)
    {
        if (_powerUpTimeRemaining <= 0f)
        {
            SetEnemiesWarning(false);
            SetEnemiesVulnerable(false);
            return;
        }

        _powerUpTimeRemaining = Math.Max(0f, _powerUpTimeRemaining - dt);
        bool isWarning = _powerUpTimeRemaining > 0f && _powerUpTimeRemaining <= 2f;
        SetEnemiesWarning(isWarning);
        if (_powerUpTimeRemaining <= 0f)
        {
            SetEnemiesWarning(false);
            SetEnemiesVulnerable(false);
        }
    }

    // Applies vulnerable mode to every rival.
    private void SetEnemiesVulnerable(bool isVulnerable)
    {
        foreach (Enemy enemy in _enemies)
        {
            enemy.SetVulnerable(isVulnerable);
        }
    }

    // Applies the ending-soon warning state to every rival.
    private void SetEnemiesWarning(bool isWarning)
    {
        foreach (Enemy enemy in _enemies)
        {
            enemy.IsWarning = isWarning;
        }
    }

    // Sends the latest score, lives, timer, and rival counts to the HUD.
    private void UpdateHud()
    {
        if (_hud == null)
        {
            return;
        }

        int remainingCollectibles = _collectibles?.Count ?? 0;
        int vulnerableCount = _enemies?.Count(e => e.IsVulnerable) ?? 0;
        int enemyCount = _enemies?.Count ?? 0;
        _hud.Update(
            _player?.Score ?? _finalScore,
            _player?.Lives ?? 0,
            remainingCollectibles,
            _powerUpTimeRemaining,
            _elapsedRoundTime,
            enemyCount,
            vulnerableCount);
    }

    // Starts a new round from the end screen.
    private void RestartGame()
    {
        BuildNewSession();
        _gameState.RestartGameplay();
        UpdateHud();
    }

    // Draws the maze, pickups, rivals, player, and in-game HUD.
    private void DrawWorld()
    {
        _maze.Draw(_spriteBatch, _pixel);

        foreach (Collectible collectible in _collectibles)
        {
            collectible.Draw(_spriteBatch, _pixel);
        }

        foreach (PowerUp powerUp in _powerUps)
        {
            powerUp.Draw(_spriteBatch, _pixel);
        }

        foreach (Enemy enemy in _enemies)
        {
            enemy.Draw(_spriteBatch, GetEnemyTexture(enemy));
        }

        _player.Draw(_spriteBatch, _bevoTexture);
        if (_gameState.CurrentScreen != ScreenType.Start)
        {
            _hud.Draw(_spriteBatch, _pixel, _font);
        }
    }

    // Selects the correct rival sprite for type and facing direction.
    private Texture2D GetEnemyTexture(Enemy enemy)
    {
        bool facingLeft = enemy.Direction.X < 0f;

        if (enemy.Type == Enemy.RivalType.OU)
        {
            return facingLeft ? _ponyLeftTexture : _ponyRightTexture;
        }

        return facingLeft ? _dogLeftTexture : _dogRightTexture;
    }

    // Draws the start, pause, win, or lose overlay when one is active.
    private void DrawOverlay()
    {
        switch (_gameState.CurrentScreen)
        {
            case ScreenType.Start:
                DrawDimOverlay();
                DrawCenteredTitle("BEVO :     THE RIVALRY RUN", 132);
                DrawCenteredText("Collect every football and dodge OU + A&M rivals.", 190);
                DrawCenteredText("Power-ups make the rivals vulnerable for a short time.", 230);
                DrawCenteredText("Press Enter or Space to Start", 274);
                DrawCenteredText("WASD / Arrow Keys to Move   |   P to Pause", 318);
                break;

            case ScreenType.Paused:
                DrawDimOverlay();
                DrawCenteredText("PAUSED", 210);
                DrawCenteredText($"Score: {_player.Score}   Lives: {_player.Lives}   Balls Left: {_collectibles.Count}", 252);
                DrawCenteredText("Press P to Resume", 294);
                break;

            case ScreenType.Win:
                DrawDimOverlay();
                DrawCenteredText("TOUCHDOWN! YOU CLEARED THE FIELD!", 186);
                DrawCenteredText($"Final Score: {_finalScore}   |   High Score: {_highScore}", 240);
                DrawCenteredText($"Final Time: {_elapsedRoundTime:0.0}s", 278);
                DrawCenteredText("Press Enter or Space to Play Again", 316);
                break;

            case ScreenType.Lose:
                DrawDimOverlay();
                DrawCenteredText("GAME OVER", 186);
                DrawCenteredText($"Final Score: {_finalScore}   |   High Score: {_highScore}", 240);
                DrawCenteredText($"Final Time: {_elapsedRoundTime:0.0}s", 278);
                DrawCenteredText("Press Enter or Space to Try Again", 316);
                break;
        }
    }

    // Darkens the field behind menu and end-screen text.
    private void DrawDimOverlay()
    {
        Rectangle overlay = new(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
        _spriteBatch.Draw(_pixel, overlay, Color.Black * 0.55f);

        Rectangle panel = new(72, 96, _graphics.PreferredBackBufferWidth - 144, 264);
        _spriteBatch.Draw(_pixel, panel, new Color(18, 35, 18) * 0.9f);
        Rectangle borderTop = new(panel.X, panel.Y, panel.Width, 4);
        Rectangle borderBottom = new(panel.X, panel.Bottom - 4, panel.Width, 4);
        Rectangle borderLeft = new(panel.X, panel.Y, 4, panel.Height);
        Rectangle borderRight = new(panel.Right - 4, panel.Y, 4, panel.Height);
        _spriteBatch.Draw(_pixel, borderTop, Color.Gold * 0.85f);
        _spriteBatch.Draw(_pixel, borderBottom, Color.Gold * 0.85f);
        _spriteBatch.Draw(_pixel, borderLeft, Color.Gold * 0.85f);
        _spriteBatch.Draw(_pixel, borderRight, Color.Gold * 0.85f);
    }

    // Centers regular overlay text horizontally.
    private void DrawCenteredText(string text, int y)
    {
        Vector2 size = _bodyFont.MeasureString(text);
        Vector2 position = new(
            (_graphics.PreferredBackBufferWidth - size.X) / 2f,
            y);

        _spriteBatch.DrawString(_bodyFont, text, position, Color.White);
    }

    // Centers and scales the title font for the start screen.
    private void DrawCenteredTitle(string text, int y)
    {
        const float titleScale = 2f;
        Vector2 size = _titleFont.MeasureString(text) * titleScale;
        Vector2 position = new(
            (_graphics.PreferredBackBufferWidth - size.X) / 2f,
            y);

        _spriteBatch.DrawString(
            _titleFont,
            text,
            position,
            Color.Gold,
            0f,
            Vector2.Zero,
            titleScale,
            SpriteEffects.None,
            0f);
    }

    // Returns true only on the first frame a key is pressed.
    private bool Pressed(KeyboardState current, Keys key)
    {
        return current.IsKeyDown(key) && !_previousKeyboard.IsKeyDown(key);
    }

    // Treats Enter and Space as the confirm buttons for overlays.
    private bool ConfirmPressed(KeyboardState keyboard)
    {
        return Pressed(keyboard, Keys.Enter) || Pressed(keyboard, Keys.Space);
    }
}
