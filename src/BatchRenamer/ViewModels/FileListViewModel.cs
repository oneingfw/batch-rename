using System.Collections.ObjectModel;
using BatchRenamer.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchRenamer.ViewModels;

public partial class FileListViewModel : ObservableObject
{
    public ObservableCollection<FileInfoModel> Files { get; } = new();
}
