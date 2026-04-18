using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using monogame_bevo_pacman.Core;
using System.Collections.Generic;

namespace monogame_bevo_pacman.Entities;

public class Player
{
    private readonly int _size = 36;
    private readonly Animation _runAnimation = new(2, 0.16f);
    private SpriteEffects _spriteEffects = SpriteEffects.None;

    public Vector2 Position { get; private set; }
    public Vector2 MovementDirection { get; private set; }
    public float Speed { get; set; } = 180f;
    public int Lives { get; private set; } = 3;
    public int Score { get; private set; }

    public Rectangle Bounds => new((int)Position.X, (int)Position.Y, _size, _size);

    public Player(Vector2 startPosition)
    {
        Position = startPosition;
    }

    // Reads input, updates animation, and moves Bevo for the current frame.
    public void Update(GameTime gameTime, List<Rectangle> walls)
    {
        HandleInput();

        if (MovementDirection != Vector2.Zero)
        {
            _runAnimation.Update(gameTime);
        }
        else
        {
            _runAnimation.Reset();
        }

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Move(MovementDirection * Speed * dt, walls);
    }

    // Draws Bevo and flips the sprite based on movement direction.
    public void Draw(SpriteBatch spriteBatch, Texture2D texture)
    {
        Rectangle drawRect = Bounds;
        if (_runAnimation.CurrentFrame == 1)
        {
            drawRect.Inflate(1, 1);
        }

        spriteBatch.Draw(
            texture,
            drawRect,
            null,
            Color.White,
            0f,
            Vector2.Zero,
            _spriteEffects,
            0f);
    }

    // Adds points to the player's current score.
    public void AddScore(int amount)
    {
        Score += amount;
    }

    // Removes one life without letting the value go below zero.
    public void LoseLife()
    {
        if (Lives > 0)
        {
            Lives--;
        }
    }

    // Returns Bevo to the spawn position and stops movement.
    public void ResetPosition(Vector2 spawnPosition)
    {
        Position = spawnPosition;
        MovementDirection = Vector2.Zero;
    }

    // Converts WASD or arrow-key input into a normalized movement direction.
    private void HandleInput()
    {
        KeyboardState keyboard = Keyboard.GetState();
        Vector2 movement = Vector2.Zero;

        if (keyboard.IsKeyDown(Keys.W) || keyboard.IsKeyDown(Keys.Up))
        {
            movement.Y -= 1;
        }

        if (keyboard.IsKeyDown(Keys.S) || keyboard.IsKeyDown(Keys.Down))
        {
            movement.Y += 1;
        }

        if (keyboard.IsKeyDown(Keys.A) || keyboard.IsKeyDown(Keys.Left))
        {
            movement.X -= 1;
        }

        if (keyboard.IsKeyDown(Keys.D) || keyboard.IsKeyDown(Keys.Right))
        {
            movement.X += 1;
        }

        if (movement != Vector2.Zero)
        {
            movement.Normalize();
        }

        MovementDirection = movement;

        if (MovementDirection.X < 0f)
        {
            _spriteEffects = SpriteEffects.FlipHorizontally;
        }
        else if (MovementDirection.X > 0f)
        {
            _spriteEffects = SpriteEffects.None;
        }
    }

    // Moves on each axis separately so Bevo can slide along walls.
    private void Move(Vector2 amount, List<Rectangle> walls)
    {
        MoveX(amount.X, walls);
        MoveY(amount.Y, walls);
    }

    // Applies horizontal movement and snaps back when Bevo hits a wall.
    private void MoveX(float amount, List<Rectangle> walls)
    {
        Position = new Vector2(Position.X + amount, Position.Y);

        Rectangle bounds = Bounds;
        foreach (Rectangle wall in walls)
        {
            if (!bounds.Intersects(wall))
            {
                continue;
            }

            if (amount > 0)
            {
                Position = new Vector2(wall.Left - bounds.Width, Position.Y);
            }
            else if (amount < 0)
            {
                Position = new Vector2(wall.Right, Position.Y);
            }

            break;
        }
    }

    // Applies vertical movement and snaps back when Bevo hits a wall.
    private void MoveY(float amount, List<Rectangle> walls)
    {
        Position = new Vector2(Position.X, Position.Y + amount);

        Rectangle bounds = Bounds;
        foreach (Rectangle wall in walls)
        {
            if (!bounds.Intersects(wall))
            {
                continue;
            }

            if (amount > 0)
            {
                Position = new Vector2(Position.X, wall.Top - bounds.Height);
            }
            else if (amount < 0)
            {
                Position = new Vector2(Position.X, wall.Bottom);
            }

            break;
        }
    }
}
