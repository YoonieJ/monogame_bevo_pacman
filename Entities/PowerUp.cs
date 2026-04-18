using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using monogame_bevo_pacman.Core;

namespace monogame_bevo_pacman.Entities;

public class PowerUp
{
    private readonly int _size = 18;
    private readonly Animation _animation = new(2, 0.15f);

    public Vector2 Position { get; }
    public float DurationSeconds { get; }
    public bool Collected { get; private set; }

    public Rectangle Bounds => new((int)Position.X, (int)Position.Y, _size, _size);

    public PowerUp(Vector2 position, float durationSeconds)
    {
        Position = position;
        DurationSeconds = durationSeconds;
    }

    // Advances the power-up pulse while it is still on the field.
    public void Update(GameTime gameTime)
    {
        if (Collected)
        {
            return;
        }

        _animation.Update(gameTime);
    }

    // Marks the power-up used and reports whether activation succeeded.
    public bool Activate()
    {
        if (Collected)
        {
            return false;
        }

        Collected = true;
        return true;
    }

    // Draws a cross-shaped power-up using rectangles from the shared pixel texture.
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        if (Collected)
        {
            return;
        }

        Rectangle drawRect = Bounds;
        if (_animation.CurrentFrame == 1)
        {
            drawRect.Inflate(2, 2);
        }

        Rectangle vertical = new(drawRect.Center.X - 2, drawRect.Y, 4, drawRect.Height);
        Rectangle horizontal = new(drawRect.X, drawRect.Center.Y - 2, drawRect.Width, 4);
        Rectangle core = new(drawRect.X + 4, drawRect.Y + 4, drawRect.Width - 8, drawRect.Height - 8);

        spriteBatch.Draw(pixel, vertical, Color.DeepSkyBlue);
        spriteBatch.Draw(pixel, horizontal, Color.DeepSkyBlue);
        spriteBatch.Draw(pixel, core, Color.White);
    }
}
