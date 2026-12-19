using SDL3;

namespace CustomScreamerRework.Screamer.MediaPlayer;

public class ImageLibrary : MediaLibrary
{
    protected override string[] SupportedExtensions { get; } = [".jpg", ".jpeg", ".png", ".svg"];

    public ImageLibrary(string folderPath)
    {
        LoadFromFolder(folderPath);
    }

    ~ImageLibrary() => Dispose();

    protected override IntPtr LoadFile(string path)
    {
        return Image.Load(path);
    }

    protected override void FreeFile(IntPtr handle)
    {
        SDL.DestroySurface(handle);
    }
}
