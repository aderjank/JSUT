"""Read-only Blender scene inventory.

Run from the folder containing the scene:
    blender -b "scene.blend" --python tools/blender/audit_scene.py

Writes a JSON inventory to ./scene_audit.json. It reports every scene,
object-type counts, mesh statistics, collection names, image paths and
whether image datablocks are packed. It does not modify or save the source.
"""
from pathlib import Path
import json
import bpy
from mathutils import Vector

def bounds_for_scene(scene):
    points = []
    for obj in scene.objects:
        if obj.type != "MESH":
            continue
        try:
            for corner in obj.bound_box:
                points.append(obj.matrix_world @ Vector(corner))
        except Exception:
            continue
    if not points:
        return None
    return {
        "min": [min(p[i] for p in points) for i in range(3)],
        "max": [max(p[i] for p in points) for i in range(3)],
    }

def object_type_counts(scene):
    counts = {}
    for obj in scene.objects:
        counts[obj.type] = counts.get(obj.type, 0) + 1
    return counts

def collection_names():
    collections = getattr(bpy.data, "collections", None)
    if collections is not None:
        return sorted(c.name for c in collections)
    groups = getattr(bpy.data, "groups", None)
    if groups is not None:
        return sorted(g.name for g in groups)
    return []

def image_inventory():
    result = []
    for image in bpy.data.images:
        packed = bool(getattr(image, "packed_file", None))
        filepath = bpy.path.abspath(image.filepath) if image.filepath else ""
        result.append({
            "name": image.name,
            "filepath": filepath,
            "exists": bool(filepath and Path(filepath).exists()),
            "packed": packed,
            "size": list(image.size),
        })
    return result

report = {
    "blender_version": bpy.app.version_string,
    "source_file": bpy.data.filepath,
    "scene_count": len(bpy.data.scenes),
    "scenes": [],
    "collections_or_groups": collection_names(),
    "images": image_inventory(),
}

for scene in bpy.data.scenes:
    mesh_objects = [obj for obj in scene.objects if obj.type == "MESH"]
    report["scenes"].append({
        "name": scene.name,
        "object_count": len(scene.objects),
        "object_types": object_type_counts(scene),
        "mesh_object_count": len(mesh_objects),
        "mesh_vertex_count": sum(len(obj.data.vertices) for obj in mesh_objects),
        "mesh_polygon_count": sum(len(obj.data.polygons) for obj in mesh_objects),
        "bounds_world": bounds_for_scene(scene),
        "camera": scene.camera.name if scene.camera else None,
    })

output = Path.cwd() / "scene_audit.json"
output.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
print("=== JSUT Blender scene audit ===")
print(json.dumps(report, ensure_ascii=False, indent=2))
print("Audit saved to:", output)
