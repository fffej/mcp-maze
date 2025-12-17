namespace MazeMcp.Events;

public enum MazeEventType
{
    MoveSucceeded,
    MoveFailed,
    Reset
}

public record MazeEventArgs(
    MazeEventType EventType,
    string? Direction,
    int CurrentX,
    int CurrentY,
    int MoveCount,
    bool GoalReached,
    List<string> AvailableDirections,
    List<(int X, int Y)> MovementHistory
);
