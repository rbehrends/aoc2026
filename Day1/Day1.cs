using static Util;

namespace Day1;

class Day1 {
  static void Main() {
    Part1(() => {
      var nums = ParseNumbers(ReadFile(InputFile()));
      return nums
        .CountBy(n => n)
        .OrderByDescending(p => p.Value)
        .Take(3)
        .Aggregate(1, (acc, p) => acc * p.Key);
    });
    Part2(() => {
      var nums = ParseNumbers(ReadFile(InputFile()));
      return nums
        .CountBy(n => n)
        .OrderBy(p => p.Value)
        .Take(3)
        .Aggregate(1, (acc, p) => acc * p.Key);
    });
  }
}