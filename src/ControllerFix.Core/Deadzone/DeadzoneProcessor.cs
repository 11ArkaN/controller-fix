using ControllerFix.Core.Controllers;

namespace ControllerFix.Core.Deadzone;

public sealed class DeadzoneProcessor
{
    private bool _leftCenterLocked = true;
    private bool _rightCenterLocked = true;

    public Axis2 Apply(Axis2 raw, double inner, double outer, bool radialMode)
    {
        inner = Math.Clamp(inner, 0, 0.95);
        outer = Math.Clamp(outer, 0, 0.95);

        if (inner + outer >= 0.98)
        {
            outer = 0.98 - inner;
        }

        return radialMode
            ? ApplyRadial(raw, inner, outer)
            : new Axis2(ApplyAxis(raw.X, inner, outer), ApplyAxis(raw.Y, inner, outer));
    }

    public ControllerSnapshot Apply(ControllerSnapshot snapshot, DeadzoneSettings settings)
    {
        DeadzoneSettings normalized = settings.Normalized();

        return snapshot.WithSticks(
            ApplyWithCenterLock(
                snapshot.LeftStick,
                normalized.LeftInner,
                normalized.LeftOuter,
                normalized.RadialMode,
                normalized.CenterLockEnabled,
                normalized.LeftCenterLock,
                normalized.CenterUnlockMargin,
                ref _leftCenterLocked),
            ApplyWithCenterLock(
                snapshot.RightStick,
                normalized.RightInner,
                normalized.RightOuter,
                normalized.RadialMode,
                normalized.CenterLockEnabled,
                normalized.RightCenterLock,
                normalized.CenterUnlockMargin,
                ref _rightCenterLocked));
    }

    public double CalibrateInner(IEnumerable<Axis2> restSamples, double margin = 0.03)
    {
        double maxDrift = restSamples.Select(sample => sample.Magnitude).DefaultIfEmpty(0).Max();
        return Math.Clamp(maxDrift + margin, 0.05, 0.35);
    }

    public void ResetCenterLock()
    {
        _leftCenterLocked = true;
        _rightCenterLocked = true;
    }

    public static double NormalizeThumb(short value)
    {
        return value < 0
            ? Math.Clamp(value / 32768.0, -1.0, 0.0)
            : Math.Clamp(value / 32767.0, 0.0, 1.0);
    }

    public static short ToXInputThumb(double value)
    {
        value = Math.Clamp(value, -1.0, 1.0);
        return value < 0
            ? (short)Math.Round(value * 32768.0)
            : (short)Math.Round(value * 32767.0);
    }

    public static byte ToXInputTrigger(double value)
    {
        return (byte)Math.Round(Math.Clamp(value, 0.0, 1.0) * byte.MaxValue);
    }

    private static Axis2 ApplyRadial(Axis2 raw, double inner, double outer)
    {
        double magnitude = raw.Magnitude;

        if (magnitude <= inner)
        {
            return Axis2.Zero;
        }

        if (magnitude <= double.Epsilon)
        {
            return Axis2.Zero;
        }

        double usableRange = 1.0 - inner - outer;
        if (usableRange <= double.Epsilon || magnitude >= 1.0 - outer)
        {
            return Normalize(raw);
        }

        double scaledMagnitude = (magnitude - inner) / usableRange;
        Axis2 direction = Normalize(raw);

        return new Axis2(direction.X * scaledMagnitude, direction.Y * scaledMagnitude);
    }

    private static double ApplyAxis(double value, double inner, double outer)
    {
        double magnitude = Math.Abs(value);
        if (magnitude <= inner)
        {
            return 0;
        }

        double usableRange = 1.0 - inner - outer;
        if (usableRange <= double.Epsilon || magnitude >= 1.0 - outer)
        {
            return Math.Sign(value);
        }

        double scaled = (magnitude - inner) / usableRange;
        return Math.Sign(value) * scaled;
    }

    private Axis2 ApplyWithCenterLock(
        Axis2 raw,
        double inner,
        double outer,
        bool radialMode,
        bool centerLockEnabled,
        double centerLock,
        double unlockMargin,
        ref bool locked)
    {
        if (!centerLockEnabled)
        {
            locked = false;
            return Apply(raw, inner, outer, radialMode);
        }

        double magnitude = raw.Magnitude;
        double lockRadius = Math.Max(inner, centerLock);
        double unlockRadius = Math.Min(0.95, lockRadius + unlockMargin);

        if (locked)
        {
            if (magnitude <= unlockRadius)
            {
                return Axis2.Zero;
            }

            locked = false;
        }
        else if (magnitude <= lockRadius)
        {
            locked = true;
            return Axis2.Zero;
        }

        return Apply(raw, inner, outer, radialMode);
    }

    private static Axis2 Normalize(Axis2 value)
    {
        double magnitude = value.Magnitude;
        return magnitude <= double.Epsilon
            ? Axis2.Zero
            : new Axis2(value.X / magnitude, value.Y / magnitude);
    }
}
