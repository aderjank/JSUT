# Received Blender scene: static file audit

This note records a byte-level inspection of the user-provided file. It is not a substitute for opening the scene in Blender.

## File identity

- Original file: `JSUT_CM11_4_主教楼.blend`
- Original size: 153,950,231 bytes (about 146.8 MiB)
- Container: Zstandard-compressed stream
- Decompressed size: 535,234,298 bytes (about 510.3 MiB)
- SHA-256 of uploaded compressed file: `3df551cd98909b15bbaa7c9925dd26e4014c98665d02e02f05d4e6c934568ab1`
- Decompressed prefix: `BLENDER17-01v0503REND`

## What the static inspection found

Readable embedded text includes scene and collection labels referring to multiple campus areas and assets, including:

- North gate and entrance areas (`SC00`, `SC01`, `GR08`, `GR24`)
- Library, north garden and Lingbo Lake (`CM11.2`, `GR43`–`GR48`)
- South campus buildings and roads (`CM11.3`, `GR49`–`GR55`)
- Boxue Building, its wings, plaza and garden (`CM11.4`, `GR56`–`GR63`)
- Teaching buildings, student living areas, sports facilities, landscape and roads (`GR04`–`GR14` and later grouped collections)
- Embedded text blocks containing Blender Python snippets and scene notes.

This is strong evidence that the file contains data and labels for a much broader campus scene than a single isolated building. It is not proof that every object is present, enabled, correctly linked, or renderable in the active scene.

## Compatibility warning

The decompressed prefix is `BLENDER17-01v0503REND`, not the conventional `BLENDER-vNNN` header expected by ordinary Blender files. The current build environment has no Blender executable or `bpy` module, so an actual open/save/export test could not be performed here.

**Do not rename this file or upload it as a normal `.blend` asset yet.** First open the original compressed file in the Blender version/tool that created it, or confirm the exact container format. If it is a custom wrapper around a Blender project, the wrapper needs to be decoded before standard Blender can read it.

## Next validation on the creator's Windows PC

1. Keep an untouched backup of the original file.
2. Try opening the original file in the Blender environment used to create it.
3. If it opens, use File > Save As to save a normal working copy.
4. Check the Outliner for the scene/collection groups listed above.
5. Check File > External Data > Report Missing Files.
6. Pack external resources or collect them beside the project.
7. Export a small test area first (for example, the north gate) to OBJ and verify the scale, axes, materials and textures in the runtime before exporting the full campus.

## Distribution

The compressed and decompressed files are both larger than GitHub's ordinary 100 MiB Git file limit. Do not commit either as a regular Git blob. After confirming ownership and redistribution rights, use Git LFS or a versioned release asset.
