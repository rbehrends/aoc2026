using static Util;

namespace Day1;

class Day1 {
  static void Main() {
    Part1(() => {
      var nums = ParseNumbers(ReadFile(InputFile()));
      return nums
        .GroupBy(n => n)
        .Select(g => (g.Key, g.Count()))
        .OrderByDescending(p => p.Item2)
        .Take(3)
        .Aggregate(1, (acc, x) => acc * x.Item1);
    });
    Part2(() => {
      var nums = ParseNumbers(ReadFile(InputFile()));
      return nums
        .GroupBy(n => n)
        .Select(g => (g.Key, g.Count()))
        .OrderBy(p => p.Item2)
        .Take(3)
        .Aggregate(1, (acc, x) => acc * x.Item1);
    });
  }
}