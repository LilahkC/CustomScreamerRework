using System.Diagnostics;
using CustomScreamerRework;
using SDL3;

public class Application
{
    public static Application Instance { get; private set; }
    private Window Window;

    private const string WindowTitle = "CustomScreamerReworked Settings";
    private const int BaseWindowWidth = 1280;
    private const int BaseWindowHeight = 720;

    public ImGuiRenderer ImGuiRenderer;

    private bool running = true;

    public int Fps { get; private set; }
    public long Memory { get; private set; }

    public Application()
    {
        if (Instance != null)
            throw new InvalidOperationException($"There should be only one {nameof(Application)} instance.");
        
        Instance = this;
        
        if (!SDL.Init(SDL.InitFlags.Video))
            throw new InvalidOperationException($"SDL.Init failed: {SDL.GetError()}");

        Console.WriteLine($"Starting {nameof(Application)} instance...");

        Window = new(WindowTitle, BaseWindowWidth, BaseWindowHeight);
        Window.CloseRequested += (_, _) => running = false;
    }
    
    public void Initialize()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        Console.WriteLine($"Initializing {nameof(Application)}...");

        ImGuiRenderer = new(this);

        Window.AllowUserResizing = true;
        Window.Title = WindowTitle;

        Console.WriteLine($"{nameof(Application)} initialization complete. Took {stopwatch.ElapsedMilliseconds}ms");
    }

    public void Run()
    {
        Initialize();

        while (running)
        {
            Window.PollEvents();
            SDL.Delay(16);
        }

        Window.Dispose();
        SDL.Quit();
    }
}
