namespace ControllerFix_App.Services;

public static class StartupCrashLogger
{
    public static void Write(string scope, Exception exception)
    {
        try
        {
            string directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ControllerFix",
                "logs");
            Directory.CreateDirectory(directory);
            File.AppendAllText(
                Path.Combine(directory, "startup-crash.log"),
                $"{DateTimeOffset.Now:O} [{scope}] {exception}{Environment.NewLine}");
        }
        catch
        {
            try
            {
                File.AppendAllText(
                    Path.Combine(AppContext.BaseDirectory, "startup-crash.log"),
                    $"{DateTimeOffset.Now:O} [{scope}] {exception}{Environment.NewLine}");
            }
            catch
            {
            }
        }
    }
}
