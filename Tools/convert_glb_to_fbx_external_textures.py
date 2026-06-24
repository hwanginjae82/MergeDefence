import re
import sys
from pathlib import Path

import bpy


def safe_name(name: str) -> str:
    return re.sub(r"[^A-Za-z0-9_.-]+", "_", name).strip("_") or "texture"


def used_images():
    images = []
    seen = set()
    for material in bpy.data.materials:
        if not material.use_nodes or not material.node_tree:
            continue
        for node in material.node_tree.nodes:
            if node.bl_idname != "ShaderNodeTexImage" or not node.image:
                continue
            image = node.image
            if image.name not in seen and image.size[0] > 0 and image.size[1] > 0:
                seen.add(image.name)
                images.append(image)
    return images


def main() -> int:
    if "--" not in sys.argv:
        print("Usage: blender --background --python convert_glb_to_fbx_external_textures.py -- input.glb output.fbx texture_dir")
        return 2

    args = sys.argv[sys.argv.index("--") + 1:]
    if len(args) != 3:
        print("Usage: blender --background --python convert_glb_to_fbx_external_textures.py -- input.glb output.fbx texture_dir")
        return 2

    input_path = Path(args[0])
    output_path = Path(args[1])
    texture_dir = Path(args[2])

    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    bpy.ops.import_scene.gltf(filepath=str(input_path))

    asset_name = output_path.stem  # e.g. kingdom_cannon_08_goblin_v2
    texture_dir.mkdir(parents=True, exist_ok=True)
    images = used_images()
    for i, image in enumerate(images):
        tex_name = asset_name if len(images) == 1 else f"{asset_name}_{i:02d}"
        image.name = tex_name  # FBX 내부 참조도 이 이름으로 업데이트
        image_path = texture_dir / f"{tex_name}.png"
        image.filepath_raw = str(image_path)
        image.file_format = "PNG"
        image.save()
        print(f"Saved texture {tex_name} -> {image_path}")

    output_path.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.export_scene.fbx(
        filepath=str(output_path),
        path_mode="RELATIVE",
        embed_textures=False,
        add_leaf_bones=False,
    )

    print(f"Converted {input_path} -> {output_path}")
    return 0


raise SystemExit(main())
