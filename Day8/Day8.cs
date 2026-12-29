using System.Text;
using static Util;

namespace Day8;

record struct Input(string Seed, int Start, int Length);

record struct Interval(long Start, long End) {
  public static Interval operator +(Interval interval, long offset) =>
    new(interval.Start + offset, interval.End + offset);
}

class Day8 {
  static void Main() {
    Input ParseInput() {
      var (seed, start, len) = ReadLines(InputFile()).AsTriple();
      return new Input(seed.Split()[^1], ParseNumbers(start)[0],
        ParseNumbers(len)[0]);
    }

    Part1(() => {
      var input = ParseInput();
      var text = input.Seed;
      var n = 1;
      while (text.Length < input.Start + input.Length) {
        text += new string([.. text.Substring(n - 1, n).Reverse()]);
        n++;
      }
      return text.Substring(input.Start - 1, input.Length);
    });

    Part2(() => {
      var input = ParseInput();
      var start = input.Start + 100000000000000;
      var seedLen = input.Seed.Length;

      Interval Bounds(long m) {
        // We're solving n * (n + 1) / 2 = m <=> n^2 + n - 2m = 0, then round
        // up to find n for the end of the interval.
        //
        // IEEE 754 requires that if 8 * m + 1 is a perfect square, then the
        // square root must be represented exactly. We therefore do not have
        // to worry about rounding errors.
        var hi = (long)Math.Ceiling((Math.Sqrt(8 * m + 1) - 1) / 2);
        var lo = hi - 1;
        return new Interval(lo * (lo + 1) / 2, hi * (hi + 1) / 2);
      }

      var password = new StringBuilder();
      while (password.Length < input.Length) {
        var pos = start + password.Length;
        while (pos > seedLen) {
          var bounds = Bounds(pos - seedLen) + seedLen;
          var size = bounds.End - bounds.Start;
          var offset = bounds.End - pos;
          pos = size + offset;
        }
        password.Append(input.Seed[(int)pos - 1]);
      }
      return password.ToString();
    });
  }
}
