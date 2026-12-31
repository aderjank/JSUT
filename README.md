# JSUT Campus Walk

江苏理工学院校园三维漫游项目。目标是将校园 Blender 场景整理为可在 Windows 64 位电脑运行的第一人称漫游程序，并逐步公开可维护的项目源码。

> **当前状态：源码原型已提交，校园模型尚未接入。**  
> 仓库包含 OpenTK / OpenGL 3.3 的第一阶段程序骨架和 Windows CI 构建流程。该原型目前绘制测试地面与占位方块，支持基本第一人称移动；尚未恢复原 EXE 的完整功能，也没有加载校园模型。

## 已提交内容

- `src/JSUTCampusWalk/`：C# / .NET 8 / OpenTK 程序原型。
- `.github/workflows/build-windows.yml`：Windows x64 自动构建工作流。
- `docs/BUILD.md`：本地构建说明。
- `docs/ASSET_INVENTORY.md`：已收到文件的检查记录。
- `docs/REBUILD_PLAN.md`：重建路线图。

## 操作

| 按键 | 功能 |
|---|---|
| W / A / S / D | 前后左右移动 |
| 鼠标 | 转动视角 |
| Shift | 加速 |
| Space / Ctrl | 上升 / 下降（原型调试用） |
| Esc | 退出 |

## 当前资源情况

- `JSUT_CM11_4_主教楼.blend`：已收到并成功解压为 Blender 文件，约 511 MiB；场景完整性、外部贴图及是否覆盖完整校园仍需在 Blender 中核验。
- `CM11_9_Walk.exe`：已确认是 Windows x64 Mono/.NET 程序集。静态字符串显示使用 OpenGL 3.3 / GLSL，并引用 `campus.z`、`physics.z` 等资源名称；原始工程和这些资源尚未取得。

## 构建

需要 Windows 10/11 x64 和 .NET 8 SDK：

```powershell
dotnet restore .\src\JSUTCampusWalk\JSUTCampusWalk.csproj
dotnet build .\src\JSUTCampusWalk\JSUTCampusWalk.csproj -c Release
dotnet run --project .\src\JSUTCampusWalk\JSUTCampusWalk.csproj
```

GitHub Actions 会在 Windows runner 上执行 restore 和 build。以 Actions 成功记录为准；在 CI 成功前不将该原型标记为已验证构建。

## 后续计划

1. 在 Blender 中核验模型范围、材质、贴图和外部依赖。
2. 建立可重复的 Blender 场景导出流程。
3. 实现场景导入、纹理、碰撞、阴影和画质设置。
4. 在 Windows x64 环境验证性能与稳定性。
5. 将经过验证的版本发布到 GitHub Releases。

## 大文件与许可

模型和 EXE 均超过 GitHub 普通 Git 文件的 100 MiB 限制，暂不直接提交。后续根据文件授权与体积使用 Git LFS 或 GitHub Releases。确认模型、贴图、字体等素材的授权范围前，不指定开源许可证。
