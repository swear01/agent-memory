using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Godot;
using HarmonyLib;

namespace AdvisorSkin;

/// Feeds the advisor's own card pick page with co-op data, in the shape its loader produces.
internal static class PickPage
{
    static Type dataType = null!;
    static MethodInfo totals = null!;
    static FieldInfo context = null!, character = null!, rewards = null!, issue = null!;
    static bool replaced;
    static string version = "";

    internal static void Bind(Assembly advisor)
    {
        dataType = advisor.GetType("AlphaDefectAdvisor.CardPickData", true)!;
        totals = AccessTools.DeclaredMethod(advisor.GetType("AlphaDefectAdvisor.PickTotals", true)!, "From") ?? throw new MissingMethodException("PickTotals.From");
        var screen = advisor.GetType("AlphaDefectAdvisor.CardPickScreen", true)!;
        FieldInfo Field(string name) => AccessTools.DeclaredField(screen, name) ?? throw new MissingFieldException(screen.FullName, name);
        context = Field("context"); character = Field("character"); rewards = Field("rewards"); issue = Field("loadIssue");
    }

    internal static object Convert(CoopTable table)
    {
        var json = JsonSerializer.SerializeToUtf8Bytes(new {
            Schema = 1, table.GameVersion, Ascension = 10,
            Characters = table.Characters.Select(c => new {
                c.Id, Source = "Spire Codex", ModelVersion = "Co-op A10", ModelSha256 = "", c.Games, c.Wins,
                Rewards = c.Floors.Sum(f => f.Rewards), c.Floors,
                // Naming the pool lets the page include cards that only co-op rewards offer.
                NormalPoolIds = c.Floors.SelectMany(f => f.Cards).GroupBy(x => x.Id).Where(g => g.Sum(x => x.Offered) >= 20).Select(g => g.Key) })
        });
        var data = JsonSerializer.Deserialize(json, dataType)!;
        foreach (var role in (Array)Get(data, "Characters")) {
            var floors = (Array)Get(role, "Floors");
            Array Where(int? act) {
                var match = floors.Cast<object>().Where(f => act == null || (int)Get(f, "Act") == act).ToArray();
                var typed = Array.CreateInstance(floors.GetType().GetElementType()!, match.Length);
                Array.Copy(match, typed, match.Length);
                return typed;
            }
            Set(role, "AllFloors", totals.Invoke(null, [Where(null)])!);
            var byAct = AccessTools.Property(role.GetType(), "ByAct");
            var map = (System.Collections.IDictionary)Activator.CreateInstance(byAct.PropertyType)!;
            foreach (int act in floors.Cast<object>().Select(f => (int)Get(f, "Act")).Distinct()) map[act] = totals.Invoke(null, [Where(act)]);
            byAct.SetValue(role, map);
        }
        return data;
    }

    static object Get(object target, string name) => AccessTools.Property(target.GetType(), name).GetValue(target)!;
    static void Set(object target, string name, object value) => AccessTools.Property(target.GetType(), name).SetValue(target, value);

    internal static bool BeforeLoad(ref object __result)
    {
        try {
            // One party size of a new version is a thin sample, so the page pools all co-op runs.
            var table = CoopTable.Merge(new[] { 2, 3, 4 }.Select(n => CoopTable.Read(CoopData.Folder, n)).ToArray());
            __result = Convert(table);
            version = table.GameVersion;
            return !(replaced = true);
        } catch (Exception ex) {
            Entry.Warn(ex);
            return true;
        }
    }

    internal static void AfterRefresh(object __instance)
    {
        try {
            if (!replaced || issue.GetValue(__instance) != null || character.GetValue(__instance) is not { } role) return;
            int games = (int)Get(role, "Games"), wins = (int)Get(role, "Wins");
            string win = games == 0 ? "—" : $"{100d * wins / games:0.0}%";
            int count = (int)rewards.GetValue(__instance)!;
            ((Label)context.GetValue(__instance)!).Text = Entry.Chinese
                ? $"{version}　多人 A10　{games:N0} 份玩家记录　胜率 {win}　{count:N0} 次奖励"
                : $"{version}    Co-op A10    {games:N0} players    Win {win}    {count:N0} rewards";
        } catch (Exception ex) { Entry.Warn(ex); }
    }
}
