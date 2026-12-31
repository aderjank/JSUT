# 校园模型导入流程

当前第一版运行时使用轻量 Wavefront OBJ 读取器。它读取 OBJ 顶点与面，并从同目录的 MTL 文件读取基础漫反射颜色（`Kd`）。本阶段尚不读取贴图图片、骨骼、动画或复杂 PBR 材质。

## 1. 在 Blender 中核验原始场景

先运行仓库提供的只读审计脚本，确认文件是否能被 Blender 正常打开，并列出场景、网格数量、顶点/面数、包围盒和贴图依赖：

```powershell
blender -b "D:\Models\JSUT_CM11_4_主教楼.blend" --python tools/blender/audit_scene.py
```

脚本会在当前工作目录生成 `scene_audit.json`。如果 Blender 无法打开源文件，不要继续导出，也不要覆盖原文件。

1. 打开收到的 `JSUT_CM11_4_主教楼.blend`。
2. 检查场景中是否确实包含校园所有建筑、道路、绿化和地形。
3. 检查材质贴图是否缺失；通过 File > External Data > Report Missing Files 检查外部资源。
4. 如需迁移资源，先执行 File > External Data > Pack Resources，再另存一份工作副本。

文件名本身不能证明模型包含完整校园；请以 Blender 场景内容为准。

## 2. 导出 OBJ

在仓库根目录运行 Blender，并执行：

```powershell
blender -b "D:\Models\JSUT_CM11_4_主教楼.blend" --python tools/blender/export_obj.py
```

脚本会将模型导出到 `Assets/Campus/campus.obj`，并生成 MTL 文件。导出后检查 OBJ 引用的所有纹理是否存在。

也可以在 Blender GUI 中使用 File > Export > Wavefront (.obj)，保持 Y 轴向上、-Z 轴向前，并启用材质和三角化。

## 3. 放置资源

将以下文件放在程序运行目录：

```text
Assets/
└── Campus/
    ├── campus.obj
    ├── campus.mtl
    └── (referenced textures)
```

程序启动时会查找 `Assets/Campus/campus.obj`。如果找不到模型，会显示内置占位测试场景。

## 4. 当前限制

- MTL 的 `Kd` 基础颜色会读取；`map_Kd` 贴图目前尚未渲染。
- 模型会按最长边缩放到约 220 个世界单位，并平移至原点附近。
- 当前无真实地形碰撞、遮挡剔除、LOD 或大型场景分块；数百万三角形模型可能非常卡顿。
- 如果导出模型过大，建议在 Blender 中按建筑/地形分区导出，后续实现分块加载。
