using System.Collections.Generic;
using System.IO;
using BatchRenamer.Models;

namespace BatchRenamer.Services;

public class RenameService : IRenameService
{
    public void UpdatePreview(IList<FileInfoModel> files, IList<RenameRule> rules)
    {
        for (int i = 0; i < files.Count; i++)
        {
            var file = files[i];
            file.NewName = CalculateNewName(file.OriginalName, rules, i);
            file.HasChanged = file.OriginalName != file.NewName;
        }
    }

    public string CalculateNewName(string originalName, IList<RenameRule> rules, int index)
    {
        var currentName = originalName;

        foreach (var rule in rules)
        {
            if (rule.IsEnabled)
            {
                currentName = rule.Apply(currentName, index);
            }
        }

        return currentName;
    }
}
