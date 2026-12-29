using static Util;

namespace Day2;

class Day2 {
  static void Main() {
    var colors = "roygbv"
      .Select((ch, index) => (ch, Index: index))
      .ToDictionary(kv => kv.ch, kv => kv.Index);

    var numColors = colors.Count;

    int Move(int pos, int nextColor, int repeat) {
      pos++;
      var dist = nextColor - pos % numColors;
      if (dist < 0) {
        dist += numColors;
      }
      return pos + dist + (repeat - 1) * numColors;
    }

    Part1(() => {
      var program = ReadFile(InputFile());
      var pos = 0;
      foreach (var ch in program) {
        var nextColor = colors[ch];
        pos = Move(pos, nextColor, 1);
      }
      return pos;
    });

    Part2(() => {
      var program = ReadFile(InputFile()).Select(ch => colors[ch]).ToArray();
      var counts = new int[numColors];
      foreach (var i in program) {
        counts[i]++;
      }
      var pos = 0;
      for (var d = 0; d < numColors; d++) {
        var nextColor = (numColors - d) % numColors;
        if (counts[nextColor] > 0) {
          pos = Move(pos, nextColor, counts[nextColor]);
        }
      }
      return pos;
    });
  }
}