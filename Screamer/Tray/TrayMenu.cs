using System.Reflection;
using SDL3;

namespace CustomScreamerRework.Screamer.Tray;

public class TrayMenu : IDisposable
{
    public nint Tray { get; private set; }

    private static readonly SDL.TrayCallback BootCallback = LaunchOnBoot.SetStartup;
    public static event EventHandler? ShowSettingsWindow;
    private static readonly SDL.TrayCallback SettingsCallback = ShowSettings;

    private static readonly SDL.TrayCallback QuitCallback = OnQuit;
    
    public TrayMenu()
    {
        using Stream content = Assembly.GetExecutingAssembly().GetManifestResourceStream("CustomScreamerRework.Icon.sssdfg.png")!;
        using SDL.IOStreamOwner stream = SDL.IOFromStream(content);
        nint image = Image.LoadPNGIO(stream.Handle);
        
        Tray = SDL.CreateTray(image, "CustomScreamerRework");
        if (Tray == nint.Zero)
            throw new InvalidOperationException($"SDL.CreateTray failed: {SDL.GetError()}");

        nint menu = SDL.CreateTrayMenu(Tray);
        if (menu == nint.Zero)
            throw new InvalidOperationException($"SDL.CreateTrayMenu failed: {SDL.GetError()}");

        nint settings = SDL.InsertTrayEntryAt(menu, -1, "Show Settings", SDL.TrayEntryFlags.Button);
        if (settings == nint.Zero)
            throw new InvalidOperationException($"InsertTrayEntryAt failed: {SDL.GetError()}");
        SDL.SetTrayEntryCallback(settings, SettingsCallback, nint.Zero);

        nint boot = SDL.InsertTrayEntryAt(menu, -1, "Launch at boot", SDL.TrayEntryFlags.CheckBox);
        if (boot == nint.Zero)
            throw new InvalidOperationException($"InsertTrayEntryAt failed: {SDL.GetError()}");
        SDL.SetTrayEntryChecked(boot, LaunchOnBoot.IsOpenOnBootEnabled());
        SDL.SetTrayEntryCallback(boot, BootCallback, nint.Zero);

        nint quit = SDL.InsertTrayEntryAt(menu, -1, "Quit", SDL.TrayEntryFlags.Button);
        if (quit == nint.Zero)
            throw new InvalidOperationException($"InsertTrayEntryAt failed: {SDL.GetError()}");
        SDL.SetTrayEntryCallback(quit, QuitCallback, nint.Zero);
    }

    private static void ShowSettings(nint userdata, nint entry)
    {
        ShowSettingsWindow?.Invoke(null, EventArgs.Empty);
    }

    private static void OnQuit(nint userdata, nint entry)
    {
        SDL.Event quit = new() { Type = (uint)SDL.EventType.Quit };
        SDL.PushEvent(ref quit);
        SDL.LogInfo(SDL.LogCategory.Application, "User pressed Quit in System Tray");
    }

    ~TrayMenu() => Dispose();

    public void Dispose()
    {
        if (Tray == nint.Zero)
            return;

        SDL.DestroyTray(Tray);
        Tray = nint.Zero;

        GC.SuppressFinalize(this);
    }
}
