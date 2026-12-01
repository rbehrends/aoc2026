using System.Diagnostics;
using static Util;

namespace Day4;

class Day4 {
  static void Main() {
    static int Cost(string barcode) {
      outer: for (var patternSize = 1;
                  patternSize <= barcode.Length;
                  patternSize++) {
        for (var offset = 0; offset < patternSize; offset++) {
          var color = barcode[offset];
          for (var pos = offset; pos < barcode.Length; pos += patternSize) {
            if (barcode[pos] != color && barcode[pos] != '?') {
              if (color == '?') {
                color = barcode[pos];
              } else {
                continue outer;
              }
            }
          }
        }
        return patternSize;
      }
      throw new UnreachableException("cannot happen");
    }

    Part1(() => {
      var barcodes = ReadLines(InputFile());
      return barcodes.Select(Cost).Sum();
    });

    Part2(() => {
      var barcode = String.Join("", ReadLines(InputFile()));
      return Cost(barcode);
    });
  }
}
