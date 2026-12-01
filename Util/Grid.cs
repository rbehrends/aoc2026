public class VirtualGrid(int rows, int columns) {
  public int Rows = rows;
  public int Columns = columns;

  public IEnumerable<ValueTuple<int, int>> AdjacentPos(int row, int col) {
    for (int dr = -1; dr <= 1; dr++)
      for (int dc = -1; dc <= 1; dc++)
        if ((dr | dc) != 0) {
          var r = row + dr;
          var c = col + dc;
          if (r >= 0 && r < Rows && c >= 0 && c < Columns)
            yield return (r, c);
        }
  }

  public IEnumerable<ValueTuple<int, int>>
    DirectlyAdjacentPos(int row, int col) {
    if (row > 0)
      yield return (row - 1, col);
    if (row < Rows - 1)
      yield return (row + 1, col);
    if (col > 0)
      yield return (row, col - 1);
    if (col < Columns - 1)
      yield return (row, col + 1);
  }

  public IEnumerable<ValueTuple<int, int>> EachPos() {
    for (int row = 0; row < Rows; row++)
      for (int col = 0; col < Columns; col++)
        yield return (row, col);
  }
}

public class Grid<T> : VirtualGrid where T: struct {
  private readonly T[,] _grid;
  private readonly T _defaultValue;

  public Grid(int rows, int columns, Func<int, int, T> init) : base(rows,
    columns) {
    _defaultValue = default;
    _grid = new T[rows, columns];
    for (int row = 0; row < rows; row++) {
      for (int col = 0; col < columns; col++) {
        _grid[row, col] = init(row, col);
      }
    }
  }

  public Grid(int rows, int columns, T defaultValue) : base(rows, columns) {
    _defaultValue = defaultValue;
    _grid = new T[rows, columns];
    for (int row = 0; row < rows; row++) {
      for (int col = 0; col < columns; col++) {
        _grid[row, col] = defaultValue;
      }
    }
  }

  public Grid<T> Clone() =>
    new(Rows, Columns, (row, col) => _grid[row, col]);

  public Grid<T> Transpose() =>
    new(Columns, Rows, (row, col) => _grid[col, row]);

  public T this[int row, int col] {
    set => _grid[row, col] = value;
    get => row >= 0 && row < Rows && col >= 0 && col < Columns ? _grid[row, col] : _defaultValue;
  }

  public IEnumerable<ValueTuple<int, int, T>> Each() {
    for (int row = 0; row < Rows; row++)
      for (int col = 0; col < Columns; col++)
        yield return (row, col, _grid[row, col]);
  }

  public IEnumerable<ValueTuple<int, int, T>> Adjacent(int row, int col) {
    foreach (var (r, c) in AdjacentPos(row, col)) {
      yield return (r, c, _grid[r, c]);
    }
  }

  public IEnumerable<ValueTuple<int, int, T>>
    DirectlyAdjacent(int row, int col) {
    foreach (var (r, c) in DirectlyAdjacentPos(row, col)) {
      yield return (r, c, _grid[r, c]);
    }
  }

  public Grid<U> Select<U>(Func<T, U> map) where U: struct {
    var result = new Grid<U>(Rows, Columns, default(U));
    for (int row = 0; row < Rows; row++)
      for (int col = 0; col < Columns; col++)
        result[row, col] = map(_grid[row, col]);
    return result;
  }
  
}

public static class GridUtils {
  public static Grid<char> fromStrings(string[] lines) {
    return new Grid<char>(lines.Length, lines[0].Length,
      (r, c) => lines[r][c]);
  }
}