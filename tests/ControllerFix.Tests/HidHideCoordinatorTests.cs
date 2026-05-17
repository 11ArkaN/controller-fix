using ControllerFix.Core.HidHide;
using Nefarius.Drivers.HidHide;

namespace ControllerFix.Tests;

public sealed class HidHideCoordinatorTests
{
    [Fact]
    public void EnableForSession_AddsMissingEntries_AndDisableRemovesOnlyOwnEntries()
    {
        FakeHidHideControlService fake = new() { IsActive = false };
        HidHideCoordinator coordinator = new(fake);

        coordinator.EnableForSession(@"C:\ControllerFix.exe", @"HID\VID_045E&PID_TEST\1");

        Assert.True(fake.IsActive);
        Assert.Contains(@"C:\ControllerFix.exe", fake.Applications);
        Assert.Contains(@"HID\VID_045E&PID_TEST\1", fake.Blocked);

        coordinator.DisableSession();

        Assert.False(fake.IsActive);
        Assert.DoesNotContain(@"C:\ControllerFix.exe", fake.Applications);
        Assert.DoesNotContain(@"HID\VID_045E&PID_TEST\1", fake.Blocked);
    }

    [Fact]
    public void DisableSession_KeepsEntriesThatExistedBeforeSession()
    {
        FakeHidHideControlService fake = new() { IsActive = true };
        fake.Applications.Add(@"C:\ControllerFix.exe");
        fake.Blocked.Add(@"HID\VID_045E&PID_TEST\1");
        HidHideCoordinator coordinator = new(fake);

        coordinator.EnableForSession(@"C:\ControllerFix.exe", @"HID\VID_045E&PID_TEST\1");
        coordinator.DisableSession();

        Assert.True(fake.IsActive);
        Assert.Contains(@"C:\ControllerFix.exe", fake.Applications);
        Assert.Contains(@"HID\VID_045E&PID_TEST\1", fake.Blocked);
    }

    private sealed class FakeHidHideControlService : IHidHideControlService
    {
        public List<string> Applications { get; } = [];

        public List<string> Blocked { get; } = [];

        public bool IsActive { get; set; }

        public bool IsInstalled => true;

        public bool IsDriverNodePresent => true;

        public bool IsOperational => true;

        public Version LocalDriverVersion { get; } = new(3, 3, 0);

        public bool IsAppListInverted { get; set; }

        public IReadOnlyList<string> BlockedInstanceIds => Blocked;

        public IReadOnlyList<string> ApplicationPaths => Applications;

        public void AddBlockedInstanceId(string instanceId) => Blocked.Add(instanceId);

        public void RemoveBlockedInstanceId(string instanceId) => Blocked.RemoveAll(value => value.Equals(instanceId, StringComparison.OrdinalIgnoreCase));

        public void ClearBlockedInstancesList() => Blocked.Clear();

        public void AddApplicationPath(string path, bool throwIfInvalid = true) => Applications.Add(path);

        public void RemoveApplicationPath(string path) => Applications.RemoveAll(value => value.Equals(path, StringComparison.OrdinalIgnoreCase));

        public void ClearApplicationsList() => Applications.Clear();
    }
}
