# Campus asset staging

Place the Blender-exported campus files in this folder:

- `campus.obj`
- `campus.mtl`
- any image textures referenced by the MTL (texture rendering is not implemented yet)

The runtime currently loads `campus.obj` and material `Kd` colors. Do not commit the original 147 MiB compressed .blend file or the 511 MiB decompressed scene as a normal Git object. Confirm the model's contents and redistribution rights first; then use Git LFS or a release asset if appropriate.

To export, follow [the model import guide](../../docs/MODEL_IMPORT.md).
