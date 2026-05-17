namespace ControllerFix.Core.Profiles;

public sealed record AppSettings(
    string ActiveProfileId,
    int LastXInputSlot,
    string? LastHidHideInstanceId)
{
    public string? UiLanguage { get; init; }

    public static AppSettings Default { get; } = new("default", 0, null);
}
