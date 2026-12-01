using static Util;

namespace Day3;

class Day3 {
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
      foreach (var (row, col) in grid.EachPos()) {
        if (grid[row, col]) {
          for (var len = 1;
               len < Math.Min(grid.Rows - row, grid.Columns - col);
               len++) {
            if (grid[row + len, col] && grid[row, col + len] &&
                grid[row + len, col + len])
              squares++;
          }
          // The indexing operation of Grid returns false if the indices are out
          // of bounds, so we don't need more precise constraints on dr and dc,
          // especially as the already code runs in time < 20ms.
          for (var dr = 1; dr < grid.Rows - row; dr++) {
            for (var dc = 1; dc < grid.Columns - col; dc++) {
              if (grid[row + dr, col + dc] && grid[row + dc, col - dr] &&
                  grid[row + dr + dc, col + dc - dr])
                squares++;
            }
          }
        }
      }
      return squares;
    });
  }
}