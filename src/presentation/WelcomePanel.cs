using Application;
using ImGuiNET;

namespace Presentation;

internal sealed class WelcomePanel(CountClick countClick, StyleSelector styleSelector, MessageBoard board)
{
    private const float MessageWidth = 480f;

    private int clickCount;
    private bool isDemoVisible;

    public bool IsCloseRequested { get; private set; }

    public void Draw()
    {
        if (ImGui.Begin("Welcome", ImGuiWindowFlags.AlwaysAutoResize))
        {
            DrawContent();
        }

        ImGui.End();

        if (isDemoVisible)
        {
            ImGui.ShowDemoWindow(ref isDemoVisible);
        }
    }

    private void DrawContent()
    {
        ImGui.Text("Your application is running.");
        if (ImGui.Button("Click me"))
        {
            clickCount = countClick.Execute();
        }

        ImGui.SameLine();
        ImGui.Text($"Clicks: {clickCount}");
        ImGui.Checkbox("Show demo", ref isDemoVisible);
        styleSelector.Draw();
        if (ImGui.Button("Close"))
        {
            IsCloseRequested = true;
        }

        DrawMessages();
    }

    private void DrawMessages()
    {
        ImGui.PushTextWrapPos(ImGui.GetCursorPosX() + MessageWidth);
        foreach (string message in board.Messages)
        {
            ImGui.Separator();
            // Unformatted: a path or a reason may hold a percent sign.
            ImGui.TextUnformatted(message);
        }

        ImGui.PopTextWrapPos();
    }
}
