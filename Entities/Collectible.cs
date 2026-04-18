using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using monogame_bevo_pacman.Core;

namespace monogame_bevo_pacman.Entities;

public class Collectible
{
    private readonly int _size = 14;
    private readonly Animation _animation = new(2, 0.2f);

    public Vector2 Position { get; }
    public int Value { get; }
    public bool Collected { get; private set; }

    public Rectangle Bounds => new((int)Position.X, (int)Position.Y, _size, _size);

    public Collectible(Vector2 position, int value)
    {
        Position = position;
        Value = value;
    }

    // Advances the football's idle pulse while it has not been collected.
    public void Update(GameTime gameTime)
    {
        if (Collected)
        {
            return;
        }

        _animation.Update(gameTime);
    }

    // Marks the football collected and reports whether this was a new pickup.
    public bool Collect()
    {
        if (Collected)
        {
            return false;
        }

        Collected = true;
        return true;
    }

    // Draws a small football using rectangles from the shared pixel texture.
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        if (Collected)
        {
            return;
        }

        Rectangle drawRect = Bounds;
        if (_animation.CurrentFrame == 1)
        {
            drawRect.Inflate(1, 1);
        }

        Rectangle body = new(drawRect.X, drawRect.Y + 2, drawRect.Width, drawRect.Height - 4);
        Rectangle stripeLeft = new(drawRect.X + 2, drawRect.Y + 5, 2, drawRect.Height - 10);
        Rectangle stripeRight = new(drawRect.Right - 4, drawRect.Y + 5, 2, drawRect.Height - 10);
        Rectangle lace = new(drawRect.Center.X - 3, drawRect.Center.Y - 1, 6, 2);
        Rectangle laceTop = new(drawRect.Center.X - 1, drawRect.Center.Y - 4, 2, 3);
        Rectangle laceBottom = new(drawRect.Center.X - 1, drawRect.Center.Y + 1, 2, 3);

        spriteBatch.Draw(pixel, body, new Color(121, 62, 20));
        spriteBatch.Draw(pixel, stripeLeft, Color.White);
        spriteBatch.Draw(pixel, stripeRight, Color.White);
        spriteBatch.Draw(pixel, lace, Color.White);
        spriteBatch.Draw(pixel, laceTop, Color.White);
        spriteBatch.Draw(pixel, laceBottom, Color.White);
    }
}
