using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;
using CustomScreamerRework.Screamer.Utils;
using SDL3;
using SDL3ImGui;
using Color = CustomScreamerRework.Screamer.Utils.Color;

namespace CustomScreamerRework.Screamer;

public sealed class Window : IDisposable
{
    public IntPtr Handle { get; private set; }
    public IntPtr Renderer { get; private set; }

    private readonly SDL.EventFilter eventWatch;

    private readonly SDL.DialogFileCallback callback;
    
    public event Action<SDL.Event>? EventReceived;
    
    public event EventHandler? ExposedDuringResize;
    public event EventHandler<string>? FileDrop;
    public event EventHandler? CloseRequested;
    
    public void OpenFolderDialog() => SDL.ShowOpenFolderDialog(callback, IntPtr.Zero, Handle, AppContext.BaseDirectory, false);
    
    ~Window() => Dispose();

    public Window(string title, int width, int height, bool resizable = true)
    {
        SDL.WindowFlags flags = 0;
        if (resizable)
            flags |= SDL.WindowFlags.Resizable;

        Handle = SDL.CreateWindow(title, width, height, flags);
        
        SDL.GetDisplayBounds(SDL.GetPrimaryDisplay(), out SDL.Rect displayBounds);
        
        Width = displayBounds.W / 2;
        Height = displayBounds.H / 2;
        SDL.SetWindowPosition(Handle, Width / 2, Height / 2);

        if (Handle == IntPtr.Zero)
            throw new InvalidOperationException($"SDL.CreateWindow failed: {SDL.GetError()}");
        
        Renderer = SDL.CreateRenderer(Handle, "");
        
        if (Renderer == IntPtr.Zero)
            throw new InvalidOperationException($"SDL.CreateRenderer failed: {SDL.GetError()}");
        
        SDL.SetRenderVSync(Renderer, 1);
        
        eventWatch = OnEventWatch;
        SDL.AddEventWatch(eventWatch, IntPtr.Zero);
        
        callback = DialogFileCallback;
    }
    
    public string? Title
    {
        get => SDL.GetWindowTitle(Handle);
        
        set
        {
            if (!SDL.SetWindowTitle(Handle, value ?? string.Empty))
                throw new InvalidOperationException($"SDL.SetWindowTitle failed: {SDL.GetError()}");
        }
    }

    public bool AllowUserResizing
    {
        get => (SDL.GetWindowFlags(Handle) & SDL.WindowFlags.Resizable) != 0;
        set => SDL.SetWindowResizable(Handle, value);
    }

    public bool Bordered
    {
        get => (SDL.GetWindowFlags(Handle) & SDL.WindowFlags.Borderless) == 0;
        set => SDL.SetWindowBordered(Handle, value);
    }

    public bool Fullscreen
    {
        get => (SDL.GetWindowFlags(Handle) & SDL.WindowFlags.Fullscreen) != 0;
        set
        {
            if(RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                SDL.SetWindowFullscreenMode(Handle, nint.Zero);
                
            SDL.SetWindowFullscreen(Handle, value);
        }
    }
    
    public bool AlwaysOnTop
    {
        get => (SDL.GetWindowFlags(Handle) & SDL.WindowFlags.AlwaysOnTop) != 0;
        set => SDL.SetWindowAlwaysOnTop(Handle, value);
    }

    public bool ShowWindow
    {
        get => (SDL.GetWindowFlags(Handle) & SDL.WindowFlags.Hidden) == 0;
        set => _ = value ? SDL.ShowWindow(Handle) : SDL.HideWindow(Handle);
    }

    public int Width
    {
        get => WindowSize.Width;
        set => SDL.SetWindowSize(Handle, value, Height);
    }

    public int Height
    {
        get => WindowSize.Height;
        set => SDL.SetWindowSize(Handle, Width, value);
    }

    public Size WindowSize
    {
        get
        {
            SDL.GetWindowSize(Handle, out int w, out int h);
            return new(w, h);
        }
        
        set => SDL.SetWindowSize(Handle, value.Width, value.Height);
    }

    public void PollEvents()
    {
        while (SDL.PollEvent(out SDL.Event e))
        {
            EventReceived?.Invoke(e);
            
            switch ((SDL.EventType) e.Type)
            {
                case SDL.EventType.Quit:
                case SDL.EventType.WindowCloseRequested:
                    CloseRequested?.Invoke(this, EventArgs.Empty);
                    break;
                
                case SDL.EventType.DropFile:
                    string? path = Marshal.PtrToStringUTF8(e.Drop.Data);
                    if (path != null)
                        FileDrop?.Invoke(this, path);
                    break;
            }
        }
    }
    
    private bool OnEventWatch(IntPtr userdata, ref SDL.Event e)
    {
        if ((SDL.EventType)e.Type == SDL.EventType.WindowExposed
            && e.Window.WindowID == SDL.GetWindowID(Handle))
        {
            ExposedDuringResize?.Invoke(this, EventArgs.Empty);
        }
        return true;
    }
    
    private static void DialogFileCallback(IntPtr userdata, IntPtr filelist, int filter)
    {
        if (filelist == IntPtr.Zero && filter == -1)
        {
            SDL.LogError(SDL.LogCategory.Application, $"SDL Error: {SDL.GetError()}");
        }

        string[] list = SDL.PointerToStringArray(filelist) ?? [];
        string confirmationText = "Folder not selected";
        Vector4 color = Color.Red;

        if (list.Length > 0)
        {
            Folders.SetUserFolder(list[0]);
            confirmationText = $"Successfully loaded folder: {Folders.GetFolderName(list[0], false)}";
            color =  Color.Green;
        }

        ImGuiScreamer.ShowConfirmation(ImGuiScreamer.Section.Application, confirmationText, color);
        SDL.LogInfo(SDL.LogCategory.Application, list.Length == 0 ? "Folder not selected" : $"Selected folder: {list[0]}");
    }

    public void Dispose()
    {
        if (Handle == IntPtr.Zero)
            return;
        
        SDL.RemoveEventWatch(eventWatch, IntPtr.Zero);
        SDL.DestroyRenderer(Renderer);
        Renderer = IntPtr.Zero;
        SDL.DestroyWindow(Handle);
        Handle = IntPtr.Zero;
        
        GC.SuppressFinalize(this);
    }
}