namespace ControllerFix.Core.Controllers;

public interface IControllerOutputSink : IDisposable
{
    bool IsConnected { get; }

    void Connect();

    void Submit(ControllerSnapshot snapshot);

    void Disconnect();
}
