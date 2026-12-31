# JSUT Campus Walk

江苏理工学院校园三维漫游项目，目标是在 Windows 64 位电脑上提供第一人称校园浏览体验。

> **当前状态：可编译的 OpenGL 原型 + OBJ 场景加载器。**  
> 程序能加载放在 `Assets/Campus/campus.obj` 的三角化 OBJ 网格，并读取同目录 MTL 的基础漫反射颜色。收到的压缩场景文件已做静态内容审查，发现北门、图书馆、凌波湖、南苑、博学楼、运动设施等多个区域的命名集合；但文件解压后的头部不是标准 Blender `BLENDER-vNNN` 格式，尚未能在 Blender 中实际打开和导出，也已加入基础三角面法线、方向光漫反射和距离雾；尚未实现贴图渲染、真实碰撞、动态阴影和完整游戏体验。

## 已提交内容

- `src/JSUTCampusWalk/`：C# / .NET 8 / OpenTK 程序。
- `ObjModel.cs`：Wavefront OBJ/MTL 基础网格读取器。
- `tools/blender/audit_scene.py`：只读审计 Blender 场景、网格统计与贴图依赖。
- `tools/blender/export_obj.py`：从 Blender 导出 OBJ 的辅助脚本。
- `.github/workflows/build-windows.yml`：Windows x64 自动构建与发布构件。
- `docs/`：构建、资源核验和模型导入说明；`BLENDER_SCENE_AUDIT.md` 记录了原始场景文件的静态审查结果。

## 控制方式

| 按键 | 功能 |
|---|---|
| W / A / S / D | 前后左右移动 |
| 鼠标 | 转动视角 |
| Shift | 加速 |
| Space / Ctrl | 上升 / 下降（调试用） |
| Esc | 退出 |

## 导入校园模型

1. 在 Blender 中打开校园场景并检查外部贴图。
2. 在仓库根目录运行 `blender -b "your_scene.blend" --python tools/blender/export_obj.py`。
3. 确认 `Assets/Campus/campus.obj`、对应 MTL 和依赖资源均存在。
4. 运行程序；若 OBJ 不存在，程序显示内置测试场景。

详见 [模型导入指南](docs/MODEL_IMPORT.md)。

## 构建

需要 Windows 10/11 x64 和 .NET 8 SDK：

```powershell
dotnet restore .\src\JSUTCampusWalk\JSUTCampusWalk.csproj
dotnet build .\src\JSUTCampusWalk\JSUTCampusWalk.csproj -c Release
dotnet run --project .\src\JSUTCampusWalk\JSUTCampusWalk.csproj
```

GitHub Actions 会构建 self-contained 单文件 Windows x64 程序并上传短期测试构件（14 天有效）。请从 Actions 对应运行记录的 Artifacts 下载；正式 Release 需在模型导入和运行测试通过后发布。

## 已知限制

- 仅支持 OBJ 三角面与 MTL 的 `Kd` 基础颜色；支持基础方向光与距离雾，暂不支持贴图、法线贴图、PBR 材质、透明材质。
- 模型会按最长边缩放到约 220 个世界单位，并移动到原点附近。
- 当前没有场景分块、LOD、视锥剔除和碰撞系统；超大场景可能消耗大量内存并影响帧率。OBJ 读取器已有基础自动化测试，但尚未用真实校园导出文件做端到端验证。
- 静态审查显示场景文本中包含北门、图书馆、凌波湖、南苑、博学楼、体育设施等区域标签；由于解压后的文件头不符合标准 Blender 文件签名，完整场景仍需在创建它的原始工具中打开确认。
- 原 EXE 中发现 OpenGL/GLSL 与自定义资源名称，只能作为重建线索，不代表原工程已恢复。

## 大型资源与许可

原始 Blender 文件及旧 EXE 均超过 GitHub 普通 Git 文件的 100 MiB 限制，暂不直接提交。公开模型前须确认其版权和再分发许可；后续按情况使用 Git LFS 或 GitHub Releases。
