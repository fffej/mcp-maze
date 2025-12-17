namespace MazeGenerator;

public class Maze
{
    private readonly Cell[,] _grid;
    private readonly Random _random;

    public int Width { get; }
    public int Height { get; }
    public (int X, int Y) Start { get; }
    public (int X, int Y) Goal { get; }

    internal Cell[,] Grid => _grid;

    public Maze(MazeSettings settings)
    {
        Width = settings.Width;
        Height = settings.Height;
        Start = (0, 0);
        Goal = (Width - 1, Height - 1);

        _random = settings.Seed.HasValue
            ? new Random(settings.Seed.Value)
            : new Random();

        _grid = new Cell[Width, Height];
        InitializeGrid();
        Generate(settings);
    }

    public MazeNavigator CreateNavigator() => new(this);

    private void InitializeGrid()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                _grid[x, y] = Cell.AllWalls();
            }
        }
    }

    private void Generate(MazeSettings settings)
    {
        var visited = new bool[Width, Height];
        var stack = new Stack<(int X, int Y)>();
        var frontier = new List<(int X, int Y, int FromX, int FromY)>();

        // Start from a position that will create winding paths to the goal
        int startX = 0;
        int startY = 0;

        visited[startX, startY] = true;
        stack.Push((startX, startY));
        AddFrontier(startX, startY, visited, frontier);

        // Hybrid generation based on branching factor
        while (frontier.Count > 0 || stack.Count > 0)
        {
            bool usePrims = _random.NextDouble() < settings.BranchingFactor;

            if (usePrims && frontier.Count > 0)
            {
                // Prim's style: pick random frontier cell
                int index = _random.Next(frontier.Count);
                var (x, y, fromX, fromY) = frontier[index];
                frontier.RemoveAt(index);

                if (!visited[x, y])
                {
                    visited[x, y] = true;
                    CarvePassage(fromX, fromY, x, y);
                    AddFrontier(x, y, visited, frontier);
                    stack.Push((x, y));
                }
            }
            else if (stack.Count > 0)
            {
                // DFS style: continue from current path
                var (cx, cy) = stack.Peek();
                var neighbors = GetUnvisitedNeighbors(cx, cy, visited);

                if (neighbors.Count > 0)
                {
                    // Apply windiness: prefer directions that lead away from goal
                    var (nx, ny) = SelectNeighbor(neighbors, settings.SolutionWindiness);
                    visited[nx, ny] = true;
                    CarvePassage(cx, cy, nx, ny);
                    AddFrontier(nx, ny, visited, frontier);
                    stack.Push((nx, ny));
                }
                else
                {
                    stack.Pop();
                }
            }
        }

        // Add extra dead ends based on density
        AddDeadEnds(settings.DeadEndDensity);
    }

    private void AddFrontier(int x, int y, bool[,] visited, List<(int, int, int, int)> frontier)
    {
        foreach (var (nx, ny) in GetAllNeighbors(x, y))
        {
            if (!visited[nx, ny])
            {
                frontier.Add((nx, ny, x, y));
            }
        }
    }

    private List<(int X, int Y)> GetUnvisitedNeighbors(int x, int y, bool[,] visited)
    {
        var neighbors = new List<(int X, int Y)>();

        foreach (var (nx, ny) in GetAllNeighbors(x, y))
        {
            if (!visited[nx, ny])
            {
                neighbors.Add((nx, ny));
            }
        }

        return neighbors;
    }

    private IEnumerable<(int X, int Y)> GetAllNeighbors(int x, int y)
    {
        if (y > 0) yield return (x, y - 1);           // North
        if (y < Height - 1) yield return (x, y + 1);  // South
        if (x < Width - 1) yield return (x + 1, y);   // East
        if (x > 0) yield return (x - 1, y);           // West
    }

    private (int X, int Y) SelectNeighbor(List<(int X, int Y)> neighbors, float windiness)
    {
        if (_random.NextDouble() > windiness || neighbors.Count == 1)
        {
            // Direct: pick randomly
            return neighbors[_random.Next(neighbors.Count)];
        }

        // Winding: prefer cells that increase distance from goal
        var scored = neighbors
            .Select(n => (Cell: n, Score: ManhattanDistance(n.X, n.Y, Goal.X, Goal.Y)))
            .OrderByDescending(x => x.Score)
            .ToList();

        // Weighted random favoring higher scores (farther from goal)
        int totalWeight = 0;
        for (int i = 0; i < scored.Count; i++)
        {
            totalWeight += scored.Count - i;
        }

        int pick = _random.Next(totalWeight);
        int cumulative = 0;
        for (int i = 0; i < scored.Count; i++)
        {
            cumulative += scored.Count - i;
            if (pick < cumulative)
            {
                return scored[i].Cell;
            }
        }

        return scored[0].Cell;
    }

    private static int ManhattanDistance(int x1, int y1, int x2, int y2)
        => Math.Abs(x1 - x2) + Math.Abs(y1 - y2);

    private void CarvePassage(int fromX, int fromY, int toX, int toY)
    {
        if (toX == fromX + 1)
        {
            _grid[fromX, fromY].RemoveWall(Direction.East);
            _grid[toX, toY].RemoveWall(Direction.West);
        }
        else if (toX == fromX - 1)
        {
            _grid[fromX, fromY].RemoveWall(Direction.West);
            _grid[toX, toY].RemoveWall(Direction.East);
        }
        else if (toY == fromY + 1)
        {
            _grid[fromX, fromY].RemoveWall(Direction.South);
            _grid[toX, toY].RemoveWall(Direction.North);
        }
        else if (toY == fromY - 1)
        {
            _grid[fromX, fromY].RemoveWall(Direction.North);
            _grid[toX, toY].RemoveWall(Direction.South);
        }
    }

    private void AddDeadEnds(float density)
    {
        // Already a perfect maze with natural dead ends
        // For higher density, we don't add loops but the branching factor
        // during generation already creates more dead ends
        // This is a no-op for perfect mazes, but kept for potential future enhancement
    }

    public bool HasWall(int x, int y, Direction direction) => _grid[x, y].HasWall(direction);
}
