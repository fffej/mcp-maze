using MazeGenerator;
using MazeMcp.Events;

namespace MazeMcp;

public class MazeState
{
    private static MazeState? _instance;

    public static MazeState Instance => _instance ?? throw new InvalidOperationException("MazeState not initialized");

    public Maze Maze { get; }
    public MazeNavigator Navigator { get; }
    public DiagnosticLogger Logger { get; }
    public IMazeEventBroadcaster EventBroadcaster { get; }

    private readonly object _lock = new();
    private readonly List<(int X, int Y)> _movementHistory = new();
    private int _currentX;
    private int _currentY;

    private MazeState(Maze maze, DiagnosticLogger logger, IMazeEventBroadcaster eventBroadcaster)
    {
        Maze = maze;
        Navigator = maze.CreateNavigator();
        Logger = logger;
        EventBroadcaster = eventBroadcaster;
        _currentX = maze.Start.X;
        _currentY = maze.Start.Y;

        lock (_lock)
        {
            _movementHistory.Add((_currentX, _currentY));
        }
    }

    public static void Initialize(Maze maze, DiagnosticLogger logger, IMazeEventBroadcaster eventBroadcaster)
    {
        _instance = new MazeState(maze, logger, eventBroadcaster);
    }

    public (int X, int Y) GetPosition()
    {
        lock (_lock)
        {
            return (_currentX, _currentY);
        }
    }

    public List<(int X, int Y)> GetMovementHistory()
    {
        lock (_lock)
        {
            return new List<(int X, int Y)>(_movementHistory);
        }
    }

    public void UpdatePosition(string direction, bool success, List<string> availableDirections)
    {
        lock (_lock)
        {
            if (success)
            {
                switch (direction)
                {
                    case "north": _currentY--; break;
                    case "south": _currentY++; break;
                    case "east": _currentX++; break;
                    case "west": _currentX--; break;
                }
                _movementHistory.Add((_currentX, _currentY));
            }

            var eventArgs = new MazeEventArgs(
                success ? MazeEventType.MoveSucceeded : MazeEventType.MoveFailed,
                direction,
                _currentX,
                _currentY,
                Navigator.MoveCount,
                Navigator.IsAtGoal(),
                availableDirections,
                GetMovementHistory()
            );

            EventBroadcaster.BroadcastStateChange(eventArgs);
        }
    }
}
