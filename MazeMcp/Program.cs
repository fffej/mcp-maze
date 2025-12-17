using MazeGenerator;
using MazeMcp;
using MazeMcp.Events;
using MazeMcp.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;

// Parse command line arguments
var settings = new MazeSettings();
string? logPath = null;
int webPort = 5000;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--width" when i + 1 < args.Length:
            settings.Width = int.Parse(args[++i]);
            break;
        case "--height" when i + 1 < args.Length:
            settings.Height = int.Parse(args[++i]);
            break;
        case "--windiness" when i + 1 < args.Length:
            settings.SolutionWindiness = float.Parse(args[++i]);
            break;
        case "--branching" when i + 1 < args.Length:
            settings.BranchingFactor = float.Parse(args[++i]);
            break;
        case "--dead-ends" when i + 1 < args.Length:
            settings.DeadEndDensity = float.Parse(args[++i]);
            break;
        case "--seed" when i + 1 < args.Length:
            settings.Seed = int.Parse(args[++i]);
            break;
        case "--log-path" when i + 1 < args.Length:
            logPath = args[++i];
            break;
        case "--port" when i + 1 < args.Length:
            webPort = int.Parse(args[++i]);
            break;
    }
}

if (string.IsNullOrEmpty(logPath))
{
    Console.Error.WriteLine("Error: --log-path is required");
    Console.Error.WriteLine("Usage: maze-mcp --log-path <path> [--width <int>] [--height <int>] [--windiness <float>] [--branching <float>] [--dead-ends <float>] [--seed <int>] [--port <int>]");
    Environment.Exit(1);
}

// Generate maze and initialize state
var maze = new Maze(settings);
var logger = new DiagnosticLogger(logPath);
var eventBroadcaster = new MazeEventBroadcaster();
var asciiMaze = MazeRenderer.RenderAscii(maze);

MazeState.Initialize(maze, logger, eventBroadcaster);
logger.LogStartup(settings, asciiMaze, maze.Start, maze.Goal);

// Initialize WebSocket hub and start web host
var webSocketHub = new WebSocketHub(MazeState.Instance);
var webHost = WebHosting.CreateWebHost(webPort, webSocketHub);
var webHostTask = webHost.RunAsync();

Console.Error.WriteLine($"Web visualization available at http://localhost:{webPort}");

// Start MCP server
var builder = Host.CreateEmptyApplicationBuilder(settings: null);
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<MazeTools>();

await builder.Build().RunAsync();

// Cleanup
await webHost.StopAsync();
webSocketHub.Dispose();
