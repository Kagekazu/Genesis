using System;
using System.Collections.Generic;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;

namespace Genesis;

// Settings rows come from Ocelot; the easing and the card shadow from WrathCombo. See THIRD-PARTY.md.
public static class Widgets
{
    private static readonly Dictionary<uint, float> Eased = [];
    private static float Inset { get; set; }

    private static float Scale => ImGuiHelpers.GlobalScale;

    public static float Available => ImGui.GetContentRegionAvail().X - Inset;

    // Cards can't be nested: ImGui allows only one split of a window's draw list at a time.
    public static CardScope Card(string? title = null) => new(title);

    public static bool SwitchRow(string label, ref bool value, string? help = null, string? warning = null)
    {
        var on = value;
        var size = new Vector2(34f, 20f) * Scale;
        var changed = SettingRow(label, size, labelClicked => Toggle(size, on) || labelClicked, help, warning);
        value ^= changed;
        return changed;
    }

    public static bool NumberRow(string label, ref int value, int min, int max, int step = 1, string format = "%d", string? help = null)
    {
        var number = value;
        var button = ImGui.GetFrameHeight();
        var gap = 2f * Scale;
        var word = format.Contains('%', StringComparison.Ordinal) ? 0f : ImGui.CalcTextSize(format).X;
        var field = Math.Max(ImGui.CalcTextSize("00000").X, word) + (ImGui.GetStyle().FramePadding.X * 2f);
        SettingRow(label, new Vector2((button + gap) * 2f + field, button), _ =>
        {
            if (StepButton("-", button, number > min))
            {
                number -= step;
            }

            ImGui.SameLine(0f, gap);
            ImGui.SetNextItemWidth(field);
            ImGui.DragInt("##value", ref number, 0.2f, min, max, format, ImGuiSliderFlags.AlwaysClamp);
            ImGui.SameLine(0f, gap);
            if (StepButton("+", button, number < max))
            {
                number += step;
            }

            return false;
        }, help);
        number = Math.Clamp(number, min, max);
        var changed = number != value;
        value = number;
        return changed;
    }

    // A combo cuts its picked value off instead of wrapping it, so one that doesn't fit beside the label goes below it.
    public static void ComboRow(string label, string preview, Action options, string? help = null)
    {
        var height = ImGui.GetFrameHeight();
        var needed = ImGui.CalcTextSize(preview).X + height + (ImGui.GetStyle().FramePadding.X * 2f);
        var width = Math.Max(needed, Math.Min(280f * Scale, Available * 0.5f));
        if (width <= Available * 0.6f)
        {
            SettingRow(label, new Vector2(width, height), _ => Combo(width), help);
            return;
        }

        using var id = ImRaii.PushId(label);
        ImGui.TextWrapped(label);
        HelpMarker(help);
        Combo(Available);

        bool Combo(float comboWidth)
        {
            ImGui.SetNextItemWidth(comboWidth);
            using var combo = ImRaii.Combo("##value", preview);
            if (combo)
            {
                options();
            }

            return false;
        }
    }

    public static void HelpMarker(string? text)
    {
        if (text is null)
        {
            return;
        }

        var hovered = ImGui.IsItemHovered();
        ImGui.SameLine(0f, ImGui.GetStyle().ItemInnerSpacing.X);
        using (ImRaii.PushFont(UiBuilder.IconFont))
        {
            ImGui.TextColored(Theme.Colors.Muted, FontAwesomeIcon.QuestionCircle.ToIconString());
        }

        if (!hovered && !ImGui.IsItemHovered())
        {
            return;
        }

        using var tooltip = ImRaii.Tooltip();
        ImGui.PushTextWrapPos(ImGui.GetFontSize() * 26f);
        ImGui.TextUnformatted(text);
        ImGui.PopTextWrapPos();
    }

    public static void Bar(float fraction, float width, Vector4 color)
    {
        var size = new Vector2(width, 4f * Scale);
        var pos = ImGui.GetCursorScreenPos();
        ImGui.Dummy(size);
        var drawList = ImGui.GetWindowDrawList();
        drawList.AddRectFilled(pos, pos + size, ToU32(Theme.Colors.Track), size.Y / 2f);
        if (fraction > 0f)
        {
            var filled = Math.Max(size.Y, width * Math.Min(fraction, 1f));
            drawList.AddRectFilled(pos, pos + size with { X = filled }, ToU32(color), size.Y / 2f);
        }
    }

    public static void Highlight(string text, float width)
    {
        var padding = ImGuiHelpers.ScaledVector2(10f, 6f);
        var pos = ImGui.GetCursorScreenPos();
        var size = new Vector2(width, ImGui.CalcTextSize(text, false, width - (padding.X * 2f)).Y + (padding.Y * 2f));
        var drawList = ImGui.GetWindowDrawList();
        drawList.AddRectFilled(pos, pos + size, ToU32(Theme.Colors.Accent.Main with { W = 0.14f }), ImGui.GetStyle().FrameRounding);
        drawList.AddText(
            ImGui.GetFont(), ImGui.GetFontSize(), pos + padding, ToU32(Theme.Colors.Accent.Bright), text, width - (padding.X * 2f));
        ImGui.Dummy(size);
    }

    public static bool PrimaryButton(string label)
    {
        var accent = Theme.Colors.Accent;
        using var colors = ImRaii.PushColor(ImGuiCol.Button, accent.Main)
            .Push(ImGuiCol.ButtonHovered, accent.Bright)
            .Push(ImGuiCol.ButtonActive, accent.Dark)
            .Push(ImGuiCol.Text, Theme.Colors.OnAccent);
        return ImGui.Button(label);
    }

    public static bool DangerButton(string label)
    {
        var red = new Vector4(0.95f, 0.45f, 0.45f, 1f);
        using var colors = ImRaii.PushColor(ImGuiCol.Button, red with { W = 0.20f })
            .Push(ImGuiCol.ButtonHovered, red with { W = 0.32f })
            .Push(ImGuiCol.ButtonActive, red with { W = 0.45f })
            .Push(ImGuiCol.Text, Vector4.Lerp(red, Theme.Colors.Text, 0.35f));
        return ImGui.Button(label);
    }

    public static bool ChoiceButton(string label, bool selected, Vector4 text)
    {
        var accent = Theme.Colors.Accent.Main;
        using var colors = ImRaii.PushColor(ImGuiCol.Button, selected ? accent with { W = 0.18f } : Theme.Colors.Panel)
            .Push(ImGuiCol.Border, accent, selected)
            .Push(ImGuiCol.Text, text);
        return ImGui.Button(label);
    }

    public static float ChipWidth(string text) => ImGui.CalcTextSize(text).X + (18f * Scale);

    public static void Chip(string text, Vector4 color)
    {
        var padding = ImGuiHelpers.ScaledVector2(9f, 2f);
        var pos = ImGui.GetCursorScreenPos();
        var size = ImGui.CalcTextSize(text) + (padding * 2f);
        ImGui.Dummy(size);
        var drawList = ImGui.GetWindowDrawList();
        drawList.AddRectFilled(pos, pos + size, ToU32(color with { W = 0.16f }), size.Y / 2f);
        drawList.AddText(pos + padding, ToU32(color), text);
    }

    // Draws only the row; the caller puts its content on top and sets the cursor back.
    public static bool ListRow(string id, float height, bool selected)
    {
        var pos = ImGui.GetCursorScreenPos();
        var size = new Vector2(Available, height);
        var clicked = ImGui.InvisibleButton(id, size);
        var hover = Ease(id, ImGui.IsItemHovered());
        var alpha = selected ? 0.18f : 0.08f * hover;
        ImGui.GetWindowDrawList().AddRectFilled(pos, pos + size, ToU32(Theme.Colors.Accent.Main with { W = alpha }), 6f * Scale);
        return clicked;
    }

    // Side by side, or below each other once a column would be narrower than minWidth.
    public static void Columns(float minWidth, params Action[] columns)
    {
        var gap = 20f * Scale;
        var width = (Available - (gap * (columns.Length - 1))) / columns.Length;
        if (width < minWidth * Scale)
        {
            foreach (var column in columns)
            {
                column();
            }

            return;
        }

        var start = ImGui.GetCursorPos();
        var bottom = start.Y;
        var outer = Inset;
        for (var index = 0; index < columns.Length; index++)
        {
            ImGui.SetCursorPos(start + new Vector2(index * (width + gap), 0f));
            ImGui.BeginGroup();
            Inset = ImGui.GetContentRegionAvail().X - width;
            ImGui.PushTextWrapPos(ImGui.GetCursorPosX() + width);
            columns[index]();
            ImGui.PopTextWrapPos();
            ImGui.EndGroup();
            bottom = Math.Max(bottom, ImGui.GetCursorPosY());
        }

        Inset = outer;
        ImGui.SetCursorPos(start with { Y = bottom });
        ImGui.Dummy(Vector2.Zero);
    }

    public static ImRaii.TabItemDisposable Tab(string label)
    {
        var tab = ImRaii.TabItem(label);
        if (tab)
        {
            TabUnderline();
        }

        return tab;
    }

    public static void TabUnderline()
    {
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        ImGui.GetWindowDrawList().AddRectFilled(min with { Y = max.Y - (2f * Scale) }, max, ToU32(Theme.Colors.Accent.Main));
    }

    private static bool SettingRow(string label, Vector2 controlSize, Func<bool, bool> control, string? help, string? warning = null)
    {
        using var id = ImRaii.PushId(label);
        var start = ImGui.GetCursorPos();
        var available = Available;
        var helpWidth = help is null ? 0f : ImGui.GetFontSize() + ImGui.GetStyle().ItemInnerSpacing.X;
        var labelWidth = Math.Max(60f * Scale, available - controlSize.X - helpWidth - (12f * Scale));
        var textHeight = ImGui.CalcTextSize(label, false, labelWidth).Y;
        var height = Math.Max(textHeight, Math.Max(controlSize.Y, ImGui.GetFrameHeight()));

        ImGui.SetCursorPosY(start.Y + ((height - textHeight) / 2f));
        ImGui.PushTextWrapPos(start.X + labelWidth);
        ImGui.TextUnformatted(label);
        ImGui.PopTextWrapPos();
        var labelClicked = ImGui.IsItemClicked();
        HelpMarker(help);

        ImGui.SetCursorPos(new Vector2(start.X + available - controlSize.X, start.Y + ((height - controlSize.Y) / 2f)));
        var changed = control(labelClicked);

        ImGui.SetCursorPos(new Vector2(start.X, start.Y + height));
        if (warning is not null)
        {
            ImGui.PushTextWrapPos(start.X + available - controlSize.X - (12f * Scale));
            ImGui.TextColored(Theme.Colors.Muted, warning);
            ImGui.PopTextWrapPos();
        }

        ImGui.Dummy(Vector2.Zero);
        return changed;
    }

    private static bool StepButton(string glyph, float size, bool enabled)
    {
        using var disabled = ImRaii.Disabled(!enabled);
        ImGui.PushButtonRepeat(true);
        var pressed = ImGui.Button(glyph, new Vector2(size));
        ImGui.PopButtonRepeat();
        return pressed;
    }

    private static bool Toggle(Vector2 size, bool on)
    {
        var pos = ImGui.GetCursorScreenPos();
        var clicked = ImGui.InvisibleButton("##toggle", size);
        var hover = Ease("hover", ImGui.IsItemHovered());
        var progress = Ease("on", on);
        var colors = Theme.Colors;
        var drawList = ImGui.GetWindowDrawList();
        var radius = size.Y / 2f;
        var off = Vector4.Lerp(colors.Control, colors.ControlActive, hover);
        drawList.AddRectFilled(pos, pos + size, ToU32(Vector4.Lerp(off, colors.Accent.Main, progress)), radius);
        drawList.AddRect(pos, pos + size, ToU32(colors.Muted with { W = 0.6f * (1f - progress) }), radius);
        drawList.AddCircleFilled(
            pos + new Vector2(radius + ((size.X - size.Y) * progress), radius),
            radius - (3f * Scale),
            ToU32(Vector4.Lerp(colors.Muted, colors.OnAccent, progress)));
        return clicked;
    }

    private static float Ease(string id, bool on)
    {
        var key = ImGui.GetID(id);
        var target = on ? 1f : 0f;
        var value = Eased.GetValueOrDefault(key, target);
        value += (target - value) * (1f - MathF.Exp(-18f * Math.Min(ImGui.GetIO().DeltaTime, 0.1f)));
        if (MathF.Abs(target - value) < 0.005f)
        {
            value = target;
        }

        Eased[key] = value;
        return value;
    }

    private static uint ToU32(Vector4 color) => ImGui.GetColorU32(color);

    public sealed class CardScope : IDisposable
    {
        private readonly Vector2 min;
        private readonly float width;
        private readonly float padding = 12f * Scale;

        internal CardScope(string? title)
        {
            min = ImGui.GetCursorScreenPos();
            width = Available;
            var drawList = ImGui.GetWindowDrawList();
            drawList.ChannelsSplit(2);
            drawList.ChannelsSetCurrent(1);
            ImGui.SetCursorScreenPos(min + new Vector2(padding));
            ImGui.BeginGroup();
            Inset = padding;
            ImGui.PushTextWrapPos(ImGui.GetCursorPosX() + width - (padding * 2f));
            if (title is not null)
            {
                ImGui.TextColored(Theme.Colors.Accent.Heading, title);
                ImGui.Spacing();
            }
        }

        public void Dispose()
        {
            ImGui.PopTextWrapPos();
            Inset = 0f;
            ImGui.EndGroup();
            var max = new Vector2(min.X + width, ImGui.GetItemRectMax().Y + padding);
            var drawList = ImGui.GetWindowDrawList();
            drawList.ChannelsSetCurrent(0);
            var rounding = 8f * Scale;
            if (!Theme.UseDalamudTheme)
            {
                for (var layer = 5; layer >= 1; layer--)
                {
                    var spread = new Vector2(1.5f * Scale * layer);
                    var drop = new Vector2(0f, 3f * Scale);
                    drawList.AddRectFilled(min + drop - spread, max + drop + spread, ToU32(new Vector4(0f, 0f, 0f, 0.04f)), rounding + spread.X);
                }
            }

            drawList.AddRectFilled(min, max, ToU32(Theme.Colors.Panel), rounding);
            drawList.AddRect(min, max, ToU32(Theme.Colors.PanelBorder), rounding);
            drawList.ChannelsMerge();
            ImGui.SetCursorScreenPos(new Vector2(min.X, max.Y));
            ImGui.Dummy(new Vector2(width, 5f * Scale));
        }
    }
}
