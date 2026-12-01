using static Util;

namespace Day5;

readonly record struct BackSpace;
readonly record struct Octal;
readonly record struct Times(int N);
readonly record struct Divide(int N);
readonly record struct Append(int N);
readonly record struct Replace(int A, int B);

readonly union Button(BackSpace, Octal, Times, Divide, Append, Replace) {
  public override string ToString() => Value?.ToString() ?? string.Empty;
}

class Day5 {
  static void Main() {
    List<Button> ParseButtons(string buttonText) =>
      buttonText
        .Split()
        .Select<string, Button>(buttonLabel => {
          var nums = ParseNumbers(buttonLabel);
          return buttonLabel switch {
            "[bksp]" => new BackSpace(),
            "[oct]" => new Octal(),
            var label when label.StartsWith("[*") => new Times(nums[0]),
            var label when label.StartsWith("[/") => new Divide(nums[0]),
            var label when label.Contains("->") =>
              new Replace(nums[0], nums[1]),
            _ => new Append(nums[0])
          };
        })
        .ToList();

    int PushButton(Button button, int input) {
      int Bound(int result) =>
        result <= 9999 ? result : input;

      int ToOctal(int value) =>
        int.Parse(Convert.ToString(value, 8));

      return button switch {
        BackSpace => input / 10,
        Octal => Bound(ToOctal(input)),
        Times(var n) => Bound(input * n),
        Divide(var n) => input / n,
        Append(var n) => Bound(input * 10 + n),
        Replace(var a, var b) => int.Parse(input
          .ToString()
          .Replace((char)(a + '0'), (char)(b + '0')))
      };
    }

    HashSet<int> Next(HashSet<int> current, List<Button> buttons) {
      var result = new HashSet<int>();
      foreach (var input in current) {
        foreach (var button in buttons) {
          var output = PushButton(button, input);
          if (!current.Contains(output)) {
            result.Add(output);
          }
        }
      }
      return result;
    }

    Part1(() => {
      var buttons = ParseButtons(ReadFile(InputFile()));
      HashSet<int> reachable = [0];
      for (int i = 0; i < 3; i++) {
        reachable.UnionWith(Next(reachable, buttons));
      }
      return reachable.Sum();
    });

    Part2(() => {
      var buttons = ParseButtons(ReadFile(InputFile()));
      HashSet<int> current = [0];
      while (true) {
        var next = Next(current, buttons);
        if (next.Count == 0)
          return current.Sum();
        current.UnionWith(next);
      }
    });
  }
}
