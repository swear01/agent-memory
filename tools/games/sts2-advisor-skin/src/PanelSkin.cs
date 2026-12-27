using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Godot;
using HarmonyLib;

namespace AdvisorSkin;

internal sealed class PanelSkin
{
    static readonly Color Gold = new("e8b45a"), Cyan = new("63b7cc"), Text = new("eef2f4");
    static readonly ConditionalWeakTable<object, PanelSkin> Skins = new();
    static FieldInfo panelField = null!, bodyField = null!, contextField = null!, bestField = null!, othersField = null!, ruleField = null!;

    readonly Label context, best, others;
    readonly ColorRect metricRule;
    readonly Control list = new() { Name = "AdvisorSkinRows", MouseFilter = Control.MouseFilterEnum.Ignore, Visible = false };
    readonly List<RowView> views = new();
    List<Advice.Row>? rows;

    internal static void Bind(Type type)
    {
        FieldInfo Field(string name, Type expected) {
            var field = AccessTools.DeclaredField(type, name) ?? throw new MissingFieldException(type.FullName, name);
            return expected.IsAssignableFrom(field.FieldType) ? field : throw new MissingFieldException(type.FullName, name);
        }
        panelField = Field("panel", typeof(Panel));
        bodyField = Field("body", typeof(Control));
        contextField = Field("context", typeof(Label));
        bestField = Field("best", typeof(Label));
        othersField = Field("others", typeof(Label));
        ruleField = Field("metricRule", typeof(ColorRect));
    }

    PanelSkin(object owner)
    {
        context = (Label)contextField.GetValue(owner)!;
        best = (Label)bestField.GetValue(owner)!;
        others = (Label)othersField.GetValue(owner)!;
        metricRule = (ColorRect)ruleField.GetValue(owner)!;
        var box = Box("10161e80", 10);
        ((Panel)panelField.GetValue(owner)!).AddThemeStyleboxOverride("panel", box);
        ((Control)bodyField.GetValue(owner)!).AddChild(list);
    }

    static StyleBoxFlat Box(string color, int radius)
    {
        var box = new StyleBoxFlat { BgColor = new Color(color) };
        box.SetCornerRadiusAll(radius);
        return box;
    }

    internal static void BeforeShowText(object __instance, ref string __0, string __1, string __2)
    {
        try {
            var skin = Skins.GetValue(__instance, owner => new PanelSkin(owner));
            __0 = __0?.Replace(" · 联机建议", "").Replace(" · Co-op advice", "") ?? "";
            skin.SetRows(Advice.Parse(__1, __2));
        } catch (Exception ex) { Entry.Warn(ex); }
    }

    internal static bool BeforeBodyHeight(object __instance, float __0, ref float __result)
    {
        try {
            if (!Skins.TryGetValue(__instance, out var skin)) return true;
            // Errors, waiting messages and the performance readout keep the original layout.
            bool custom = skin.rows != null && !skin.metricRule.Visible;
            skin.list.Visible = custom;
            skin.best.Visible = !custom;
            if (!custom) return true;
            skin.others.Visible = false;
            __result = skin.Place(__0);
            return false;
        } catch (Exception ex) {
            Entry.Warn(ex);
            return true;
        }
    }

    void SetRows(List<Advice.Row>? next)
    {
        rows = next;
        foreach (var label in new[] { context, best, others }) Outline(label.LabelSettings);
        if (rows == null) return;
        var font = context.LabelSettings?.Font ?? context.GetThemeFont("font");
        while (views.Count < rows.Count) views.Add(new RowView(list, views.Count));
        for (int i = 0; i < views.Count; i++) views[i].Set(i < rows.Count ? rows[i] : null, font);
    }

    // The panel is see-through, so text needs its own contrast against the scene.
    static void Outline(LabelSettings? settings)
    {
        if (settings == null || settings.OutlineSize == 5) return;
        settings.OutlineSize = 5;
        settings.OutlineColor = new Color("0a0e12d0");
    }

    float Place(float width)
    {
        float y = 0;
        foreach (var view in views.Take(rows!.Count)) y = view.Place(y, width) + 4;
        list.Size = new(width, y);
        return y;
    }

    sealed class RowView
    {
        readonly bool first;
        readonly Panel track = Shape(), fill = Shape();
        readonly Label name, percent;
        double value;

        static Panel Shape() => new() { MouseFilter = Control.MouseFilterEnum.Ignore };

        internal RowView(Control parent, int index)
        {
            first = index == 0;
            track.AddThemeStyleboxOverride("panel", Box("ffffff30", 4));
            var bar = Box("ffffff", 4);
            bar.BgColor = first ? Gold : Cyan;
            fill.AddThemeStyleboxOverride("panel", bar);
            name = NewLabel(HorizontalAlignment.Left);
            name.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            percent = NewLabel(HorizontalAlignment.Right);
            foreach (var node in new Control[] { track, fill, name, percent }) parent.AddChild(node);
        }

        static Label NewLabel(HorizontalAlignment align) => new() {
            HorizontalAlignment = align, MouseFilter = Control.MouseFilterEnum.Ignore,
            TextureFilter = CanvasItem.TextureFilterEnum.Linear };

        internal void Set(Advice.Row? row, Font font)
        {
            foreach (var node in new Control[] { track, fill, name, percent }) node.Visible = row != null;
            if (row is not { } data) return;
            value = Math.Clamp(data.Percent / 100, 0, 1);
            Style(name, font, first ? 22 : 18, first ? new Color("ffe7aa") : Text);
            Style(percent, font, first ? 21 : 18, first ? Gold : Text);
            name.Text = data.Name;
            percent.Text = data.Percent.ToString("0.0") + "%";
        }

        static void Style(Label label, Font font, int size, Color color)
        {
            if (label.LabelSettings is { } old && old.Font == font) return;
            label.LabelSettings = new LabelSettings { Font = font, FontSize = size, FontColor = color };
            Outline(label.LabelSettings);
        }

        internal float Place(float y, float width)
        {
            const float percentWidth = 76, gap = 8;
            float barWidth = Math.Clamp(width * .22f, 30, 130);
            float nameWidth = Math.Max(40, width - barWidth - percentWidth - gap * 2);
            name.Size = new(nameWidth, 0);
            float text = Mathf.Ceil(name.GetMinimumSize().Y), height = Math.Max(first ? 34 : 28, text + 4);
            name.Position = new(0, y + (height - text) / 2);
            name.Size = new(nameWidth, text);
            Center(percent, width - percentWidth, percentWidth);
            float barX = width - percentWidth - gap - barWidth, barHeight = first ? 10 : 8;
            track.Position = new(barX, y + (height - barHeight) / 2);
            track.Size = new(barWidth, barHeight);
            fill.Position = track.Position;
            fill.Size = new((float)(barWidth * value), barHeight);
            fill.Visible = fill.Size.X >= 1;
            return y + height;

            void Center(Label label, float x, float w) {
                float h = label.GetMinimumSize().Y;
                label.Position = new(x, y + (height - h) / 2);
                label.Size = new(w, h);
            }
        }
    }
}
