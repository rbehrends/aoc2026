using static Util;

namespace Day10;

using Pos = (int Row, int Col);

sealed class StateComparer : IEqualityComparer<List<Pos>> {
  public bool Equals(List<Pos>? x, List<Pos>? y) {
    if (ReferenceEquals(x, y)) return true;
    if (x is null) return false;
    if (y is null) return false;
    return x.SequenceEqual(y);
  }

  public int GetHashCode(List<Pos> obj) {
    var hash = new HashCode();
    foreach (var robot in obj) {
      hash.Add(robot.Row);
      hash.Add(robot.Col);
    }
    return hash.ToHashCode();
  }
}

class Day10 {
  static void Main() {
    Part1(() => {
      var regions = ReadRecords(InputFile())
        .Select(r => GridUtils.FromStrings(r.Split("\n")))
        .ToArray();

      int MoveRobot(Grid<char> region, int startRow, int startCol) {
        var seen = new HashSet<(int, int)>();
        var dist = 0;
        var todo = new HashSet<(int, int)> { (startRow, startCol) };
        while (true) {
          var next = new HashSet<(int, int)>();
          foreach (var (row, col) in todo) {
            if (region[row, col] == 'S') {
              return dist;
            }
            foreach (var (nextRow, nextCol, tile) in region.DirectlyAdjacent(
                       row, col)) {
              if (tile is '.' or 'S') {
                if (!seen.Contains((nextRow, nextCol)) &&
                    !todo.Contains((nextRow, nextCol))) {
                  next.Add((nextRow, nextCol));
                }
              }
            }
          }
          seen.UnionWith(next);
          todo = next;
          dist++;
        }
      }

      int MoveAllRobots(Grid<char> region) {
        return region
          .Each()
          .Where(tile => tile.Value is '@')
          .Sum(tile => MoveRobot(region, tile.Row, tile.Col));
      }

      return regions
        .Select(MoveAllRobots)
        .Aggregate(1L, (acc, dist) => acc * dist);
    });

    Part2(() => {
      var regions = ReadRecords(InputFile())
        .Select(r => GridUtils.FromStrings(r.Split("\n")))
        .ToArray();

      Grid<int> FindDistances(Grid<char> region) {
        var distances = new Grid<int>(region.Rows, region.Columns, 0);
        foreach (var (startRow, startCol, _) in region
                   .Each()
                   .Where(tile => tile.Value is 'S')) {
          var seen = new HashSet<(int, int)> { (startRow, startCol) };
          var dist = 0;
          var todo = new HashSet<(int, int)> { (startRow, startCol) };
          while (todo.Count > 0) {
            var next = new HashSet<(int, int)>();
            foreach (var (row, col) in todo) {
              distances[row, col] = dist;
              foreach (var (nextRow, nextCol, tile) in region.DirectlyAdjacent(
                         row, col)) {
                if (tile is '.' or 'S' or '@') {
                  if (!seen.Contains((nextRow, nextCol)) &&
                      !todo.Contains((nextRow, nextCol))) {
                    next.Add((nextRow, nextCol));
                  }
                }
              }
            }
            seen.UnionWith(next);
            todo = next;
            dist++;
          }
        }
        return distances;
      }

      int MoveAllRobots(Grid<char> region) {
        var distances = FindDistances(region);

        int MaxDistance(List<Pos> robots) =>
          robots.Select(r => distances[r.Row, r.Col]).Max();

        bool Finished(List<Pos> robots) =>
          robots.All(r => region[r.Row, r.Col] is 'S');

        var robots = region
          .Each()
          .Where(tile => tile.Value is '@')
          .Select(tile => (tile.Row, tile.Col))
          .ToList();
        var queue = new PriorityQueue<(List<Pos>, int), int>();
        queue.Enqueue((robots, 0), MaxDistance(robots));
        var offsets = new[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
        var seen = new HashSet<List<Pos>>(new StateComparer());
        while (queue.Count > 0) {
          var (state, dist) = queue.Dequeue();
          if (Finished(state)) return dist;
          if (!seen.Add(state)) continue;
          dist += 1;
          foreach (var (dr, dc) in offsets) {
            var nextState = state[..];
            for (var i = 0; i < nextState.Count; i++) {
              var (row, col) = nextState[i];
              var (nextRow, nextCol) = (row + dr, col + dc);
              if (region[nextRow, nextCol] is not '#') {
                nextState[i] = (nextRow, nextCol);
              }
            }
            if (!seen.Contains(nextState)) {
              queue.Enqueue((nextState, dist), dist + MaxDistance(nextState));
            }
          }
        }
        throw new Exception("No solution found");
      }

      return regions
        .Select(MoveAllRobots)
        .Aggregate(1L, (acc, dist) => acc * dist);
    });
  }
}