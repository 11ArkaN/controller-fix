using ControllerFix.Core.Controllers;
using ControllerFix.Core.Deadzone;
using ControllerFix.Core.Devices;
using ControllerFix.Core.Feeder;
using ControllerFix.Core.HidHide;
using ControllerFix.Core.Profiles;
using ControllerFix.Core.Storage;
using Windows.Gaming.Input;
using WgiButtons = Windows.Gaming.Input.GamepadButtons;

namespace ControllerFix_App.Services;

public sealed class ControllerAppService : IDisposable
{
    private readonly DeadzoneProcessor _previewDeadzoneProcessor = new();
    private readonly DeadzoneProcessor _feederDeadzoneProcessor = new();
    private readonly XInputControllerReader _reader = new();
    private readonly HidHideCoordinator _hidHide = new();
    private readonly JsonProfileStore _profileStore;
    private readonly SimpleFileLogger _logger;
    private readonly GlobalFeeder _globalFeeder;
    private readonly GitHubDriverInstaller _driverInstaller;
    private List<ControllerProfile> _profiles;
    private AppSettings _settings;

    public ControllerAppService()
    {
        string basePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ControllerFix");
        AppDataPaths paths = new(basePath);

        _profileStore = new JsonProfileStore(paths.BaseDirectory);
        _profiles = _profileStore.LoadProfiles().ToList();
        _settings = _profileStore.LoadSettings();
        EnsureLanguageInitialized();
        _logger = new SimpleFileLogger(paths.LogPath);
        _driverInstaller = new GitHubDriverInstaller(_hidHide, Path.Combine(paths.BaseDirectory, "drivers"), _logger);
        _globalFeeder = new GlobalFeeder(
            _reader,
            new ViGEmXbox360OutputSink(),
            _hidHide,
            _reader,
            _feederDeadzoneProcessor,
            _logger);
        _globalFeeder.StatusChanged += status => GlobalStatusChanged?.Invoke(status);
    }

    public event Action<GlobalFeederStatus>? GlobalStatusChanged;

    public event Action? LanguageChanged;

    public IReadOnlyList<ControllerProfile> Profiles => _profiles;

    public ControllerProfile ActiveProfile =>
        _profiles.FirstOrDefault(profile => profile.Id == _settings.ActiveProfileId) ?? _profiles[0];

    public AppSettings Settings => _settings;

    public string UiLanguage => AppLocalizer.NormalizeLanguage(_settings.UiLanguage);

    public GlobalFeederStatus GlobalStatus => _globalFeeder.Status;

    public IReadOnlyList<PhysicalControllerInfo> GetXInputControllers() => _reader.GetConnectedControllers();

    public IReadOnlyList<PhysicalControllerInfo> GetHidHideDevices() => _hidHide.GetGamingDevices();

    public HidHideStatus GetHidHideStatus() => _hidHide.GetStatus();

    public DriverInstallStatus GetDriverInstallStatus() => _driverInstaller.GetStatus();

    public Task<DriverInstallStatus> InstallMissingDriversAsync(IProgress<string>? progress = null, CancellationToken cancellationToken = default)
    {
        return _driverInstaller.InstallMissingAsync(progress, cancellationToken);
    }

    public ControllerSnapshot ReadRaw()
    {
        int? slot = ResolveActiveXInputSlot();
        return slot is int activeSlot ? _reader.Read(activeSlot) : ControllerSnapshot.Disconnected(_settings.LastXInputSlot);
    }

    public string GetInputStatus()
    {
        IReadOnlyList<PhysicalControllerInfo> xinput = _reader.GetConnectedControllers();
        int wgiCount = Gamepad.Gamepads.Count;
        string pads = xinput.Count == 0 ? T("Input.NoXInput") : F("Input.XInputCount", xinput.Count);

        return $"{pads} | WGI: {wgiCount}";
    }

    public string T(string key) => AppLocalizer.Get(UiLanguage, key);

    public string F(string key, params object?[] args) => AppLocalizer.Format(UiLanguage, key, args);

    public string S(string statusMessage) => AppLocalizer.LocalizeStatusMessage(UiLanguage, statusMessage);

    public string GetProfileDisplayName(ControllerProfile profile)
    {
        return AppLocalizer.LocalizeProfileName(UiLanguage, profile.Id, profile.Name);
    }

    public void SetUiLanguage(string language)
    {
        string normalized = AppLocalizer.NormalizeLanguage(language);
        if (UiLanguage == normalized)
        {
            return;
        }

        _settings = _settings with { UiLanguage = normalized };
        _profileStore.SaveSettings(_settings);
        LanguageChanged?.Invoke();
    }

    public ControllerSnapshot ReadFiltered()
    {
        return _previewDeadzoneProcessor.Apply(ReadRaw(), ActiveProfile.Deadzone);
    }

    public void SetActiveProfile(string profileId)
    {
        if (_profiles.Any(profile => profile.Id == profileId))
        {
            _settings = _settings with { ActiveProfileId = profileId };
            _profileStore.SaveSettings(_settings);
            ResetDeadzoneState();
        }
    }

    public void UpdateActiveDeadzone(DeadzoneSettings settings)
    {
        int index = _profiles.FindIndex(profile => profile.Id == ActiveProfile.Id);
        if (index < 0)
        {
            return;
        }

        _profiles[index] = _profiles[index] with { Deadzone = settings.Normalized() };
        _profileStore.SaveProfiles(_profiles);
        ResetDeadzoneState();
    }

    public ControllerProfile CreateProfileFromActive(string name)
    {
        string id = $"profile-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
        ControllerProfile profile = new(id, name, ActiveProfile.Deadzone);
        _profiles.Add(profile);
        _profileStore.SaveProfiles(_profiles);
        SetActiveProfile(id);
        return profile;
    }

    public void ResetProfiles()
    {
        _profiles =
        [
            ControllerProfile.Default,
            new("drift-light", "Lekki drift", new DeadzoneSettings(0.16, 0.02, 0.16, 0.02, true)
            {
                LeftCenterLock = 0.30,
                RightCenterLock = 0.30
            }),
            new("drift-strong", "Mocny drift", new DeadzoneSettings(0.24, 0.02, 0.24, 0.02, true)
            {
                LeftCenterLock = 0.38,
                RightCenterLock = 0.38,
                CenterUnlockMargin = 0.10
            })
        ];
        _profileStore.SaveProfiles(_profiles);
        SetActiveProfile("default");
    }

    public double CalibrateInner(IEnumerable<Axis2> restSamples) => _previewDeadzoneProcessor.CalibrateInner(restSamples);

    public void SetLastXInputSlot(int slot)
    {
        _settings = _settings with { LastXInputSlot = Math.Clamp(slot, 0, 3) };
        _profileStore.SaveSettings(_settings);
    }

    public void SetLastHidHideInstance(string? instanceId)
    {
        _settings = _settings with { LastHidHideInstanceId = instanceId };
        _profileStore.SaveSettings(_settings);
    }

    public void StartGlobalFix(string? physicalInstanceId)
    {
        int slot = ResolveActiveXInputSlot() ?? _settings.LastXInputSlot;
        string appPath = Environment.ProcessPath ?? AppContext.BaseDirectory;
        _feederDeadzoneProcessor.ResetCenterLock();
        _globalFeeder.Start(new GlobalFeederOptions(
            slot,
            appPath,
            physicalInstanceId,
            ActiveProfile.Deadzone));
    }

    public Task StopGlobalFixAsync() => _globalFeeder.StopAsync();

    public async Task<bool> VibrateAsync(double left, double right, double leftTrigger, double rightTrigger, int milliseconds = 450)
    {
        if (left > 0 || right > 0)
        {
            int slot = ResolveActiveXInputSlot() ?? _settings.LastXInputSlot;
            bool ok = _reader.SetVibration(slot, left, right);
            await Task.Delay(milliseconds);
            _reader.SetVibration(slot, 0, 0);

            if (leftTrigger <= 0 && rightTrigger <= 0)
            {
                return ok;
            }
        }

        Gamepad? gamepad = Gamepad.Gamepads.FirstOrDefault();
        if (gamepad is not null)
        {
            gamepad.Vibration = new GamepadVibration
            {
                LeftMotor = Math.Clamp(left, 0, 1),
                RightMotor = Math.Clamp(right, 0, 1),
                LeftTrigger = Math.Clamp(leftTrigger, 0, 1),
                RightTrigger = Math.Clamp(rightTrigger, 0, 1)
            };

            await Task.Delay(milliseconds);
            gamepad.Vibration = new GamepadVibration();
            return true;
        }

        return false;
    }

    public void Dispose()
    {
        _globalFeeder.Dispose();
    }

    private void EnsureLanguageInitialized()
    {
        if (_settings.UiLanguage?.Equals(AppLocalizer.Polish, StringComparison.OrdinalIgnoreCase) == true
            || _settings.UiLanguage?.Equals(AppLocalizer.English, StringComparison.OrdinalIgnoreCase) == true)
        {
            return;
        }

        _settings = _settings with { UiLanguage = AppLocalizer.DetectSystemLanguage() };
        _profileStore.SaveSettings(_settings);
    }

    private static ControllerSnapshot FromGamepadReading(GamepadReading reading)
    {
        HashSet<ControllerButton> buttons = [];
        AddIfPressed(buttons, reading.Buttons, WgiButtons.A, ControllerButton.A);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.B, ControllerButton.B);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.X, ControllerButton.X);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.Y, ControllerButton.Y);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.DPadUp, ControllerButton.DPadUp);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.DPadDown, ControllerButton.DPadDown);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.DPadLeft, ControllerButton.DPadLeft);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.DPadRight, ControllerButton.DPadRight);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.LeftShoulder, ControllerButton.LeftBumper);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.RightShoulder, ControllerButton.RightBumper);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.View, ControllerButton.View);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.Menu, ControllerButton.Menu);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.LeftThumbstick, ControllerButton.LeftStick);
        AddIfPressed(buttons, reading.Buttons, WgiButtons.RightThumbstick, ControllerButton.RightStick);

        return new ControllerSnapshot(
            true,
            buttons,
            reading.LeftTrigger,
            reading.RightTrigger,
            new Axis2(reading.LeftThumbstickX, reading.LeftThumbstickY),
            new Axis2(reading.RightThumbstickX, reading.RightThumbstickY),
            unchecked((long)Math.Min(reading.Timestamp, (ulong)long.MaxValue)),
            DateTimeOffset.UtcNow);
    }

    private int? ResolveActiveXInputSlot()
    {
        ControllerSnapshot last = _reader.Read(_settings.LastXInputSlot);
        if (last.IsConnected)
        {
            return _settings.LastXInputSlot;
        }

        PhysicalControllerInfo? first = _reader
            .GetConnectedControllers()
            .FirstOrDefault(controller => controller.XInputSlot is not null);

        if (first?.XInputSlot is int slot)
        {
            _settings = _settings with { LastXInputSlot = slot };
            _profileStore.SaveSettings(_settings);
            return slot;
        }

        return null;
    }

    private static void AddIfPressed(ISet<ControllerButton> buttons, WgiButtons state, WgiButtons flag, ControllerButton button)
    {
        if ((state & flag) == flag)
        {
            buttons.Add(button);
        }
    }

    private void ResetDeadzoneState()
    {
        _previewDeadzoneProcessor.ResetCenterLock();
        _feederDeadzoneProcessor.ResetCenterLock();
    }
}
