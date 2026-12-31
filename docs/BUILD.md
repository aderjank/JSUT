# Windows 10/11 x64 构建说明

## 环境

- Windows 10 或 Windows 11 x64
- .NET 8 SDK
- 支持 OpenGL 3.3 的显卡及驱动

## 构建与运行

在仓库根目录打开 PowerShell：

```powershell
dotnet restore .\src\JSUTCampusWalk\JSUTCampusWalk.csproj
dotnet build .\src\JSUTCampusWalk\JSUTCampusWalk.csproj -c Release
dotnet run --project .\src\JSUTCampusWalk\JSUTCampusWalk.csproj
```

## 校园资源

程序从工作目录或程序目录下查找 `Assets/Campus/campus.obj`。若有模型文件，将自动加载；否则显示内置测试场景。OBJ 与 MTL 说明见 [MODEL_IMPORT.md](MODEL_IMPORT.md)。

## GitHub Actions 构建

每次推送到 main 后，Windows runner 会执行 restore、build、publish，并上传名为 `JSUTCampusWalk-win-x64` 的短期构件（保留 14 天）。从 Actions 对应运行记录页面底部的 Artifacts 下载 ZIP。

当前发布为依赖 .NET 8 Desktop Runtime 的框架依赖型构建。若需要免安装 .NET 的单文件版本，可在后续调整为 self-contained 发布。

## 当前原型边界

当前程序支持 OpenGL 3.3 窗口、OBJ 三角网格加载、MTL 的基础 Kd 颜色、WASD 移动、鼠标视角、Shift 加速、Space/Ctrl 垂直移动、Esc 退出。

尚未实现贴图渲染、真实地形碰撞、遮挡剔除、LOD、场景分块、阴影和设置界面。
