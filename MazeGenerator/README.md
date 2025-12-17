# MazeGenerator

A C# library for generating mazes of configurable complexity with a navigation API designed for AI agents.

## Installation

Add a reference to the `MazeGenerator` project or DLL.

## Quick Start

```csharp
using MazeGenerator;

// Create a maze with default settings
var maze = new Maze(new MazeSettings { Width = 10, Height = 10 });
var navigator = maze.CreateNavigator();

// Navigate the maze
while (!navigator.IsAtGoal())
{
    if (navigator.CanMoveEast())
        navigator.MoveEast();
    else if (navigator.CanMoveSouth())
        navigator.MoveSouth();
    else if (navigator.CanMoveNorth())
        navigator.MoveNorth();
    else if (navigator.CanMoveWest())
        navigator.MoveWest();
}

Console.WriteLine($"Reached goal in {navigator.MoveCount} moves!");
```

## API Reference

### MazeSettings

Configuration for maze generation.

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Width` | `int` | 10 | Maze width (minimum 3) |
| `Height` | `int` | 10 | Maze height (minimum 3) |
| `DeadEndDensity` | `float` | 0.5 | Dead end frequency (0.0-1.0). Higher = more dead ends |
| `BranchingFactor` | `float` | 0.5 | Branching frequency (0.0-1.0). Lower = long corridors, higher = bushy layout |
| `SolutionWindiness` | `float` | 0.5 | Solution path length (0.0-1.0). Higher = longer, more winding path |
| `Seed` | `int?` | null | Random seed for reproducible mazes |

```csharp
var settings = new MazeSettings
{
    Width = 20,
    Height = 20,
    DeadEndDensity = 0.7f,
    BranchingFactor = 0.3f,
    SolutionWindiness = 0.8f,
    Seed = 12345
};
```

### Maze

Generates and holds the maze structure.

| Method | Returns | Description |
|--------|---------|-------------|
| `Maze(MazeSettings settings)` | - | Constructor: generates a new maze |
| `CreateNavigator()` | `MazeNavigator` | Creates a navigator at the start position |

| Property | Type | Description |
|----------|------|-------------|
| `Width` | `int` | Maze width |
| `Height` | `int` | Maze height |
| `Start` | `(int X, int Y)` | Start position (always 0,0) |
| `Goal` | `(int X, int Y)` | Goal position (always Width-1, Height-1) |

### MazeNavigator

Handles movement through the maze with fog-of-war visibility.

#### Movement Methods

All movement methods return `bool`: `true` if the move succeeded, `false` if blocked by a wall.

| Method | Description |
|--------|-------------|
| `MoveNorth()` | Move up (decreasing Y) |
| `MoveSouth()` | Move down (increasing Y) |
| `MoveEast()` | Move right (increasing X) |
| `MoveWest()` | Move left (decreasing X) |

#### Query Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `CanMoveNorth()` | `bool` | Is north passage open? |
| `CanMoveSouth()` | `bool` | Is south passage open? |
| `CanMoveEast()` | `bool` | Is east passage open? |
| `CanMoveWest()` | `bool` | Is west passage open? |
| `IsAtGoal()` | `bool` | Has the navigator reached the goal? |
| `IsAtStart()` | `bool` | Is the navigator at the start? |

#### Other

| Member | Type | Description |
|--------|------|-------------|
| `MoveCount` | `int` | Total moves taken since start/reset |
| `Reset()` | `void` | Return to start, reset move count |

## Coordinate System

- Origin (0,0) is at **top-left**
- X increases going **East** (right)
- Y increases going **South** (down)
- Start is always at (0,0)
- Goal is always at (Width-1, Height-1)

```
     0   1   2   3   (X)
   ┌───┬───┬───┬───┐
 0 │ S │   │   │   │
   ├───┼───┼───┼───┤
 1 │   │   │   │   │
   ├───┼───┼───┼───┤
 2 │   │   │   │ G │
   └───┴───┴───┴───┘
(Y)
```

## Complexity Tuning Guide

| Scenario | Settings |
|----------|----------|
| Easy maze | Small size, low windiness, low branching |
| Hard maze | Large size, high windiness, high branching |
| Long corridors | Low branching factor (0.1-0.3) |
| Many dead ends | High branching factor (0.7-0.9) |
| Direct solution | Low windiness (0.1-0.3) |
| Winding solution | High windiness (0.7-0.9) |

## Guarantees

- Every generated maze is **solvable**
- The maze is a **perfect maze** (no loops) - exactly one path between any two cells
- All cells are **reachable** from the start
- The goal is always **reachable**
