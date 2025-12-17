# MCP Maze Server

An MCP (Model Context Protocol) server that generates mazes and provides tools for AI agents to navigate them. The agent can only see available directions from their current position, making this a challenge of spatial reasoning and memory.

## Features

- Procedurally generated perfect mazes (exactly one path between any two cells)
- Two simple tools: `look` and `move`
- Configurable maze complexity via branching factor and solution windiness
- Deterministic generation with optional seed
- Real-time web visualization
- Detailed logging for debugging and replay

## Installation

Add the MCP server to Claude Code:

```bash
claude mcp add maze -- dotnet run --project /home/fffej/code/mcp-maze/MazeMcp/MazeMcp.csproj -- --log-path /tmp/maze.log --width 10 --height 10 --seed 42 --port 5000
```

## MCP Tools

### `look`

See which directions are available from the current position.

**Parameters:** None

**Returns:**
```json
{
  "available": ["north", "east"],
  "goalReached": false
}
```

### `move`

Move in the specified direction.

**Parameters:**
- `direction` (string): "north", "south", "east", or "west"

**Returns on success:**
```json
{
  "success": true,
  "available": ["south", "west"],
  "goalReached": false
}
```

**Returns on failure:**
```json
{
  "success": false,
  "message": "Cannot move north - wall",
  "available": ["south", "east"],
  "goalReached": false
}
```

## Configuration Options

| Option | Description | Default |
|--------|-------------|---------|
| `--width <int>` | Maze width (minimum 3) | 10 |
| `--height <int>` | Maze height (minimum 3) | 10 |
| `--windiness <float>` | Solution path windiness (0.0-1.0) | 0.5 |
| `--branching <float>` | Branching factor (0.0-1.0) | 0.5 |
| `--dead-ends <float>` | Dead end density (0.0-1.0) | 0.5 |
| `--seed <int>` | Random seed for reproducibility | random |
| `--port <int>` | Web visualization port | 5000 |
| `--log-path <path>` | Diagnostic log file location | required |

### Difficulty Tuning

- **Easy maze:** Small size, low windiness (0.2), low branching (0.3)
- **Hard maze:** Large size, high windiness (0.8), high branching (0.8)

## Web Visualization

While the maze is running, open `http://localhost:5000` (or your configured port) to watch the agent navigate in real-time. The visualization shows:

- Maze walls and structure
- Start position (green)
- Goal position (red)
- Current position (blue)
- Path trail

## Project Structure

```
mcp-maze/
├── MazeGenerator/      # Reusable maze generation library
│   ├── Cell.cs         # Maze cell with wall flags
│   ├── Direction.cs    # North, South, East, West enum
│   ├── Maze.cs         # Core generation algorithm
│   ├── MazeNavigator.cs # Navigation API
│   └── MazeSettings.cs # Configuration
│
└── MazeMcp/            # MCP server application
    ├── Program.cs      # Entry point and CLI
    ├── MazeTools.cs    # MCP tool implementations
    ├── MazeState.cs    # Maze state management
    ├── MazeRenderer.cs # ASCII rendering
    └── wwwroot/        # Web visualization frontend
```

## How It Works

The maze generator uses a hybrid algorithm combining Depth-First Search (DFS) and Prim's algorithm:

- High branching factor creates bushy layouts with more intersections
- Low branching factor creates long corridors
- Solution windiness controls how direct the path to the goal is

The agent starts at (0, 0) and must reach the goal at (width-1, height-1). The agent never receives coordinate information - only which directions are available. This challenges the agent to build a mental map through exploration.

## Requirements

- .NET 8.0 SDK
