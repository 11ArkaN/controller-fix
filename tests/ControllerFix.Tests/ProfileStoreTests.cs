using ControllerFix.Core.Controllers;
using ControllerFix.Core.Profiles;

namespace ControllerFix.Tests;

public sealed class ProfileStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), $"ControllerFixTests-{Guid.NewGuid():N}");

    [Fact]
    public void LoadProfiles_CreatesDefaults_WhenFileIsMissing()
    {
        JsonProfileStore store = new(_directory);

        IReadOnlyList<ControllerProfile> profiles = store.LoadProfiles();

        Assert.NotEmpty(profiles);
        Assert.Contains(profiles, profile => profile.Id == "default");
        Assert.True(File.Exists(Path.Combine(_directory, "profiles.json")));
    }

    [Fact]
    public void LoadProfiles_ReturnsDefault_WhenFileIsCorrupt()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(Path.Combine(_directory, "profiles.json"), "{not json");
        JsonProfileStore store = new(_directory);

        IReadOnlyList<ControllerProfile> profiles = store.LoadProfiles();

        Assert.Single(profiles);
        Assert.Equal("default", profiles[0].Id);
    }

    [Fact]
    public void SaveProfiles_RoundTripsDeadzoneValues()
    {
        JsonProfileStore store = new(_directory);
        ControllerProfile profile = new("custom", "Custom", new DeadzoneSettings(0.2, 0.03, 0.22, 0.04, true)
        {
            CenterLockEnabled = true,
            LeftCenterLock = 0.33,
            RightCenterLock = 0.37
        });

        store.SaveProfiles([profile]);
        IReadOnlyList<ControllerProfile> loaded = store.LoadProfiles();

        Assert.Single(loaded);
        Assert.Equal(0.2, loaded[0].Deadzone.LeftInner);
        Assert.Equal(0.22, loaded[0].Deadzone.RightInner);
        Assert.True(loaded[0].Deadzone.CenterLockEnabled);
        Assert.Equal(0.33, loaded[0].Deadzone.LeftCenterLock);
        Assert.Equal(0.37, loaded[0].Deadzone.RightCenterLock);
    }

    [Fact]
    public void LoadProfiles_AppliesCenterLockDefaults_WhenProfileFileIsLegacy()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(
            Path.Combine(_directory, "profiles.json"),
            """
            [
              {
                "Id": "legacy",
                "Name": "Legacy",
                "Deadzone": {
                  "LeftInner": 0.18,
                  "LeftOuter": 0.02,
                  "RightInner": 0.19,
                  "RightOuter": 0.02,
                  "RadialMode": true
                }
              }
            ]
            """);
        JsonProfileStore store = new(_directory);

        IReadOnlyList<ControllerProfile> loaded = store.LoadProfiles();

        Assert.Single(loaded);
        Assert.True(loaded[0].Deadzone.CenterLockEnabled);
        Assert.Equal(0.28, loaded[0].Deadzone.LeftCenterLock);
        Assert.Equal(0.28, loaded[0].Deadzone.RightCenterLock);
    }

    [Fact]
    public void LoadSettings_CreatesDefaults_WhenFileIsMissing()
    {
        JsonProfileStore store = new(_directory);

        AppSettings settings = store.LoadSettings();

        Assert.Equal("default", settings.ActiveProfileId);
        Assert.Equal(0, settings.LastXInputSlot);
        Assert.Null(settings.UiLanguage);
        Assert.True(File.Exists(Path.Combine(_directory, "settings.json")));
    }

    [Fact]
    public void SaveSettings_RoundTripsUiLanguage()
    {
        JsonProfileStore store = new(_directory);
        AppSettings settings = AppSettings.Default with { UiLanguage = "en" };

        store.SaveSettings(settings);
        AppSettings loaded = store.LoadSettings();

        Assert.Equal("en", loaded.UiLanguage);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
