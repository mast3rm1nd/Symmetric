using System.IO;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Symmetric.Utils;

namespace Symmetric.Services;

/// <summary>
/// Service for exporting visuals to image files.
/// </summary>
public sealed class ImageExportService : IImageExportService
{
    public bool ExportBitmapToPng(RenderTargetBitmap bitmap, string filePath)
    {
        try
        {
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));

            using var fileStream = new FileStream(filePath, FileMode.Create);
            encoder.Save(fileStream);

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public bool ExportBitmapWithDialog(RenderTargetBitmap bitmap)
    {
        var dialog = new SaveFileDialog
        {
            Filter = Constants.Export.PngFilter,
            FileName = Constants.Export.DefaultFileName,
            DefaultExt = ".png",
            AddExtension = true
        };

        if (dialog.ShowDialog() != true)
            return false;

        return ExportBitmapToPng(bitmap, dialog.FileName);
    }
}
