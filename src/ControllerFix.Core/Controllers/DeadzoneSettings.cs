namespace ControllerFix.Core.Controllers;

public sealed record DeadzoneSettings(
    double LeftInner,
    double LeftOuter,
    double RightInner,
    double RightOuter,
    bool RadialMode)
{
    public bool CenterLockEnabled { get; init; } = true;

    public double LeftCenterLock { get; init; } = 0.28;

    public double RightCenterLock { get; init; } = 0.28;

    public double CenterUnlockMargin { get; init; } = 0.08;

    public static DeadzoneSettings Default { get; } = new(0.12, 0.02, 0.12, 0.02, true);

    public DeadzoneSettings Normalized() => new(
        ClampDeadzone(LeftInner),
        ClampDeadzone(LeftOuter),
        ClampDeadzone(RightInner),
        ClampDeadzone(RightOuter),
        RadialMode)
    {
        CenterLockEnabled = CenterLockEnabled,
        LeftCenterLock = ClampCenterLock(LeftCenterLock),
        RightCenterLock = ClampCenterLock(RightCenterLock),
        CenterUnlockMargin = Math.Clamp(CenterUnlockMargin, 0.02, 0.25)
    };

    private static double ClampDeadzone(double value) => Math.Clamp(value, 0, 0.95);

    private static double ClampCenterLock(double value) => Math.Clamp(value, 0.05, 0.65);
}
