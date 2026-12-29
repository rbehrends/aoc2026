using System.Diagnostics;
using System.Numerics;
using static Util;

namespace Day9;

using static Directions;

[Flags]
enum Directions {
  None = 0,
  Up = 1,
  Down = 2,
  Left = 4,
  Right = 8,
}

static class DirectionMethods {
  extension(Directions dir) {
    public int Count => BitOperations.PopCount((uint)dir);

    public Directions Reverse() => dir switch {
      Up => Down,
      Down => Up,
      Left => Right,
      Right => Left,
      _ => throw new ArgumentException(),
    };

    public (int, int) Delta() => dir switch {
      Up => (-1, 0),
      Down => (1, 0),
      Left => (0, -1),
      Right => (0, 1),
      _ => throw new ArgumentException(),
    };

    public (int, int) Move(int row, int col) {
      var (dr, dc) = dir.Delta();
      return (row + dr, col + dc);
    }

    public IEnumerable<Directions> Each() {
      if (dir.HasFlag(Up)) yield return Up;
      if (dir.HasFlag(Down)) yield return Down;
      if (dir.HasFlag(Left)) yield return Left;
      if (dir.HasFlag(Right)) yield return Right;
    }
  }
}

class Day9 {
  static Directions MakeDirs(char tile) {
    return tile switch {
      '#' => None,
      '.' => Up | Down | Left | Right,
      '|' => Up | Down,
      '-' => Left | Right,
      'F' => Right | Down,
      '7' => Left | Down,
      'L' => Right | Up,
      'J' => Left | Up,
      _ => throw new Exception($"Invalid direction: {tile}"),
    };
  }

  static char ReconstructTile(Directions dir) {
    return dir.Count switch {
      0 => '#',
      1 => '?',
      >= 3 => '.',
      _ => "|-F7LJ".First(tile => MakeDirs(tile) == dir)
    };
  }

  static int PrintTime(Directions dir) =>
    ReconstructTile(dir) switch {
      '.' or '#' or '?' or ':' => 0,
      '|' => 2,
      '-' => 3,
      'F' => 5,
      '7' => 7,
      'L' => 11,
      'J' => 13,
      _ => throw new UnreachableException(),
    };

  static void Main() {
    Grid<Directions> MakeGrid(string[] lines) {
      var numRows = lines.Length;
      var numCols = lines[0].Length;
      return new Grid<Directions>(numRows, numCols,
        (row, col) => MakeDirs(lines[row][col]), None);
    }

    long TotalPrintTime(Grid<Directions> grid) {
      var printTime = grid
        .Each()
        .Select(tile =>
          (1L + tile.Row + tile.Col * 1000) * PrintTime(tile.Value))
        .Sum();
      return printTime;
    }

    Part1(() => {
      var grid = MakeGrid(ReadLines(InputFile()));
      var cardinalDirections = new[] { Up, Down, Left, Right };
      var changed = true;
      while (changed) {
        changed = false;
        foreach (var (row, col, dir) in grid.Each()) {
          if (dir.Count > 2) {
            var unblocked = None;
            var connected = None;
            foreach (var outgoing in cardinalDirections) {
              var incoming = outgoing.Reverse();
              var (adjRow, adjCol) = outgoing.Move(row, col);
              var backEdges = grid[adjRow, adjCol];
              if (backEdges.HasFlag(incoming)) {
                unblocked |= outgoing;
                if (backEdges.Count == 2)
                  connected |= outgoing;
              }
            }
            if (unblocked.Count == 2) {
              grid[row, col] = unblocked;
              changed = true;
            } else if (connected.Count == 2) {
              grid[row, col] = connected;
              changed = true;
            }
          }
        }
      }
      return TotalPrintTime(grid);
    });

    Part2(() => {
      var grid = MakeGrid(ReadLines(InputFile()));
      var cardinalDirections = new[] { Up, Down, Left, Right };
      var changed = true;
      while (changed) {
        changed = false;
        foreach (var (row, col, dir) in grid.Each()) {
          if (dir.Count > 2) {
            var unblocked = None;
            var connected = None;
            foreach (var outgoing in cardinalDirections) {
              var incoming = outgoing.Reverse();
              var (adjRow, adjCol) = outgoing.Move(row, col);
              var backEdges = grid[adjRow, adjCol];
              if (backEdges.HasFlag(incoming)) {
                unblocked |= outgoing;
                if (backEdges.Count == 2)
                  connected |= outgoing;
              }
            }
            if (unblocked.Count == 2) {
              grid[row, col] = unblocked;
              changed = true;
            } else if (connected.Count == 2) {
              grid[row, col] = connected;
              changed = true;
            } else if (connected.Count == 1) {
              // This has the dual purpose of preventing circles and also to
              // generate enough constraints to find a solution at all.
              //
              // This approach is very input-dependent, but for our input, we
              // only need to protect against circles locally and then propagate
              // the resulting constraints for the loop to terminate with a
              // solution.
              var outgoing = connected.Each().First();
              var (r, c) = outgoing.Move(row, col);
              while (grid[r, c].Count == 2) {
                outgoing =
                  grid[r, c].Each().First(d => d.Reverse() != outgoing);
                (r, c) = outgoing.Move(r, c);
              }
              foreach (var d in dir.Each()) {
                if (d.Move(row, col) == (r, c)) {
                  grid[row, col] &= ~d;
                }
              }
              changed = true;
            }
          }
        }
      }
      return TotalPrintTime(grid);
    });
  }
}
