using System.Windows.Media.Imaging;

namespace Symmetric.Services;

/// <summary>
/// Service interface for exporting visuals to image files.
/// </summary>
public interface IImageExportService
{
    /// <summary>
    /// Exports a bitmap to a PNG file.
    /// </summary>
    /// <param name="bitmap">The bitmap to export.</param>
    /// <param name="filePath">The destination file path.</param>
    /// <returns>True if export was successful, false otherwise.</returns>
    bool ExportBitmapToPng(RenderTargetBitmap bitmap, string filePath);

    /// <summary>
    /// Shows a save file dialog and exports the bitmap if a path is selected.
    /// </summary>
    /// <param name="bitmap">The bitmap to export.</param>
    /// <returns>True if export was successful, false if cancelled or failed.</returns>
    bool ExportBitmapWithDialog(RenderTargetBitmap bitmap);
}
