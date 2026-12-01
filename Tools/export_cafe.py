# Run inside Blender's Python console:
# exec(compile(open('/absolute/path/to/AnythingElse/Tools/export_cafe.py').read(), 'export_cafe.py', 'exec'))
# Or: blender --background --python Tools/export_cafe.py
import bpy
from pathlib import Path
# In the console, set ANYTHING_ELSE_ROOT to the repository directory first if needed.
ROOT = Path(globals().get('ANYTHING_ELSE_ROOT', '/Users/maiaarrais/Documents/Codex/2026-12-01/ok-2/outputs/AnythingElse'))
SOURCE = ROOT / 'Assets/Art/TinyCafe/Tiny_Cafe_Scene_v006.blend'
OUTPUT = ROOT / 'Assets/Art/TinyCafe/TinyCafe.fbx'
# Load into a temporary scene; leave the open scene and source file untouched.
original = bpy.context.window.scene
with bpy.data.libraries.load(str(SOURCE), link=False) as (src, dst):
    dst.scenes = list(src.scenes)
loaded = [s for s in dst.scenes if s]
if not loaded:
    raise RuntimeError('No scenes found in café source')
temporary = loaded[0]
bpy.context.window.scene = temporary
try:
    temporary.frame_set(1)
    for o in temporary.objects:
        o.select_set(o.type == 'MESH')
    bpy.ops.export_scene.fbx(filepath=str(OUTPUT), use_selection=True, object_types={'MESH'}, use_mesh_modifiers=True, bake_anim=False, add_leaf_bones=False, axis_forward='-Z', axis_up='Y', path_mode='COPY', embed_textures=True)
    print('Café exported:', OUTPUT)
finally:
    bpy.context.window.scene = original
# No save_mainfile call: the Blender sources are unchanged.
