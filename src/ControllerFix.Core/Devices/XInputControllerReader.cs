using System.Runtime.InteropServices;
using ControllerFix.Core.Controllers;
using ControllerFix.Core.Deadzone;

namespace ControllerFix.Core.Devices;

public sealed class XInputControllerReader : IPhysicalControllerReader
{
    private const int ErrorSuccess = 0;
    private const int MaxControllers = 4;

    private const ushort XInputGamepadDPadUp = 0x0001;
    private const ushort XInputGamepadDPadDown = 0x0002;
    private const ushort XInputGamepadDPadLeft = 0x0004;
    private const ushort XInputGamepadDPadRight = 0x0008;
    private const ushort XInputGamepadStart = 0x0010;
    private const ushort XInputGamepadBack = 0x0020;
    private const ushort XInputGamepadLeftThumb = 0x0040;
    private const ushort XInputGamepadRightThumb = 0x0080;
    private const ushort XInputGamepadLeftShoulder = 0x0100;
    private const ushort XInputGamepadRightShoulder = 0x0200;
    private const ushort XInputGamepadA = 0x1000;
    private const ushort XInputGamepadB = 0x2000;
    private const ushort XInputGamepadX = 0x4000;
    private const ushort XInputGamepadY = 0x8000;

    public IReadOnlyList<PhysicalControllerInfo> GetConnectedControllers()
    {
        List<PhysicalControllerInfo> controllers = [];

        for (int slot = 0; slot < MaxControllers; slot++)
        {
            if (TryGetState(slot, out _))
            {
                controllers.Add(new PhysicalControllerInfo(
                    $"xinput:{slot}",
                    $"XInput slot {slot + 1}",
                    slot,
                    null,
                    true));
            }
        }

        return controllers;
    }

    public ControllerSnapshot Read(int slot)
    {
        if (slot < 0 || slot >= MaxControllers || !TryGetState(slot, out XInputState state))
        {
            return ControllerSnapshot.Disconnected(slot);
        }

        HashSet<ControllerButton> buttons = [];
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadA, ControllerButton.A);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadB, ControllerButton.B);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadX, ControllerButton.X);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadY, ControllerButton.Y);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadDPadUp, ControllerButton.DPadUp);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadDPadDown, ControllerButton.DPadDown);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadDPadLeft, ControllerButton.DPadLeft);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadDPadRight, ControllerButton.DPadRight);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadLeftShoulder, ControllerButton.LeftBumper);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadRightShoulder, ControllerButton.RightBumper);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadBack, ControllerButton.View);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadStart, ControllerButton.Menu);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadLeftThumb, ControllerButton.LeftStick);
        AddIfPressed(buttons, state.Gamepad.Buttons, XInputGamepadRightThumb, ControllerButton.RightStick);

        return new ControllerSnapshot(
            true,
            buttons,
            state.Gamepad.LeftTrigger / 255.0,
            state.Gamepad.RightTrigger / 255.0,
            new Axis2(DeadzoneProcessor.NormalizeThumb(state.Gamepad.ThumbLX), DeadzoneProcessor.NormalizeThumb(state.Gamepad.ThumbLY)),
            new Axis2(DeadzoneProcessor.NormalizeThumb(state.Gamepad.ThumbRX), DeadzoneProcessor.NormalizeThumb(state.Gamepad.ThumbRY)),
            state.PacketNumber,
            DateTimeOffset.UtcNow);
    }

    public bool SetVibration(int slot, double leftMotor, double rightMotor)
    {
        if (slot < 0 || slot >= MaxControllers)
        {
            return false;
        }

        XInputVibration vibration = new()
        {
            LeftMotorSpeed = (ushort)Math.Round(Math.Clamp(leftMotor, 0, 1) * ushort.MaxValue),
            RightMotorSpeed = (ushort)Math.Round(Math.Clamp(rightMotor, 0, 1) * ushort.MaxValue)
        };

        return XInputSetState((uint)slot, ref vibration) == ErrorSuccess;
    }

    private static bool TryGetState(int slot, out XInputState state)
    {
        try
        {
            return XInputGetState((uint)slot, out state) == ErrorSuccess;
        }
        catch (DllNotFoundException)
        {
            state = default;
            return false;
        }
        catch (EntryPointNotFoundException)
        {
            state = default;
            return false;
        }
    }

    private static void AddIfPressed(ISet<ControllerButton> buttons, ushort state, ushort flag, ControllerButton button)
    {
        if ((state & flag) == flag)
        {
            buttons.Add(button);
        }
    }

    [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
    private static extern int XInputGetState(uint dwUserIndex, out XInputState pState);

    [DllImport("xinput1_4.dll", EntryPoint = "XInputSetState")]
    private static extern int XInputSetState(uint dwUserIndex, ref XInputVibration pVibration);

    [StructLayout(LayoutKind.Sequential)]
    private struct XInputState
    {
        public uint PacketNumber;
        public XInputGamepad Gamepad;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct XInputGamepad
    {
        public ushort Buttons;
        public byte LeftTrigger;
        public byte RightTrigger;
        public short ThumbLX;
        public short ThumbLY;
        public short ThumbRX;
        public short ThumbRY;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct XInputVibration
    {
        public ushort LeftMotorSpeed;
        public ushort RightMotorSpeed;
    }
}
