namespace ControllerFix.Core.Controllers;

public sealed record PhysicalControllerInfo(
    string Id,
    string DisplayName,
    int? XInputSlot = null,
    string? InstanceId = null,
    bool IsConnected = true);
