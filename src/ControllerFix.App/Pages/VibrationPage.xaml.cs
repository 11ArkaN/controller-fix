using ControllerFix_App.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ControllerFix_App.Pages;

public sealed partial class VibrationPage : Page, ILocalizedView
{
    public VibrationPage()
    {
        InitializeComponent();
        Loaded += (_, _) => ApplyLanguage();
    }

    public void ApplyLanguage()
    {
        TitleText.Text = App.Services.T("Vibration.Title");
        LeftMotorHeaderText.Text = App.Services.T("Vibration.LeftMotor");
        RightMotorHeaderText.Text = App.Services.T("Vibration.RightMotor");
        LeftTriggerHeaderText.Text = App.Services.T("Vibration.LeftTrigger");
        RightTriggerHeaderText.Text = App.Services.T("Vibration.RightTrigger");
        LeftMotorButton.Content = App.Services.T("Common.Test");
        RightMotorButton.Content = App.Services.T("Common.Test");
        LeftTriggerButton.Content = App.Services.T("Common.Test");
        RightTriggerButton.Content = App.Services.T("Common.Test");
        PulseButton.Content = App.Services.T("Vibration.PresetPulse");
        SweepButton.Content = App.Services.T("Vibration.PresetSweep");
        if (StatusText.Text is "Gotowy" or "Ready")
        {
            StatusText.Text = App.Services.T("Common.Ready");
        }
    }

    private async void LeftMotor_Click(object sender, RoutedEventArgs e)
    {
        await RunTest(LeftMotorSlider.Value, 0, 0, 0);
    }

    private async void RightMotor_Click(object sender, RoutedEventArgs e)
    {
        await RunTest(0, RightMotorSlider.Value, 0, 0);
    }

    private async void LeftTrigger_Click(object sender, RoutedEventArgs e)
    {
        await RunTest(0, 0, LeftTriggerSlider.Value, 0);
    }

    private async void RightTrigger_Click(object sender, RoutedEventArgs e)
    {
        await RunTest(0, 0, 0, RightTriggerSlider.Value);
    }

    private async void Pulse_Click(object sender, RoutedEventArgs e)
    {
        for (int i = 0; i < 3; i++)
        {
            await RunTest(0.8, 0.35, 0.6, 0.6, 180);
            await Task.Delay(110);
        }
    }

    private async void Sweep_Click(object sender, RoutedEventArgs e)
    {
        await RunTest(0.85, 0, 0, 0, 240);
        await RunTest(0, 0.85, 0, 0, 240);
        await RunTest(0, 0, 0.85, 0, 240);
        await RunTest(0, 0, 0, 0.85, 240);
    }

    private async Task RunTest(double left, double right, double leftTrigger, double rightTrigger, int milliseconds = 450)
    {
        StatusText.Text = App.Services.T("Vibration.Testing");
        bool ok = await App.Services.VibrateAsync(left, right, leftTrigger, rightTrigger, milliseconds);
        StatusText.Text = ok ? App.Services.T("Common.Ready") : App.Services.T("Vibration.NoSupport");
    }
}
