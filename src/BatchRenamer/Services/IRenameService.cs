using System.Collections.Generic;
using BatchRenamer.Models;

namespace BatchRenamer.Services;

public interface IRenameService
{
    void UpdatePreview(IList<FileInfoModel> files, IList<RenameRule> rules);
    string CalculateNewName(string originalName, IList<RenameRule> rules, int index);
}
