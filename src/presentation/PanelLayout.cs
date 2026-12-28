using Application;
using ImGuiNET;

namespace Presentation;

/// <summary>Saves the panel positions itself: ImGui does not report a file it cannot write.</summary>
internal sealed class PanelLayout(SavedState savedState)
{
    // Without a file name ImGui neither reads nor writes: it only asks for the layout to be saved.
    public static unsafe void DisableImGuiFile() => ImGui.GetIO().NativePtr->IniFilename = null;

    public void Restore()
    {
        if (savedState.LoadPanelLayout() is { } layout)
        {
            ImGui.LoadIniSettingsFromMemory(layout);
        }
    }

    public void SaveIfRequested()
    {
        ImGuiIOPtr io = ImGui.GetIO();
        if (io.WantSaveIniSettings)
        {
            Save();
            io.WantSaveIniSettings = false;
        }
    }

    public void Save() => savedState.SavePanelLayout(ImGui.SaveIniSettingsToMemory());
}
