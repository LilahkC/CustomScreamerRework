using System.Numerics;
using System.Runtime.InteropServices;
using SDL3;

namespace CustomScreamerRework;

public sealed class Window : IDisposable
{
    public IntPtr Handle { get; private set; }

    public event EventHandler? ClientSizeChanged;
    public event EventHandler<string>? FileDrop;
    public event EventHandler? CloseRequested;

    public Window(string title, int width, int height, bool resizable = true)
    {
        SDL.WindowFlags flags = 0;
        if (resizable)
            flags |= SDL.WindowFlags.Resizable;

        Handle = SDL.CreateWindow(title, width, height, flags);

        if (Handle == IntPtr.Zero)
            throw new InvalidOperationException($"SDL.CreateWindow failed: {SDL.GetError()}");
    }

    public string? Title
    {
        set
        {
            if (!SDL.SetWindowTitle(Handle, value ?? string.Empty))
                throw new InvalidOperationException($"SDL.SetWindowTitle failed: {SDL.GetError()}");
        }
    }

    public bool AllowUserResizing
    {
        set => SDL.SetWindowResizable(Handle, value);
    }

    public bool SetBordered
    {
        set => SDL.SetWindowBordered(Handle, value);
    }

    public bool SetFullscreen
    {
        set
        {
            if(RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                SDL.SetWindowFullscreenMode(Handle, nint.Zero);
                
            SDL.SetWindowFullscreen(Handle, value);
        }
    }
    
    public bool AlwaysOnTop
    {
        set => SDL.SetWindowAlwaysOnTop(Handle, value);
    }

    public bool ShowWindow
    {
        set => _ = value ? SDL.ShowWindow(Handle) : SDL.HideWindow(Handle);
    }

    public int Width
    {
        get
        {
            SDL.GetWindowSize(Handle, out int w, out _);
            return w;
        }
        
        set => SDL.SetWindowSize(Handle, value, Height);
    }

    public int Height
    {
        get
        {
            SDL.GetWindowSize(Handle, out _, out int h);
            return h;
        }
        
        set => SDL.SetWindowSize(Handle, Width, value);
    }

    public Vector2 WindowSize
    {
        get
        {
            SDL.GetWindowSize(Handle, out int w, out int h);
            return new(w, h);
        }
        
        set => SDL.SetWindowSize(Handle, (int)value.X, (int)value.Y);
    }

    public void PollEvents()
    {
        while (SDL.PollEvent(out SDL.Event e))
        {
            switch ((SDL.EventType) e.Type)
            {
                case SDL.EventType.Quit:
                case SDL.EventType.WindowCloseRequested:
                    CloseRequested?.Invoke(this, EventArgs.Empty);
                    break;

                case SDL.EventType.WindowResized:
                    ClientSizeChanged?.Invoke(this, EventArgs.Empty);
                    break;

                case SDL.EventType.DropFile:
                    string? path = Marshal.PtrToStringUTF8(e.Drop.Data);
                    if (path != null)
                        FileDrop?.Invoke(this, path);
                    break;
            }
        }
    }

    public void Dispose()
    {
        if (Handle == IntPtr.Zero)
            return;
        
        SDL.DestroyWindow(Handle);
        Handle = IntPtr.Zero;
    }
}