using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using BatchRenamer.Models;
using BatchRenamer.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BatchRenamer.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly IFileService _fileService;
    private readonly IRenameService _renameService;
    private Window? _window;

    [ObservableProperty]
    private string _statusText = "准备就绪";

    [ObservableProperty]
    private bool _isProcessing;

    public FileListViewModel FileList { get; } = new();
    public RuleConfigViewModel RuleConfig { get; } = new();

    public MainWindowViewModel(IFileService fileService, IRenameService renameService)
    {
        _fileService = fileService;
        _renameService = renameService;

        RuleConfig.Rules.CollectionChanged += OnRulesCollectionChanged;
    }

    public void SetWindow(Window window)
    {
        _window = window;
    }

    private void OnRulesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // 监听新添加规则的属性变化
        if (e.NewItems != null)
        {
            foreach (RenameRule rule in e.NewItems)
            {
                rule.PropertyChanged += (_, _) => UpdatePreview();
            }
        }

        UpdatePreview();
    }

    [RelayCommand]
    private async Task OpenFilesAsync()
    {
        if (_window == null) return;

        var storage = _window.StorageProvider;
        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "选择文件",
            AllowMultiple = true
        });

        if (files.Count > 0)
        {
            var paths = files.Select(f => f.TryGetLocalPath() ?? string.Empty)
                             .Where(p => !string.IsNullOrEmpty(p))
                             .ToList();

            var loaded = await _fileService.LoadFilesAsync(paths);
            FileList.Files.Clear();
            foreach (var f in loaded)
                FileList.Files.Add(f);

            UpdatePreview();
            StatusText = $"已加载 {FileList.Files.Count} 个文件";
        }
    }

    [RelayCommand]
    private async Task OpenFolderAsync()
    {
        if (_window == null) return;

        var storage = _window.StorageProvider;
        var folders = await storage.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "选择文件夹",
            AllowMultiple = false
        });

        if (folders.Count > 0)
        {
            var path = folders[0].TryGetLocalPath();
            if (!string.IsNullOrEmpty(path))
            {
                var loaded = await _fileService.LoadFolderAsync(path);
                FileList.Files.Clear();
                foreach (var f in loaded)
                    FileList.Files.Add(f);

                UpdatePreview();
                StatusText = $"已加载 {FileList.Files.Count} 个文件";
            }
        }
    }

    [RelayCommand]
    private async Task ExecuteRenameAsync()
    {
        if (FileList.Files.Count == 0)
        {
            StatusText = "没有可重命名的文件";
            return;
        }

        if (RuleConfig.Rules.Count == 0)
        {
            StatusText = "请先添加重命名规则";
            return;
        }

        IsProcessing = true;
        var successCount = 0;
        var failCount = 0;
        var skipCount = 0;

        for (int i = 0; i < FileList.Files.Count; i++)
        {
            var file = FileList.Files[i];
            if (!file.HasChanged)
            {
                skipCount++;
                continue;
            }

            var oldPath = file.FullPath;
            var newPath = System.IO.Path.Combine(file.Directory, file.NewName);

            if (_fileService.FileExists(newPath))
            {
                skipCount++;
                continue;
            }

            var success = await _fileService.RenameFileAsync(oldPath, newPath);
            if (success)
            {
                file.OriginalName = file.NewName;
                file.HasChanged = false;
                successCount++;
            }
            else
            {
                failCount++;
            }

            StatusText = $"正在重命名... {i + 1}/{FileList.Files.Count}";
        }

        IsProcessing = false;
        StatusText = $"完成：成功 {successCount}，失败 {failCount}，跳过 {skipCount}";
    }

    private void UpdatePreview()
    {
        _renameService.UpdatePreview(
            FileList.Files.ToList(),
            RuleConfig.Rules.ToList()
        );
    }
}
