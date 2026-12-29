using static Util;

namespace Day3a;

class Day3a {
  static void Main(string[] args) {
    Part1(() => {
      var grid = GridUtils
        .FromStrings(ReadLines(InputFile()))
        .Select(ch => ch == '#');
      var squares = 0;
      foreach (var (row, col) in grid.EachPos()) {
        if (grid[row, col]) {
          for (var len = 1;
               len < Math.Min(grid.Rows - row, grid.Columns - col);
               len++) {
            if (grid[row + len, col] && grid[row, col + len] &&
                grid[row + len, col + len])
              squares++;
          }
        }
      }
      return squares;
    });

    Part2(() => {
      var grid = GridUtils
        .FromStrings(ReadLines(InputFile()))
        .Select(ch => ch == '#');
      var squares = 0;
      var occupied = new List<(int, int)>();
      foreach (var (row, col) in grid.EachPos()) {
        if (grid[row, col]) {
          occupied.Add((row, col));
          for (var len = 1;
               len < Math.Min(grid.Rows - row, grid.Columns - col);
               len++) {
            if (grid[row + len, col] && grid[row, col + len] &&
                grid[row + len, col + len])
              squares++;
          }
        }
      }
      foreach (var (row, col) in occupied) {
        foreach (var (row2, col2) in occupied) {
          if (row2 > row && col2 > col) {
            var dr = row2 - row;
            var dc = col2 - col;
            if (grid[row + dr, col + dc] && grid[row + dc, col - dr] &&
                grid[row + dr + dc, col + dc - dr])
              squares++;
          }
        }
      }
      return squares;
    });
  }
}