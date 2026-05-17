namespace ControllerFix.Core.Storage;

public sealed class AppDataPaths
{
    public AppDataPaths(string baseDirectory)
    {
        BaseDirectory = baseDirectory;
        LogsDirectory = Path.Combine(baseDirectory, "logs");
        SessionPath = Path.Combine(baseDirectory, "active-session.json");
        LogPath = Path.Combine(LogsDirectory, "controllerfix.log");
    }

    public string BaseDirectory { get; }

    public string LogsDirectory { get; }

    public string SessionPath { get; }

    public string LogPath { get; }
}
