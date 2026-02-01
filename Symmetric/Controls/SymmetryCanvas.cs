using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Symmetric.Utils;

namespace Symmetric.Controls;

/// <summary>
/// Base class for all drawable shapes.
/// </summary>
internal abstract class ShapeData
{
    public Color StrokeColor { get; init; }
    public double StrokeThickness { get; init; }

    public abstract void Draw(DrawingContext dc, Point center, double rotationOffset,
        double sectorAngle, int symmetryAxes, double canvasWidth, double canvasHeight);

    protected Pen CreatePen()
    {
        var brush = new SolidColorBrush(StrokeColor);
        brush.Freeze();
        var pen = new Pen(brush, StrokeThickness)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
            LineJoin = PenLineJoin.Round
        };
        pen.Freeze();
        return pen;
    }

    protected static Point RotatePoint(Point point, Point center, double angle)
    {
        var cos = Math.Cos(angle);
        var sin = Math.Sin(angle);
        var dx = point.X - center.X;
        var dy = point.Y - center.Y;
        return new Point(center.X + dx * cos - dy * sin, center.Y + dx * sin + dy * cos);
    }

    protected static Point MirrorPoint(Point point, Point center, double axisAngle)
    {
        var dx = point.X - center.X;
        var dy = point.Y - center.Y;
        var cos2 = Math.Cos(2 * axisAngle);
        var sin2 = Math.Sin(2 * axisAngle);
        return new Point(center.X + dx * cos2 + dy * sin2, center.Y + dx * sin2 - dy * cos2);
    }

    protected Point ToAbsolute(Point relative, double width, double height) =>
        new(relative.X * width, relative.Y * height);
}

/// <summary>
/// Freehand stroke data.
/// </summary>
internal sealed class FreehandData : ShapeData
{
    public List<Point> Points { get; } = [];

    public override void Draw(DrawingContext dc, Point center, double rotationOffset,
        double sectorAngle, int symmetryAxes, double canvasWidth, double canvasHeight)
    {
        if (Points.Count < 2) return;

        var pen = CreatePen();
        for (int i = 1; i < Points.Count; i++)
        {
            var start = ToAbsolute(Points[i - 1], canvasWidth, canvasHeight);
            var end = ToAbsolute(Points[i], canvasWidth, canvasHeight);
            DrawSymmetricLine(dc, pen, start, end, center, rotationOffset, sectorAngle, symmetryAxes);
        }
    }

    private static void DrawSymmetricLine(DrawingContext dc, Pen pen, Point start, Point end,
        Point center, double rotationOffset, double sectorAngle, int symmetryAxes)
    {
        for (int i = 0; i < symmetryAxes; i++)
        {
            // Keep the base stroke aligned with the cursor; axes rotate via mirror only.
            var rotationAngle = 2 * sectorAngle * i;
            dc.DrawLine(pen, RotatePoint(start, center, rotationAngle), RotatePoint(end, center, rotationAngle));

            var mirrorAxisAngle = sectorAngle * i + rotationOffset;
            dc.DrawLine(pen, MirrorPoint(start, center, mirrorAxisAngle), MirrorPoint(end, center, mirrorAxisAngle));
        }
    }
}

/// <summary>
/// Bezier curve data.
/// </summary>
internal sealed class BezierData : ShapeData
{
    public Point StartPoint { get; set; }
    public Point ControlPoint1 { get; set; }
    public Point ControlPoint2 { get; set; }
    public Point EndPoint { get; set; }

    public override void Draw(DrawingContext dc, Point center, double rotationOffset,
        double sectorAngle, int symmetryAxes, double canvasWidth, double canvasHeight)
    {
        var pen = CreatePen();
        var start = ToAbsolute(StartPoint, canvasWidth, canvasHeight);
        var cp1 = ToAbsolute(ControlPoint1, canvasWidth, canvasHeight);
        var cp2 = ToAbsolute(ControlPoint2, canvasWidth, canvasHeight);
        var end = ToAbsolute(EndPoint, canvasWidth, canvasHeight);

        for (int i = 0; i < symmetryAxes; i++)
        {
            // Keep the base curve aligned with the cursor; axes rotate via mirror only.
            var rotationAngle = 2 * sectorAngle * i;
            DrawBezier(dc, pen,
                RotatePoint(start, center, rotationAngle),
                RotatePoint(cp1, center, rotationAngle),
                RotatePoint(cp2, center, rotationAngle),
                RotatePoint(end, center, rotationAngle));

            var mirrorAxisAngle = sectorAngle * i + rotationOffset;
            DrawBezier(dc, pen,
                MirrorPoint(start, center, mirrorAxisAngle),
                MirrorPoint(cp1, center, mirrorAxisAngle),
                MirrorPoint(cp2, center, mirrorAxisAngle),
                MirrorPoint(end, center, mirrorAxisAngle));
        }
    }

    private static void DrawBezier(DrawingContext dc, Pen pen, Point start, Point cp1, Point cp2, Point end)
    {
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(start, false, false);
            ctx.BezierTo(cp1, cp2, end, true, false);
        }
        geometry.Freeze();
        dc.DrawGeometry(null, pen, geometry);
    }
}

/// <summary>
/// High-performance canvas for symmetrical drawing with Bezier curves support.
/// </summary>
public class SymmetryCanvas : FrameworkElement
{
    #region Dependency Properties

    public static readonly DependencyProperty SymmetryAxesProperty =
        DependencyProperty.Register(nameof(SymmetryAxes), typeof(int), typeof(SymmetryCanvas),
            new FrameworkPropertyMetadata(Constants.Symmetry.DefaultAxes,
                FrameworkPropertyMetadataOptions.AffectsRender, OnSymmetrySettingsChanged));

    public static readonly DependencyProperty RotationAngleProperty =
        DependencyProperty.Register(nameof(RotationAngle), typeof(double), typeof(SymmetryCanvas),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender, OnSymmetrySettingsChanged));

    public static readonly DependencyProperty BrushColorProperty =
        DependencyProperty.Register(nameof(BrushColor), typeof(Color), typeof(SymmetryCanvas),
            new PropertyMetadata(Colors.Black));

    public static readonly DependencyProperty BrushThicknessProperty =
        DependencyProperty.Register(nameof(BrushThickness), typeof(double), typeof(SymmetryCanvas),
            new PropertyMetadata(Constants.Brush.DefaultThickness));

    public static readonly DependencyProperty IsBezierModeProperty =
        DependencyProperty.Register(nameof(IsBezierMode), typeof(bool), typeof(SymmetryCanvas),
            new PropertyMetadata(false, OnBezierModeChanged));

    public int SymmetryAxes
    {
        get => (int)GetValue(SymmetryAxesProperty);
        set => SetValue(SymmetryAxesProperty, value);
    }

    public double RotationAngle
    {
        get => (double)GetValue(RotationAngleProperty);
        set => SetValue(RotationAngleProperty, value);
    }

    public Color BrushColor
    {
        get => (Color)GetValue(BrushColorProperty);
        set => SetValue(BrushColorProperty, value);
    }

    public double BrushThickness
    {
        get => (double)GetValue(BrushThicknessProperty);
        set => SetValue(BrushThicknessProperty, value);
    }

    public bool IsBezierMode
    {
        get => (bool)GetValue(IsBezierModeProperty);
        set => SetValue(IsBezierModeProperty, value);
    }

    #endregion

    #region Events

    public event EventHandler? DrawingStarted;

    #endregion

    #region Private Fields

    private readonly VisualCollection _visuals;
    private readonly DrawingVisual _backgroundVisual;
    private readonly DrawingVisual _axesVisual;
    private readonly DrawingVisual _drawingVisual;
    private readonly DrawingVisual _previewVisual;
    private readonly DrawingVisual _controlPointsVisual;

    private readonly List<ShapeData> _shapes = [];
    private FreehandData? _currentFreehand;

    private Point? _lastPoint;
    private bool _isDrawing;

    // Bezier state
    private int _bezierClickCount;
    private Point _bezierStart;
    private Point _bezierControl1;
    private Point _bezierControl2;
    private Point _currentMousePos;

    // Control point appearance
    private static readonly double ControlPointRadius = 6;
    private static readonly double ControlPointInnerRadius = 4;
    
    private static readonly SolidColorBrush StartPointBrush = CreateFrozenBrush(Color.FromRgb(76, 175, 80));    // Green
    private static readonly SolidColorBrush Control1Brush = CreateFrozenBrush(Color.FromRgb(33, 150, 243));    // Blue
    private static readonly SolidColorBrush Control2Brush = CreateFrozenBrush(Color.FromRgb(156, 39, 176));    // Purple
    private static readonly SolidColorBrush EndPointBrush = CreateFrozenBrush(Color.FromRgb(244, 67, 54));     // Red
    private static readonly SolidColorBrush WhiteBrush = CreateFrozenBrush(Colors.White);
    private static readonly Pen ControlLinePen = CreateFrozenPen(Color.FromArgb(128, 100, 100, 100), 1, [4, 2]);

    #endregion

    #region Constructor

    public SymmetryCanvas()
    {
        _visuals = new VisualCollection(this);
        _backgroundVisual = new DrawingVisual();
        _axesVisual = new DrawingVisual();
        _drawingVisual = new DrawingVisual();
        _previewVisual = new DrawingVisual();
        _controlPointsVisual = new DrawingVisual();

        _visuals.Add(_backgroundVisual);
        _visuals.Add(_axesVisual);
        _visuals.Add(_drawingVisual);
        _visuals.Add(_previewVisual);
        _visuals.Add(_controlPointsVisual);

        Cursor = Cursors.Cross;
        RenderOptions.SetEdgeMode(this, EdgeMode.Unspecified);

        Loaded += OnLoaded;
        SizeChanged += OnSizeChanged;
    }

    private static SolidColorBrush CreateFrozenBrush(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private static Pen CreateFrozenPen(Color color, double thickness, double[]? dashArray = null)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        var pen = new Pen(brush, thickness);
        if (dashArray != null)
        {
            pen.DashStyle = new DashStyle(dashArray, 0);
        }
        pen.Freeze();
        return pen;
    }

    #endregion

    #region Visual Tree Overrides

    protected override int VisualChildrenCount => _visuals.Count;

    protected override Visual GetVisualChild(int index)
    {
        if (index < 0 || index >= _visuals.Count)
            throw new ArgumentOutOfRangeException(nameof(index));
        return _visuals[index];
    }

    #endregion

    #region Event Handlers

    private void OnLoaded(object sender, RoutedEventArgs e) => RedrawAll();
    private void OnSizeChanged(object sender, SizeChangedEventArgs e) => RedrawAll();

    private static void OnSymmetrySettingsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SymmetryCanvas canvas) canvas.RedrawAll();
    }

    private static void OnBezierModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SymmetryCanvas canvas)
        {
            canvas.CancelCurrentOperation();
            canvas.UpdateCursor();
        }
    }

    #endregion

    #region Mouse Handling

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        if (ActualWidth <= 0 || ActualHeight <= 0) return;

        var pos = e.GetPosition(this);
        var relativePos = ToRelative(pos);

        if (IsBezierMode)
        {
            HandleBezierClick(relativePos);
        }
        else
        {
            StartFreehand(pos, relativePos);
        }

        DrawingStarted?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        var pos = e.GetPosition(this);
        _currentMousePos = ToRelative(pos);

        if (IsBezierMode && _bezierClickCount > 0)
        {
            UpdateBezierPreview();
        }
        else if (_isDrawing && !IsBezierMode)
        {
            ContinueFreehand(pos, _currentMousePos);
        }
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonUp(e);

        if (!IsBezierMode && _isDrawing)
        {
            FinishFreehand();
        }

        ReleaseMouseCapture();
    }

    protected override void OnMouseRightButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseRightButtonDown(e);
        CancelCurrentOperation();
    }

    private void CancelCurrentOperation()
    {
        _isDrawing = false;
        _lastPoint = null;
        _currentFreehand = null;
        _bezierClickCount = 0;
        ClearPreview();
        ClearControlPoints();
        UpdateCursor();
    }

    private void UpdateCursor()
    {
        if (IsBezierMode)
        {
            Cursor = _bezierClickCount switch
            {
                0 => Cursors.Cross,      // Начальная точка
                1 => Cursors.Cross,      // Конечная точка
                2 => Cursors.Hand,       // Контрольная точка 1
                3 => Cursors.Hand,       // Контрольная точка 2
                _ => Cursors.Cross
            };
        }
        else
        {
            Cursor = Cursors.Cross;
        }
    }

    #endregion

    #region Freehand Drawing

    private void StartFreehand(Point absolutePos, Point relativePos)
    {
        _isDrawing = true;
        _lastPoint = absolutePos;

        _currentFreehand = new FreehandData
        {
            StrokeColor = BrushColor,
            StrokeThickness = BrushThickness
        };
        _currentFreehand.Points.Add(relativePos);

        CaptureMouse();
    }

    private void ContinueFreehand(Point absolutePos, Point relativePos)
    {
        if (_currentFreehand == null || _lastPoint == null) return;

        _currentFreehand.Points.Add(relativePos);
        DrawSegmentToMain(_lastPoint.Value, absolutePos);
        _lastPoint = absolutePos;
    }

    private void FinishFreehand()
    {
        if (_currentFreehand != null && _currentFreehand.Points.Count > 1)
        {
            _shapes.Add(_currentFreehand);
        }
        _isDrawing = false;
        _lastPoint = null;
        _currentFreehand = null;
    }

    #endregion

    #region Bezier Drawing

    private void HandleBezierClick(Point relativePos)
    {
        _bezierClickCount++;

        switch (_bezierClickCount)
        {
            case 1:
                // Начальная точка
                _bezierStart = relativePos;
                CaptureMouse();
                break;
            case 2:
                // Конечная точка
                _bezierControl2 = relativePos; // Временно храним конечную точку в _bezierControl2
                break;
            case 3:
                // Первая контрольная точка
                _bezierControl1 = relativePos;
                break;
            case 4:
                // Вторая контрольная точка и завершение
                var bezier = new BezierData
                {
                    StrokeColor = BrushColor,
                    StrokeThickness = BrushThickness,
                    StartPoint = _bezierStart,
                    ControlPoint1 = _bezierControl1,
                    ControlPoint2 = relativePos,
                    EndPoint = _bezierControl2 // Используем сохранённую конечную точку
                };
                _shapes.Add(bezier);
                RedrawAllShapes();
                ClearPreview();
                ClearControlPoints();
                _bezierClickCount = 0;
                ReleaseMouseCapture();
                break;
        }

        UpdateCursor();
        UpdateBezierPreview();
    }

    private void UpdateBezierPreview()
    {
        if (_bezierClickCount == 0)
        {
            ClearPreview();
            ClearControlPoints();
            return;
        }

        // Determine points based on new click order:
        // 1: start, 2: end, 3: cp1, 4: cp2
        Point start = _bezierStart;
        Point end;
        Point cp1;
        Point cp2;

        switch (_bezierClickCount)
        {
            case 1:
                // Только начальная точка, конец следует за курсором
                end = _currentMousePos;
                cp1 = start;
                cp2 = end;
                break;
            case 2:
                // Начало и конец заданы, контрольные точки на прямой линии
                end = _bezierControl2;
                cp1 = new Point((start.X + end.X) / 2, (start.Y + end.Y) / 2);
                cp2 = cp1;
                break;
            case 3:
                // Начало, конец и первая контрольная точка заданы
                end = _bezierControl2;
                cp1 = _bezierControl1;
                cp2 = _currentMousePos;
                break;
            default:
                return;
        }

        // Draw Bezier preview
        var bezier = new BezierData
        {
            StrokeColor = BrushColor,
            StrokeThickness = BrushThickness,
            StartPoint = start,
            ControlPoint1 = cp1,
            ControlPoint2 = cp2,
            EndPoint = end
        };

        using (var dc = _previewVisual.RenderOpen())
        {
            if (ActualWidth > 0 && ActualHeight > 0)
            {
                var center = new Point(ActualWidth / 2, ActualHeight / 2);
                var rotationOffset = RotationAngle * Math.PI / 180.0;
                var sectorAngle = Math.PI / SymmetryAxes;
                bezier.Draw(dc, center, rotationOffset, sectorAngle, SymmetryAxes, ActualWidth, ActualHeight);
            }
        }

        // Draw control points and lines
        DrawControlPoints(start, end, cp1, cp2);
    }

    private void DrawControlPoints(Point start, Point end, Point cp1, Point cp2)
    {
        using var dc = _controlPointsVisual.RenderOpen();

        var startAbs = ToAbsolute(start);
        var endAbs = ToAbsolute(end);
        var cp1Abs = ToAbsolute(cp1);
        var cp2Abs = ToAbsolute(cp2);

        // Draw control lines (tangent handles) only when control points are set
        if (_bezierClickCount >= 3)
        {
            dc.DrawLine(ControlLinePen, startAbs, cp1Abs);
            dc.DrawLine(ControlLinePen, endAbs, cp2Abs);
        }

        // Draw points with labels based on new order
        DrawControlPoint(dc, startAbs, StartPointBrush, "1", _bezierClickCount >= 1);
        DrawControlPoint(dc, endAbs, EndPointBrush, "2", _bezierClickCount >= 2);
        
        if (_bezierClickCount >= 3)
        {
            DrawControlPoint(dc, cp1Abs, Control1Brush, "3", _bezierClickCount >= 3);
        }
        
        if (_bezierClickCount >= 4)
        {
            DrawControlPoint(dc, cp2Abs, Control2Brush, "4", false);
        }

        // Draw instruction text
        var instruction = _bezierClickCount switch
        {
            1 => "Кликните для конечной точки",
            2 => "Кликните для 1-й контрольной точки (у начала)",
            3 => "Кликните для 2-й контрольной точки (у конца)",
            _ => "Кликните для начальной точки"
        };

        var formattedText = new FormattedText(
            instruction,
            System.Globalization.CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface("Segoe UI"),
            12,
            new SolidColorBrush(Color.FromRgb(100, 100, 100)),
            VisualTreeHelper.GetDpi(this).PixelsPerDip);

        dc.DrawText(formattedText, new Point(10, ActualHeight - 25));
    }

    private void DrawControlPoint(DrawingContext dc, Point position, Brush brush, string label, bool isPlaced)
    {
        // Outer circle
        dc.DrawEllipse(brush, null, position, ControlPointRadius, ControlPointRadius);
        
        // Inner white circle
        dc.DrawEllipse(WhiteBrush, null, position, ControlPointInnerRadius, ControlPointInnerRadius);

        // Label
        if (isPlaced)
        {
            var labelBrush = new SolidColorBrush(Color.FromRgb(60, 60, 60));
            labelBrush.Freeze();
            
            var formattedText = new FormattedText(
                label,
                System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface("Segoe UI Semibold"),
                10,
                labelBrush,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);

            dc.DrawText(formattedText, new Point(position.X - 3, position.Y - 6));
        }
    }

    private void ClearControlPoints()
    {
        using var dc = _controlPointsVisual.RenderOpen();
        // Empty
    }

    #endregion

    #region Coordinate Conversion

    private Point ToRelative(Point absolute) => new(absolute.X / ActualWidth, absolute.Y / ActualHeight);
    private Point ToAbsolute(Point relative) => new(relative.X * ActualWidth, relative.Y * ActualHeight);

    #endregion

    #region Drawing Methods

    private void RedrawAll()
    {
        RedrawBackground();
        RedrawAxes();
        RedrawAllShapes();
    }

    private void RedrawBackground()
    {
        using var dc = _backgroundVisual.RenderOpen();
        if (ActualWidth <= 0 || ActualHeight <= 0) return;
        dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, ActualWidth, ActualHeight));
    }

    private void RedrawAxes()
    {
        using var dc = _axesVisual.RenderOpen();
        if (ActualWidth <= 0 || ActualHeight <= 0) return;

        var center = new Point(ActualWidth / 2, ActualHeight / 2);
        var maxRadius = Math.Max(ActualWidth, ActualHeight);
        var sectorAngle = Math.PI / SymmetryAxes;
        var rotationOffset = RotationAngle * Math.PI / 180.0;

        var axisPen = new Pen(
            new SolidColorBrush(Color.FromArgb((byte)(255 * Constants.Canvas.AxisLineOpacity), 128, 128, 128)),
            Constants.Canvas.AxisLineThickness)
        {
            DashStyle = new DashStyle(Constants.Canvas.AxisLineDashArray, 0)
        };
        axisPen.Freeze();

        for (int i = 0; i < SymmetryAxes; i++)
        {
            var angle = sectorAngle * i + rotationOffset;
            var endX = center.X + maxRadius * Math.Cos(angle);
            var endY = center.Y + maxRadius * Math.Sin(angle);
            var startX = center.X - maxRadius * Math.Cos(angle);
            var startY = center.Y - maxRadius * Math.Sin(angle);
            dc.DrawLine(axisPen, new Point(startX, startY), new Point(endX, endY));
        }
    }

    private void RedrawAllShapes()
    {
        using var dc = _drawingVisual.RenderOpen();
        if (ActualWidth <= 0 || ActualHeight <= 0) return;

        var center = new Point(ActualWidth / 2, ActualHeight / 2);
        var rotationOffset = RotationAngle * Math.PI / 180.0;
        var sectorAngle = Math.PI / SymmetryAxes;

        foreach (var shape in _shapes)
        {
            shape.Draw(dc, center, rotationOffset, sectorAngle, SymmetryAxes, ActualWidth, ActualHeight);
        }
    }

    private void DrawSegmentToMain(Point start, Point end)
    {
        using var dc = _drawingVisual.RenderOpen();

        var existingDrawing = _drawingVisual.Drawing;
        if (existingDrawing != null) dc.DrawDrawing(existingDrawing);

        var brush = new SolidColorBrush(BrushColor);
        brush.Freeze();
        var pen = new Pen(brush, BrushThickness)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
            LineJoin = PenLineJoin.Round
        };
        pen.Freeze();

        var center = new Point(ActualWidth / 2, ActualHeight / 2);
        var rotationOffset = RotationAngle * Math.PI / 180.0;
        var sectorAngle = Math.PI / SymmetryAxes;

        for (int i = 0; i < SymmetryAxes; i++)
        {
            // Keep the base stroke aligned with the cursor; axes rotate via mirror only.
            var rotationAngle = 2 * sectorAngle * i;
            dc.DrawLine(pen, RotatePoint(start, center, rotationAngle), RotatePoint(end, center, rotationAngle));

            var mirrorAxisAngle = sectorAngle * i + rotationOffset;
            dc.DrawLine(pen, MirrorPoint(start, center, mirrorAxisAngle), MirrorPoint(end, center, mirrorAxisAngle));
        }
    }

    private void ClearPreview()
    {
        using var dc = _previewVisual.RenderOpen();
    }

    private static Point RotatePoint(Point point, Point center, double angle)
    {
        var cos = Math.Cos(angle);
        var sin = Math.Sin(angle);
        var dx = point.X - center.X;
        var dy = point.Y - center.Y;
        return new Point(center.X + dx * cos - dy * sin, center.Y + dx * sin + dy * cos);
    }

    private static Point MirrorPoint(Point point, Point center, double axisAngle)
    {
        var dx = point.X - center.X;
        var dy = point.Y - center.Y;
        var cos2 = Math.Cos(2 * axisAngle);
        var sin2 = Math.Sin(2 * axisAngle);
        return new Point(center.X + dx * cos2 + dy * sin2, center.Y + dx * sin2 - dy * cos2);
    }

    public void Clear()
    {
        _shapes.Clear();
        CancelCurrentOperation();
        using var dc = _drawingVisual.RenderOpen();
    }

    public void Undo()
    {
        if (_shapes.Count > 0)
        {
            _shapes.RemoveAt(_shapes.Count - 1);
            RedrawAllShapes();
        }
    }

    public RenderTargetBitmap? ExportToBitmap(bool withWhiteBackground = true)
    {
        if (ActualWidth <= 0 || ActualHeight <= 0) return null;

        var width = (int)ActualWidth;
        var height = (int)ActualHeight;

        var bitmap = new RenderTargetBitmap(width, height,
            Constants.Export.DefaultDpi, Constants.Export.DefaultDpi, PixelFormats.Pbgra32);

        var exportVisual = new DrawingVisual();
        using (var dc = exportVisual.RenderOpen())
        {
            if (withWhiteBackground)
                dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, width, height));

            var center = new Point(width / 2.0, height / 2.0);
            var rotationOffset = RotationAngle * Math.PI / 180.0;
            var sectorAngle = Math.PI / SymmetryAxes;

            foreach (var shape in _shapes)
                shape.Draw(dc, center, rotationOffset, sectorAngle, SymmetryAxes, width, height);
        }

        bitmap.Render(exportVisual);
        return bitmap;
    }

    #endregion
}
