using System.Windows;
using System.Windows.Media;

namespace Symmetric.Models;

/// <summary>
/// Represents a single stroke segment between two points.
/// </summary>
public readonly struct StrokeSegment
{
    public Point StartPoint { get; }
    public Point EndPoint { get; }

    public StrokeSegment(Point startPoint, Point endPoint)
    {
        StartPoint = startPoint;
        EndPoint = endPoint;
    }
}

/// <summary>
/// Represents a complete drawing stroke with its visual properties.
/// </summary>
public sealed class DrawingStroke
{
    public List<Point> Points { get; } = [];
    public Color Color { get; }
    public double Thickness { get; }

    public DrawingStroke(Color color, double thickness)
    {
        Color = color;
        Thickness = thickness;
    }

    public void AddPoint(Point point)
    {
        Points.Add(point);
    }

    public IEnumerable<StrokeSegment> GetSegments()
    {
        for (int i = 1; i < Points.Count; i++)
        {
            yield return new StrokeSegment(Points[i - 1], Points[i]);
        }
    }
}
