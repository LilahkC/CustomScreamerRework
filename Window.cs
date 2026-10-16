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