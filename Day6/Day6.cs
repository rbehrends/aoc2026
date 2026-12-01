using System.Diagnostics;
using static Util;

namespace Day6;

using Lattice = Dictionary<int, HashSet<int>>;

record Pos(int Row, int Col) {
  public static Pos operator +(Pos p1, Pos p2) =>
    new(p1.Row + p2.Row, p1.Col + p2.Col);

  public static Pos operator -(Pos p1, Pos p2) =>
    new(p1.Row - p2.Row, p1.Col - p2.Col);
}

class Day6 {
  static void Main() {
    List<(int, int[])> ParseConnection(string[] lines) => [
      .. lines
        .Select(line => {
          var nums = ParseNumbers(line);
          return (nums[0], nums.Skip(1).ToArray());
        })
    ];

    Lattice BuildLattice(List<(int, int[])> connections) {
      var result = new Lattice();
      foreach (var (node, to) in connections) {
        foreach (var next in to) {
          if (!result.ContainsKey(node)) {
            result[node] = [];
          }
          result[node].Add(next);
          if (!result.ContainsKey(next)) {
            result[next] = [];
          }
          result[next].Add(node);
        }
      }
      return result;
    }

    Grid<int> BuildGrid(Lattice lattice) {
      var corner = lattice.Keys.First(node => lattice[node].Count == 2);
      var next = lattice[corner].First();
      List<int> topRow = [corner, next];
      do {
        foreach (var node in lattice[topRow.Last()]) {
          if (node != topRow[^2] && lattice[node].Count <= 3) {
            topRow.Add(node);
            break;
          }
        }
      } while (lattice[topRow[^1]].Count > 2);
      var grid = new Grid<int>(topRow.Count, topRow.Count, 0);
      for (int i = 0; i < topRow.Count; i++) {
        grid[0, i] = topRow[i];
      }
      var seen = topRow.ToHashSet();
      for (int row = 1; row < grid.Rows; row++) {
        for (int col = 0; col < topRow.Count; col++) {
          var from = grid[row - 1, col];
          var to = lattice[from].First(adj => !seen.Contains(adj));
          grid[row, col] = to;
          seen.Add(to);
        }
      }
      return grid;
    }

    Part1(() => {
      var connections = ParseConnection(ReadLines(InputFile()));
      var lattice = BuildLattice(connections);
      var grid = BuildGrid(lattice);
      return grid[grid.Rows / 2, grid.Columns / 2];
    });

    Part2(() => {
      var connections = ParseConnection(ReadLines(InputFile()));
      var lattice = BuildLattice(connections);
      var grid = BuildGrid(lattice);

      Pos FindById(Grid<int> grid, int id) =>
        grid
          .Each()
          .Where(tile => tile.Value == id)
          .Select(tile => new Pos(tile.Row, tile.Col))
          .First();

      // All of D4
      List<Func<Grid<int>>> ops = [
        () => grid,
        grid.RotateRight,
        grid.Rotate180,
        grid.RotateLeft,
        grid.FlipVertically,
        grid.FlipVertically().RotateRight,
        grid.FlipVertically().Rotate180,
        grid.FlipVertically().RotateLeft,
      ];

      Pos[] targets = [new Pos(47, 30), new Pos(29, 59), new Pos(56, 35)];
      // For the example:
      // Pos[] targets = [new Pos(11, 20), new Pos(10, 22), new Pos(12, 20)];
      foreach (var op in ops) {
        var transformedGrid = op();
        var positions = new List<Pos>();
        for (int i = 1; i <= 3; i++) {
          var pos = FindById(transformedGrid, i);
          positions.Add(pos);
        }
        var offset = targets[0] - positions[0];
        if (targets[1] - positions[1] == offset &&
            targets[2] - positions[2] == offset) {
          var (row, col) = FindById(transformedGrid, 2026);
          return $"{row + offset.Row},{col + offset.Col}";
        }
      }
      throw new UnreachableException();
    });
  }
}