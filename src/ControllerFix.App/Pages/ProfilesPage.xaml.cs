using ControllerFix.Core.Controllers;
using ControllerFix_App.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ControllerFix_App.Pages;

public sealed partial class ProfilesPage : Page, ILocalizedView
{
    private bool _updating;

    public ProfilesPage()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            ApplyLanguage();
            Refresh();
        };
    }

    public void ApplyLanguage()
    {
        TitleText.Text = App.Services.T("Profiles.Title");
        ActiveProfileHeaderText.Text = App.Services.T("Profiles.Active");
        NewProfileName.Header = App.Services.T("Profiles.Name");
        if (string.IsNullOrWhiteSpace(NewProfileName.Text)
            || NewProfileName.Text == "Moj profil"
            || NewProfileName.Text == "My profile")
        {
            NewProfileName.Text = App.Services.T("Profiles.DefaultName");
        }

        CreateProfileButton.Content = App.Services.T("Profiles.NewFromCurrent");
        ResetProfilesButton.Content = App.Services.T("Common.Reset");
        ValuesHeaderText.Text = App.Services.T("Profiles.Values");
        Refresh();
    }

    private void Refresh()
    {
        _updating = true;
        List<ProfileItem> items = App.Services.Profiles
            .Select(profile => new ProfileItem(profile, App.Services.GetProfileDisplayName(profile)))
            .ToList();
        ProfilesCombo.ItemsSource = items;
        ProfilesCombo.SelectedItem = items.FirstOrDefault(item => item.Profile.Id == App.Services.ActiveProfile.Id);
        ProfileDetails.Text = FormatProfile(App.Services.ActiveProfile);
        _updating = false;
    }

    private void ProfilesCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_updating || ProfilesCombo.SelectedItem is not ProfileItem item)
        {
            return;
        }

        App.Services.SetActiveProfile(item.Profile.Id);
        ProfileDetails.Text = FormatProfile(item.Profile);
    }

    private void CreateProfile_Click(object sender, RoutedEventArgs e)
    {
        string name = string.IsNullOrWhiteSpace(NewProfileName.Text)
            ? App.Services.F("Profiles.GeneratedName", App.Services.Profiles.Count + 1)
            : NewProfileName.Text.Trim();
        App.Services.CreateProfileFromActive(name);
        Refresh();
    }

    private void ResetProfiles_Click(object sender, RoutedEventArgs e)
    {
        App.Services.ResetProfiles();
        Refresh();
    }

    private static string FormatProfile(ControllerProfile profile)
    {
        DeadzoneSettings d = profile.Deadzone;
        return App.Services.F(
            "Profiles.Details",
            App.Services.GetProfileDisplayName(profile),
            d.LeftInner,
            d.LeftOuter,
            d.LeftCenterLock,
            d.RightInner,
            d.RightOuter,
            d.RightCenterLock,
            d.CenterLockEnabled ? App.Services.T("Profiles.CenterLocked") : App.Services.T("Profiles.CenterOff"),
            d.RadialMode ? "radial" : "axis");
    }

    private sealed record ProfileItem(ControllerProfile Profile, string DisplayName)
    {
        public override string ToString() => DisplayName;
    }
}
