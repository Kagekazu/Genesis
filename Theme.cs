using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;

namespace Genesis;

public sealed record Accent(Vector4 Main, Vector4 Bright, Vector4 Dark, Vector4 Heading)
{
    public static readonly Accent Gold = new(
        new(0xD0 / 255f, 0x9E / 255f, 0x43 / 255f, 1f),
        new(0xF1 / 255f, 0xCA / 255f, 0x6E / 255f, 1f),
        new(0x93 / 255f, 0x6E / 255f, 0x30 / 255f, 1f),
        new(0.85f, 0.72f, 0.35f, 1f));
}

public sealed record Palette(
    Accent Accent, Vector4 OnAccent, Vector4 Text, Vector4 Muted, Vector4 Panel, Vector4 PanelBorder,
    Vector4 Control, Vector4 ControlHover, Vector4 ControlActive, Vector4 Track);

// Quiet keeps the accent for what is on, selected or the main action: no card shadows, no tinted hovers or idle icons.
public sealed record Look(
    Palette Colors, (ImGuiCol Col, Vector4 Color)[] Styles, (ImGuiStyleVar Var, float Value)[]? Vars = null, bool Quiet = false);

public static class Theme
{
    private static readonly Vector4 NavyDark = Rgb(0x0B, 0x12, 0x1E);
    private static readonly Vector4 Navy = Rgb(0x0F, 0x18, 0x27);
    private static readonly Vector4 NavyRaised = Rgb(0x18, 0x24, 0x3A);
    private static readonly Vector4 Ivory = Rgb(0xF5, 0xF3, 0xF0);
    private static readonly Vector4 Slate = Rgb(0x8E, 0x97, 0xA8);
    private static readonly Vector4 Control = Rgb(0x2B, 0x3D, 0x5E);
    private static readonly Vector4 ControlHover = Rgb(0x36, 0x4C, 0x73);
    private static readonly Vector4 ControlActive = Rgb(0x41, 0x5A, 0x86);

    private static Palette own = Own(Accent.Gold);
    private static (ImGuiCol Col, Vector4 Color)[] styles = Styles(Accent.Gold);
    private static (ImGuiStyleVar Var, float Value)[] vars = [];
    private static bool quiet;
    private static int pushedColors;
    private static int pushedVars;

    public static bool UseDalamudTheme { get; set; }

    public static Palette Colors { get; private set; } = own;

    internal static bool Quiet => quiet && !UseDalamudTheme;

    public static void SetAccent(Accent accent) => SetLook(new(Own(accent), Styles(accent)));

    public static void SetLook(Look look)
    {
        own = look.Colors;
        styles = look.Styles;
        vars = look.Vars ?? [];
        quiet = look.Quiet;
        Colors = own;
    }

    public static void Push()
    {
        if (UseDalamudTheme)
        {
            Colors = FromDalamud();
            return;
        }

        Colors = own;
        foreach (var (col, color) in styles)
        {
            ImGui.PushStyleColor(col, color);
        }

        pushedColors = styles.Length;
        PushVar(ImGuiStyleVar.WindowRounding, 8f);
        PushVar(ImGuiStyleVar.PopupRounding, 8f);
        PushVar(ImGuiStyleVar.ScrollbarRounding, 6f);
        PushVar(ImGuiStyleVar.FrameRounding, 4f);
        PushVar(ImGuiStyleVar.GrabRounding, 4f);
        PushVar(ImGuiStyleVar.TabRounding, 4f);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 1f);
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, ImGuiHelpers.ScaledVector2(6f, 4f));
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, ImGuiHelpers.ScaledVector2(7f, 5f));
        pushedVars += 3;
        foreach (var (styleVar, value) in vars)
        {
            PushVar(styleVar, value);
        }
    }

    // Pops what Push really pushed: the Dalamud theme switch can be clicked between the two.
    public static void Pop()
    {
        ImGui.PopStyleVar(pushedVars);
        ImGui.PopStyleColor(pushedColors);
        pushedVars = 0;
        pushedColors = 0;
    }

    private static void PushVar(ImGuiStyleVar var, float value)
    {
        ImGui.PushStyleVar(var, value * ImGuiHelpers.GlobalScale);
        pushedVars++;
    }

    private static Palette Own(Accent accent) => new(
        accent, NavyDark, Ivory, Slate, NavyRaised, accent.Dark with { W = 0.65f }, Control, ControlHover, ControlActive, NavyDark);

    private static Palette FromDalamud()
    {
        static Vector4 Get(ImGuiCol col) => ImGui.GetStyle().Colors[(int)col];
        var text = Get(ImGuiCol.Text);
        var main = Get(ImGuiCol.CheckMark) with { W = 1f };
        var bright = 0.2126f * main.X + 0.7152f * main.Y + 0.0722f * main.Z > 0.45f;
        return new(
            new(main, main, main with { W = 0.6f }, main), bright ? new(0f, 0f, 0f, 1f) : Vector4.One, text, Get(ImGuiCol.TextDisabled),
            text with { W = 0.05f }, Get(ImGuiCol.Border), Get(ImGuiCol.Button), Get(ImGuiCol.ButtonHovered), Get(ImGuiCol.ButtonActive),
            text with { W = 0.12f });
    }

    // Text is the accent here because Dalamud draws the title bar and its icons in it; ThemedWindow sets it back for the content.
    private static (ImGuiCol, Vector4)[] Styles(Accent accent) =>
    [
        (ImGuiCol.Text, accent.Bright),
        (ImGuiCol.TextDisabled, Slate),
        (ImGuiCol.WindowBg, Navy with { W = 0.97f }),
        (ImGuiCol.ChildBg, Vector4.Zero),
        (ImGuiCol.PopupBg, Navy with { W = 0.98f }),
        (ImGuiCol.Border, accent.Dark with { W = 0.55f }),
        (ImGuiCol.BorderShadow, Vector4.Zero),
        (ImGuiCol.FrameBg, Control),
        (ImGuiCol.FrameBgHovered, ControlHover),
        (ImGuiCol.FrameBgActive, ControlActive),
        (ImGuiCol.TitleBg, NavyDark),
        (ImGuiCol.TitleBgActive, NavyDark),
        (ImGuiCol.TitleBgCollapsed, NavyDark),
        (ImGuiCol.MenuBarBg, NavyRaised),
        (ImGuiCol.ScrollbarBg, Navy with { W = 0.60f }),
        (ImGuiCol.ScrollbarGrab, accent.Dark with { W = 0.55f }),
        (ImGuiCol.ScrollbarGrabHovered, accent.Main with { W = 0.75f }),
        (ImGuiCol.ScrollbarGrabActive, accent.Main),
        (ImGuiCol.CheckMark, accent.Bright),
        (ImGuiCol.SliderGrab, accent.Main),
        (ImGuiCol.SliderGrabActive, accent.Bright),
        (ImGuiCol.Button, Control),
        (ImGuiCol.ButtonHovered, ControlHover),
        (ImGuiCol.ButtonActive, accent.Dark with { W = 0.90f }),
        (ImGuiCol.Header, accent.Dark with { W = 0.35f }),
        (ImGuiCol.HeaderHovered, accent.Main with { W = 0.40f }),
        (ImGuiCol.HeaderActive, accent.Dark with { W = 0.90f }),
        (ImGuiCol.Tab, Vector4.Zero),
        (ImGuiCol.TabHovered, Control),
        (ImGuiCol.TabActive, accent.Main with { W = 0.20f }),
        (ImGuiCol.TabUnfocused, Vector4.Zero),
        (ImGuiCol.TabUnfocusedActive, accent.Main with { W = 0.20f }),
        (ImGuiCol.Separator, accent.Dark with { W = 0.50f }),
        (ImGuiCol.SeparatorHovered, accent.Main),
        (ImGuiCol.SeparatorActive, accent.Bright),
        (ImGuiCol.ResizeGrip, accent.Dark with { W = 0.30f }),
        (ImGuiCol.ResizeGripHovered, accent.Main with { W = 0.65f }),
        (ImGuiCol.ResizeGripActive, accent.Bright),
        (ImGuiCol.PlotLines, accent.Main),
        (ImGuiCol.PlotLinesHovered, accent.Bright),
        (ImGuiCol.PlotHistogram, accent.Dark),
        (ImGuiCol.PlotHistogramHovered, accent.Main),
        (ImGuiCol.TableHeaderBg, NavyRaised),
        (ImGuiCol.TableBorderStrong, accent.Dark with { W = 0.60f }),
        (ImGuiCol.TableBorderLight, accent.Dark with { W = 0.30f }),
        (ImGuiCol.TableRowBg, Vector4.Zero),
        (ImGuiCol.TableRowBgAlt, NavyRaised with { W = 0.45f }),
        (ImGuiCol.TextSelectedBg, accent.Main with { W = 0.35f }),
        (ImGuiCol.DragDropTarget, accent.Bright),
        (ImGuiCol.ModalWindowDimBg, Navy with { W = 0.60f }),
    ];

    private static Vector4 Rgb(byte r, byte g, byte b) => new(r / 255f, g / 255f, b / 255f, 1f);
}

public abstract class ThemedWindow(string name, ImGuiWindowFlags flags = ImGuiWindowFlags.None) : Window(name, flags)
{
    public override void PreDraw() => Theme.Push();

    public override void PostDraw() => Theme.Pop();

    public sealed override void Draw()
    {
        using var text = ImRaii.PushColor(ImGuiCol.Text, Theme.Colors.Text);
        DrawContent();
    }

    protected abstract void DrawContent();
}
