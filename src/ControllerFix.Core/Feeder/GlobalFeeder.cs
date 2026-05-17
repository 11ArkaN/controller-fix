using ControllerFix.Core.Controllers;
using ControllerFix.Core.Deadzone;
using ControllerFix.Core.Devices;
using ControllerFix.Core.HidHide;
using ControllerFix.Core.Storage;

namespace ControllerFix.Core.Feeder;

public sealed class GlobalFeeder : IDisposable
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(4);
    private static readonly TimeSpan EmergencyHold = TimeSpan.FromSeconds(2);

    private readonly IPhysicalControllerReader _reader;
    private readonly ViGEmXbox360OutputSink _outputSink;
    private readonly IHidHideCoordinator _hidHide;
    private readonly XInputControllerReader _xInputVibration;
    private readonly DeadzoneProcessor _deadzoneProcessor;
    private readonly SimpleFileLogger _logger;
    private CancellationTokenSource? _cts;
    private Task? _worker;
    private DateTimeOffset? _emergencyStarted;
    private long _lastPacket = -1;
    private int _currentXInputSlot;

    public GlobalFeeder(
        IPhysicalControllerReader reader,
        ViGEmXbox360OutputSink outputSink,
        IHidHideCoordinator hidHide,
        XInputControllerReader xInputVibration,
        DeadzoneProcessor deadzoneProcessor,
        SimpleFileLogger logger)
    {
        _reader = reader;
        _outputSink = outputSink;
        _hidHide = hidHide;
        _xInputVibration = xInputVibration;
        _deadzoneProcessor = deadzoneProcessor;
        _logger = logger;
        _outputSink.FeedbackReceived += OnVirtualFeedback;
    }

    public GlobalFeederStatus Status { get; private set; } = GlobalFeederStatus.Stopped;

    public event Action<GlobalFeederStatus>? StatusChanged;

    public bool IsRunning => _cts is not null;

    public void Start(GlobalFeederOptions options)
    {
        if (IsRunning)
        {
            return;
        }

        _logger.Info("Starting global feeder");
        _currentXInputSlot = options.XInputSlot;
        _outputSink.Connect();

        if (!string.IsNullOrWhiteSpace(options.PhysicalInstanceId))
        {
            _hidHide.EnableForSession(options.ApplicationPath, options.PhysicalInstanceId);
        }

        _cts = new CancellationTokenSource();
        _worker = Task.Run(() => RunAsync(options, _cts.Token));
        SetStatus(new GlobalFeederStatus(true, "Globalny fix aktywny"));
    }

    public async Task StopAsync()
    {
        if (_cts is null)
        {
            return;
        }

        _logger.Info("Stopping global feeder");
        CancellationTokenSource cts = _cts;
        _cts = null;
        cts.Cancel();

        try
        {
            if (_worker is not null && Task.CurrentId != _worker.Id)
            {
                await _worker.ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            cts.Dispose();
            _worker = null;
            _outputSink.Disconnect();
            _hidHide.DisableSession();
            _emergencyStarted = null;
            _lastPacket = -1;
            SetStatus(GlobalFeederStatus.Stopped);
        }
    }

    public void Dispose()
    {
        _outputSink.FeedbackReceived -= OnVirtualFeedback;
        StopAsync().GetAwaiter().GetResult();
        _outputSink.Dispose();
    }

    private async Task RunAsync(GlobalFeederOptions options, CancellationToken cancellationToken)
    {
        using PeriodicTimer timer = new(PollInterval);

        try
        {
            while (await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false))
            {
                ControllerSnapshot raw = _reader.Read(options.XInputSlot);
                if (!raw.IsConnected)
                {
                    _outputSink.Submit(raw.Neutralized());
                    SetStatus(new GlobalFeederStatus(true, "Pad odlaczony - wirtualny pad jest neutralny"));
                    continue;
                }

                if (raw.PacketNumber == _lastPacket)
                {
                    continue;
                }

                _lastPacket = raw.PacketNumber;

                if (IsEmergencyChord(raw))
                {
                    if (_emergencyStarted is null)
                    {
                        _emergencyStarted = raw.Timestamp;
                    }
                    else if (raw.Timestamp - _emergencyStarted >= EmergencyHold)
                    {
                        _ = Task.Run(StopAsync);
                        return;
                    }
                }
                else
                {
                    _emergencyStarted = null;
                }

                ControllerSnapshot filtered = _deadzoneProcessor.Apply(raw, options.Deadzone);
                _outputSink.Submit(filtered);
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.Error("Global feeder failed", ex);
            SetStatus(new GlobalFeederStatus(false, ex.Message));
            _ = Task.Run(StopAsync);
        }
    }

    private static bool IsEmergencyChord(ControllerSnapshot snapshot)
    {
        return snapshot.IsPressed(ControllerButton.View)
            && snapshot.IsPressed(ControllerButton.Menu)
            && snapshot.IsPressed(ControllerButton.Y);
    }

    private void OnVirtualFeedback(double largeMotor, double smallMotor)
    {
        // XInput exposes two body motors; trigger impulse motors are not available here.
        _xInputVibration.SetVibration(_currentXInputSlot, largeMotor, smallMotor);
    }

    private void SetStatus(GlobalFeederStatus status)
    {
        Status = status;
        StatusChanged?.Invoke(status);
    }
}
