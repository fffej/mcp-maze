# Maze Generator Design

## Overview

A C# maze generation library that creates mazes of configurable complexity for AI agent testing. The maze uses fog-of-war visibility where the AI can only see adjacent walls and must explore to find the goal.

## Core Classes

### Maze

Holds the grid structure, handles generation, knows start/goal positions.

- Generates maze based on complexity settings
- Stores the grid as a 2D array of `Cell` structs
- Provides `CreateNavigator()` to get a fresh navigator at start position

### MazeNavigator

Wraps a maze, tracks current position, exposes movement methods with local-only visibility.

**Movement methods** (return `bool` indicating success):
- `MoveNorth()`, `MoveSouth()`, `MoveEast()`, `MoveWest()`

**Visibility methods:**
- `CanMoveNorth()`, `CanMoveSouth()`, `CanMoveEast()`, `CanMoveWest()`
- `IsAtGoal()`, `IsAtStart()`

**Other:**
- `MoveCount` - number of moves taken
- `Reset()` - return to start position

### MazeSettings

Configuration record with:
- `Width`, `Height` - grid dimensions (minimum 3x3)
- `DeadEndDensity` (0.0-1.0) - higher = more dead ends
- `BranchingFactor` (0.0-1.0) - lower = long corridors, higher = bushy layout
- `SolutionWindiness` (0.0-1.0) - higher = longer solution path
- `Seed` (optional) - for reproducible mazes

### Cell

Struct with boolean flags: `NorthWall`, `SouthWall`, `EastWall`, `WestWall`

### Direction

Enum: `North`, `South`, `East`, `West`

## Coordinate System

- Origin (0,0) at top-left
- X increases going East (right)
- Y increases going South (down)
- Start defaults to (0,0), Goal to (width-1, height-1)

## Generation Algorithm

Hybrid approach blending recursive backtracker (DFS) and Prim's algorithm:
- Low `BranchingFactor` → DFS-like long corridors
- High `BranchingFactor` → Prim's-like frequent branching

Post-processing applies `DeadEndDensity` and `SolutionWindiness` adjustments.

## Guarantees

- **Solvable** - every maze has exactly one solution path (perfect maze, no loops)
- **Connected** - all cells reachable from start
- **Goal reachable** - start and goal always connected

## File Structure

```
MazeGenerator/
├── MazeGenerator.csproj
├── Maze.cs
├── MazeNavigator.cs
├── MazeSettings.cs
├── Cell.cs
├── Direction.cs
└── README.md
```

## Usage Example

```csharp
var settings = new MazeSettings
{
    Width = 15,
    Height = 15,
    DeadEndDensity = 0.6f,
    BranchingFactor = 0.5f,
    SolutionWindiness = 0.7f,
    Seed = 12345
};

var maze = new Maze(settings);
var navigator = maze.CreateNavigator();

while (!navigator.IsAtGoal())
{
    if (navigator.CanMoveNorth())
        navigator.MoveNorth();
    else if (navigator.CanMoveEast())
        navigator.MoveEast();
    // ... AI decision logic
}

Console.WriteLine($"Solved in {navigator.MoveCount} moves!");
navigator.Reset();  // Try again with same maze
```
