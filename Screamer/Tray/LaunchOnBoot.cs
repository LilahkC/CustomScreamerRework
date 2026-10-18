using System.Reflection;
using System.Runtime.Versioning;
using Microsoft.Win32;
using SDL3;

namespace CustomScreamerRework.Screamer.Tray;

public static class LaunchOnBoot
{
    private const string RunKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

    private static readonly string AppName = Assembly.GetExecutingAssembly().GetName().Name ?? "CustomScreamerRework";

    private static string AppPath => Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, AppName);

    private static string LinuxDesktopFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "autostart", $"{AppName}.desktop");

    public static void SetStartup(nint userdata, nint entry) => SetStartup(SDL.GetTrayEntryChecked(entry));

    public static void SetStartup(bool enable)
    {
        if (OperatingSystem.IsWindows())
            SetStartupWindows(enable);
        else if (OperatingSystem.IsLinux())
            SetStartupLinux(enable);
    }

    public static bool IsOpenOnBootEnabled()
    {
        if (OperatingSystem.IsWindows())
        {
            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath);
            return key?.GetValue(AppName) is not null;
        }

        return OperatingSystem.IsLinux() && File.Exists(LinuxDesktopFile);
    }

    [SupportedOSPlatform("windows")]
    private static void SetStartupWindows(bool enable)
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
        if (key is null)
            return;

        if (enable)
            key.SetValue(AppName, $"\"{AppPath}\"");
        else
            key.DeleteValue(AppName, throwOnMissingValue: false);
    }

    [SupportedOSPlatform("linux")]
    private static void SetStartupLinux(bool enable)
    {
        string file = LinuxDesktopFile;

        if (!enable)
        {
            if (File.Exists(file))
                File.Delete(file);
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, $"""
            [Desktop Entry]
            Type=Application
            Name={AppName}
            Exec="{AppPath}"
            X-GNOME-Autostart-enabled=true
            """);
    }
}
