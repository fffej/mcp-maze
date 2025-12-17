namespace MazeGenerator;

public class MazeNavigator
{
    private readonly Maze _maze;
    private int _x;
    private int _y;

    public int MoveCount { get; private set; }

    internal MazeNavigator(Maze maze)
    {
        _maze = maze;
        _x = maze.Start.X;
        _y = maze.Start.Y;
        MoveCount = 0;
    }

    public bool IsAtGoal() => _x == _maze.Goal.X && _y == _maze.Goal.Y;

    public bool IsAtStart() => _x == _maze.Start.X && _y == _maze.Start.Y;

    public bool CanMoveNorth() => !_maze.HasWall(_x, _y, Direction.North);

    public bool CanMoveSouth() => !_maze.HasWall(_x, _y, Direction.South);

    public bool CanMoveEast() => !_maze.HasWall(_x, _y, Direction.East);

    public bool CanMoveWest() => !_maze.HasWall(_x, _y, Direction.West);

    public bool MoveNorth()
    {
        if (!CanMoveNorth()) return false;
        _y--;
        MoveCount++;
        return true;
    }

    public bool MoveSouth()
    {
        if (!CanMoveSouth()) return false;
        _y++;
        MoveCount++;
        return true;
    }

    public bool MoveEast()
    {
        if (!CanMoveEast()) return false;
        _x++;
        MoveCount++;
        return true;
    }

    public bool MoveWest()
    {
        if (!CanMoveWest()) return false;
        _x--;
        MoveCount++;
        return true;
    }

    public void Reset()
    {
        _x = _maze.Start.X;
        _y = _maze.Start.Y;
        MoveCount = 0;
    }
}
