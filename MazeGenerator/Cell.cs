namespace MazeGenerator;

public struct Cell
{
    public bool NorthWall { get; set; }
    public bool SouthWall { get; set; }
    public bool EastWall { get; set; }
    public bool WestWall { get; set; }

    public static Cell AllWalls() => new()
    {
        NorthWall = true,
        SouthWall = true,
        EastWall = true,
        WestWall = true
    };

    public bool HasWall(Direction direction) => direction switch
    {
        Direction.North => NorthWall,
        Direction.South => SouthWall,
        Direction.East => EastWall,
        Direction.West => WestWall,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    public void RemoveWall(Direction direction)
    {
        switch (direction)
        {
            case Direction.North: NorthWall = false; break;
            case Direction.South: SouthWall = false; break;
            case Direction.East: EastWall = false; break;
            case Direction.West: WestWall = false; break;
        }
    }
}
