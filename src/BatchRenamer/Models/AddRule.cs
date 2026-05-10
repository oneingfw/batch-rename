using BatchRenamer.Models.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchRenamer.Models;

public partial class AddRule : RenameRule
{
    public override string RuleName => "添加";

    [ObservableProperty]
    private AddPosition _position = AddPosition.Prefix;

    [ObservableProperty]
    private string _text = string.Empty;

    public bool IsPrefix
    {
        get => Position == AddPosition.Prefix;
        set { if (value) Position = AddPosition.Prefix; }
    }

    public bool IsSuffix
    {
        get => Position == AddPosition.Suffix;
        set { if (value) Position = AddPosition.Suffix; }
    }

    public override string Apply(string originalName, int index)
    {
        if (string.IsNullOrEmpty(Text))
            return originalName;

        return Position == AddPosition.Prefix
            ? Text + originalName
            : originalName + Text;
    }
}
