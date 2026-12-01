using static Util;

namespace Day7;

closed record Location(string Name);
record At(string Name, int X, int Y) : Location(Name);
record From(string Name, string Source, int OffX, int OffY) : Location(Name);
record Between(string Name, string A, string B) : Location(Name);

record struct Pos(int X, int Y) {
  public static Pos operator +(Pos a, Pos b) => new(a.X + b.X, a.Y + b.Y);
  public static Pos operator -(Pos a, Pos b) => new(a.X - b.X, a.Y - b.Y);
  public static Pos operator /(Pos a, int d) => new(a.X / d, a.Y / d);
  public static Pos operator *(Pos a, int m) => new(a.X * m, a.Y * m);
  public static Pos operator -(Pos a) => new(-a.X, -a.Y);
}

record Equation(Dictionary<string, int> Terms, Pos Constant) {
  public Pos Constant { get; set; } = Constant;
}

class Day7 {
  static int Gcd(int a, int b) {
    while (b != 0)
      (a, b) = (b, a % b);
    return Math.Abs(a);
  }

  static int Lcm(int a, int b) =>
    a == 0 || b == 0 ? 0 : Math.Abs(a / Gcd(a, b) * b);

  static void Main() {
    Location ParseLocation(string text) {
      var nums = ParseSignedNumbers(text);
      var words = text.Split();
      var name = words[0];
      if (text.Contains("is at")) {
        return new At(name, nums[0], nums[1]);
      }
      if (text.Contains("from")) {
        return new From(name, words[^1], nums[0], nums[1]);
      }
      if (text.Contains("between")) {
        return new Between(name, words[^3], words[^1]);
      }
      throw new ArgumentException("Invalid location syntax");
    }

    Part1(() => {
      var locations = ReadLines(InputFile())
        .Select(ParseLocation)
        .DistinctBy(loc => loc.Name)
        .ToDictionary(loc => loc.Name, loc => loc);


      Pos Find(string name) =>
        locations[name] switch {
          At at => new Pos(at.X, at.Y),
          From from => Find(from.Source) + new Pos(from.OffX, from.OffY),
          Between between => (Find(between.A) + Find(between.B)) / 2
        };

      var pos = Find("SHOVEL");
      return $"{pos.X},{pos.Y}";
    });

    Part2(() => {
      var locations = ReadLines(InputFile()).Select(ParseLocation);

      Equation ConvertToEquation(Location loc) => loc switch {
        At at => new Equation(new() { [at.Name] = 1 }, new Pos(at.X, at.Y)),
        Between between => new Equation(
          new() { [between.Name] = 2, [between.A] = -1, [between.B] = -1 },
          new Pos(0, 0)),
        From from => new Equation(
          new() { [from.Name] = 1, [from.Source] = -1 },
          new Pos(from.OffX, from.OffY))
      };

      // We use substitution instead of Gaussian Elimination both for simplicty
      // and to exploit the sparsity of the system of linear equations, giving
      // us only slightly slower than O(n^2) performance for our input.

      void Substitute(Equation source, Equation into, string name) {
        // Silent overflow would be bad, so we raise an exception if it happens.
        // Luckily, coefficient blow-up doesn't seem to happen for our input.
        // Otherwise, the algorithm also works for larger integer sizes or big
        // integers.
        checked {
          var lcm = Lcm(source.Terms[name], into.Terms[name]);
          var sourceMult = lcm / source.Terms[name];
          var intoMult = lcm / into.Terms[name];
          foreach (var intoName in into.Terms.Keys) {
            into.Terms[intoName] *= intoMult;
          }
          into.Terms.Remove(name);
          foreach (var (sourceName, sourceCoeff) in source.Terms) {
            if (sourceName != name) {
              if (into.Terms.ContainsKey(sourceName)) {
                into.Terms[sourceName] -= sourceCoeff * sourceMult;
                if (into.Terms[sourceName] == 0) {
                  into.Terms.Remove(sourceName);
                }
              } else {
                into.Terms[sourceName] = -sourceCoeff * sourceMult;
              }
            }
          }
          into.Constant *= intoMult;
          into.Constant -= source.Constant * sourceMult;
        }
      }

      var equations = locations
        .Select(ConvertToEquation)
        .ToList();

      while (true) {
        equations.Sort((a, b) =>
          a.Terms.Count.CompareTo(b.Terms.Count));
        var index = new Dictionary<string, HashSet<int>>();
        for (int i = 0; i < equations.Count; i++) {
          var eq = equations[i];
          foreach (var name in eq.Terms.Keys) {
            if (index.TryGetValue(name, out var list)) {
              list.Add(i);
            } else {
              index[name] = [i];
            }
          }
        }
        for (int i = 0; i < equations.Count; i++) {
          var eq1 = equations[i];
          var name = eq1.Terms.FirstOrDefault(pair => pair.Key != "X").Key;
          if (name == null) {
            var xcoeff = eq1.Terms.First().Value;
            var xpos = eq1.Constant / xcoeff;
            return $"{xpos.X},{xpos.Y}";
          }
          foreach (var j in index[name]) {
            if (j <= i) continue;
            var eq2 = equations[j];
            if (eq2.Terms.ContainsKey(name)) {
              Substitute(eq1, eq2, name);
              index[name].Remove(j);
              foreach (var name2 in eq2.Terms.Keys) {
                index[name2].Add(j);
              }
            }
          }
        }
      }
    });
  }
}