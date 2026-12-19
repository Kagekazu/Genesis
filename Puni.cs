using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace Genesis;

// The Puni.sh main repo look: greys with a coral accent.
public static class Puni
{
    public static readonly Accent Accent = new(
        Rgb(0xFF, 0x73, 0x58), Rgb(0xFF, 0x8A, 0x6C), Rgb(0xB3, 0x50, 0x3E), Rgb(0xA3, 0xA3, 0xA3));

    public static readonly Vector4 AccentSoft = Accent.Main with { W = 0.16f };
    public static readonly Vector4 AccentFrom = Rgb(0xFF, 0x95, 0x43);
    public static readonly Vector4 AccentTo = Rgb(0xFF, 0x51, 0x6E);

    public static readonly Vector4 Text = Rgb(0xED, 0xED, 0xED);
    public static readonly Vector4 Muted = Rgb(0xA3, 0xA3, 0xA3);
    public static readonly Vector4 Faint = Rgb(0x6B, 0x6B, 0x6B);

    public static readonly Vector4 Dark = Rgb(0x0F, 0x0F, 0x0F);
    public static readonly Vector4 Window = Rgb(0x15, 0x15, 0x15);
    public static readonly Vector4 Panel = Rgb(0x1C, 0x1C, 0x1C);
    public static readonly Vector4 PanelHover = Rgb(0x24, 0x24, 0x24);
    public static readonly Vector4 PanelActive = Rgb(0x2C, 0x2C, 0x2C);
    public static readonly Vector4 Edge = Rgb(0x2B, 0x2B, 0x2B);
    public static readonly Vector4 EdgeStrong = Rgb(0x40, 0x40, 0x40);
    public static readonly Vector4 Control = Rgb(0x2E, 0x2E, 0x2E);
    public static readonly Vector4 ControlHover = Rgb(0x38, 0x38, 0x38);
    public static readonly Vector4 ControlActive = Rgb(0x42, 0x42, 0x42);

    public static readonly Look Look = new(
        new(Accent, Dark, Text, Muted, Panel, Edge, Control, ControlHover, ControlActive, Dark),
        [
            (ImGuiCol.Text, Accent.Bright),
            (ImGuiCol.TextDisabled, Faint),
            (ImGuiCol.WindowBg, Window with { W = 0.96f }),
            (ImGuiCol.ChildBg, Vector4.Zero),
            (ImGuiCol.PopupBg, Panel),
            (ImGuiCol.Border, EdgeStrong),
            (ImGuiCol.BorderShadow, Vector4.Zero),
            (ImGuiCol.FrameBg, Dark),
            (ImGuiCol.FrameBgHovered, Rgb(0x17, 0x17, 0x17)),
            (ImGuiCol.FrameBgActive, Rgb(0x1F, 0x1F, 0x1F)),
            (ImGuiCol.TitleBg, Dark),
            (ImGuiCol.TitleBgActive, Dark),
            (ImGuiCol.TitleBgCollapsed, Dark),
            (ImGuiCol.MenuBarBg, Panel),
            (ImGuiCol.ScrollbarBg, Vector4.Zero),
            (ImGuiCol.ScrollbarGrab, EdgeStrong),
            (ImGuiCol.ScrollbarGrabHovered, Faint),
            (ImGuiCol.ScrollbarGrabActive, Muted),
            (ImGuiCol.CheckMark, Accent.Main),
            (ImGuiCol.SliderGrab, Accent.Main),
            (ImGuiCol.SliderGrabActive, Accent.Bright),
            (ImGuiCol.Button, Control),
            (ImGuiCol.ButtonHovered, ControlHover),
            (ImGuiCol.ButtonActive, ControlActive),
            (ImGuiCol.Header, AccentSoft),
            (ImGuiCol.HeaderHovered, PanelHover),
            (ImGuiCol.HeaderActive, PanelActive),
            (ImGuiCol.Tab, Vector4.Zero),
            (ImGuiCol.TabHovered, PanelHover),
            (ImGuiCol.TabActive, AccentSoft),
            (ImGuiCol.TabUnfocused, Vector4.Zero),
            (ImGuiCol.TabUnfocusedActive, AccentSoft),
            (ImGuiCol.Separator, Edge),
            (ImGuiCol.SeparatorHovered, EdgeStrong),
            (ImGuiCol.SeparatorActive, Accent.Main),
            (ImGuiCol.ResizeGrip, EdgeStrong),
            (ImGuiCol.ResizeGripHovered, Faint),
            (ImGuiCol.ResizeGripActive, Accent.Main),
            (ImGuiCol.PlotLines, Accent.Main),
            (ImGuiCol.PlotLinesHovered, Accent.Bright),
            (ImGuiCol.PlotHistogram, Accent.Main),
            (ImGuiCol.PlotHistogramHovered, Accent.Bright),
            (ImGuiCol.TableHeaderBg, Panel),
            (ImGuiCol.TableBorderStrong, EdgeStrong),
            (ImGuiCol.TableBorderLight, Edge),
            (ImGuiCol.TableRowBg, Vector4.Zero),
            (ImGuiCol.TableRowBgAlt, Panel with { W = 0.45f }),
            (ImGuiCol.TextSelectedBg, Accent.Main with { W = 0.35f }),
            (ImGuiCol.DragDropTarget, Accent.Bright),
            (ImGuiCol.ModalWindowDimBg, Dark with { W = 0.60f }),
        ]);

    private static Vector4 Rgb(byte r, byte g, byte b) => new(r / 255f, g / 255f, b / 255f, 1f);
}
