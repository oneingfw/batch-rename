using BatchRenamer.Models.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchRenamer.Models;

public partial class NumberRule : RenameRule
{
    public override string RuleName => "编号";

    [ObservableProperty]
    private int _startNumber = 1;

    [ObservableProperty]
    private int _step = 1;

    [ObservableProperty]
    private int _digits = 3;

    [ObservableProperty]
    private AddPosition _position = AddPosition.Prefix;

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
        var number = StartNumber + (index * Step);
        var numberStr = number.ToString().PadLeft(Digits, '0');

        return Position == AddPosition.Prefix
            ? numberStr + originalName
            : originalName + numberStr;
    }
}
