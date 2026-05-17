namespace ControllerFix.Core.Controllers;

public readonly record struct Axis2(double X, double Y)
{
    public static Axis2 Zero { get; } = new(0, 0);

    public double Magnitude => Math.Sqrt((X * X) + (Y * Y));
}
