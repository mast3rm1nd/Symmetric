using System.Windows;
using Symmetric.ViewModels;

namespace Symmetric.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = new MainViewModel();
        DataContext = _viewModel;

        _viewModel.ClearCanvasRequested += OnClearCanvasRequested;
        _viewModel.SaveImageRequested += OnSaveImageRequested;
        _viewModel.UndoRequested += OnUndoRequested;
        DrawingCanvas.DrawingStarted += OnDrawingStarted;
    }

    private void OnClearCanvasRequested(object? sender, EventArgs e)
    {
        DrawingCanvas.Clear();
    }

    private void OnSaveImageRequested(object? sender, SaveImageEventArgs e)
    {
        var bitmap = DrawingCanvas.ExportToBitmap(withWhiteBackground: true);
        if (bitmap != null)
        {
            e.ExportService.ExportBitmapWithDialog(bitmap);
        }
    }

    private void OnDrawingStarted(object? sender, EventArgs e)
    {
        _viewModel.HideHint();
    }

    private void OnUndoRequested(object? sender, EventArgs e)
    {
        DrawingCanvas.Undo();
    }

    protected override void OnClosed(EventArgs e)
    {
        _viewModel.ClearCanvasRequested -= OnClearCanvasRequested;
        _viewModel.SaveImageRequested -= OnSaveImageRequested;
        _viewModel.UndoRequested -= OnUndoRequested;
        DrawingCanvas.DrawingStarted -= OnDrawingStarted;
        base.OnClosed(e);
    }
}
