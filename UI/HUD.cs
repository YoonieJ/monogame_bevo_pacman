using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace monogame_bevo_pacman.UI;

public class HUD
{
    private readonly Rectangle _bounds;

    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int CollectiblesRemaining { get; private set; }
    public float PowerUpTimeRemaining { get; private set; }
    public float ElapsedTime { get; private set; }
    public int EnemyCount { get; private set; }
    public int VulnerableEnemyCount { get; private set; }

    public HUD(int screenWidth, int height = 52)
    {
        _bounds = new Rectangle(0, 0, screenWidth, height);
    }

    // Stores the latest gameplay values that the HUD will draw.
    public void Update(int score, int lives, int collectiblesRemaining, float powerUpTimeRemaining, float elapsedTime, int enemyCount, int vulnerableEnemyCount)
    {
        Score = score;
        Lives = lives;
        CollectiblesRemaining = collectiblesRemaining;
        PowerUpTimeRemaining = powerUpTimeRemaining;
        ElapsedTime = elapsedTime;
        EnemyCount = enemyCount;
        VulnerableEnemyCount = vulnerableEnemyCount;
    }

    // Draws the top status bar with score, lives, pickups, timer, and rivals.
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font)
    {
        spriteBatch.Draw(pixel, _bounds, Color.Black * 0.7f);
        int sectionWidth = _bounds.Width / 6;

        for (int index = 1; index < 6; index++)
        {
            Rectangle divider = new(sectionWidth * index, 8, 2, _bounds.Height - 16);
            spriteBatch.Draw(pixel, divider, Color.White * 0.18f);
        }

        DrawSection(spriteBatch, font, "SCORE", Score.ToString(), 0, Color.Gold);
        DrawSection(spriteBatch, font, "LIVES", Lives.ToString(), 1, Lives <= 1 ? Color.IndianRed : Color.White);
        DrawSection(spriteBatch, font, "BALLS", CollectiblesRemaining.ToString(), 2, Color.White);
        DrawSection(
            spriteBatch,
            font,
            "POWER",
            PowerUpTimeRemaining > 0 ? $"{PowerUpTimeRemaining:0.0}s" : "READY",
            3,
            PowerUpTimeRemaining > 0 ? Color.DeepSkyBlue : Color.LightGray);
        DrawSection(spriteBatch, font, "TIME", $"{ElapsedTime:0.0}s", 4, Color.White);
        DrawSection(
            spriteBatch,
            font,
            "RIVALS",
            EnemyCount.ToString(),
            5,
            VulnerableEnemyCount > 0 ? Color.CornflowerBlue : Color.White);
    }

    // Draws one labeled column in the HUD bar.
    private void DrawSection(SpriteBatch spriteBatch, SpriteFont font, string label, string value, int columnIndex, Color valueColor)
    {
        int sectionWidth = _bounds.Width / 6;
        float x = columnIndex * sectionWidth + 12;
        spriteBatch.DrawString(font, label, new Vector2(x, 6), Color.White * 0.75f, 0f, Vector2.Zero, 0.58f, SpriteEffects.None, 0f);
        spriteBatch.DrawString(font, value, new Vector2(x, 24), valueColor, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);
    }
}
