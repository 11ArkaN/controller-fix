namespace ControllerFix.Core.Controllers;

public sealed record ControllerSnapshot(
    bool IsConnected,
    IReadOnlySet<ControllerButton> Buttons,
    double LeftTrigger,
    double RightTrigger,
    Axis2 LeftStick,
    Axis2 RightStick,
    long PacketNumber,
    DateTimeOffset Timestamp)
{
    public static ControllerSnapshot Disconnected(int slot = -1) => new(
        false,
        new HashSet<ControllerButton>(),
        0,
        0,
        Axis2.Zero,
        Axis2.Zero,
        slot,
        DateTimeOffset.UtcNow);

    public bool IsPressed(ControllerButton button) => Buttons.Contains(button);

    public ControllerSnapshot WithSticks(Axis2 leftStick, Axis2 rightStick) =>
        this with { LeftStick = leftStick, RightStick = rightStick };

    public ControllerSnapshot Neutralized() => this with
    {
        Buttons = new HashSet<ControllerButton>(),
        LeftTrigger = 0,
        RightTrigger = 0,
        LeftStick = Axis2.Zero,
        RightStick = Axis2.Zero
    };
}
