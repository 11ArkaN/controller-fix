using ControllerFix.Core.Controllers;
using ControllerFix.Core.Deadzone;
using Nefarius.ViGEm.Client;
using Nefarius.ViGEm.Client.Targets;
using Nefarius.ViGEm.Client.Targets.Xbox360;

namespace ControllerFix.Core.Devices;

public sealed class ViGEmXbox360OutputSink : IControllerOutputSink
{
    private ViGEmClient? _client;
    private IXbox360Controller? _controller;

    public bool IsConnected => _controller is not null;

    public event Action<double, double>? FeedbackReceived;

    public void Connect()
    {
        if (_controller is not null)
        {
            return;
        }

        _client = new ViGEmClient();
        _controller = _client.CreateXbox360Controller();
        _controller.AutoSubmitReport = false;
        _controller.FeedbackReceived += OnFeedbackReceived;
        _controller.Connect();
    }

    public void Submit(ControllerSnapshot snapshot)
    {
        if (_controller is null)
        {
            throw new InvalidOperationException("Wirtualny kontroler nie jest podlaczony.");
        }

        SetButtons(snapshot);
        _controller.SetSliderValue(Xbox360Slider.LeftTrigger, DeadzoneProcessor.ToXInputTrigger(snapshot.LeftTrigger));
        _controller.SetSliderValue(Xbox360Slider.RightTrigger, DeadzoneProcessor.ToXInputTrigger(snapshot.RightTrigger));
        _controller.SetAxisValue(Xbox360Axis.LeftThumbX, DeadzoneProcessor.ToXInputThumb(snapshot.LeftStick.X));
        _controller.SetAxisValue(Xbox360Axis.LeftThumbY, DeadzoneProcessor.ToXInputThumb(snapshot.LeftStick.Y));
        _controller.SetAxisValue(Xbox360Axis.RightThumbX, DeadzoneProcessor.ToXInputThumb(snapshot.RightStick.X));
        _controller.SetAxisValue(Xbox360Axis.RightThumbY, DeadzoneProcessor.ToXInputThumb(snapshot.RightStick.Y));
        _controller.SubmitReport();
    }

    public void Disconnect()
    {
        if (_controller is not null)
        {
            _controller.FeedbackReceived -= OnFeedbackReceived;
            _controller.ResetReport();
            _controller.SubmitReport();
            _controller.Disconnect();
            _controller = null;
        }

        _client?.Dispose();
        _client = null;
    }

    public void Dispose() => Disconnect();

    private void SetButtons(ControllerSnapshot snapshot)
    {
        if (_controller is null)
        {
            return;
        }

        _controller.SetButtonState(Xbox360Button.A, snapshot.IsPressed(ControllerButton.A));
        _controller.SetButtonState(Xbox360Button.B, snapshot.IsPressed(ControllerButton.B));
        _controller.SetButtonState(Xbox360Button.X, snapshot.IsPressed(ControllerButton.X));
        _controller.SetButtonState(Xbox360Button.Y, snapshot.IsPressed(ControllerButton.Y));
        _controller.SetButtonState(Xbox360Button.Up, snapshot.IsPressed(ControllerButton.DPadUp));
        _controller.SetButtonState(Xbox360Button.Down, snapshot.IsPressed(ControllerButton.DPadDown));
        _controller.SetButtonState(Xbox360Button.Left, snapshot.IsPressed(ControllerButton.DPadLeft));
        _controller.SetButtonState(Xbox360Button.Right, snapshot.IsPressed(ControllerButton.DPadRight));
        _controller.SetButtonState(Xbox360Button.LeftShoulder, snapshot.IsPressed(ControllerButton.LeftBumper));
        _controller.SetButtonState(Xbox360Button.RightShoulder, snapshot.IsPressed(ControllerButton.RightBumper));
        _controller.SetButtonState(Xbox360Button.Back, snapshot.IsPressed(ControllerButton.View));
        _controller.SetButtonState(Xbox360Button.Start, snapshot.IsPressed(ControllerButton.Menu));
        _controller.SetButtonState(Xbox360Button.LeftThumb, snapshot.IsPressed(ControllerButton.LeftStick));
        _controller.SetButtonState(Xbox360Button.RightThumb, snapshot.IsPressed(ControllerButton.RightStick));
    }

    private void OnFeedbackReceived(object sender, Xbox360FeedbackReceivedEventArgs e)
    {
        FeedbackReceived?.Invoke(e.LargeMotor / 255.0, e.SmallMotor / 255.0);
    }
}
