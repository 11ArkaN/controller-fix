namespace ControllerFix.Core.Controllers;

public interface IPhysicalControllerReader
{
    IReadOnlyList<PhysicalControllerInfo> GetConnectedControllers();

    ControllerSnapshot Read(int slot);
}
