using static Util;

namespace Day12;

using static Side;
using Connections =
  Dictionary<(Side Side, long Offset),
    Dictionary<(Side Side, long Offset), long>>;

record Room(char Name, Grid<char> Structure, Grid<bool> Layout);

enum Side {
  Top,
  Bottom,
  Left,
  Right
}

class Day12 {
  static Room ParseRoom(string roomDesc) {
    var (title, structureDesc, layoutDesc) = roomDesc.Split("\n\n").AsTriple();
    return new Room(title[6], GridUtils.FromStrings(structureDesc.Split('\n')),
      GridUtils
        .FromStrings(layoutDesc.Split('\n'))
        .Select(tile => tile == '.'));
  }

  static Connections BasicConnections(Grid<bool> layout) {
    (Side, long) Normalize((long Row, long Col, Side Side) pos) {
      return pos.Side switch {
        Bottom or Top => (pos.Side, pos.Col),
        Left or Right => (pos.Side, pos.Row),
        _ => throw new ArgumentOutOfRangeException(),
      };
    }

    var result = new Connections();
    var size = layout.Rows;
    var midpoint = layout.Rows / 2;
    var openings = new (int Row, int Col, Side Side)[] {
      (0, midpoint, Top), (midpoint, 0, Left), (size - 1, midpoint, Bottom),
      (midpoint, size - 1, Right)
    };
    foreach (var start in openings) {
      var distances = new Grid<long>(layout.Rows, layout.Columns, 0L);
      var seen = new HashSet<(int, int)> { (start.Row, start.Col) };
      var todo = new List<(int, int)> { (start.Row, start.Col) };
      var dist = 0;
      while (todo.Count > 0) {
        var next = new HashSet<(int, int)>();
        foreach (var (row, col) in todo) {
          distances[row, col] = dist;
          foreach (var (adjRow, adjCol, adjTile) in layout.DirectlyAdjacent(
                     row, col)) {
            if (adjTile && !seen.Contains((adjRow, adjCol))) {
              next.Add((adjRow, adjCol));
            }
          }
        }
        seen.UnionWith(todo);
        todo = [.. next];
        dist++;
      }
      var from = Normalize(start);
      foreach (var end in openings) {
        var to = Normalize(end);
        var distFromStart = distances[end.Row, end.Col];
        if (end != start && distFromStart > 0) {
          if (!result.ContainsKey(from)) {
            result[from] = [];
          }
          result[from][to] = distFromStart;
        }
      }
    }
    return result;
  }

  static Dictionary<(int Row, int Col, Side Side, long Offset), long>
    Dijkstra(Grid<Connections> grid,
      Grid<HashSet<(Side Side, long Offset)>> openings,
      (int Row, int Col, Side Side, long Offset) origin) {
    var distances =
      new Dictionary<(int Row, int Col, Side Side, long Offset), long> {
        [origin] = 0L
      };
    var todo = new PriorityQueue<
      ((int Row, int Col, Side Side, long Offset) State, long Dist), long>();
    todo.Enqueue((origin, 0L), 0L);
    while (todo.Count > 0) {
      var (state, dist) = todo.Dequeue();
      var (row, col, side, offset) = state;
      if (distances.TryGetValue(state, out var bestDist) &&
          dist > bestDist) {
        continue;
      }
      if (grid[row, col].TryGetValue((side, offset), out var connections)) {
        foreach (var ((toSide, toOffset), length) in connections) {
          var adj = (row, col, toSide, toOffset);
          var adjDist = dist + length;
          if (!distances.TryGetValue(adj, out var oldDist) ||
              adjDist < oldDist) {
            distances[adj] = adjDist;
            todo.Enqueue((adj, adjDist), adjDist);
          }
        }
      }
      var nextRow = row + side switch {
        Top => -1,
        Bottom => 1,
        _ => 0
      };
      var nextCol = col + side switch {
        Left => -1,
        Right => 1,
        _ => 0
      };
      if (nextRow < 0 || nextRow >= grid.Rows || nextCol < 0 ||
          nextCol >= grid.Columns) {
        continue;
      }
      var nextSide = side switch {
        Top => Bottom,
        Bottom => Top,
        Left => Right,
        Right => Left,
        _ => throw new ArgumentOutOfRangeException()
      };
      if (!openings[nextRow, nextCol].Contains((nextSide, offset))) {
        continue;
      }
      var next = (nextRow, nextCol, nextSide, offset);
      var nextDist = dist + 1;
      if (!distances.TryGetValue(next, out var oldNextDist) ||
          nextDist < oldNextDist) {
        distances[next] = nextDist;
        todo.Enqueue((next, nextDist), nextDist);
      }
    }
    return distances;
  }

  static Connections RecursiveConnections(Grid<char> structure,
    Dictionary<char, Connections> below, int level) {
    var result = new Connections();
    var empty = new Connections();
    var rows = structure.Rows;
    var columns = structure.Columns;
    var grid = new Grid<Connections>(rows, columns,
      (row, col) => below[structure[row, col]], empty);
    var sideLength = 1L;
    for (int i = 0; i < level; i++) sideLength *= rows;
    var openings = new Grid<HashSet<(Side Side, long Offset)>>(
      rows, columns, (row, col) => {
        var set = new HashSet<(Side Side, long Offset)>();
        foreach (var (from, connections) in grid[row, col]) {
          set.Add(from);
          foreach (var (to, _) in connections) set.Add(to);
        }
        return set;
      }, new HashSet<(Side Side, long Offset)>());
    // Conversion to placement within the parent grid.
    var placedOpenings = new Dictionary<(Side Side, long Offset),
      (int Row, int Col, Side Side, long Offset)>();
    for (int row = 0; row < rows; row++) {
      for (int col = 0; col < columns; col++) {
        foreach (var (side, offset) in openings[row, col]) {
          (Side Side, long Offset) opening;
          if (side == Top && row == 0) {
            opening = (Top, col * sideLength + offset);
          } else if (side == Bottom && row == rows - 1) {
            opening = (Bottom, col * sideLength + offset);
          } else if (side == Left && col == 0) {
            opening = (Left, row * sideLength + offset);
          } else if (side == Right && col == columns - 1) {
            opening = (Right, row * sideLength + offset);
          } else {
            continue;
          }
          var openingWithCoords = (row, col, side, offset);
          placedOpenings[opening] = openingWithCoords;
        }
      }
    }
    foreach (var (fromPos, origin) in placedOpenings) {
      var distances = Dijkstra(grid, openings, origin);
      var reachable = new Dictionary<(Side Side, long Offset), long>();
      foreach (var (toPos, dest) in placedOpenings) {
        if (fromPos != toPos && distances.TryGetValue(dest, out var dist)) {
          reachable[toPos] = dist;
        }
      }
      if (reachable.Count > 0) {
        result[fromPos] = reachable;
      }
    }
    return result;
  }

  static void Main() {
    Part1(() => {
      var rooms = ReadFile(InputFile())
        .Split("\n\n\n")
        .Select(ParseRoom)
        .ToDictionary(room => room.Name, room => room);
      var connectionMap = rooms
        .Select(kvp => (kvp.Key, BasicConnections(kvp.Value.Layout)))
        .ToDictionary(p => p.Item1, x => x.Item2);
      for (var level = 0; level <= 8; level++) {
        var newConnectionMap = new Dictionary<char, Connections>();
        foreach (var (name, room) in rooms) {
          newConnectionMap[name] =
            RecursiveConnections(room.Structure, connectionMap, level);
        }
        connectionMap = newConnectionMap;
      }
      return connectionMap['T']
        .Where(kvp => kvp.Key.Side == Left)
        .Min(kvp =>
          kvp
            .Value.Where(x => x.Key.Side == Right)
            .Select(x => x.Value)
            .DefaultIfEmpty(long.MaxValue)
            .Min());
    });
  }
}
