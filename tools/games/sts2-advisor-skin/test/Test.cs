using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;

static class Test
{
    const BindingFlags All = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static int failed;
    static void Check(string name, bool ok, object? detail = null) { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {name} {detail}"); if (!ok) failed++; }

    static int Main(string[] args)
    {
        string game = args[0], advisorDll = args[1], skinDll = args[2];
        AssemblyLoadContext.Default.Resolving += (c, n) => {
            foreach (var p in new[] { Path.Combine(game, n.Name + ".dll"), args[3] })
                if (Path.GetFileNameWithoutExtension(p) == n.Name && File.Exists(p)) return c.LoadFromAssemblyPath(p);
            return null;
        };
        var advisor = AssemblyLoadContext.Default.LoadFromAssemblyPath(advisorDll);
        var skin = AssemblyLoadContext.Default.LoadFromAssemblyPath(skinDll);
        Type T(string n) => skin.GetType("AdvisorSkin." + n, true)!;

        // Text the advisor really produces, plus states that must keep the original layout.
        var parse = T("Advice").GetMethod("Parse")!;
        string Rows(string a, string b) => parse.Invoke(null, new object[] { a, b }) is System.Collections.IEnumerable r ? string.Join("|", r.Cast<object>()) : "null";
        Check("Chinese rows", Rows("打击 → 异螨 (62 HP·#2)\n50.4%", "备选1 岩石铠甲（33.7%）\n备选2 打击 → 异螨 (63 HP·#1)（8.2%）").Count(c => c == '|') == 2);
        Check("English rows", Rows("Strike\n50.4%", "Alt 1 Play (x) (33.7%)\nAlt 2 End turn (0.0%)") is var e && e.Contains("Play (x)") && e.Contains("33.7"), Rows("Strike\n50.4%", "Alt 1 Play (x) (33.7%)"));
        Check("Single row", Rows("Leave\n100.0%", "") != "null");
        Check("Waiting text", Rows("Computing…", "") == "null");
        Check("Error text", Rows("Model failed", "stack\ntrace 5%") == "null");

        // Bind and patch exactly as at startup. Every target must exist in the installed 3.0.2 adapter.
        var entry = T("Entry").GetMethod("Apply", All)!;
        try { entry.Invoke(null, new object[] { advisor }); Check("All patches applied", true); }
        catch (Exception ex) { Check("All patches applied", false, ex.GetBaseException()); return 1; }

        // The advisor's own loader now returns the new table.
        var type = advisor.GetType("AlphaDefectAdvisor.CardPickData", true)!;
        var data = type.GetMethod("Load", All)!.Invoke(null, null)!;
        object Get(object o, string p) => o.GetType().GetProperty(p, All)!.GetValue(o)!;
        Check("Page version", (string)Get(data, "GameVersion") == "v0.115.0", Get(data, "GameVersion"));
        var roles = ((Array)Get(data, "Characters")).Cast<object>().ToArray();
        Check("Six characters", roles.Length == 6);
        foreach (var role in roles) {
            var all = Get(role, "AllFloors"); var cards = (System.Collections.IDictionary)Get(all, "Cards");
            var acts = (System.Collections.IDictionary)Get(role, "ByAct");
            int byAct = acts.Values.Cast<object>().Sum(a => (int)Get(a, "Rewards"));
            var offers = cards.Values.Cast<object>().Select(c => ((int)Get(c, "Offered"), (int)Get(c, "Picked"))).ToArray();
            Check($"{Get(role, "Id")}", acts.Count >= 3 && byAct == (int)Get(all, "Rewards") && offers.All(o => o.Item2 <= o.Item1),
                $"seats {Get(role, "Games")} wins {Get(role, "Wins")} rewards {byAct} cards {cards.Count} median offered {offers.Select(o => o.Item1).Order().ElementAt(offers.Length / 2)}");
        }
        string Rate(string role, string card) {
            var r = roles.First(x => (string)Get(x, "Id") == role); var c = ((System.Collections.IDictionary)Get(Get(r, "AllFloors"), "Cards"))[card];
            return c == null ? "missing" : $"{Get(c, "Picked")}/{Get(c, "Offered")} {Get(c, "DisplayRate")}";
        }
        foreach (var (r, c) in new[] { ("IRONCLAD", "DEMONIC_SHIELD"), ("IRONCLAD", "STOKE"), ("SILENT", "FLANKING"), ("DEFECT", "ENERGY_SURGE") }) Check($"{r} {c}", Rate(r, c) != "missing", Rate(r, c));

        for (int n = 1; n <= 4; n++) {
            var table = T("CoopTable").GetMethod("Read")!.Invoke(null, new object[] { Path.Combine(Path.GetDirectoryName(skinDll)!, "data"), n })!;
            Check($"{n}P table", ((Array)Get(table, "Characters")).Cast<object>().All(c => (int)Get(c, "Games") > 0 && (double)Get(c, "CardAverage") is > 0 and < 100),
                string.Join(" ", ((Array)Get(table, "Characters")).Cast<object>().Select(c => $"{Get(c, "Id")}:{Get(c, "Games")}/{Get(c, "CardAverage"):0}%")));
        }
        return failed;
    }
}
