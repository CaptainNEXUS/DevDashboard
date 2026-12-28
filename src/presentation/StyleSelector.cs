using Application;
using ImGuiNET;

namespace Presentation;

internal sealed class StyleSelector(StyleSelection selection)
{
    private StyleSheet? styleSheet;

    public void Start()
    {
        styleSheet = new StyleSheet();
        Apply(selection.Start());
    }

    public void Draw()
    {
        string preview = Path.GetFileNameWithoutExtension(selection.CurrentFile) ?? string.Empty;
        if (!ImGui.BeginCombo("Style", preview))
        {
            return;
        }

        foreach (string file in selection.Files)
        {
            // The part after "##" is not shown: it keeps the identifier of each option apart.
            if (ImGui.Selectable($"{Path.GetFileNameWithoutExtension(file)}##{file}", file == selection.CurrentFile))
            {
                Apply(selection.Select(file));
            }
        }

        ImGui.EndCombo();
    }

    private void Apply(StyleSettings? settings)
    {
        if (settings is not null)
        {
            styleSheet!.Apply(settings);
        }
    }
}
