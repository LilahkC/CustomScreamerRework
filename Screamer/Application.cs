using System.Diagnostics;
using CustomScreamerRework.Screamer.Tray;
using CustomScreamerRework.Screamer.Utils;
using CustomScreamerRework.Utils;
using ImGuiNET;
using SDL3;

namespace CustomScreamerRework.Screamer;

public class Application
{
    public static Application Instance { get; private set; }
    
    public readonly Window SettingsWindow;
    
    private const string SettingsWindowTitle = "CustomScreamerReworked Settings";
    private const int SettingsBaseWindowWidth = 1280;
    private const int SettingsBaseWindowHeight = 720;

    public readonly ImGuiScreamer ImGuiRenderer;
    private TrayMenu tray;
    
    public bool Running { get; private set; }

    public Application()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        Console.WriteLine($"Initializing {nameof(Application)}...");

        if (Instance != null)
            throw new InvalidOperationException($"There should be only one {nameof(Application)} instance.");
        
        Instance = this;
        Console.WriteLine($"Starting {nameof(Application)} instance...");
        
        if (!SDL.Init(SDL.InitFlags.Video))
            throw new InvalidOperationException($"SDL.Init failed: {SDL.GetError()}");
        
        tray = new();
        
        SettingsWindow = new(SettingsWindowTitle, SettingsBaseWindowWidth, SettingsBaseWindowHeight);
        SettingsWindow.FileDrop += (_, args) => Folders.SetUserFolder(args);
        SettingsWindow.CloseRequested += (_, _) => Running = false;
        SettingsWindow.ExposedDuringResize += (_, _) => 
        {
            if (RuntimeInfo.IsLinux)
                return;
            
            Update();
            Render();
        };
        
        IntPtr context = ImGui.CreateContext();
        ImGui.SetCurrentContext(context);
        
        ImGuiRenderer = new(SettingsWindow.Handle, SettingsWindow.Renderer);
        SettingsWindow.EventReceived += e => ImGuiRenderer.ProcessEvent(e);
        ImGuiRenderer.OpenFolderDialogRequested += (_, _) => SettingsWindow.OpenFolderDialog();
        
        Console.WriteLine($"{nameof(Application)} initialization complete. Took {stopwatch.ElapsedMilliseconds}ms");
    }

    public void Update()
    {
        ImGuiRenderer.Update();
    }

    public void Run()
    {
        Running = true;

        while (Running)
        {
            SettingsWindow.PollEvents();
            Update();
            Render();
            SDL.Delay(16);
        }

        ImGuiRenderer.Dispose();
        SettingsWindow.Dispose();
        SDL.Quit();
    }
    
    public void Render()
    {
        SDL.SetRenderDrawColor(SettingsWindow.Renderer, 30, 30, 30, 255);
        SDL.RenderClear(SettingsWindow.Renderer);

        ImGuiRenderer.Render();

        SDL.RenderPresent(SettingsWindow.Renderer);
    }
}