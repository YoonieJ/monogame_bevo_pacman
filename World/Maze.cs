using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using monogame_bevo_pacman.Entities;
using System.Collections.Generic;
using System.Linq;

namespace monogame_bevo_pacman.World;

public class Maze
{
    // 1 means wall and 0 means walkable field.
    private readonly int[,] _grid =
    {
        { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 },
        { 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 1 },
        { 1, 0, 1, 1, 1, 0, 1, 0, 1, 1, 1, 1, 1, 0, 1 },
        { 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 1 },
        { 1, 0, 1, 0, 1, 1, 1, 1, 1, 1, 1, 0, 1, 0, 1 },
        { 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1 },
        { 1, 1, 1, 0, 1, 0, 1, 1, 1, 0, 1, 0, 1, 1, 1 },
        { 1, 0, 0, 0, 0, 0, 1, 0, 1, 0, 0, 0, 0, 0, 1 },
        { 1, 0, 1, 1, 1, 0, 1, 0, 1, 0, 1, 1, 1, 0, 1 },
        { 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1 },
        { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 }
    };

    private readonly List<Tile> _tiles = [];
    private readonly Point _playerSpawnTile = new(1, 1);
    private readonly Point[] _enemySpawnTiles =
    {
        new(7, 3),
        new(7, 7),
        new(5, 5),
        new(9, 5)
    };
    private readonly Point[] _powerUpTiles =
    {
        new(13, 1),
        new(1, 9),
        new(13, 9)
    };

    public int TileSize { get; } = 48;
    public int Rows => _grid.GetLength(0);
    public int Cols => _grid.GetLength(1);

    public Vector2 PlayerSpawn => GetSpawnPosition(_playerSpawnTile);

    public Maze()
    {
        LoadMap();
    }

    // Converts the integer grid into drawable tile objects.
    public void LoadMap()
    {
        _tiles.Clear();

        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Cols; col++)
            {
                TileType type = _grid[row, col] == 1 ? TileType.Wall : TileType.Path;
                _tiles.Add(new Tile(new Point(col, row), TileSize, type));
            }
        }
    }

    // Converts a tile coordinate to a pixel position inside that tile.
    public Vector2 GetSpawnPosition(Point tilePosition)
    {
        return new Vector2(tilePosition.X * TileSize + 6, tilePosition.Y * TileSize + 6);
    }

    // Returns wall rectangles used by player and rival collision checks.
    public List<Rectangle> GetWallRectangles()
    {
        return _tiles
            .Where(tile => tile.IsWall)
            .Select(tile => tile.Bounds)
            .ToList();
    }

    // Returns the four configured rival spawn positions in pixels.
    public List<Vector2> GetEnemySpawnPositions()
    {
        return _enemySpawnTiles.Select(GetSpawnPosition).ToList();
    }

    // Creates football collectibles on walkable tiles that are not reserved.
    public List<Collectible> CreateCollectibles()
    {
        HashSet<Point> reservedTiles = [_playerSpawnTile, .. _enemySpawnTiles, .. _powerUpTiles];
        List<Collectible> collectibles = [];

        foreach (Tile tile in _tiles)
        {
            if (!tile.IsWalkable || reservedTiles.Contains(tile.GridPosition))
            {
                continue;
            }

            collectibles.Add(new Collectible(GetItemPosition(tile.Bounds, 14), 10));
        }

        return collectibles;
    }

    // Creates power-ups at the configured reachable tile locations.
    public List<PowerUp> CreatePowerUps()
    {
        List<PowerUp> powerUps = [];

        foreach (Point tile in _powerUpTiles)
        {
            Rectangle tileBounds = GetTileBounds(tile);
            powerUps.Add(new PowerUp(GetItemPosition(tileBounds, 18), 8f));
        }

        return powerUps;
    }

    // Draws field stripes, walls, and yard-line details.
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        foreach (Tile tile in _tiles)
        {
            bool alternateStripe = (tile.GridPosition.X + tile.GridPosition.Y) % 2 == 0;
            Color tileColor = tile.IsWall
                ? new Color(178, 88, 36)
                : alternateStripe
                    ? new Color(34, 123, 65)
                    : new Color(29, 109, 57);

            spriteBatch.Draw(pixel, tile.Bounds, tileColor);

            if (tile.IsWalkable)
            {
                Rectangle yardLine = new(tile.Bounds.Center.X - 1, tile.Bounds.Top + 6, 2, tile.Bounds.Height - 12);
                Rectangle hashLeft = new(tile.Bounds.Left + 10, tile.Bounds.Center.Y - 1, 8, 2);
                Rectangle hashRight = new(tile.Bounds.Right - 18, tile.Bounds.Center.Y - 1, 8, 2);
                spriteBatch.Draw(pixel, yardLine, Color.White * 0.16f);
                spriteBatch.Draw(pixel, hashLeft, Color.White * 0.12f);
                spriteBatch.Draw(pixel, hashRight, Color.White * 0.12f);
            }
            else
            {
                Rectangle border = new(tile.Bounds.X + 4, tile.Bounds.Y + 4, tile.Bounds.Width - 8, tile.Bounds.Height - 8);
                spriteBatch.Draw(pixel, border, Color.Black * 0.12f);
            }
        }
    }

    // Converts a tile coordinate to its full tile rectangle.
    private Rectangle GetTileBounds(Point tilePosition)
    {
        return new Rectangle(
            tilePosition.X * TileSize,
            tilePosition.Y * TileSize,
            TileSize,
            TileSize);
    }

    // Centers a smaller item inside a tile.
    private static Vector2 GetItemPosition(Rectangle tileBounds, int itemSize)
    {
        return new Vector2(
            tileBounds.Center.X - itemSize / 2f,
            tileBounds.Center.Y - itemSize / 2f);
    }
}
