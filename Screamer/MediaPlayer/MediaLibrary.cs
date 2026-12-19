using CustomScreamerRework.Screamer.Utils;
using SDL3;

namespace CustomScreamerRework.Screamer.MediaPlayer;

public abstract class MediaLibrary : IDisposable
{
    protected abstract string[] SupportedExtensions { get; }

    private readonly Dictionary<string, nint> media = new();
    public IReadOnlyDictionary<string, nint> Media => media;

    public bool LoadFromFolder(string folderPath)
    {
        if (!Directory.Exists(folderPath))
        {
            Console.WriteLine($"Folder not found: '{folderPath}'");
            return false;
        }

        FreeMediaList();

        string[] files = Folders.GetSubFiles(folderPath);
        Console.WriteLine($"Loading {GetType().Name} from '{folderPath}' ({files.Length} files found)");

        foreach (string file in files)
        {
            string fileName = Path.GetFileName(file);

            if (!SupportedExtensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
                continue;

            nint handle = LoadFile(file);

            if (handle == nint.Zero)
            {
                Console.WriteLine($"Failed to load {fileName}: {SDL.GetError()}");
                continue;
            }

            media.Add(Path.GetRelativePath(folderPath, file), handle);
            Console.WriteLine($"Loaded: {fileName}");
        }

        return true;
    }

    protected abstract nint LoadFile(string path);

    protected abstract void FreeFile(nint handle);

    protected void FreeMediaList()
    {
        foreach ((string path, nint handle) in media)
        {
            FreeFile(handle);
            Console.WriteLine($"Unloaded : {path}");
        }

        media.Clear();
    }

    public void Dispose()
    {
        FreeMediaList();
        GC.SuppressFinalize(this);
    }
}
