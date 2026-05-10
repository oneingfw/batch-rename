using Avalonia.Controls;
using Avalonia.Interactivity;
using BatchRenamer.Models;
using BatchRenamer.ViewModels;

namespace BatchRenamer.Views;

public partial class RulePanelView : UserControl
{
    public RulePanelView()
    {
        InitializeComponent();
    }

    private void OnRemoveRuleClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is RenameRule rule)
        {
            if (DataContext is RuleConfigViewModel viewModel)
            {
                viewModel.RemoveRuleCommand.Execute(rule);
            }
        }
    }
}
