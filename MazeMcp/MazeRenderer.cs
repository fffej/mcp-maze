using System.Text;
using MazeGenerator;

namespace MazeMcp;

public static class MazeRenderer
{
    public static string RenderAscii(Maze maze)
    {
        var sb = new StringBuilder();

        // Top border
        sb.Append('+');
        for (int x = 0; x < maze.Width; x++)
        {
            sb.Append("---+");
        }
        sb.AppendLine();

        for (int y = 0; y < maze.Height; y++)
        {
            // Cell contents and vertical walls
            sb.Append('|');
            for (int x = 0; x < maze.Width; x++)
            {
                // Cell content
                if (x == maze.Start.X && y == maze.Start.Y)
                    sb.Append(" S ");
                else if (x == maze.Goal.X && y == maze.Goal.Y)
                    sb.Append(" G ");
                else
                    sb.Append("   ");

                // East wall
                if (maze.HasWall(x, y, Direction.East))
                    sb.Append('|');
                else
                    sb.Append(' ');
            }
            sb.AppendLine();

            // Horizontal walls below this row
            sb.Append('+');
            for (int x = 0; x < maze.Width; x++)
            {
                if (maze.HasWall(x, y, Direction.South))
                    sb.Append("---");
                else
                    sb.Append("   ");
                sb.Append('+');
            }
            sb.AppendLine();
        }

        return sb.ToString().TrimEnd();
    }
}
