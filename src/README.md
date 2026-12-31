# 源码目录

此目录用于存放重建后的可维护工程。

当前尚未提交实际渲染器或可执行工程。下一步应先确定并固定 Windows 构建工具链，再逐步加入：

- Application：窗口、主循环和配置
- Renderer：OpenGL 上下文、着色器、材质与阴影
- Scene：Blender 导出资源的加载与管理
- Camera：第一人称相机与输入
- Physics：基础碰撞与地面检测
- UI：画质、控制和调试界面

旧 EXE 中出现的 OpenGL 3.3、GLSL、WASD 及自定义资源名称可作为行为参考，但不能替代原始源码或资源文件。
