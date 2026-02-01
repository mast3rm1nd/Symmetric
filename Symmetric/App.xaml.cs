using System.Windows;

namespace Symmetric;

/// <summary>
/// Application entry point and lifecycle management.
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Configure high-quality rendering for the entire application
        System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.Default;
    }
}
