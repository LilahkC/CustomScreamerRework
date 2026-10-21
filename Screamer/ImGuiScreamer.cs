using System.Diagnostics;
using System.Numerics;
using ImGuiNET;
using SDL3;
using SDL3ImGui;

namespace CustomScreamerRework.Screamer;

public class ImGuiScreamer : IDisposable
{
    public readonly ImGuiSDL3 Platform;
    public readonly ImGuiSDL3Renderer Renderer;

    public enum Section { Application, Twitch }
    
    private struct Confirmation
    {
        public string Text;
        public Vector4 Color;
        public double HideTime;
    }

    private static readonly Dictionary<Section, Confirmation> Confirmations = new();
    
    public void ProcessEvent(SDL.Event e) => Platform.ProcessEvent(e);
    public event EventHandler? OpenFolderDialogRequested;
    public event EventHandler? OpenPlayWindowRequested;

    ~ImGuiScreamer() => Dispose();
    
    public ImGuiScreamer(nint sdlWindowHandle, nint sdlRenderer)
    {
        IntPtr context = ImGui.CreateContext();
        ImGui.SetCurrentContext(context);

        Platform = new(sdlWindowHandle, sdlRenderer);
        Renderer = new(sdlRenderer);
    }
    
    public void Dispose()
    {
        Renderer.Dispose();
        Platform.Dispose();
        ImGui.DestroyContext();
        GC.SuppressFinalize(this);
    }

    public void Update()
    {
        Platform.NewFrame();
        Renderer.NewFrame();
        ImGui.NewFrame();
        
        ImGuiViewportPtr viewport = ImGui.GetMainViewport();
        ImGui.SetNextWindowPos(viewport.WorkPos);
        ImGui.SetNextWindowSize(viewport.WorkSize);

        const ImGuiWindowFlags Flags = ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoMove;

        if (ImGui.Begin("ImGUI", Flags))
        {
            if (ImGui.Button("Play"))
            {
                OpenPlayWindowRequested?.Invoke(this, EventArgs.Empty);
            }

            ImGui.NewLine();
            if (ImGui.Button("Choose Screamer Folder"))
                OpenFolderDialogRequested?.Invoke(this, EventArgs.Empty);

            DrawConfirmation(Section.Application);
            
            ImGui.NewLine();
            if (ImGui.Button("Quit"))
                Quit();
        }
        
        ImGui.End();
    }
    
    public void Render()
    {
        ImGui.Render();
        Renderer.RenderDrawData(ImGui.GetDrawData());
    }
    
    private static void Quit()
    {
        SDL.Event quit = new() { Type = (uint)SDL.EventType.Quit };
        SDL.PushEvent(ref quit);
        SDL.LogInfo(SDL.LogCategory.Application, "User pressed Quit in ImGui Window");
    }

    public static void ShowConfirmation(Section section, string text, Vector4 color, double duration = 5)
    {
        Confirmations[section] = new()
        {
            Text = text,
            Color = color,
            HideTime = ImGui.GetTime() + duration
        };
    }

    private static void DrawConfirmation(Section section)
    {
        if (!Confirmations.TryGetValue(section, out Confirmation c) || ImGui.GetTime() >= c.HideTime)
            return;

        ImGui.PushStyleColor(ImGuiCol.Text, c.Color);
        ImGui.TextWrapped(c.Text);
        ImGui.PopStyleColor();
    }
}
