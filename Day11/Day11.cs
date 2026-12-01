using System.Diagnostics;
using static System.Math;
using static Util;

namespace Day11;

using Instruction = (Op, Cond);
using Interval = (long Lo, long Hi);

record struct Always;
record struct LessThan(long Value);
record struct GreaterThan(long Value);
union Cond(Always, LessThan, GreaterThan);
record struct Add(long Value);
record struct Sub(long Value);
union Op(Add, Sub);

class Day11 {
  static Instruction[] ParseCode(string[] lines) {
    return lines
      .Select(line => {
        var nums = ParseSignedLongNumbers(line);
        Cond cond = new Always();
        if (line.Contains('<')) {
          cond = new LessThan(nums[1]);
        } else if (line.Contains('>')) {
          cond = new GreaterThan(nums[1]);
        }
        Op op = line.Contains('+') ? new Add(nums[0]) : new Sub(nums[0]);
        return (op, cond);
      })
      .ToArray();
  }

  static long Exec(long acc, Instruction instr) {
    var (op, cond) = instr;
    var condVal = cond switch {
      LessThan(var value) => acc < value,
      GreaterThan(var value) => acc > value,
      _ => true,
    };
    if (!condVal) {
      return acc;
    }
    return op switch {
      Add(var value) add => acc + value,
      Sub(var value) => value - acc,
      _ => throw new UnreachableException()
    };
  }

  static Interval[] ReverseExec(Interval acc, Instruction instr) {
    var (lo, hi) = acc;
    var (op, cond) = instr;
    switch (cond) {
      case Always:
        switch (op) {
          case Add(var value):
            return [(lo - value, hi - value)];
          case Sub(var value):
            return [(value - hi, value - lo)];
        }
        break;
      case LessThan(var threshold):
        switch (op) {
          case Add(var value):
            return [
              (lo - value, Min(hi - value, threshold - 1)),
              (Max(lo, threshold), hi)
            ];
          case Sub(var value):
            return [
              (value - hi, Min(value - lo, threshold - 1)),
              (Max(lo, threshold), hi)
            ];
        }
        break;
      case GreaterThan(var threshold):
        switch (op) {
          case Add(var value):
            return [
              (Max(lo - value, threshold + 1), hi - value),
              (lo, Min(hi, threshold))
            ];
          case Sub(var value):
            return [
              (Max(value - hi, threshold + 1), value - lo),
              (lo, Min(hi, threshold))
            ];
        }
        break;
    }
    throw new UnreachableException();
  }

  static void Main() {
    Part1(() => {
      var instructions = ParseCode(ReadLines(InputFile()));
      return instructions.Aggregate(2026L, Exec);
    });
    Part2(() => {
      var instructions = ParseCode(ReadLines(InputFile()));
      var values = new List<Interval> { (2026, 2026) };
      foreach (var instr in instructions.Reverse()) {
        var next = new List<Interval>();
        foreach (var acc in values) {
          foreach (var interval in ReverseExec(acc, instr)) {
            if (interval.Lo <= interval.Hi) {
              next.Add(interval);
            }
          }
        }
        next.Sort();
        values = [next[0]];
        foreach (var interval in next.Skip(1)) {
          if (interval.Lo > values[^1].Hi + 1) {
            values.Add(interval);
          } else {
            values[^1] = (values[^1].Lo, Max(values[^1].Hi, interval.Hi));
          }
        }
      }
      values.Sort();
      return values.Sum(interval => interval.Hi - interval.Lo + 1);
    });
  }
}