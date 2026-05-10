using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchRenamer.Models;

public abstract partial class RenameRule : ObservableObject
{
    [ObservableProperty]
    private bool _isEnabled = true;

    public abstract string RuleName { get; }

    public abstract string Apply(string originalName, int index);
}
