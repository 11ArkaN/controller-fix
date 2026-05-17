using ControllerFix.Core.Controllers;
using ControllerFix_App.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace ControllerFix_App.Pages;

public sealed partial class TesterPage : Page, ILocalizedView
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(33) };
    private readonly SolidColorBrush _activeBrush = new(Color.FromArgb(230, 84, 214, 165));
    private readonly SolidColorBrush _inactiveBrush = new(Color.FromArgb(42, 140, 151, 166));
    private readonly SolidColorBrush _pressedBrush = new(Color.FromArgb(235, 109, 183, 255));

    public TesterPage()
    {
        InitializeComponent();
        _timer.Tick += (_, _) => Update();
        Loaded += (_, _) =>
        {
            ApplyLanguage();
            _timer.Start();
        };
        Unloaded += (_, _) => _timer.Stop();
    }

    public void ApplyLanguage()
    {
        TitleText.Text = App.Services.T("Tester.Title");
        InputHeaderText.Text = App.Services.T("Tester.Input");
        ProfileHeaderText.Text = App.Services.T("Tester.ActiveProfile");
        SimpleVibrationButton.Content = App.Services.T("Tester.SimpleVibration");
        Update();
    }

    private void Update()
    {
        ControllerSnapshot raw = App.Services.ReadRaw();
        ControllerSnapshot filtered = App.Services.ReadFiltered();
        ControllerProfile profile = App.Services.ActiveProfile;

        StatusText.Text = raw.IsConnected
            ? App.Services.F("Tester.Connected", raw.PacketNumber, App.Services.GetInputStatus())
            : App.Services.F("Tester.Disconnected", App.Services.GetInputStatus());
        ButtonsText.Text = raw.Buttons.Count == 0
            ? App.Services.T("Tester.ButtonsNone")
            : App.Services.F("Tester.Buttons", string.Join(", ", raw.Buttons.OrderBy(button => button)));
        TriggersText.Text = App.Services.F("Tester.Triggers", raw.LeftTrigger, raw.RightTrigger);
        RawSticksText.Text = App.Services.F("Tester.RawSticks", FormatAxis(raw.LeftStick), FormatAxis(raw.RightStick));
        FilteredSticksText.Text = App.Services.F("Tester.FilteredSticks", FormatAxis(filtered.LeftStick), FormatAxis(filtered.RightStick));
        ProfileText.Text = App.Services.GetProfileDisplayName(profile);
        DeadzoneText.Text = App.Services.F(
            "Tester.DeadzoneSummary",
            profile.Deadzone.LeftInner,
            profile.Deadzone.LeftOuter,
            profile.Deadzone.LeftCenterLock,
            profile.Deadzone.RightInner,
            profile.Deadzone.RightOuter,
            profile.Deadzone.RightCenterLock);

        Set(DPadUp, raw.IsPressed(ControllerButton.DPadUp));
        Set(DPadDown, raw.IsPressed(ControllerButton.DPadDown));
        Set(DPadLeft, raw.IsPressed(ControllerButton.DPadLeft));
        Set(DPadRight, raw.IsPressed(ControllerButton.DPadRight));
        Set(LeftStickButton, raw.IsPressed(ControllerButton.LeftStick), _pressedBrush);
        Set(RightStickButton, raw.IsPressed(ControllerButton.RightStick), _pressedBrush);
        Set(ViewButton, raw.IsPressed(ControllerButton.View));
        Set(MenuButton, raw.IsPressed(ControllerButton.Menu));
        Set(AButton, raw.IsPressed(ControllerButton.A), _pressedBrush);
        Set(BButton, raw.IsPressed(ControllerButton.B), _pressedBrush);
        Set(XButton, raw.IsPressed(ControllerButton.X), _pressedBrush);
        Set(YButton, raw.IsPressed(ControllerButton.Y), _pressedBrush);
        Set(LeftBumper, raw.IsPressed(ControllerButton.LeftBumper));
        Set(RightBumper, raw.IsPressed(ControllerButton.RightBumper));

        LeftTriggerBar.Width = 190 * raw.LeftTrigger;
        RightTriggerBar.Width = 190 * raw.RightTrigger;
        MoveStick(LeftStickPoint, 279, 219, filtered.LeftStick, 42);
        MoveStick(RightStickPoint, 465, 327, filtered.RightStick, 42);
    }

    private void Set(Border indicator, bool active, Brush? activeBrush = null)
    {
        indicator.Background = active ? activeBrush ?? _activeBrush : _inactiveBrush;
        indicator.Opacity = active ? 0.95 : 0.28;
        indicator.BorderBrush = active ? activeBrush ?? _activeBrush : _inactiveBrush;
        indicator.BorderThickness = new Thickness(active ? 2 : 1);
    }

    private static void MoveStick(FrameworkElement dot, double centerX, double centerY, Axis2 value, double radius)
    {
        Canvas.SetLeft(dot, centerX + (value.X * radius) - (dot.Width / 2));
        Canvas.SetTop(dot, centerY - (value.Y * radius) - (dot.Height / 2));
    }

    private async void SimpleVibration_Click(object sender, RoutedEventArgs e)
    {
        VibrationStatusText.Text = App.Services.T("Tester.VibrationTesting");
        bool ok = await App.Services.VibrateAsync(0.75, 0.75, 0, 0, 650);
        VibrationStatusText.Text = ok ? App.Services.T("Tester.VibrationOk") : App.Services.T("Tester.VibrationNoXInput");
    }

    private static string FormatAxis(Axis2 axis) => $"{axis.X,6:0.00}; {axis.Y,6:0.00}";
}
