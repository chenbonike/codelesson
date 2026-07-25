# SOLIDWORKS 模型信息插件

这是一个可直接二次开发的 SOLIDWORKS C# COM Add-in 示例。插件加载后会在
**工具 > 模型信息助手** 中加入“显示模型信息”命令，用来显示当前文档的名称、
类型、保存路径和当前配置。

## 环境要求

- Windows 10/11
- SOLIDWORKS 2020 或更高版本
- Visual Studio 2022（安装“.NET 桌面开发”工作负载）
- .NET Framework 4.8 Developer Pack

## 编译

项目默认从 `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist` 引用
SOLIDWORKS API 程序集。如果 SOLIDWORKS 安装在别处，可以传入路径：

```powershell
dotnet build .\SolidWorksModelInfo.sln -p:SolidWorksApiDir="D:\SOLIDWORKS\api\redist"
```

也可以在 Visual Studio 中打开 `SolidWorksModelInfo.sln` 后直接生成。

## 安装与卸载

以管理员身份打开 **Developer PowerShell for VS 2022**，执行：

```powershell
# 安装（按实际输出目录调整路径）
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe" `
  .\src\SolidWorksModelInfo\bin\Debug\net48\SolidWorksModelInfo.dll /codebase

# 卸载
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe" `
  .\src\SolidWorksModelInfo\bin\Debug\net48\SolidWorksModelInfo.dll /unregister
```

重新启动 SOLIDWORKS，然后在 **工具 > 加载项** 中确认“模型信息助手”已勾选。

## 项目结构

- `src/SolidWorksModelInfo/ModelInfoAddin.cs`：加载项生命周期、COM 注册和命令栏。
- `src/SolidWorksModelInfo/ModelInfoService.cs`：读取当前模型信息，便于继续扩展。

> SOLIDWORKS 只运行于 Windows；在 Linux/macOS 上可以查看和修改源码，但无法编译
> 或运行此插件。
