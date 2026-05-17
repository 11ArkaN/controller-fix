using ControllerFix_App.Services;
using Microsoft.UI.Xaml;

namespace ControllerFix_App;

public partial class App : Application
{
    private Window? _window;

    public static ControllerAppService Services { get; } = new();

    public App()
    {
        UnhandledException += (_, args) => StartupCrashLogger.Write("Application.UnhandledException", args.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception)
            {
                StartupCrashLogger.Write("AppDomain.UnhandledException", exception);
            }
        };
        TaskScheduler.UnobservedTaskException += (_, args) => StartupCrashLogger.Write("TaskScheduler.UnobservedTaskException", args.Exception);

        InitializeComponent();
    }

    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        try
        {
            _window = new MainWindow();
            _window.Activate();
        }
        catch (Exception ex)
        {
            StartupCrashLogger.Write("App.OnLaunched", ex);
            throw;
        }
    }
}
