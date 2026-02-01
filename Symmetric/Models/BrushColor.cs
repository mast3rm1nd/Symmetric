using System.Windows.Media;

namespace Symmetric.Models;

/// <summary>
/// Represents a selectable brush color with display name.
/// </summary>
public sealed class BrushColor
{
    public string Name { get; }
    public Color Color { get; }
    public SolidColorBrush Brush { get; }

    public BrushColor(string name, Color color)
    {
        Name = name;
        Color = color;
        Brush = new SolidColorBrush(color);
        Brush.Freeze();
    }

    public static IReadOnlyList<BrushColor> DefaultColors { get; } =
    [
        new("Чёрный", Color.FromRgb(33, 33, 33)),
        new("Тёмно-синий", Color.FromRgb(21, 101, 192)),
        new("Индиго", Color.FromRgb(63, 81, 181)),
        new("Фиолетовый", Color.FromRgb(123, 31, 162)),
        new("Бирюзовый", Color.FromRgb(0, 151, 167)),
        new("Изумрудный", Color.FromRgb(0, 137, 123)),
        new("Зелёный", Color.FromRgb(56, 142, 60)),
        new("Оранжевый", Color.FromRgb(245, 124, 0)),
        new("Красный", Color.FromRgb(211, 47, 47)),
        new("Коричневый", Color.FromRgb(109, 76, 65)),
    ];

    public override string ToString() => Name;
}
