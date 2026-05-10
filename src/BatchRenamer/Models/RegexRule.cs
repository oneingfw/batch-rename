using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchRenamer.Models;

public partial class RegexRule : RenameRule
{
    public override string RuleName => "正则";

    [ObservableProperty]
    private string _pattern = string.Empty;

    [ObservableProperty]
    private string _replacement = string.Empty;

    [ObservableProperty]
    private bool _caseSensitive;

    public override string Apply(string originalName, int index)
    {
        if (string.IsNullOrEmpty(Pattern))
            return originalName;

        try
        {
            var options = CaseSensitive
                ? RegexOptions.None
                : RegexOptions.IgnoreCase;

            return Regex.Replace(originalName, Pattern, Replacement, options);
        }
        catch (RegexParseException)
        {
            return originalName;
        }
    }
}
