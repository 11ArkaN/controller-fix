using ControllerFix.Core.Controllers;
using ControllerFix.Core.Devices;
using Nefarius.Drivers.HidHide;

namespace ControllerFix.Core.HidHide;

public sealed class HidHideCoordinator : IHidHideCoordinator
{
    private readonly IHidHideControlService _controlService;
    private readonly RegistryHidDeviceEnumerator _deviceEnumerator;
    private readonly HashSet<string> _addedApplicationPaths = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _addedBlockedInstances = new(StringComparer.OrdinalIgnoreCase);
    private bool? _previousActiveState;

    public HidHideCoordinator()
        : this(new HidHideControlService(), new RegistryHidDeviceEnumerator())
    {
    }

    public HidHideCoordinator(IHidHideControlService controlService, RegistryHidDeviceEnumerator? deviceEnumerator = null)
    {
        _controlService = controlService;
        _deviceEnumerator = deviceEnumerator ?? new RegistryHidDeviceEnumerator();
    }

    public IReadOnlyList<PhysicalControllerInfo> GetGamingDevices() => _deviceEnumerator.GetGamingDevices();

    public HidHideStatus GetStatus()
    {
        try
        {
            bool installed = _controlService.IsInstalled;
            bool operational = installed && _controlService.IsOperational;
            bool active = operational && _controlService.IsActive;
            Version? version = operational ? _controlService.LocalDriverVersion : null;

            return new HidHideStatus(installed, operational, active, version, operational ? "HidHide gotowy" : "HidHide nieaktywny");
        }
        catch (Exception ex)
        {
            return HidHideStatus.Unavailable(ex.Message);
        }
    }

    public void EnableForSession(string applicationPath, string physicalInstanceId)
    {
        if (string.IsNullOrWhiteSpace(applicationPath))
        {
            throw new ArgumentException("Brak sciezki aplikacji.", nameof(applicationPath));
        }

        if (string.IsNullOrWhiteSpace(physicalInstanceId))
        {
            throw new ArgumentException("Brak identyfikatora fizycznego pada.", nameof(physicalInstanceId));
        }

        _previousActiveState ??= SafeGetActive();

        IReadOnlyList<string> applications = _controlService.ApplicationPaths;
        if (!applications.Contains(applicationPath, StringComparer.OrdinalIgnoreCase))
        {
            _controlService.AddApplicationPath(applicationPath, throwIfInvalid: false);
            _addedApplicationPaths.Add(applicationPath);
        }

        IReadOnlyList<string> blockedInstances = _controlService.BlockedInstanceIds;
        if (!blockedInstances.Contains(physicalInstanceId, StringComparer.OrdinalIgnoreCase))
        {
            _controlService.AddBlockedInstanceId(physicalInstanceId);
            _addedBlockedInstances.Add(physicalInstanceId);
        }

        _controlService.IsAppListInverted = false;
        _controlService.IsActive = true;
    }

    public void DisableSession()
    {
        foreach (string instanceId in _addedBlockedInstances.ToArray())
        {
            Try(() => _controlService.RemoveBlockedInstanceId(instanceId));
            _addedBlockedInstances.Remove(instanceId);
        }

        foreach (string path in _addedApplicationPaths.ToArray())
        {
            Try(() => _controlService.RemoveApplicationPath(path));
            _addedApplicationPaths.Remove(path);
        }

        if (_previousActiveState.HasValue)
        {
            bool previous = _previousActiveState.Value;
            Try(() => _controlService.IsActive = previous);
            _previousActiveState = null;
        }
    }

    private bool SafeGetActive()
    {
        try
        {
            return _controlService.IsActive;
        }
        catch
        {
            return false;
        }
    }

    private static void Try(Action action)
    {
        try
        {
            action();
        }
        catch
        {
            // Cleanup must be best-effort; the UI reports current HidHide status separately.
        }
    }
}
