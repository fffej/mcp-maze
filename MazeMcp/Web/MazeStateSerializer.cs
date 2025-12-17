using System.Text.Json;
using MazeGenerator;
using MazeMcp.Events;

namespace MazeMcp.Web;

public static class MazeStateSerializer
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static string SerializeFullState(MazeState state)
    {
        var maze = state.Maze;
        var cells = new List<CellData>();

        for (int y = 0; y < maze.Height; y++)
        {
            for (int x = 0; x < maze.Width; x++)
            {
                cells.Add(new CellData
                {
                    X = x,
                    Y = y,
                    NorthWall = maze.HasWall(x, y, Direction.North),
                    SouthWall = maze.HasWall(x, y, Direction.South),
                    EastWall = maze.HasWall(x, y, Direction.East),
                    WestWall = maze.HasWall(x, y, Direction.West)
                });
            }
        }

        var position = state.GetPosition();
        var fullState = new
        {
            type = "fullState",
            maze = new
            {
                width = maze.Width,
                height = maze.Height,
                cells = cells,
                start = new { x = maze.Start.X, y = maze.Start.Y },
                goal = new { x = maze.Goal.X, y = maze.Goal.Y }
            },
            position = new { x = position.X, y = position.Y },
            moveCount = state.Navigator.MoveCount,
            goalReached = state.Navigator.IsAtGoal(),
            movementHistory = state.GetMovementHistory().Select(p => new { x = p.X, y = p.Y }).ToList()
        };

        return JsonSerializer.Serialize(fullState, JsonOptions);
    }

    public static string SerializeUpdate(MazeEventArgs eventArgs)
    {
        var update = new
        {
            type = "update",
            eventType = eventArgs.EventType.ToString(),
            direction = eventArgs.Direction,
            position = new { x = eventArgs.CurrentX, y = eventArgs.CurrentY },
            moveCount = eventArgs.MoveCount,
            goalReached = eventArgs.GoalReached,
            availableDirections = eventArgs.AvailableDirections,
            movementHistory = eventArgs.MovementHistory.Select(p => new { x = p.X, y = p.Y }).ToList()
        };

        return JsonSerializer.Serialize(update, JsonOptions);
    }

    private class CellData
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool NorthWall { get; set; }
        public bool SouthWall { get; set; }
        public bool EastWall { get; set; }
        public bool WestWall { get; set; }
    }
}
