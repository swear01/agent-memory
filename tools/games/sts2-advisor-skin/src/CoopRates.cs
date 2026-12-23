using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Localization.Fonts;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;
using MegaCrit.Sts2.Core.Nodes.Screens.ScreenContext;
using MegaCrit.Sts2.Core.Runs;

namespace AdvisorSkin;

internal static class CoopRates
{
    static readonly Dictionary<NGridCardHolder, Label> labels = new();
    static ulong nextPoll;

    static bool Live(Node? node) => GodotObject.IsInstanceValid(node) && !node!.IsQueuedForDeletion() && node.IsInsideTree();

    internal static void AfterUpdateRates(RunState? __0)
    {
        ulong now = Time.GetTicksMsec();
        if (now < nextPoll) return;
        nextPoll = now + 100;
        try { Update(__0); }
        catch (Exception ex) { Clear(); Entry.Warn(ex); }
    }

    static void Clear()
    {
        foreach (var label in labels.Values) if (GodotObject.IsInstanceValid(label)) label.QueueFree();
        labels.Clear();
    }

    static void Update(RunState? run)
    {
        if (run == null || run.Players.Count is < 1 or > 4) { Clear(); return; }
        var table = CoopData.TryGet(run.Players.Count); // Starts loading early in the run.
        var me = LocalContext.GetMe(run);
        if (table == null || me == null || ActiveScreenContext.Instance.GetCurrentScreen() is not NCardRewardSelectionScreen screen) { Clear(); return; }
        var role = table.Characters.FirstOrDefault(c => c.Id == me.Character.Id.Entry);
        if (role == null || role.Games == 0) { Clear(); return; }
        var holders = screen.GetNode<Control>("UI/CardRow").GetChildren().OfType<NGridCardHolder>().Where(Live).ToArray();
        foreach (var old in labels.Keys.Except(holders).ToArray()) {
            if (GodotObject.IsInstanceValid(labels[old])) labels[old].QueueFree();
            labels.Remove(old);
        }
        foreach (var holder in holders) {
            if (!labels.TryGetValue(holder, out var label) || !Live(label)) labels[holder] = label = Create(holder);
            var (offered, picked) = role.Offers(holder.CardModel.Id.Entry);
            var (seats, wins) = role.Deck(holder.CardModel.Id.Entry);
            // Below 20 observations a percentage says more about chance than about the card.
            string pick = offered >= 20 ? $"{100d * picked / offered:0}%" : "—";
            double? win = seats >= 20 ? 100d * wins / seats : null;
            label.Text = Entry.Chinese ? $"抓 {pick}　胜 {win?.ToString("0") + "%"}" : $"Pick {pick}   Win {win?.ToString("0") + "%"}";
            if (win == null) label.Text = label.Text[..^1] + "—";
            label.AddThemeColorOverride("font_color", new Color(win == null ? "d5dade" : win >= role.CardAverage ? "9be08f" : "f0a08a"));
            var box = holder.Hitbox.GetRect();
            // Same numbers, coarser: the advisor's own label is replaced by this one.
            holder.GetNodeOrNull<Label>("AdvisorPickRate")?.Hide();
            label.Size = new(box.Size.X + 60, 0);
            label.Position = new(box.GetCenter().X - label.Size.X / 2, box.End.Y + 29);
        }
    }

    static Label Create(NGridCardHolder holder)
    {
        var label = new Label { Name = "AdvisorSkinCoop", HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore };
        holder.AddChild(label);
        label.AddThemeFontOverride("font", ResourceLoader.Load<Font>("res://themes/kreon_regular_shared.tres"));
        label.ApplyLocaleFontSubstitution(FontType.Regular, "font");
        label.AddThemeFontSizeOverride("font_size", 21);
        label.AddThemeColorOverride("font_outline_color", Colors.Black);
        label.AddThemeConstantOverride("outline_size", 6);
        return label;
    }
}
