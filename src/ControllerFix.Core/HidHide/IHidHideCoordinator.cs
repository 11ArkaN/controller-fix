using ControllerFix.Core.Controllers;

namespace ControllerFix.Core.HidHide;

public interface IHidHideCoordinator
{
    IReadOnlyList<PhysicalControllerInfo> GetGamingDevices();

    HidHideStatus GetStatus();

    void EnableForSession(string applicationPath, string physicalInstanceId);

    void DisableSession();
}
