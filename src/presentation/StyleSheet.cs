using System.Numerics;
using Application;
using ImGuiNET;

namespace Presentation;

/// <summary>Puts a style on ImGui. Create it once ImGui is running, to keep its default roundings.</summary>
internal sealed class StyleSheet
{
    private readonly float defaultWindowRounding = ImGui.GetStyle().WindowRounding;
    private readonly float defaultFrameRounding = ImGui.GetStyle().FrameRounding;

    public static IReadOnlyList<string> ColorNames { get; } =
        [.. Enum.GetValues<ImGuiCol>().Where(color => color != ImGuiCol.COUNT).Select(color => color.ToString())];

    // It starts from ImGui's dark style each time, so nothing is left over from the style before.
    public void Apply(StyleSettings settings)
    {
        ImGui.StyleColorsDark();
        ImGuiStylePtr style = ImGui.GetStyle();
        style.WindowRounding = settings.WindowRounding ?? defaultWindowRounding;
        style.FrameRounding = settings.FrameRounding ?? defaultFrameRounding;
        foreach ((string name, StyleColor color) in settings.Colors)
        {
            style.Colors[(int)Enum.Parse<ImGuiCol>(name)] =
                new Vector4(color.Red, color.Green, color.Blue, color.Alpha) / byte.MaxValue;
        }
    }
}
