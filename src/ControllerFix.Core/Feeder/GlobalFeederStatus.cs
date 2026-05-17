namespace ControllerFix.Core.Feeder;

public sealed record GlobalFeederStatus(bool IsRunning, string Message)
{
    public static GlobalFeederStatus Stopped { get; } = new(false, "Globalny fix wylaczony");
}
