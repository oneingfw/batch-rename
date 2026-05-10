using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchRenamer.Models;

public partial class FileInfoModel : ObservableObject
{
    [ObservableProperty]
    private string _originalName = string.Empty;

    [ObservableProperty]
    private string _newName = string.Empty;

    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string _directory = string.Empty;

    [ObservableProperty]
    private bool _hasChanged;

    public string FullPath => System.IO.Path.Combine(Directory, OriginalName);
}
