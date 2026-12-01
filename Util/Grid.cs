public class VirtualGrid(int rows, int columns) {
  public int Rows = rows;
  public int Columns = columns;

  public IEnumerable<(int Row, int Col)> AdjacentPos(int row, int col) {
    for (int dr = -1; dr <= 1; dr++)
      for (int dc = -1; dc <= 1; dc++)
        if ((dr | dc) != 0) {
          var r = row + dr;
          var c = col + dc;
          if (r >= 0 && r < Rows && c >= 0 && c < Columns)
            yield return (r, c);
        }
  }

  public IEnumerable<(int Row, int Col)>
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

  public IEnumerable<(int Row, int Col)> EachPos() {
    for (int row = 0; row < Rows; row++)
      for (int col = 0; col < Columns; col++)
        yield return (row, col);
  }
}

public class Grid<T> : VirtualGrid {
  private readonly T[,] _grid;
  private readonly T _defaultValue;

  public Grid(int rows, int columns, Func<int, int, T> init,
    T defaultValue) : base(rows,
    columns) {
    _defaultValue = defaultValue!;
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
    new(Rows, Columns, (row, col) => _grid[row, col], _defaultValue);

  public Grid<T> Transpose() =>
    new(Columns, Rows, (row, col) => _grid[col, row], _defaultValue);

  public Grid<T> FlipHorizontally() =>
    new(Rows, Columns, (row, col) => _grid[row, Columns - col - 1], _defaultValue);

  public Grid<T> FlipVertically() =>
    new(Rows, Columns, (row, col) => _grid[Rows - row - 1, col], _defaultValue);

  public Grid<T> RotateRight() =>
    new(Columns, Rows, (row, col) => _grid[Columns - col - 1, row], _defaultValue);

  public Grid<T> RotateLeft() =>
    new(Columns, Rows, (row, col) => _grid[col, Rows - row - 1], _defaultValue);

  public Grid<T> Rotate180() =>
    new(Rows, Columns, (row, col) => _grid[Rows - row - 1, Columns - col - 1], _defaultValue);

  public string ToString(string sep) {
    return string.Join("\n",
      Enumerable
        .Range(0, Rows)
        .Select(row => string.Join(sep,
          Enumerable
            .Range(0, Columns)
            .Select(col => _grid[row, col]!.ToString()))));
  }

  public override string ToString() => ToString("");
  
  public Grid<T> WithDefault(T defaultValue) =>
    new(Rows, Columns, (row, col) => _grid[row, col], defaultValue);

  public T this[int row, int col] {
    set => _grid[row, col] = value;
    get => row >= 0 && row < Rows && col >= 0 && col < Columns
      ? _grid[row, col]
      : _defaultValue;
  }

  public IEnumerable<(int Row, int Col, T Value)> Each() {
    for (int row = 0; row < Rows; row++)
      for (int col = 0; col < Columns; col++)
        yield return (row, col, _grid[row, col]);
  }

  public IEnumerable<(int Row, int Col, T Value)> Adjacent(int row, int col) {
    foreach (var (r, c) in AdjacentPos(row, col)) {
      yield return (r, c, _grid[r, c]);
    }
  }

  public IEnumerable<(int Row, int Col, T Value)>
    DirectlyAdjacent(int row, int col) {
    foreach (var (r, c) in DirectlyAdjacentPos(row, col)) {
      yield return (r, c, _grid[r, c]);
    }
  }

  public Grid<U> Select<U>(Func<T, U> map) where U : struct {
    var result = new Grid<U>(Rows, Columns, map(_defaultValue));
    for (int row = 0; row < Rows; row++)
      for (int col = 0; col < Columns; col++)
        result[row, col] = map(_grid[row, col]);
    return result;
  }
}

public static class GridUtils {
  public static Grid<char>
    FromStrings(string[] lines, char defaultValue = '.') {
    return new Grid<char>(lines.Length, lines[0].Length,
      (r, c) => lines[r][c], defaultValue);
  }
}