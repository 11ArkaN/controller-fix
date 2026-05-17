using ControllerFix_App.Pages;
using ControllerFix_App.Services;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ControllerFix_App;

public sealed partial class MainWindow : Window
{
    private bool _updatingLanguage;

    public MainWindow()
    {
        try
        {
            InitializeComponent();
        }
        catch (Exception ex)
        {
            StartupCrashLogger.Write("MainWindow.InitializeComponent", ex);
            throw;
        }

        try
        {
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
            AppWindow.SetIcon("Assets/AppIcon.ico");
            App.Services.LanguageChanged += OnLanguageChanged;
            NavFrame.Navigated += (_, _) => ApplyLanguageToCurrentPage();
            NavFrame.Navigate(typeof(TesterPage));
            ApplyLanguage();
        }
        catch (Exception ex)
        {
            StartupCrashLogger.Write("MainWindow.Setup", ex);
            throw;
        }
    }

    private void TitleBar_PaneToggleRequested(TitleBar sender, object args)
    {
        NavView.IsPaneOpen = !NavView.IsPaneOpen;
    }

    private void TitleBar_BackRequested(TitleBar sender, object args)
    {
        if (NavFrame.CanGoBack)
        {
            NavFrame.GoBack();
        }
    }

    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is not NavigationViewItem item)
        {
            return;
        }

        Type pageType = item.Tag switch
        {
            "tester" => typeof(TesterPage),
            "deadzone" => typeof(DeadzonePage),
            "global" => typeof(GlobalFixPage),
            "vibration" => typeof(VibrationPage),
            "profiles" => typeof(ProfilesPage),
            _ => typeof(TesterPage)
        };

        if (NavFrame.CurrentSourcePageType != pageType)
        {
            NavFrame.Navigate(pageType);
        }
    }

    private void LanguageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_updatingLanguage || LanguageCombo.SelectedItem is not ComboBoxItem item)
        {
            return;
        }

        App.Services.SetUiLanguage(item.Tag?.ToString() ?? AppLocalizer.English);
    }

    private void OnLanguageChanged()
    {
        ApplyLanguage();
    }

    private void ApplyLanguage()
    {
        TesterNavItem.Content = App.Services.T("Nav.Tester");
        DeadzoneNavItem.Content = App.Services.T("Nav.Deadzone");
        GlobalNavItem.Content = App.Services.T("Nav.GlobalFix");
        VibrationNavItem.Content = App.Services.T("Nav.Vibration");
        ProfilesNavItem.Content = App.Services.T("Nav.Profiles");
        LanguageLabel.Text = App.Services.T("Language.Label");
        SelectCurrentLanguage();
        ApplyLanguageToCurrentPage();
    }

    private void SelectCurrentLanguage()
    {
        _updatingLanguage = true;
        foreach (object item in LanguageCombo.Items)
        {
            if (item is ComboBoxItem comboItem && comboItem.Tag?.ToString() == App.Services.UiLanguage)
            {
                LanguageCombo.SelectedItem = comboItem;
                break;
            }
        }

        _updatingLanguage = false;
    }

    private void ApplyLanguageToCurrentPage()
    {
        if (NavFrame.Content is ILocalizedView localizedView)
        {
            localizedView.ApplyLanguage();
        }
    }
}
