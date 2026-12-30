using System.Windows;
using RetroPlayer.Devices.ViewModels;

namespace RetroPlayer.Devices.Views;

/// <summary>
/// Minimal view shell hosting DeviceCatalogViewModel for modal device selection.
/// </summary>
public partial class DeviceCatalogWindow : Window
{
    private readonly DeviceCatalogViewModel _viewModel;

    public DeviceCatalogWindow(DeviceCatalogViewModel viewModel)
    {
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        DataContext = _viewModel;
        _viewModel.RequestClose += OnRequestClose;

        InitializeComponent();
    }

    protected override void OnClosed(EventArgs e)
    {
        _viewModel.RequestClose -= OnRequestClose;
        base.OnClosed(e);
    }

    private void OnRequestClose(bool dialogResult) => DialogResult = dialogResult;
}