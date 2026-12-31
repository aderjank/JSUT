"""Export the active Blender scene to a triangulated OBJ + MTL bundle.

Run from Blender's Scripting workspace or:
blender -b your_scene.blend --python tools/blender/export_obj.py

The output is written to Assets/Campus/campus.obj relative to the current
working directory. Check that the OBJ and MTL files, plus any referenced
textures, are all present before copying them into the project.
"""
from pathlib import Path
import bpy

output_dir = Path.cwd() / "Assets" / "Campus"
output_dir.mkdir(parents=True, exist_ok=True)
output_path = output_dir / "campus.obj"

# Blender 3.3+ bundled Wavefront OBJ exporter.
if hasattr(bpy.ops.wm, "obj_export"):
    bpy.ops.wm.obj_export(
        filepath=str(output_path),
        export_selected_objects=False,
        apply_modifiers=True,
        export_materials=True,
        export_triangulated_mesh=True,
        forward_axis="NEGATIVE_Z",
        up_axis="Y",
    )
# Compatibility fallback for older Blender versions.
elif hasattr(bpy.ops.export_scene, "obj"):
    bpy.ops.export_scene.obj(
        filepath=str(output_path),
        use_selection=False,
        use_mesh_modifiers=True,
        use_materials=True,
        use_triangles=True,
        axis_forward="-Z",
        axis_up="Y",
    )
else:
    raise RuntimeError("No Wavefront OBJ exporter is available in this Blender version.")

print(f"Campus OBJ exported to: {output_path}")
print("Remember to include the generated .mtl file and referenced textures.")
