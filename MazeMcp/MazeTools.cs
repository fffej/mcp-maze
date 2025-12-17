using System.ComponentModel;
using System.Text.Json;
using MazeGenerator;
using ModelContextProtocol.Server;

namespace MazeMcp;

[McpServerToolType]
public class MazeTools
{
    [McpServerTool, Description("See which directions are available from current position")]
    public static string Look()
    {
        var state = MazeState.Instance;
        var available = GetAvailableDirections(state.Navigator);
        var goalReached = state.Navigator.IsAtGoal();

        state.Logger.LogLook(available, goalReached, state.GetPosition(), state.Navigator.MoveCount);

        return JsonSerializer.Serialize(new
        {
            available,
            goalReached
        });
    }

    [McpServerTool, Description("Move in the specified direction")]
    public static string Move(
        [Description("Direction to move: north, south, east, or west")] string direction)
    {
        var state = MazeState.Instance;
        var nav = state.Navigator;

        var normalizedDirection = direction.ToLowerInvariant();
        bool success = normalizedDirection switch
        {
            "north" => nav.MoveNorth(),
            "south" => nav.MoveSouth(),
            "east" => nav.MoveEast(),
            "west" => nav.MoveWest(),
            _ => throw new ArgumentException($"Invalid direction: {direction}. Must be north, south, east, or west.")
        };

        var available = GetAvailableDirections(nav);
        var goalReached = nav.IsAtGoal();

        state.UpdatePosition(normalizedDirection, success, available);

        if (success)
        {
            state.Logger.LogMove(normalizedDirection, true, null, available, goalReached, state.GetPosition(), nav.MoveCount);

            return JsonSerializer.Serialize(new
            {
                success = true,
                available,
                goalReached
            });
        }
        else
        {
            var message = $"Cannot move {normalizedDirection} - wall";
            state.Logger.LogMove(normalizedDirection, false, "wall", available, goalReached, state.GetPosition(), nav.MoveCount);

            return JsonSerializer.Serialize(new
            {
                success = false,
                message,
                available,
                goalReached
            });
        }
    }

    private static List<string> GetAvailableDirections(MazeNavigator nav)
    {
        var directions = new List<string>();
        if (nav.CanMoveNorth()) directions.Add("north");
        if (nav.CanMoveSouth()) directions.Add("south");
        if (nav.CanMoveEast()) directions.Add("east");
        if (nav.CanMoveWest()) directions.Add("west");
        return directions;
    }
}
