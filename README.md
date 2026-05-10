# BatchRenamer

一个使用 C# 和 Avalonia UI 构建的批量文件重命名工具，采用 MVVM 模式。

## 功能概述

- **文件导入**：支持按钮选择或拖拽文件夹/多个文件到界面
- **多种重命名规则**：替换、添加前缀/后缀、编号序列、大小写转换、正则表达式
- **实时预览**：文件列表实时显示原始名称和预览新名称
- **安全执行**：处理重命名冲突并反馈结果
- **跨平台支持**：Windows、macOS、Linux

## 界面布局

简洁现代风格，左侧规则配置区，右侧文件预览列表。

## 技术栈

- .NET 8
- Avalonia UI 11
- MVVM 模式（使用 CommunityToolkit.Mvvm）

## 项目结构

```
BatchRenamer/
├── Models/          # 数据模型
├── ViewModels/      # 视图模型
├── Views/           # 视图（AXAML 文件）
├── Services/        # 业务逻辑服务
├── Converters/      # 值转换器
└── Assets/          # 资源文件
```

## 构建与运行

```bash
# 还原依赖
dotnet restore

# 构建项目
dotnet build

# 运行应用
dotnet run --project src/BatchRenamer
```

## 文档

- [项目计划](PROJECT_PLAN.md)
- [需求文档](REQUIREMENTS.md)
- [项目规范](SPECIFICATIONS.md)