namespace ControllerFix.Core.Storage;

public sealed class SimpleFileLogger
{
    private readonly string _path;

    public SimpleFileLogger(string path)
    {
        _path = path;
    }

    public void Info(string message) => Write("INFO", message);

    public void Error(string message, Exception? exception = null)
    {
        Write("ERR", exception is null ? message : $"{message} {exception}");
    }

    private void Write(string level, string message)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        File.AppendAllText(_path, $"{DateTimeOffset.Now:O} [{level}] {message}{Environment.NewLine}");
    }
}
