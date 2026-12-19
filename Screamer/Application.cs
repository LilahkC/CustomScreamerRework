using System.Diagnostics;
using CustomScreamerRework.Screamer.MediaPlayer;
using CustomScreamerRework.Screamer.Tray;
using CustomScreamerRework.Screamer.Utils;
using CustomScreamerRework.Utils;
using SDL3;

namespace CustomScreamerRework.Screamer;

public class Application
{
    public static Application Instance { get; private set; }

    public Window? SettingsWindow;
    private const string SettingsWindowTitle = "CustomScreamerReworked Settings";
    private const int SettingsBaseWindowWidth = 1280;
    private const int SettingsBaseWindowHeight = 720;

    public Window? PlayWindow;

    public readonly ImageLibrary ImageManager;
    public readonly SoundLibrary SoundManager;

    public ImGuiScreamer? ImGuiRenderer;
    private TrayMenu tray;

    public bool Running { get; private set; }

    public nint mixer;

    private bool playWindowRequested;
    private bool settingsWindowRequested;

    public Application()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        Console.WriteLine($"Initializing {nameof(Application)}...");

        if (Instance != null)
            throw new InvalidOperationException($"There should be only one {nameof(Application)} instance.");

        Instance = this;
        Console.WriteLine($"Starting {nameof(Application)} instance...");

        if (!SDL.Init(SDL.InitFlags.Video | SDL.InitFlags.Audio))
            throw new InvalidOperationException($"SDL.Init failed: {SDL.GetError()}");

        tray = new();
        TrayMenu.ShowSettingsWindow += (_, _) => RequestSettingsWindow();

        Mixer.Init();
        mixer = Mixer.CreateMixerDevice(SDL.AudioDeviceDefaultPlayback, nint.Zero);

        SoundManager = new(Folders.UserSelectedFolder, mixer);
        ImageManager = new(Folders.UserSelectedFolder);

        CreateSettingsWindow(SettingsWindowTitle, SettingsBaseWindowWidth, SettingsBaseWindowHeight);

        Console.WriteLine($"{nameof(Application)} initialization complete. Took {stopwatch.ElapsedMilliseconds}ms");
    }

    public void Update()
    {
        ImGuiRenderer!.Update();
    }

    public void Run()
    {
        Running = true;

        while (Running)
        {
            if (SettingsWindow != null)
            {
                SettingsWindow.PollEvents();
                Update();
                Render();
            }
            else
            {
                PlayWindow?.PollEvents();
            }

            if (playWindowRequested)
            {
                playWindowRequested = false;
                CreatePlayWindow();
            }

            if (settingsWindowRequested)
            {
                settingsWindowRequested = false;
                OpenSettingsWindow();
            }

            SDL.Delay(16);
        }

        DestroySettingsWindow();
        DestroyPlayWindow();

        ImageManager.Dispose();
        SoundManager.Dispose();

        Mixer.DestroyMixer(mixer);
        Mixer.Quit();

        SDL.Quit();
    }

    public void Render()
    {
        SDL.SetRenderDrawColor(SettingsWindow!.Renderer, 30, 30, 30, 255);
        SDL.RenderClear(SettingsWindow.Renderer);

        ImGuiRenderer!.Render();

        SDL.RenderPresent(SettingsWindow.Renderer);
    }

    public void RequestPlayWindow() => playWindowRequested = true;
    public void RequestSettingsWindow() => settingsWindowRequested = true;

    public void CreatePlayWindow()
    {
        if (SettingsWindow != null)
            DestroySettingsWindow();

        SDL.GetDisplayBounds(SDL.GetPrimaryDisplay(), out SDL.Rect displayBounds);
        PlayWindow = new("CustomScreamerReworked", displayBounds.W, displayBounds.H, false);

        PlayWindow.ShowWindow = false;
        PlayWindow.AlwaysOnTop = true;
        PlayWindow.Borderless = true;
        PlayWindow.Focusable = false;

        PlayWindow.CloseRequested += (_, _) => Running = false;

        //PlayWindow.ShowWindow = true;
    }

    public void DestroyPlayWindow()
    {
        PlayWindow?.Dispose();
        PlayWindow = null;
    }

    public void OpenSettingsWindow()
    {
        if (SettingsWindow != null)
        {
            if (SDL.GetWindowFlags(SettingsWindow.Handle).HasFlag(SDL.WindowFlags.Minimized))
                SDL.RestoreWindow(SettingsWindow.Handle);

            SDL.RaiseWindow(SettingsWindow.Handle);
            return;
        }

        DestroyPlayWindow();
        CreateSettingsWindow(SettingsWindowTitle, SettingsBaseWindowWidth, SettingsBaseWindowHeight);
    }

    private void Event(string path)
    {
        Folders.SetUserFolder(path);

        if(ImageManager.LoadFromFolder(path) && SoundManager.LoadFromFolder(path))
            ImGuiScreamer.ShowConfirmation(ImGuiScreamer.Section.Application, $"Successfully loaded folder: {Folders.GetFolderName(path, false)}", Color.Green);

        ImGuiScreamer.ShowConfirmation(ImGuiScreamer.Section.Application, $"Error loading folder: {Folders.GetFolderName(path, false)}", Color.Red);
    }

    public void CreateSettingsWindow(string title, int windowWidth, int windowHeight)
    {
        SettingsWindow = new(title, windowWidth, windowHeight);

        SDL.GetDisplayBounds(SDL.GetPrimaryDisplay(), out SDL.Rect displayBounds);

        SettingsWindow.Width = displayBounds.W / 2;
        SettingsWindow.Height = displayBounds.H / 2;

        SettingsWindow.FileDrop += (_, args) =>
        {
            Event(args);
        };

        SettingsWindow.FolderSelected += (_, path) =>
        {
            Event(path);
        };

        SettingsWindow.FolderDialogCanceled += (_, _) =>
        {
            ImGuiScreamer.ShowConfirmation(ImGuiScreamer.Section.Application, "Folder not selected", Color.Red);
        };

        SettingsWindow.ExposedDuringResize += (_, _) =>
        {
            if (RuntimeInfo.IsLinux)
                return;

            Update();
            Render();
        };

        SettingsWindow.CloseRequested += (_, _) => Running = false;
        SettingsWindow.EventReceived += e => ImGuiRenderer!.ProcessEvent(e);

        ImGuiRenderer = new(SettingsWindow.Handle, SettingsWindow.Renderer);
        ImGuiRenderer.OpenFolderDialogRequested += (_, _) => SettingsWindow.OpenFolderDialog();
        ImGuiRenderer.OpenPlayWindowRequested += (_, _) => RequestPlayWindow();

        Update();
        Render();
        SettingsWindow.ShowWindow = true;
    }

    public void DestroySettingsWindow()
    {
        ImGuiRenderer?.Dispose();
        ImGuiRenderer = null;

        SettingsWindow?.Dispose();
        SettingsWindow = null;
    }
}
