# Maze MCP Server Design

## Overview

An MCP server that exposes a randomly generated maze as navigable tools. An AI agent can explore the maze using directional controls without seeing the full structure.

## Command-Line Interface

```
maze-mcp --width <int> --height <int> --windiness <float> --branching <float> --dead-ends <float> --seed <int> --log-path <path>
```

| Parameter | Required | Default | Description |
|-----------|----------|---------|-------------|
| `--width` | No | 10 | Maze width (minimum 3) |
| `--height` | No | 10 | Maze height (minimum 3) |
| `--windiness` | No | 0.5 | Solution path length (0.0-1.0) |
| `--branching` | No | 0.5 | Branching frequency (0.0-1.0) |
| `--dead-ends` | No | 0.5 | Dead end density (0.0-1.0) |
| `--seed` | No | random | Random seed for reproducibility |
| `--log-path` | Yes | - | Path to diagnostic log file |

On startup, the server generates the maze immediately and writes an ASCII rendering to the log file.

## MCP Tools

### `look`

Query available directions without moving.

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
- `direction` (string, required): One of "north", "south", "east", "west"

**Returns on success:**
```json
{
  "success": true,
  "available": ["south", "west"],
  "goalReached": false
}
```

**Returns on failure (wall):**
```json
{
  "success": false,
  "message": "Cannot move north - wall",
  "available": ["south", "east"],
  "goalReached": false
}
```

Both tools always return `available` directions and `goalReached` status.

## Logging Format

The log file captures everything needed to understand and replay the session.

### On startup

```
=== Maze Server Started ===
Timestamp: 2025-12-16T14:30:00Z
Settings: width=10, height=10, windiness=0.5, branching=0.5, deadEnds=0.5, seed=12345

+---+---+---+---+---+---+---+---+---+---+
| S |       |       |   |               |
+   +---+   +   +---+   +   +---+---+   +
...
|       |       |                     G |
+---+---+---+---+---+---+---+---+---+---+

Agent at (0,0). Goal at (9,9).
```

### On each tool call

```
[14:30:05] look() -> available: [south, east], goalReached: false, position: (0,0), moves: 0
[14:30:06] move(east) -> success: true, available: [west, south], goalReached: false, position: (1,0), moves: 1
[14:30:07] move(north) -> success: false (wall), available: [west, south], goalReached: false, position: (1,0), moves: 1
```

Note: Position and move count are logged but NOT returned to the agent (agent only sees directional awareness).

## Project Structure

```
MazeGenerator/
├── MazeGenerator/           # Existing library (Maze.cs, MazeNavigator.cs, etc.)
└── MazeMcp/                 # New MCP server project
    ├── MazeMcp.csproj
    ├── Program.cs           # Entry point, CLI parsing, server setup
    ├── MazeTools.cs         # Tool implementations (look, move)
    ├── MazeRenderer.cs      # ASCII maze rendering for logs
    └── DiagnosticLogger.cs  # Log file writing
```

## Technical Decisions

| Aspect | Decision |
|--------|----------|
| Transport | stdio |
| Reset capability | None - restart server for new attempt |
| Agent feedback | Directional awareness only (no coordinates) |
| MCP library | `ModelContextProtocol` NuGet package for .NET |

## Usage

### Building

```bash
cd MazeGenerator/MazeMcp
dotnet build
```

### Running

```bash
dotnet run -- --log-path /path/to/maze.log [options]
```

### Claude Desktop Configuration

Add to `claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "maze": {
      "command": "dotnet",
      "args": ["run", "--project", "/path/to/MazeMcp/MazeMcp.csproj", "--", "--log-path", "/tmp/maze.log", "--width", "10", "--height", "10"]
    }
  }
}
```

### VS Code Configuration

Add to `.vscode/mcp.json`:

```json
{
  "servers": {
    "maze": {
      "type": "stdio",
      "command": "dotnet",
      "args": ["run", "--project", "/path/to/MazeMcp/MazeMcp.csproj", "--", "--log-path", "/tmp/maze.log"]
    }
  }
}
```
