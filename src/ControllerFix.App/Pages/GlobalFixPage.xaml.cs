using System.Diagnostics;
using ControllerFix.Core.Controllers;
using ControllerFix.Core.Devices;
using ControllerFix.Core.Feeder;
using ControllerFix.Core.HidHide;
using ControllerFix_App.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ControllerFix_App.Pages;

public sealed partial class GlobalFixPage : Page, ILocalizedView
{
    private bool _updating;

    public GlobalFixPage()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        App.Services.GlobalStatusChanged += OnGlobalStatusChanged;
        ApplyLanguage();
        Refresh();
    }

    public void ApplyLanguage()
    {
        TitleText.Text = App.Services.T("Global.Title");
        XInputLabelText.Text = App.Services.T("Global.XInputController");
        HidHideLabelText.Text = App.Services.T("Global.HidHideDevice");
        GlobalToggle.Header = App.Services.T("Global.Active");
        InstallDriversButton.Content = App.Services.T("Global.InstallDrivers");
        RefreshButton.Content = App.Services.T("Common.Refresh");
        SessionHeaderText.Text = App.Services.T("Global.Session");
        EmergencyText.Text = App.Services.T("Global.Emergency");
        Refresh();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        App.Services.GlobalStatusChanged -= OnGlobalStatusChanged;
    }

    private void Refresh_Click(object sender, RoutedEventArgs e) => Refresh();

    private async void InstallDrivers_Click(object sender, RoutedEventArgs e)
    {
        await InstallMissingDriversAsync();
    }

    private void Refresh()
    {
        _updating = true;

        IReadOnlyList<PhysicalControllerInfo> xinputControllers = App.Services.GetXInputControllers();
        XInputStatusText.Text = xinputControllers.Count == 0
            ? App.Services.T("Global.NoController")
            : App.Services.F("Global.ControllerCount", xinputControllers.Count);

        IReadOnlyList<PhysicalControllerInfo> hidDevices = App.Services.GetHidHideDevices();
        HidHideCombo.ItemsSource = hidDevices;
        HidHideCombo.SelectedItem = hidDevices.FirstOrDefault(device => device.InstanceId == App.Services.Settings.LastHidHideInstanceId)
            ?? hidDevices.FirstOrDefault();

        DriverInstallStatus installStatus = App.Services.GetDriverInstallStatus();
        DriverStatusText.Text = App.Services.F(
            "Global.DriverStatus",
            App.Services.S(installStatus.ViGEmMessage),
            App.Services.S(installStatus.HidHideMessage));
        GlobalStatusText.Text = App.Services.S(App.Services.GlobalStatus.Message);
        ProfileText.Text = App.Services.F("Global.Profile", App.Services.GetProfileDisplayName(App.Services.ActiveProfile));
        SelectedDeviceText.Text = HidHideCombo.SelectedItem is PhysicalControllerInfo selected
            ? App.Services.F("Global.Hidden", selected.InstanceId)
            : App.Services.T("Global.HiddenNone");
        GlobalToggle.IsOn = App.Services.GlobalStatus.IsRunning;
        InstallDriversButton.IsEnabled = !installStatus.IsReady;
        GlobalToggle.IsEnabled = xinputControllers.Count > 0;

        _updating = false;
    }

    private void HidHideCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_updating)
        {
            return;
        }

        string? instanceId = (HidHideCombo.SelectedItem as PhysicalControllerInfo)?.InstanceId;
        App.Services.SetLastHidHideInstance(instanceId);
        SelectedDeviceText.Text = instanceId is null ? App.Services.T("Global.HiddenNone") : App.Services.F("Global.Hidden", instanceId);
    }

    private async void GlobalToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_updating)
        {
            return;
        }

        try
        {
            if (GlobalToggle.IsOn)
            {
                DriverInstallStatus installStatus = App.Services.GetDriverInstallStatus();
                if (!installStatus.IsReady)
                {
                    installStatus = await InstallMissingDriversAsync();
                    if (!installStatus.IsReady)
                    {
                        _updating = true;
                        GlobalToggle.IsOn = false;
                        _updating = false;
                        GlobalStatusText.Text = App.Services.T("Global.DriversNotReadyRestart");
                        return;
                    }
                }

                string? instanceId = (HidHideCombo.SelectedItem as PhysicalControllerInfo)?.InstanceId;
                App.Services.StartGlobalFix(instanceId);
            }
            else
            {
                await App.Services.StopGlobalFixAsync();
            }
        }
        catch (Exception ex)
        {
            _updating = true;
            GlobalToggle.IsOn = false;
            _updating = false;
            GlobalStatusText.Text = ex.Message;
        }
    }

    private void JoyCpl_Click(object sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo("joy.cpl") { UseShellExecute = true });
    }

    private async Task<DriverInstallStatus> InstallMissingDriversAsync()
    {
        InstallDriversButton.IsEnabled = false;
        GlobalToggle.IsEnabled = false;
        Progress<string> progress = new(message => GlobalStatusText.Text = App.Services.S(message));

        try
        {
            DriverInstallStatus status = await App.Services.InstallMissingDriversAsync(progress);
            Refresh();
            GlobalStatusText.Text = status.IsReady
                ? App.Services.T("Global.DriversReady")
                : App.Services.T("Global.InstallFinishedRestart");
            return status;
        }
        catch (Exception ex)
        {
            GlobalStatusText.Text = ex.Message;
            return App.Services.GetDriverInstallStatus();
        }
        finally
        {
            DriverInstallStatus status = App.Services.GetDriverInstallStatus();
            InstallDriversButton.IsEnabled = !status.IsReady;
            GlobalToggle.IsEnabled = App.Services.GetXInputControllers().Count > 0;
        }
    }

    private void OnGlobalStatusChanged(GlobalFeederStatus status)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            GlobalStatusText.Text = App.Services.S(status.Message);
            _updating = true;
            GlobalToggle.IsOn = status.IsRunning;
            _updating = false;
        });
    }
}
