using ControllerFix.Core.Controllers;
using ControllerFix_App.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Shapes;

namespace ControllerFix_App.Pages;

public sealed partial class DeadzonePage : Page, ILocalizedView
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(33) };
    private bool _loaded;
    private bool _updating;

    public DeadzonePage()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += (_, _) => _timer.Stop();
        _timer.Tick += (_, _) => UpdatePreview();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        LoadValues();
        ApplyLanguage();
        _loaded = true;
        _timer.Start();
    }

    public void ApplyLanguage()
    {
        TitleText.Text = App.Services.T("Deadzone.Title");
        LeftStickHeaderText.Text = App.Services.T("Deadzone.LeftStick");
        RightStickHeaderText.Text = App.Services.T("Deadzone.RightStick");
        CenterLockSwitch.Header = App.Services.T("Deadzone.CenterLock");
        RadialSwitch.Header = App.Services.T("Deadzone.Radial");
        AutoCalibrateButton.Content = App.Services.T("Deadzone.AutoCalibration");
        PreviewHeaderText.Text = App.Services.T("Deadzone.Preview");
        LeftPreviewLabel.Text = App.Services.T("Deadzone.Left");
        RightPreviewLabel.Text = App.Services.T("Deadzone.Right");
        if (CalibrationStatus.Text is "Gotowy" or "Ready")
        {
            CalibrationStatus.Text = App.Services.T("Common.Ready");
        }

        UpdateLabels(App.Services.ActiveProfile.Deadzone.Normalized());
    }

    private void LoadValues()
    {
        _updating = true;
        DeadzoneSettings settings = App.Services.ActiveProfile.Deadzone;
        LeftInnerSlider.Value = settings.LeftInner;
        LeftOuterSlider.Value = settings.LeftOuter;
        RightInnerSlider.Value = settings.RightInner;
        RightOuterSlider.Value = settings.RightOuter;
        RadialSwitch.IsOn = settings.RadialMode;
        CenterLockSwitch.IsOn = settings.CenterLockEnabled;
        LeftCenterLockSlider.Value = settings.LeftCenterLock;
        RightCenterLockSlider.Value = settings.RightCenterLock;
        _updating = false;
        UpdateLabels(settings);
    }

    private void Slider_ValueChanged(object sender, RangeBaseValueChangedEventArgs e)
    {
        if (!_loaded || _updating)
        {
            return;
        }

        SaveValues();
    }

    private void RadialSwitch_Toggled(object sender, RoutedEventArgs e)
    {
        if (!_loaded || _updating)
        {
            return;
        }

        SaveValues();
    }

    private void CenterLockSwitch_Toggled(object sender, RoutedEventArgs e)
    {
        if (!_loaded || _updating)
        {
            return;
        }

        SaveValues();
    }

    private async void AutoCalibrate_Click(object sender, RoutedEventArgs e)
    {
        CalibrationStatus.Text = App.Services.T("Deadzone.Calibrating");
        List<Axis2> left = [];
        List<Axis2> right = [];
        DateTimeOffset end = DateTimeOffset.UtcNow.AddSeconds(3);

        while (DateTimeOffset.UtcNow < end)
        {
            ControllerSnapshot raw = App.Services.ReadRaw();
            if (raw.IsConnected)
            {
                left.Add(raw.LeftStick);
                right.Add(raw.RightStick);
            }

            await Task.Delay(16);
        }

        double leftInner = App.Services.CalibrateInner(left);
        double rightInner = App.Services.CalibrateInner(right);
        double leftLock = CalibrateCenterLock(left);
        double rightLock = CalibrateCenterLock(right);

        _updating = true;
        LeftInnerSlider.Value = leftInner;
        RightInnerSlider.Value = rightInner;
        LeftCenterLockSlider.Value = leftLock;
        RightCenterLockSlider.Value = rightLock;
        CenterLockSwitch.IsOn = true;
        _updating = false;
        SaveValues();
        CalibrationStatus.Text = App.Services.F("Deadzone.Calibrated", leftInner, leftLock, rightInner, rightLock);
    }

    private void SaveValues()
    {
        DeadzoneSettings settings = new DeadzoneSettings(
            LeftInnerSlider.Value,
            LeftOuterSlider.Value,
            RightInnerSlider.Value,
            RightOuterSlider.Value,
            RadialSwitch.IsOn)
        {
            CenterLockEnabled = CenterLockSwitch.IsOn,
            LeftCenterLock = LeftCenterLockSlider.Value,
            RightCenterLock = RightCenterLockSlider.Value
        }.Normalized();
        App.Services.UpdateActiveDeadzone(settings);
        UpdateLabels(settings);
    }

    private void UpdateLabels(DeadzoneSettings settings)
    {
        LeftInnerValue.Text = App.Services.F("Deadzone.Inner", settings.LeftInner);
        LeftOuterValue.Text = App.Services.F("Deadzone.Outer", settings.LeftOuter);
        RightInnerValue.Text = App.Services.F("Deadzone.Inner", settings.RightInner);
        RightOuterValue.Text = App.Services.F("Deadzone.Outer", settings.RightOuter);
        LeftCenterLockValue.Text = App.Services.F("Deadzone.LeftReset", settings.LeftCenterLock);
        RightCenterLockValue.Text = App.Services.F("Deadzone.RightReset", settings.RightCenterLock);
    }

    private void UpdatePreview()
    {
        ControllerSnapshot raw = App.Services.ReadRaw();
        ControllerSnapshot filtered = App.Services.ReadFiltered();
        DeadzoneSettings settings = App.Services.ActiveProfile.Deadzone.Normalized();

        UpdateRing(LeftLockRing, settings.CenterLockEnabled ? Math.Max(settings.LeftInner, settings.LeftCenterLock) : settings.LeftInner);
        UpdateRing(RightLockRing, settings.CenterLockEnabled ? Math.Max(settings.RightInner, settings.RightCenterLock) : settings.RightInner);
        MoveDot(LeftRawDot, raw.LeftStick, 110, 104);
        MoveDot(RightRawDot, raw.RightStick, 110, 104);
        MoveDot(LeftFilteredDot, filtered.LeftStick, 110, 102);
        MoveDot(RightFilteredDot, filtered.RightStick, 110, 102);
    }

    private static double CalibrateCenterLock(IEnumerable<Axis2> restSamples)
    {
        double maxDrift = restSamples.Select(sample => sample.Magnitude).DefaultIfEmpty(0).Max();
        return Math.Clamp(maxDrift + 0.10, 0.16, 0.65);
    }

    private static void UpdateRing(Ellipse ring, double normalizedRadius)
    {
        double size = Math.Clamp(normalizedRadius, 0.02, 1.0) * 208;
        ring.Width = size;
        ring.Height = size;
        Canvas.SetLeft(ring, 110 - (size / 2));
        Canvas.SetTop(ring, 110 - (size / 2));
    }

    private static void MoveDot(FrameworkElement dot, Axis2 axis, double center, double radius)
    {
        Canvas.SetLeft(dot, center + (axis.X * radius) - (dot.Width / 2));
        Canvas.SetTop(dot, center - (axis.Y * radius) - (dot.Height / 2));
    }
}
