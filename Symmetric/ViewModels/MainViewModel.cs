using System.Collections.ObjectModel;
using System.Windows.Input;
using Symmetric.Models;
using Symmetric.Services;
using Symmetric.Utils;

namespace Symmetric.ViewModels;

/// <summary>
/// Main view model for the Symmetric application.
/// </summary>
public sealed class MainViewModel : ObservableObject
{
    private readonly IImageExportService _imageExportService;

    private int _symmetryAxes = Constants.Symmetry.DefaultAxes;
    private double _rotationAngle = Constants.Symmetry.DefaultRotationAngle;
    private double _brushThickness = Constants.Brush.DefaultThickness;
    private BrushColor _selectedColor;
    private bool _showHint = true;
    private bool _isBezierMode;

    public MainViewModel() : this(new ImageExportService())
    {
    }

    public MainViewModel(IImageExportService imageExportService)
    {
        _imageExportService = imageExportService;
        _selectedColor = AvailableColors[0];

        ClearCanvasCommand = new RelayCommand(ExecuteClearCanvas);
        SaveImageCommand = new RelayCommand(ExecuteSaveImage);
        ToggleBezierModeCommand = new RelayCommand(ExecuteToggleBezierMode);
        UndoCommand = new RelayCommand(ExecuteUndo);
    }

    #region Properties

    public ObservableCollection<BrushColor> AvailableColors { get; } = new(BrushColor.DefaultColors);

    public int SymmetryAxes
    {
        get => _symmetryAxes;
        set => SetProperty(ref _symmetryAxes, Math.Clamp(value, Constants.Symmetry.MinAxes, Constants.Symmetry.MaxAxes));
    }

    public double RotationAngle
    {
        get => _rotationAngle;
        set => SetProperty(ref _rotationAngle, Math.Clamp(value, Constants.Symmetry.MinRotationAngle, Constants.Symmetry.MaxRotationAngle));
    }

    public double BrushThickness
    {
        get => _brushThickness;
        set => SetProperty(ref _brushThickness, Math.Clamp(value, Constants.Brush.MinThickness, Constants.Brush.MaxThickness));
    }

    public BrushColor SelectedColor
    {
        get => _selectedColor;
        set => SetProperty(ref _selectedColor, value);
    }

    public bool ShowHint
    {
        get => _showHint;
        set => SetProperty(ref _showHint, value);
    }

    public bool IsBezierMode
    {
        get => _isBezierMode;
        set => SetProperty(ref _isBezierMode, value);
    }

    public int MinSymmetryAxes => Constants.Symmetry.MinAxes;
    public int MaxSymmetryAxes => Constants.Symmetry.MaxAxes;
    public double MinRotationAngle => Constants.Symmetry.MinRotationAngle;
    public double MaxRotationAngle => Constants.Symmetry.MaxRotationAngle;
    public double RotationAngleStep => Constants.Symmetry.RotationAngleStep;
    public double MinBrushThickness => Constants.Brush.MinThickness;
    public double MaxBrushThickness => Constants.Brush.MaxThickness;

    #endregion

    #region Commands

    public ICommand ClearCanvasCommand { get; }
    public ICommand SaveImageCommand { get; }
    public ICommand ToggleBezierModeCommand { get; }
    public ICommand UndoCommand { get; }

    public event EventHandler? ClearCanvasRequested;
    public event EventHandler<SaveImageEventArgs>? SaveImageRequested;
    public event EventHandler? UndoRequested;

    private void ExecuteClearCanvas()
    {
        ClearCanvasRequested?.Invoke(this, EventArgs.Empty);
    }

    private void ExecuteSaveImage()
    {
        SaveImageRequested?.Invoke(this, new SaveImageEventArgs(_imageExportService));
    }

    private void ExecuteToggleBezierMode()
    {
        IsBezierMode = !IsBezierMode;
    }

    private void ExecuteUndo()
    {
        UndoRequested?.Invoke(this, EventArgs.Empty);
    }

    #endregion

    #region Methods

    public void HideHint()
    {
        if (_showHint)
        {
            ShowHint = false;
        }
    }

    #endregion
}

public sealed class SaveImageEventArgs : EventArgs
{
    public IImageExportService ExportService { get; }

    public SaveImageEventArgs(IImageExportService exportService)
    {
        ExportService = exportService;
    }
}
