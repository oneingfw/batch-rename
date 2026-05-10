using System.Globalization;
using BatchRenamer.Models.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchRenamer.Models;

public partial class CaseRule : RenameRule
{
    public override string RuleName => "大小写";

    [ObservableProperty]
    private CaseType _caseType = CaseType.Upper;

    public bool IsUpper
    {
        get => CaseType == CaseType.Upper;
        set { if (value) CaseType = CaseType.Upper; }
    }

    public bool IsLower
    {
        get => CaseType == CaseType.Lower;
        set { if (value) CaseType = CaseType.Lower; }
    }

    public bool IsTitleCase
    {
        get => CaseType == CaseType.TitleCase;
        set { if (value) CaseType = CaseType.TitleCase; }
    }

    public override string Apply(string originalName, int index)
    {
        var nameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(originalName);
        var extension = System.IO.Path.GetExtension(originalName);

        var result = CaseType switch
        {
            CaseType.Upper => nameWithoutExt.ToUpper(),
            CaseType.Lower => nameWithoutExt.ToLower(),
            CaseType.TitleCase => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(nameWithoutExt.ToLower()),
            _ => nameWithoutExt
        };

        return result + extension;
    }
}
