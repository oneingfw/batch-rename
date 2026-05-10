using System.Collections.Generic;
using System.Threading.Tasks;
using BatchRenamer.Models;

namespace BatchRenamer.Services;

public interface IFileService
{
    Task<IList<FileInfoModel>> LoadFilesAsync(IEnumerable<string> filePaths);
    Task<IList<FileInfoModel>> LoadFolderAsync(string folderPath);
    Task<bool> RenameFileAsync(string oldPath, string newPath);
    bool FileExists(string path);
}
