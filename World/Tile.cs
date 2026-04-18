using Microsoft.Xna.Framework;

namespace monogame_bevo_pacman.World;

public enum TileType
{
    Wall,
    Path
}

public class Tile
{
    public Point GridPosition { get; }
    public Rectangle Bounds { get; }
    public TileType Type { get; }

    public bool IsWall => Type == TileType.Wall;
    public bool IsWalkable => !IsWall;

    // Stores a grid tile's pixel rectangle and whether it is a wall or path.
    public Tile(Point gridPosition, int tileSize, TileType type)
    {
        GridPosition = gridPosition;
        Type = type;
        Bounds = new Rectangle(
            gridPosition.X * tileSize,
            gridPosition.Y * tileSize,
            tileSize,
            tileSize);
    }
}
