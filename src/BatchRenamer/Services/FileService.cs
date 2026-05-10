using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BatchRenamer.Models;

namespace BatchRenamer.Services;

public class FileService : IFileService
{
    public async Task<IList<FileInfoModel>> LoadFilesAsync(IEnumerable<string> filePaths)
    {
        var result = new List<FileInfoModel>();

        foreach (var filePath in filePaths)
        {
            if (File.Exists(filePath))
            {
                var info = new System.IO.FileInfo(filePath);
                result.Add(new FileInfoModel
                {
                    OriginalName = info.Name,
                    NewName = info.Name,
                    FilePath = filePath,
                    Directory = info.DirectoryName ?? string.Empty
                });
            }
        }

        return await Task.FromResult(result);
    }

    public async Task<IList<FileInfoModel>> LoadFolderAsync(string folderPath)
    {
        if (!Directory.Exists(folderPath))
            return new List<FileInfoModel>();

        var files = Directory.GetFiles(folderPath);
        return await LoadFilesAsync(files);
    }

    public async Task<bool> RenameFileAsync(string oldPath, string newPath)
    {
        try
        {
            if (oldPath == newPath)
                return true;

            if (File.Exists(newPath))
                return false;

            await Task.Run(() => File.Move(oldPath, newPath));
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool FileExists(string path)
    {
        return File.Exists(path);
    }
}
