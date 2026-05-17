namespace ControllerFix.Core.Devices;

public sealed record DriverInstallStatus(
    bool IsViGEmInstalled,
    bool IsHidHideInstalled,
    string ViGEmMessage,
    string HidHideMessage)
{
    public bool IsReady => IsViGEmInstalled && IsHidHideInstalled;
}
