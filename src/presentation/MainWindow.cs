using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.OpenGL.Extensions.ImGui;
using Silk.NET.Windowing;

namespace Presentation;

internal sealed class MainWindow
{
    private readonly IWindow window;
    private readonly WelcomePanel panel;
    private readonly StyleSelector styleSelector;
    private readonly PanelLayout panelLayout;
    private GL? gl;
    private IInputContext? input;
    private ImGuiController? controller;

    public MainWindow(WelcomePanel panel, StyleSelector styleSelector, PanelLayout panelLayout)
    {
        this.panel = panel;
        this.styleSelector = styleSelector;
        this.panelLayout = panelLayout;
        window = Window.Create(WindowOptions.Default with
        {
            Title = "ImGui application",
            Size = new Vector2D<int>(1280, 800),
        });
        window.Load += Load;
        window.Render += Render;
        window.FramebufferResize += size => gl?.Viewport(size);
        window.Closing += Release;
    }

    public void Run()
    {
        window.Run();
        window.Dispose();
    }

    private void Load()
    {
        gl = window.CreateOpenGL();
        input = window.CreateInput();
        controller = new ImGuiController(gl, window, input, PanelLayout.DisableImGuiFile);
        panelLayout.Restore();
        styleSelector.Start();
    }

    private void Render(double elapsedSeconds)
    {
        controller!.Update((float)elapsedSeconds);
        gl!.ClearColor(0.08f, 0.09f, 0.12f, 1f);
        gl.Clear(ClearBufferMask.ColorBufferBit);
        panel.Draw();
        controller.Render();
        panelLayout.SaveIfRequested();

        // Closing releases the controller, so it waits until the frame is drawn.
        if (panel.IsCloseRequested)
        {
            window.Close();
        }
    }

    private void Release()
    {
        panelLayout.Save();
        controller?.Dispose();
        input?.Dispose();
        gl?.Dispose();
    }
}
