using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Runs;

namespace AdvisorSkin;

[ModInitializer(nameof(Initialize))]
public static class Entry
{
    static Func<bool>? chinese;
    static bool warned;
    internal static bool Chinese => chinese?.Invoke() ?? true;

    public static void Initialize()
    {
        try {
            var advisor = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetType("AlphaDefectAdvisor.AdvisorPanel") != null)
                ?? throw new InvalidOperationException("AlphaDefectAdvisor is not loaded");
            Apply(advisor);
            GD.Print("[AdvisorSkin] Ready");
        } catch (Exception ex) {
            GD.PushWarning("[AdvisorSkin] Disabled, the original panel is unchanged: " + ex);
        }
    }

    internal static void Apply(Assembly advisor)
    {
        var panel = advisor.GetType("AlphaDefectAdvisor.AdvisorPanel", true)!;
        var visuals = advisor.GetType("AlphaDefectAdvisor.RecommendationVisuals", true)!;
        var getter = AccessTools.PropertyGetter(advisor.GetType("AlphaDefectAdvisor.Ui", true)!, "Chinese");
        if (getter != null) chinese = getter.CreateDelegate<Func<bool>>();

        // Resolve everything first, so an advisor update never leaves half a skin applied.
        PanelSkin.Bind(panel);
        PickPage.Bind(advisor);
        CoopData.Folder = Path.Combine(Path.GetDirectoryName(typeof(Entry).Assembly.Location)!, "data");
        var load = Find(advisor.GetType("AlphaDefectAdvisor.CardPickData", true)!, "Load");
        var refresh = Find(advisor.GetType("AlphaDefectAdvisor.CardPickScreen", true)!, "Refresh");
        var showText = Find(panel, "ShowText", typeof(string), typeof(string), typeof(string));
        var bodyHeight = Find(panel, "BodyHeight", typeof(float));
        var updateRates = Find(visuals, "UpdateRates", typeof(RunState));

        var harmony = new Harmony("local.advisorskin");
        harmony.Patch(showText, prefix: new HarmonyMethod(typeof(PanelSkin), nameof(PanelSkin.BeforeShowText)));
        harmony.Patch(bodyHeight, prefix: new HarmonyMethod(typeof(PanelSkin), nameof(PanelSkin.BeforeBodyHeight)));
        harmony.Patch(updateRates, postfix: new HarmonyMethod(typeof(CoopRates), nameof(CoopRates.AfterUpdateRates)));
        harmony.Patch(load, prefix: new HarmonyMethod(typeof(PickPage), nameof(PickPage.BeforeLoad)));
        harmony.Patch(refresh, postfix: new HarmonyMethod(typeof(PickPage), nameof(PickPage.AfterRefresh)));
    }

    static MethodInfo Find(Type type, string name, params Type[] args) =>
        AccessTools.DeclaredMethod(type, name, args) ?? throw new MissingMethodException(type.FullName, name);

    internal static void Warn(Exception ex)
    {
        if (warned) return;
        warned = true;
        GD.PushWarning("[AdvisorSkin] " + ex);
    }
}
