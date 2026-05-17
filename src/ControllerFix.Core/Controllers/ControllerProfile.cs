namespace ControllerFix.Core.Controllers;

public sealed record ControllerProfile(string Id, string Name, DeadzoneSettings Deadzone)
{
    public static ControllerProfile Default { get; } = new("default", "Domyslny", DeadzoneSettings.Default);
}
