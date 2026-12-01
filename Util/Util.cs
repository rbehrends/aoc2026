using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using static System.Console;

public static class Util {
  private static Regex numberRegex = new Regex(@"\d+");
  private static Regex signedNumberRegex = new Regex(@"-?\d+");

  public static int[] ParseNumbers(string str) {
    return numberRegex
      .Matches(str)
      .Select(m => int.Parse(m.ToString()))
      .ToArray();
  }

  public static long[] ParseLongNumbers(string str) {
    return numberRegex
      .Matches(str)
      .Select(m => long.Parse(m.ToString()))
      .ToArray();
  }

  public static int[] ParseSignedNumbers(string str) {
    return signedNumberRegex
      .Matches(str)
      .Select(m => int.Parse(m.ToString()))
      .ToArray();
  }

  public static long[] ParseSignedLongNumbers(string str) {
    return signedNumberRegex
      .Matches(str)
      .Select(m => long.Parse(m.ToString()))
      .ToArray();
  }

  public static string CurrentDir([CallerFilePath] string file = "") {
    return new DirectoryInfo(file).Parent!.FullName;
  }

  public static string ParentDir([CallerFilePath] string file = "") {
    return new DirectoryInfo(file).Parent!.Parent!.FullName;
  }

  public static string Day([CallerFilePath] string file = "") {
    var day = new DirectoryInfo(file).Parent!.Name;
    var rx = new Regex(@"\d+", RegexOptions.Compiled);
    var match = rx.Match(day);
    return match.ToString();
  }

  public static string InputFile([CallerFilePath] string file = "") {
    var cmdlineargs = Environment.GetCommandLineArgs();
    if (cmdlineargs.Length >= 2)
      return cmdlineargs[1];
    else
      return $"{ParentDir(file)}/input/input{Day(file)}.txt";
  }

  public static string TestFile([CallerFilePath] string file = "") {
    return $"{ParentDir(file)}/input/test{Day(file)}.txt";
  }

  public static string ReadFile(string file) {
    return File.ReadAllText(file);
  }

  public static string[] ReadLines(string file) {
    return File.ReadAllLines(file);
  }

  public static string[] ReadRecords(string file) {
    return ReadFile(file).Split("\n\n").ToArray();
  }

  public static string DisplayTime(Stopwatch sw) {
    var elapsed = sw.Elapsed;
    if (elapsed.Seconds > 0) {
      return $"{elapsed.Seconds + elapsed.Milliseconds / 1000.0:G4}s";
    }
    else if (elapsed.Milliseconds > 0) {
      return $"{elapsed.Milliseconds + elapsed.Microseconds / 1000.0:G4}ms";
    }
    else {
      return $"{elapsed.Microseconds + elapsed.Nanoseconds / 1000.0:G4}us";
    }
  }

  private static void Part<T>(int part, Func<T> body) {
    var sw = new Stopwatch();
    sw.Start();
    var result = body();
    sw.Stop();
    WriteLine($"Part {part}: {result} ({DisplayTime(sw)})");
  }

  public static void Part1<T>(Func<T> body) {
    Part(1, body);
  }

  public static void Part2<T>(Func<T> body) {
    Part(2, body);
  }

  public static (T, T) AsPair<T>(this List<T> list) {
    return (list[0], list[1]);
  }

  public static (T, T) AsPair<T>(this T[] arr) {
    return (arr[0], arr[1]);
  }

  public static (T, T, T) AsTriple<T>(this List<T> list) {
    return (list[0], list[1], list[2]);
  }

  public static (T, T, T) AsTriple<T>(this T[] arr) {
    return (arr[0], arr[1], arr[2]);
  }

  public static List<T> Populate<T>(this List<T> list, T value) {
    for (int i = 0; i < list.Count; i++) {
      list[i] = value;
    }

    return list;
  }

  public static T[] Populate<T>(this T[] arr, T value) {
    for (int i = 0; i < arr.Length; i++) {
      arr[i] = value;
    }

    return arr;
  }

  public static List<T> Flatten<T>(this List<List<T>> e) {
    var result = new List<T>();
    foreach (var outer in e) {
      foreach (var inner in outer)
        result.Add(inner);
    }

    return result;
  }
}