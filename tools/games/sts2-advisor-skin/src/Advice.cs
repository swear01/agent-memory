using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AdvisorSkin;

/// Reads the advisor's own panel text. Anything that is not a full list of probabilities returns null.
public static class Advice
{
    public readonly record struct Row(string Name, double Percent);

    static readonly Regex Best = new(@"^(.+)\n(\d+(?:[.,]\d+)?)%$", RegexOptions.Singleline | RegexOptions.CultureInvariant);
    static readonly Regex Other = new(@"^(?:备选|Alt )\d+ (.+?) ?[（(](\d+(?:[.,]\d+)?)%[）)]$", RegexOptions.CultureInvariant);

    public static List<Row>? Parse(string? primary, string? other)
    {
        var best = Best.Match(primary ?? "");
        if (!best.Success) return null;
        var rows = new List<Row> { Read(best) };
        if (string.IsNullOrEmpty(other)) return rows;
        foreach (var line in other.Split('\n')) {
            var match = Other.Match(line);
            if (!match.Success) return null;
            rows.Add(Read(match));
        }
        return rows;
    }

    static Row Read(Match m) => new(m.Groups[1].Value.Replace('\n', ' '),
        double.Parse(m.Groups[2].Value.Replace(',', '.'), CultureInfo.InvariantCulture));
}
