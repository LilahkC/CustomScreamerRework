namespace CustomScreamerRework.Screamer.Utils;

public static class Folders
{
    private static readonly string BaseFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ListOfScreamers", "Screamer");
    public static string CurrentRandomFolder
    {
        get => field ?? BaseFolder;
        private set;
    }

    public static string UserSelectedFolder
    {
        get => field ?? BaseFolder;
        private set;
    }

    public static void SetUserFolder(string folder) => UserSelectedFolder = folder;
    private static bool MultipleSubFolders(string path) => Directory.GetDirectories(path).Length > 1;
    private static bool IsFolderEmpty(string path) => Directory.GetDirectories(path).Length == 0;
    private static string[] GetSubFolders(string path) => Directory.GetDirectories(path);
    private static string RandomFolder(string path) => Directory.GetDirectories(path)[Random.Next(GetSubFolders(path).Length)];
    public static void SetRandomFolder() => CurrentRandomFolder = RandomFolder(UserSelectedFolder);
    public static string GetFolderName(string path, bool lowercase) => lowercase ? new DirectoryInfo(path).Name.ToLower() : new DirectoryInfo(path).Name;

    private static readonly Random Random = new();

    public static string[] GetSubDirectories(string path)
    {
        string[] subDirectories = MultipleSubFolders(path) ? GetSubFolders(path) : [path];

        for(int i = 0; i < subDirectories.Length; i++)
            subDirectories[i] = GetFolderName(subDirectories[i], true);

        return subDirectories;
    }

    public static string GetSubDirectoriesText(string path)
    {
        string[] subDirectories = GetSubDirectories(path);
        string subDirectoriesText = string.Join(", !", subDirectories);

        return subDirectoriesText;
    }

    public static string[] GetSubFiles(string path)
    {
        if (File.Exists(path))
            return [path];

        EnumerationOptions options = new()
        {
            RecurseSubdirectories = true,
            MaxRecursionDepth = 3,
            IgnoreInaccessible = true
        };

        return Directory.GetFiles(path, "*", options);
    }
}
