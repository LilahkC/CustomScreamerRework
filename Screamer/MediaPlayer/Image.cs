using CustomScreamerRework.Screamer.Utils;
using SDL3;

namespace CustomScreamerRework.Screamer.MediaPlayer;

public sealed class ImageLibrary : IDisposable
{
    private static readonly string[] SupportedExtensions = [".jpg", ".jpeg", ".png", "svg"];

    public Dictionary<string, nint> Images = new();

public ImageLibrary(string folderPath) => LoadImagesFromFolder(folderPath);

    public void LoadImagesFromFolder(string folderPath)
    {
        if (!Directory.Exists(folderPath))
        {
            Console.WriteLine($"Folder not found: '{folderPath}'");
            return;
        }

        FreeImageList();

        string[] files = Folders.GetSubFiles(folderPath);
        Console.WriteLine($"Loading images from '{folderPath}' ({files.Length} files found)");

        foreach (string file in files)
        {
            string fileName = Path.GetFileName(file);
            if (!SupportedExtensions.Contains(Path.GetExtension(file)))
                continue;

            nint surface = Image.Load(file);

            if (surface == nint.Zero)
            {
                Console.WriteLine($"Failed to load {fileName}: {SDL.GetError()}");
                continue;
            }

            Images.Add(fileName, surface);
            Console.WriteLine($"Loaded: {fileName}");
        }
    }

    ~ImageLibrary() => Dispose();

    public void Dispose()
    {
        FreeImageList();
        GC.SuppressFinalize(this);
    }

    private void FreeImageList()
    {
        foreach ((string path, nint surface) in Images)
        {
            SDL.DestroySurface(surface);
            Console.WriteLine($"Unloaded: {path}");
        }

        Images.Clear();
    }
}
