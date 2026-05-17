using ControllerFix.Core.Controllers;
using Microsoft.Win32;

namespace ControllerFix.Core.Devices;

#pragma warning disable CA1416
public sealed class RegistryHidDeviceEnumerator
{
    private const string HidEnumPath = @"SYSTEM\CurrentControlSet\Enum\HID";

    public IReadOnlyList<PhysicalControllerInfo> GetGamingDevices()
    {
        List<PhysicalControllerInfo> devices = [];

        using RegistryKey? hid = Registry.LocalMachine.OpenSubKey(HidEnumPath);
        if (hid is null)
        {
            return devices;
        }

        foreach (string deviceKeyName in hid.GetSubKeyNames())
        {
            using RegistryKey? deviceKey = hid.OpenSubKey(deviceKeyName);
            if (deviceKey is null)
            {
                continue;
            }

            foreach (string instanceKeyName in deviceKey.GetSubKeyNames())
            {
                using RegistryKey? instanceKey = deviceKey.OpenSubKey(instanceKeyName);
                if (instanceKey is null)
                {
                    continue;
                }

                string instanceId = $@"HID\{deviceKeyName}\{instanceKeyName}";
                string displayName = ReadDisplayName(instanceKey, instanceId);

                if (LooksLikeGamingDevice(instanceId, displayName))
                {
                    devices.Add(new PhysicalControllerInfo(
                        instanceId,
                        displayName,
                        null,
                        instanceId,
                        true));
                }
            }
        }

        return devices
            .GroupBy(device => device.InstanceId, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .OrderBy(device => device.DisplayName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static string ReadDisplayName(RegistryKey instanceKey, string fallback)
    {
        string? friendlyName = instanceKey.GetValue("FriendlyName") as string;
        if (!string.IsNullOrWhiteSpace(friendlyName))
        {
            return friendlyName;
        }

        string? deviceDesc = instanceKey.GetValue("DeviceDesc") as string;
        if (!string.IsNullOrWhiteSpace(deviceDesc))
        {
            int semicolon = deviceDesc.LastIndexOf(';');
            return semicolon >= 0 ? deviceDesc[(semicolon + 1)..] : deviceDesc;
        }

        return fallback;
    }

    private static bool LooksLikeGamingDevice(string instanceId, string displayName)
    {
        string haystack = $"{instanceId} {displayName}".ToLowerInvariant();

        return haystack.Contains("xbox", StringComparison.Ordinal)
            || haystack.Contains("xinput", StringComparison.Ordinal)
            || haystack.Contains("controller", StringComparison.Ordinal)
            || haystack.Contains("game", StringComparison.Ordinal)
            || haystack.Contains("ig_", StringComparison.Ordinal);
    }
}
#pragma warning restore CA1416
