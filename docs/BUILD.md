# Windows 10/11 x64 构建说明

## 环境

- Windows 10 或 Windows 11 x64
- .NET 8 SDK（仅本地编译需要）
- 支持 OpenGL 3.3 的显卡及驱动

## 本地构建与运行

在仓库根目录打开 PowerShell：

```powershell
dotnet restore .\src\JSUTCampusWalk\JSUTCampusWalk.csproj
dotnet build .\src\JSUTCampusWalk\JSUTCampusWalk.csproj -c Release
dotnet run --project .\src\JSUTCampusWalk\JSUTCampusWalk.csproj
```

## 下载免安装 .NET Runtime 的 Windows 程序

GitHub Actions 会在 Windows runner 上执行 restore、build、OBJ 加载器单元测试和 publish，生成 self-contained 单文件 Windows x64 程序，并上传名为 `JSUTCampusWalk-win-x64` 的短期构件（保留 14 天）。

1. 打开仓库 Actions 页面。
2. 进入最新的绿色成功运行记录。
3. 在页面底部 Artifacts 下载 `JSUTCampusWalk-win-x64`。
4. 解压 ZIP，双击 `JSUTCampusWalk.exe`。

该发布配置将 .NET Runtime 打包进程序，不要求目标电脑预先安装 .NET 8。首次运行仍需显卡驱动支持 OpenGL 3.3。

## 校园资源

程序从工作目录或程序目录下查找 `Assets/Campus/campus.obj`。如果文件存在，会尝试加载 OBJ 三角网格和 MTL 的基础漫反射颜色；否则显示内置测试场景。模型导出说明见 [MODEL_IMPORT.md](MODEL_IMPORT.md)。

## 当前原型边界

当前程序支持 OpenGL 3.3 窗口、OBJ 三角网格加载、MTL 的基础 Kd 颜色、基于三角面的漫反射光照、距离雾、WASD 移动、鼠标视角、Shift 加速、Space/Ctrl 垂直移动、Esc 退出。

尚未实现贴图渲染、真实地形碰撞、建筑碰撞、遮挡剔除、LOD、场景分块、动态阴影和设置界面。原始 Blender 文件尚未转换并接入运行时。
