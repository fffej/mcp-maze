namespace MazeMcp;

public sealed class DiagnosticLogger : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed;

    public DiagnosticLogger(string logPath)
    {
        var directory = Path.GetDirectoryName(logPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
        _writer = new StreamWriter(logPath, append: false) { AutoFlush = true };
    }

    public void LogStartup(MazeGenerator.MazeSettings settings, string asciiMaze, (int X, int Y) start, (int X, int Y) goal)
    {
        _writer.WriteLine("=== Maze Server Started ===");
        _writer.WriteLine($"Timestamp: {DateTime.UtcNow:O}");
        _writer.WriteLine($"Settings: width={settings.Width}, height={settings.Height}, windiness={settings.SolutionWindiness}, branching={settings.BranchingFactor}, deadEnds={settings.DeadEndDensity}, seed={settings.Seed?.ToString() ?? "random"}");
        _writer.WriteLine();
        _writer.WriteLine(asciiMaze);
        _writer.WriteLine();
        _writer.WriteLine($"Agent at ({start.X},{start.Y}). Goal at ({goal.X},{goal.Y}).");
        _writer.WriteLine();
    }

    public void LogLook(IEnumerable<string> available, bool goalReached, (int X, int Y) position, int moves)
    {
        var availableStr = string.Join(", ", available);
        _writer.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] look() -> available: [{availableStr}], goalReached: {goalReached.ToString().ToLower()}, position: ({position.X},{position.Y}), moves: {moves}");
    }

    public void LogMove(string direction, bool success, string? failureReason, IEnumerable<string> available, bool goalReached, (int X, int Y) position, int moves)
    {
        var availableStr = string.Join(", ", available);
        var resultStr = success ? "success: true" : $"success: false ({failureReason})";
        _writer.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] move({direction}) -> {resultStr}, available: [{availableStr}], goalReached: {goalReached.ToString().ToLower()}, position: ({position.X},{position.Y}), moves: {moves}");
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _writer.Dispose();
            _disposed = true;
        }
    }
}
