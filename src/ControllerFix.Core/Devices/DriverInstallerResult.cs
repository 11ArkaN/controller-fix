namespace ControllerFix.Core.Devices;

public sealed record DriverInstallerResult(string Name, string InstallerPath, int? ExitCode);
