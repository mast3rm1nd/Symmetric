using Symmetric.Utils;

namespace Symmetric.Models;

/// <summary>
/// Holds the current symmetry configuration.
/// </summary>
public sealed class SymmetrySettings : ObservableObject
{
    private int _axisCount = Constants.Symmetry.DefaultAxes;

    public int AxisCount
    {
        get => _axisCount;
        set => SetProperty(ref _axisCount, Math.Clamp(value, Constants.Symmetry.MinAxes, Constants.Symmetry.MaxAxes));
    }

    /// <summary>
    /// Gets the angle in degrees between each symmetry axis.
    /// </summary>
    public double AxisAngleDegrees => 360.0 / AxisCount;

    /// <summary>
    /// Gets the angle in radians between each symmetry axis.
    /// </summary>
    public double AxisAngleRadians => Math.PI * 2 / AxisCount;
}
