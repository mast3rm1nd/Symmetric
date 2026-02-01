using System.Windows.Media;

namespace Symmetric.Utils;

/// <summary>
/// Application-wide constants to avoid magic numbers and strings.
/// </summary>
public static class Constants
{
    public static class Symmetry
    {
        public const int MinAxes = 1;
        public const int MaxAxes = 8;
        public const int DefaultAxes = 4;
        
        public const double MinRotationAngle = 0.0;
        public const double MaxRotationAngle = 180.0;
        public const double RotationAngleStep = 15.0;
        public const double DefaultRotationAngle = 0.0;
    }

    public static class Brush
    {
        public const double MinThickness = 1.0;
        public const double MaxThickness = 20.0;
        public const double DefaultThickness = 3.0;
    }

    public static class Canvas
    {
        public const double AxisLineThickness = 1.0;
        public const double AxisLineOpacity = 0.3;
        public static readonly DoubleCollection AxisLineDashArray = new([5, 3]);
    }

    public static class Window
    {
        public const double DefaultWidth = 1200;
        public const double DefaultHeight = 800;
        public const double MinWidth = 800;
        public const double MinHeight = 600;
    }

    public static class Export
    {
        public const double DefaultDpi = 96.0;
        public const string PngFilter = "PNG Image|*.png";
        public const string DefaultFileName = "symmetric_drawing.png";
    }
}
