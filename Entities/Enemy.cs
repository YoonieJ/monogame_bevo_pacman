using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace monogame_bevo_pacman.Entities;

public class Enemy
{
    // RivalType controls each enemy's speed and targeting style.
    public enum RivalType
    {
        OU,
        AM
    }

    private static readonly Random Random = new();
    private static readonly Vector2[] CandidateDirections =
    {
        new(1, 0),
        new(-1, 0),
        new(0, 1),
        new(0, -1)
    };

    private readonly int _size = 34;
    private float _decisionTimer;
    private float _respawnGraceTimer;
    private bool _resumeVulnerableAfterGrace;
    private bool _isFlashing;

    public RivalType Type { get; }
    public Vector2 Position { get; private set; }
    public Vector2 SpawnPosition { get; }
    public Vector2 Direction { get; private set; } = new(1, 0);
    public float Speed { get; }
    public bool IsVulnerable { get; private set; }
    public bool IsWarning { get; set; }
    public bool CanInteractWithPlayer => _respawnGraceTimer <= 0f;

    public Rectangle Bounds => new((int)Position.X, (int)Position.Y, _size, _size);

    public Enemy(RivalType type, Vector2 spawnPosition)
    {
        Type = type;
        SpawnPosition = spawnPosition;
        Position = spawnPosition;
        Speed = type == RivalType.OU ? 128f : 118f;
        _decisionTimer = 0.75f;
    }

    // Updates vulnerability visuals, respawn grace, direction choices, and movement.
    public void Update(GameTime gameTime, List<Rectangle> walls, Vector2 playerPosition, Vector2 playerDirection, int tileSize)
    {
        // Flash while the power-up timer is in its warning window.
        _isFlashing = IsWarning && ((float)gameTime.TotalGameTime.TotalSeconds % 0.2f < 0.1f);

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (_respawnGraceTimer > 0f)
        {
            _respawnGraceTimer = Math.Max(0f, _respawnGraceTimer - dt);

            if (_respawnGraceTimer <= 0f)
            {
                SetVulnerable(_resumeVulnerableAfterGrace);
            }

            return;
        }

        _decisionTimer -= dt;

        if (_decisionTimer <= 0f || !CanMove(Direction * Speed * dt, walls))
        {
            ChooseDirection(walls, playerPosition, playerDirection, tileSize);
        }

        Move(Direction * Speed * dt, walls);
    }

    // Draws the rival with blue tinting when vulnerable and dimming after respawn.
    public void Draw(SpriteBatch spriteBatch, Texture2D texture)
    {
        Rectangle drawRect = Bounds;
        Color drawColor = GetDrawColor();

        spriteBatch.Draw(
            texture,
            drawRect,
            null,
            drawColor,
            0f,
            Vector2.Zero,
            SpriteEffects.None,
            0f);
    }

    // Chooses normal, vulnerable, warning, or respawn-grace tinting.
    private Color GetDrawColor()
    {
        Color drawColor = Color.White;

        if (IsVulnerable && IsWarning)
        {
            drawColor = _isFlashing
                ? new Color(170, 220, 255)
                : new Color(70, 130, 255);
        }
        else if (IsVulnerable)
        {
            drawColor = new Color(90, 160, 255);
        }

        if (!CanInteractWithPlayer)
        {
            drawColor *= 0.55f;
        }

        return drawColor;
    }

    // Turns power-up vulnerability on or off for this rival.
    public void SetVulnerable(bool isVulnerable)
    {
        if (!isVulnerable)
        {
            IsWarning = false;
            _isFlashing = false;
        }

        if (IsVulnerable == isVulnerable)
        {
            return;
        }

        IsVulnerable = isVulnerable;
    }

    // Sends the rival back to spawn and briefly prevents another player collision.
    public void ResetPosition(bool resumeVulnerableAfterGrace = false)
    {
        Position = SpawnPosition;
        Direction = CandidateDirections[Random.Next(CandidateDirections.Length)];
        _decisionTimer = 0.5f;
        _respawnGraceTimer = 0.9f;
        _resumeVulnerableAfterGrace = resumeVulnerableAfterGrace;
        IsVulnerable = false;
    }

    // Chooses a valid direction that chases the player, predicts ahead, or runs away.
    private void ChooseDirection(List<Rectangle> walls, Vector2 playerPosition, Vector2 playerDirection, int tileSize)
    {
        List<Vector2> validDirections = [];
        foreach (Vector2 candidate in CandidateDirections)
        {
            if (!CanMove(candidate * 12f, walls))
            {
                continue;
            }

            validDirections.Add(candidate);
        }

        if (validDirections.Count == 0)
        {
            Direction = Vector2.Zero;
            _decisionTimer = 0.35f;
            return;
        }

        Vector2 reverseDirection = -Direction;
        if (validDirections.Count > 1)
        {
            validDirections.RemoveAll(direction => direction == reverseDirection);
        }

        Vector2 bestDirection = validDirections[0];
        float bestScore = IsVulnerable ? float.MinValue : float.MaxValue;
        Vector2 target = GetTargetPosition(playerPosition, playerDirection, tileSize);

        foreach (Vector2 candidate in validDirections)
        {
            Vector2 samplePosition = Position + candidate * tileSize;
            float score = Vector2.DistanceSquared(samplePosition, target);

            if (IsVulnerable)
            {
                if (score > bestScore)
                {
                    bestScore = score;
                    bestDirection = candidate;
                }

                continue;
            }

            if (Type == RivalType.AM)
            {
                score += (float)Random.NextDouble() * tileSize * 0.6f;
            }

            if (score < bestScore)
            {
                bestScore = score;
                bestDirection = candidate;
            }
        }

        Direction = bestDirection;
        _decisionTimer = Type == RivalType.OU ? 0.22f : 0.42f;
    }

    // Returns the point this rival uses to decide which direction is best.
    private Vector2 GetTargetPosition(Vector2 playerPosition, Vector2 playerDirection, int tileSize)
    {
        if (IsVulnerable)
        {
            return playerPosition;
        }

        if (Type == RivalType.OU)
        {
            return playerPosition;
        }

        // A&M predicts ahead of Bevo, while OU chases Bevo's current position.
        Vector2 predictionDirection = playerDirection == Vector2.Zero
            ? new Vector2(1f, 0f)
            : Vector2.Normalize(playerDirection);

        return playerPosition + predictionDirection * tileSize * 2.5f;
    }

    // Moves on each axis separately so wall collisions can slide cleanly.
    private void Move(Vector2 amount, List<Rectangle> walls)
    {
        MoveX(amount.X, walls);
        MoveY(amount.Y, walls);
    }

    // Applies horizontal movement and snaps back when a wall is hit.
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

            Direction = Vector2.Zero;
            break;
        }
    }

    // Applies vertical movement and snaps back when a wall is hit.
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

            Direction = Vector2.Zero;
            break;
        }
    }

    // Checks whether the rival's next rectangle would overlap any wall.
    private bool CanMove(Vector2 amount, List<Rectangle> walls)
    {
        Rectangle nextBounds = new(
            (int)(Position.X + amount.X),
            (int)(Position.Y + amount.Y),
            _size,
            _size);

        foreach (Rectangle wall in walls)
        {
            if (nextBounds.Intersects(wall))
            {
                return false;
            }
        }

        return true;
    }
}
