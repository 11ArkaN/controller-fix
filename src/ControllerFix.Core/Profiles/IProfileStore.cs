using ControllerFix.Core.Controllers;

namespace ControllerFix.Core.Profiles;

public interface IProfileStore
{
    IReadOnlyList<ControllerProfile> LoadProfiles();

    void SaveProfiles(IReadOnlyList<ControllerProfile> profiles);

    AppSettings LoadSettings();

    void SaveSettings(AppSettings settings);
}
