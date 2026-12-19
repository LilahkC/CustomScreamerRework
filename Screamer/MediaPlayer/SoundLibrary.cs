using SDL3;

namespace CustomScreamerRework.Screamer.MediaPlayer;

public class SoundLibrary : MediaLibrary
{
    protected override string[] SupportedExtensions { get; } = [".mp3", ".mp4", ".wav", ".flac", ".ogg", ".m4a"];

    private readonly nint mixerHandle;

    public SoundLibrary(string folderPath, nint mixer)
    {
        mixerHandle = mixer;

        LoadFromFolder(folderPath);
    }

    protected override IntPtr LoadFile(string path)
    {
        return Mixer.LoadAudio(mixerHandle, path, predecode: true);
    }

    protected override void FreeFile(IntPtr handle)
    {
        Mixer.DestroyAudio(handle);
    }
}
