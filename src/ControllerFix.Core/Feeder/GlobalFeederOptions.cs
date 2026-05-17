using ControllerFix.Core.Controllers;

namespace ControllerFix.Core.Feeder;

public sealed record GlobalFeederOptions(
    int XInputSlot,
    string ApplicationPath,
    string? PhysicalInstanceId,
    DeadzoneSettings Deadzone);
