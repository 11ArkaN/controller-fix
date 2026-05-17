using System.Text.Json;
using ControllerFix.Core.Controllers;

namespace ControllerFix.Core.Profiles;

public sealed class JsonProfileStore : IProfileStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _basePath;
    private readonly string _profilesPath;
    private readonly string _settingsPath;

    public JsonProfileStore(string basePath)
    {
        _basePath = basePath;
        _profilesPath = Path.Combine(_basePath, "profiles.json");
        _settingsPath = Path.Combine(_basePath, "settings.json");
    }

    public IReadOnlyList<ControllerProfile> LoadProfiles()
    {
        Directory.CreateDirectory(_basePath);

        if (!File.Exists(_profilesPath))
        {
            List<ControllerProfile> defaults =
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
            SaveProfiles(defaults);
            return defaults;
        }

        try
        {
            string json = File.ReadAllText(_profilesPath);
            List<ControllerProfile>? profiles = JsonSerializer.Deserialize<List<ControllerProfile>>(json, JsonOptions);
            return profiles is { Count: > 0 } ? profiles : [ControllerProfile.Default];
        }
        catch
        {
            return [ControllerProfile.Default];
        }
    }

    public void SaveProfiles(IReadOnlyList<ControllerProfile> profiles)
    {
        Directory.CreateDirectory(_basePath);
        File.WriteAllText(_profilesPath, JsonSerializer.Serialize(profiles, JsonOptions));
    }

    public AppSettings LoadSettings()
    {
        Directory.CreateDirectory(_basePath);

        if (!File.Exists(_settingsPath))
        {
            SaveSettings(AppSettings.Default);
            return AppSettings.Default;
        }

        try
        {
            string json = File.ReadAllText(_settingsPath);
            return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? AppSettings.Default;
        }
        catch
        {
            return AppSettings.Default;
        }
    }

    public void SaveSettings(AppSettings settings)
    {
        Directory.CreateDirectory(_basePath);
        File.WriteAllText(_settingsPath, JsonSerializer.Serialize(settings, JsonOptions));
    }
}
