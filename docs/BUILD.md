# Windows 10/11 x64 构建说明

## 环境

- Windows 10 或 Windows 11 x64
- .NET 8 SDK
- 支持 OpenGL 3.3 的显卡及驱动

## 构建

在仓库根目录打开 PowerShell：

```powershell
dotnet restore .\src\JSUTCampusWalk\JSUTCampusWalk.csproj
dotnet build .\src\JSUTCampusWalk\JSUTCampusWalk.csproj -c Release
dotnet run --project .\src\JSUTCampusWalk\JSUTCampusWalk.csproj
```

## 当前原型说明

当前源码是第一阶段图形与输入原型：打开 OpenGL 3.3 窗口，显示测试地面和占位方块，支持 WASD 移动、鼠标视角、Shift 加速、Space/Ctrl 垂直移动、Esc 退出。

**它还没有加载 Blender 校园模型，也不等同于原 EXE 的完整功能。** 场景导出/导入、贴图、碰撞、阴影、设置界面和性能优化仍待实现。

GitHub Actions 会在 Windows runner 上自动执行 restore 和 build。首次 CI 结果通过后，再将构建产物作为测试版发布。
