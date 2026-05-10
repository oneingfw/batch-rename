using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchRenamer.Models;

public partial class ReplaceRule : RenameRule
{
    public override string RuleName => "替换";

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _replaceText = string.Empty;

    [ObservableProperty]
    private bool _caseSensitive;

    public override string Apply(string originalName, int index)
    {
        if (string.IsNullOrEmpty(SearchText))
            return originalName;

        var comparison = CaseSensitive
            ? StringComparison.Ordinal
            : StringComparison.OrdinalIgnoreCase;

        return originalName.Replace(SearchText, ReplaceText, comparison);
    }
}
