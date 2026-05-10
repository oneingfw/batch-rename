using Avalonia.Controls;
using BatchRenamer.ViewModels;

namespace BatchRenamer.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            if (DataContext is MainWindowViewModel viewModel)
            {
                viewModel.SetWindow(this);
            }
        };
    }
}
