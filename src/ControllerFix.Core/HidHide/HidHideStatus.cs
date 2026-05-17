namespace ControllerFix.Core.HidHide;

public sealed record HidHideStatus(
    bool IsInstalled,
    bool IsOperational,
    bool IsActive,
    Version? DriverVersion,
    string Message)
{
    public static HidHideStatus Unavailable(string message) => new(false, false, false, null, message);
}
