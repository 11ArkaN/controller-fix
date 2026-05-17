using ControllerFix.Core.Controllers;
using ControllerFix.Core.Deadzone;

namespace ControllerFix.Tests;

public sealed class DeadzoneProcessorTests
{
    private readonly DeadzoneProcessor _processor = new();

    [Fact]
    public void Apply_ReturnsZero_WhenInsideRadialInnerDeadzone()
    {
        Axis2 result = _processor.Apply(new Axis2(0.08, 0.06), 0.12, 0.02, radialMode: true);

        Assert.Equal(Axis2.Zero, result);
    }

    [Fact]
    public void Apply_ScalesRadialMagnitude_OutsideInnerDeadzone()
    {
        Axis2 result = _processor.Apply(new Axis2(0.56, 0), 0.12, 0.02, radialMode: true);

        Assert.Equal(0.5116, result.X, precision: 3);
        Assert.Equal(0, result.Y, precision: 3);
    }

    [Fact]
    public void Apply_PreservesDiagonalDirection_InRadialMode()
    {
        Axis2 result = _processor.Apply(new Axis2(0.3, 0.3), 0.12, 0.02, radialMode: true);

        Assert.True(result.X > 0);
        Assert.True(result.Y > 0);
        Assert.Equal(result.X, result.Y, precision: 6);
    }

    [Fact]
    public void Apply_ClampsToEdge_WhenInsideOuterDeadzone()
    {
        Axis2 result = _processor.Apply(new Axis2(0.99, 0), 0.12, 0.02, radialMode: true);

        Assert.Equal(1, result.X, precision: 6);
        Assert.Equal(0, result.Y, precision: 6);
    }

    [Fact]
    public void Apply_AxialMode_ProcessesAxesIndependently()
    {
        Axis2 result = _processor.Apply(new Axis2(0.2, 0.05), 0.1, 0.02, radialMode: false);

        Assert.True(result.X > 0);
        Assert.Equal(0, result.Y, precision: 6);
    }

    [Fact]
    public void Apply_ProfileCenterLock_HoldsZeroUntilIntentionalMovement()
    {
        DeadzoneSettings settings = new(0.12, 0.02, 0.12, 0.02, true)
        {
            CenterLockEnabled = true,
            LeftCenterLock = 0.28,
            RightCenterLock = 0.28,
            CenterUnlockMargin = 0.08
        };

        ControllerSnapshot restingHigh = Snapshot(new Axis2(0.32, 0), Axis2.Zero);
        ControllerSnapshot filteredRest = _processor.Apply(restingHigh, settings);

        Assert.Equal(Axis2.Zero, filteredRest.LeftStick);

        ControllerSnapshot intentionalMove = Snapshot(new Axis2(0.50, 0), Axis2.Zero);
        ControllerSnapshot filteredMove = _processor.Apply(intentionalMove, settings);

        Assert.True(filteredMove.LeftStick.X > 0);
        Assert.Equal(0, filteredMove.LeftStick.Y, precision: 6);

        ControllerSnapshot returnedNearCenter = Snapshot(new Axis2(0.24, 0), Axis2.Zero);
        ControllerSnapshot filteredReturn = _processor.Apply(returnedNearCenter, settings);

        Assert.Equal(Axis2.Zero, filteredReturn.LeftStick);
    }

    [Fact]
    public void Apply_ProfileCenterLock_CanBeDisabled()
    {
        DeadzoneSettings settings = new(0.12, 0.02, 0.12, 0.02, true)
        {
            CenterLockEnabled = false,
            LeftCenterLock = 0.40,
            RightCenterLock = 0.40
        };

        ControllerSnapshot filtered = _processor.Apply(Snapshot(new Axis2(0.30, 0), Axis2.Zero), settings);

        Assert.True(filtered.LeftStick.X > 0);
    }

    [Theory]
    [InlineData(short.MinValue, -1.0)]
    [InlineData(0, 0.0)]
    [InlineData(short.MaxValue, 1.0)]
    public void NormalizeThumb_MapsXInputRange(short raw, double expected)
    {
        Assert.Equal(expected, DeadzoneProcessor.NormalizeThumb(raw), precision: 6);
    }

    [Fact]
    public void CalibrateInner_UsesLargestRestMagnitudePlusMargin()
    {
        double result = _processor.CalibrateInner([new Axis2(0.07, 0), new Axis2(0.02, 0.02)]);

        Assert.Equal(0.10, result, precision: 2);
    }

    private static ControllerSnapshot Snapshot(Axis2 left, Axis2 right)
    {
        return new ControllerSnapshot(
            true,
            new HashSet<ControllerButton>(),
            0,
            0,
            left,
            right,
            1,
            DateTimeOffset.UtcNow);
    }
}
