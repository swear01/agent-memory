using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace AdvisorSkin;

public sealed record CardCount(string Id, int Offered, int Picked);
public sealed record CoopFloor(int Act, int Floor, int Rewards, CardCount[] Cards);
public sealed record CoopRole(string Id, int Games, int Wins, CoopFloor[] Floors, Dictionary<string, int[]> Decks)
{
    Dictionary<string, (int Offered, int Picked)>? totals;
    public (int Offered, int Picked) Offers(string card) =>
        (totals ??= Floors.SelectMany(f => f.Cards).GroupBy(c => c.Id)
            .ToDictionary(g => g.Key, g => (g.Sum(c => c.Offered), g.Sum(c => c.Picked)))).GetValueOrDefault(card);
    double? cardAverage;
    /// Decks of finished runs lean towards longer, more successful runs, so cards are compared with other reward cards.
    public double CardAverage => cardAverage ??= Average();
    double Average()
    {
        var decks = Decks.Where(d => Offers(d.Key).Offered > 0).Select(d => d.Value).ToArray();
        return 100d * decks.Sum(d => d[1]) / Math.Max(1, decks.Sum(d => d[0]));
    }
    public (int Seats, int Wins) Deck(string card) => Decks.GetValueOrDefault(card) is { Length: 2 } d ? (d[0], d[1]) : default;
}

/// Standard Ascension 10 co-op runs of one game version and party size, built by tools/update_data.py.
public sealed record CoopTable(string GameVersion, int Players, string Through, CoopRole[] Characters)
{
    static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    public static CoopTable Merge(CoopTable[] parts) => new(parts[0].GameVersion, 0, parts[0].Through,
        parts.SelectMany(p => p.Characters).GroupBy(c => c.Id).Select(same => new CoopRole(same.Key, same.Sum(c => c.Games), same.Sum(c => c.Wins),
            same.SelectMany(c => c.Floors).GroupBy(f => (f.Act, f.Floor)).Select(g => new CoopFloor(g.Key.Act, g.Key.Floor, g.Sum(f => f.Rewards),
                g.SelectMany(f => f.Cards).GroupBy(c => c.Id).Select(c => new CardCount(c.Key, c.Sum(x => x.Offered), c.Sum(x => x.Picked))).ToArray())).ToArray(),
            new())).ToArray());

    public static CoopTable Read(string folder, int players)
    {
        var table = JsonSerializer.Deserialize<CoopTable>(File.ReadAllText(Path.Combine(folder, $"coop-{players}p.dat")), Options);
        return table is { Characters.Length: 6 } && table.Players == players ? table : throw new InvalidDataException($"Bad {players}P card table");
    }
}

public static class CoopData
{
    static readonly Dictionary<int, Task<CoopTable>> tables = new();
    public static string Folder { get; set; } = "";

    /// Call on the game thread. Files are parsed off-thread, null means not ready yet.
    public static CoopTable? TryGet(int players)
    {
        if (!tables.TryGetValue(players, out var task))
            tables[players] = task = Task.Run(() => CoopTable.Read(Folder, players));
        return task.IsFaulted ? throw task.Exception!.GetBaseException() : task.IsCompleted ? task.Result : null;
    }
}
