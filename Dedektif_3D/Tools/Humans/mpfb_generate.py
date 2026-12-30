# Blender + MPFB ile oyunun insanlarını üretir (her NPC'ye kendi modeli).
# Kullanım:
#   blender -b --factory-startup --python mpfb_generate.py -- specs.json OUT_DIR [--preview preview.png] [--only key1,key2]
# specs.json: make_specs.py çıktısı. Her karakter OUT_DIR/<key>.fbx olarak yazılır (Humanoid'e uygun game_engine iskeleti),
# dokular OUT_DIR/Textures altına ortak olarak kopyalanır.
import bpy, sys, os, json, math, importlib, shutil


def dynamic_import(absolute_package_str, key):
    for amod in list(sys.modules):
        if amod.endswith(absolute_package_str):
            return getattr(importlib.import_module(amod), key)
    raise ValueError(absolute_package_str)


# Eklenti --factory-startup ile yüklenmez; elle etkinleştir
try:
    bpy.ops.preferences.addon_enable(module="bl_ext.user_default.mpfb")
except Exception as e:
    print("MPFB etkinleştirme:", e)

HumanService = dynamic_import("mpfb.services.humanservice", "HumanService")
AssetService = dynamic_import("mpfb.services.assetservice", "AssetService")
ExportService = dynamic_import("mpfb.services.exportservice", "ExportService")
ObjectService = dynamic_import("mpfb.services.objectservice", "ObjectService")

argv = sys.argv[sys.argv.index("--") + 1:]
specs_path, out_dir = argv[0], argv[1]
preview = argv[argv.index("--preview") + 1] if "--preview" in argv else None
only = set(argv[argv.index("--only") + 1].split(",")) if "--only" in argv else None
no_export = "--no-export" in argv
os.makedirs(out_dir, exist_ok=True)
tex_dir = os.path.join(out_dir, "Textures")
os.makedirs(tex_dir, exist_ok=True)

specs = json.load(open(specs_path, encoding="utf-8"))
if only:
    specs = [s for s in specs if s["key"] in only]


def clear():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    for coll in (bpy.data.meshes, bpy.data.armatures, bpy.data.materials, bpy.data.images):
        for b in list(coll):
            if b.users == 0:
                coll.remove(b)


def asset(subdir, name):
    p = AssetService.find_asset_absolute_path(name + ".mhclo", asset_subdir=subdir)
    if p is None:
        print(f"  ! bulunamadı: {subdir}/{name}")
    return p


def build(spec):
    macro = {
        "gender": 0.0 if spec["female"] else 1.0,
        "age": spec["age"], "muscle": spec["muscle"], "weight": spec["weight"],
        "proportions": 0.5, "height": spec["height"], "cupsize": 0.5, "firmness": 0.5,
        "race": spec["race"],
    }
    bm = HumanService.create_human(macro_detail_dict=macro)
    skin = AssetService.find_asset_absolute_path(spec["skin"] + ".mhmat", asset_subdir="skins")
    if skin:
        HumanService.set_character_skin(skin, bm, skin_type="GAMEENGINE")
    else:
        print("  ! deri yok:", spec["skin"])
    HumanService.add_builtin_rig(bm, "game_engine")
    items = [("eyes", "low-poly", "Eyes"), ("eyebrows", spec["eyebrows"], "Eyebrows"), ("eyelashes", "eyelashes01", "Eyelashes"),
             ("teeth", "teeth_base", "Teeth"), ("tongue", "tongue01", "Tongue")]
    if spec.get("hair"):
        items.append(("hair", spec["hair"], "Hair"))
    for c in spec["clothes"]:
        items.append(("clothes", c, "Clothes"))
    for sub, name, atype in items:
        p = asset(sub, name)
        if p:
            try:
                HumanService.add_mhclo_asset(p, bm, asset_type=atype, material_type="GAMEENGINE", subdiv_levels=0)
            except Exception as e:
                print(f"  ! {name}: {e}")
    return bm


def inflate_outer(root, spec):
    # Katmanlı giysi: palto / kaban alttaki gömlek ve ceketin üstünde kalsın (içten taşma olmasın)
    for o in [root] + ObjectService.get_list_of_children(root):
        if o.type == "MESH" and any(k in o.name.lower() for k in ("coat", "kaban")):
            for v in o.data.vertices:
                v.co += v.normal * 0.016
            o.data.update()


def tint(root, spec):
    # Kıyafet renk tonu: gece sahnesinde okunsun, kişiler birbirinden ayrılsın (dokunun üstüne çarpan)
    col = spec.get("tint")
    if not col:
        return
    for o in [root] + ObjectService.get_list_of_children(root):
        if o.type != "MESH" or "clothes" not in o.name.lower() and not any(c in o.name.lower() for c in spec["clothes"]):
            continue
        for m in o.data.materials:
            if not m or not m.use_nodes:
                continue
            for n in m.node_tree.nodes:
                if n.type == "BSDF_PRINCIPLED":
                    # Kumaş mat olsun (yün, keten): parlak plastik görünümü engelle
                    rough = n.inputs["Roughness"]
                    if not rough.is_linked:
                        rough.default_value = max(rough.default_value, 0.82)
                    inp = n.inputs["Base Color"]
                    bright = tuple(min(1.0, c * 1.9) for c in col)
                    if not inp.is_linked:
                        inp.default_value = (*col, 1.0)
                    else:
                        # Doku x ton (açık), sonra koyu kumaşa %25 ton karışımı: siyah kumaş da renk alsın
                        mul = m.node_tree.nodes.new("ShaderNodeMix")
                        mul.data_type = "RGBA"; mul.blend_type = "MULTIPLY"
                        mul.inputs["Factor"].default_value = 1.0
                        m.node_tree.links.new(inp.links[0].from_socket, mul.inputs["A"])
                        mul.inputs["B"].default_value = (*bright, 1.0)
                        lift = m.node_tree.nodes.new("ShaderNodeMix")
                        lift.data_type = "RGBA"; lift.blend_type = "MIX"
                        lift.inputs["Factor"].default_value = 0.25
                        m.node_tree.links.new(mul.outputs["Result"], lift.inputs["A"])
                        lift.inputs["B"].default_value = (*(c * 0.8 for c in col), 1.0)
                        m.node_tree.links.new(lift.outputs["Result"], inp)


def export(bm, key):
    root = ExportService.create_character_copy(bm, name_suffix="_export")
    ebm = ObjectService.find_object_of_type_amongst_nearest_relatives(root, "Basemesh")
    ExportService.bake_modifiers_remove_helpers(ebm, bake_masks=True, bake_subdiv=True, remove_helpers=True, also_proxy=True)
    bpy.ops.object.select_all(action="DESELECT")
    root.select_set(True)
    for ch in ObjectService.get_list_of_children(root):
        ch.select_set(True)
    bpy.context.view_layer.objects.active = root
    fbx = os.path.join(out_dir, key + ".fbx")
    bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, add_leaf_bones=False, bake_anim=False,
                             axis_forward="-Z", axis_up="Y", apply_scale_options="FBX_SCALE_UNITS",
                             path_mode="COPY", embed_textures=False, mesh_smooth_type="FACE",
                             object_types={"ARMATURE", "MESH"})
    # Dokular FBX'in yanına kopyalandı; ortak klasöre taşı (aynı ad = aynı doku)
    for f in os.listdir(out_dir):
        if f.lower().endswith((".png", ".jpg", ".jpeg", ".tga")):
            dst = os.path.join(tex_dir, f)
            if os.path.exists(dst):
                os.remove(os.path.join(out_dir, f))
            else:
                shutil.move(os.path.join(out_dir, f), dst)
    # Dışa aktarım kopyasını sahneden kaldır
    bpy.ops.object.select_all(action="DESELECT")
    for o in [root] + ObjectService.get_list_of_children(root):
        o.select_set(True)
    bpy.ops.object.delete()
    print("  yazıldı:", fbx)


built = []
clear()
for i, spec in enumerate(specs):
    print(f"[{i + 1}/{len(specs)}] {spec['key']} {spec.get('label', '')}")
    if not preview:
        clear()
    bm = build(spec)
    rig = bm.parent if bm.parent else bm
    if preview:
        inflate_outer(rig, spec)
        tint(rig, spec)   # FBX ton düğümünü taşıyamaz, dokuyu koparır: oyunda Unity tonlar (looks.json)
    if not no_export:
        export(bm, spec["key"])
    if preview:
        rig.location.x = i * 0.75
        built.append(spec["key"])

if not no_export:
    # Oyun içi kıyafet tonu (FBX düğüm ağacını taşımaz): Unity HumanLibrary okur
    looks_path = os.path.join(out_dir, "looks.json")
    looks = json.load(open(looks_path, encoding="utf-8")) if os.path.exists(looks_path) else {}
    for sp in specs:
        looks[sp["key"]] = {"tint": sp.get("tint"), "clothes": sp["clothes"], "hair": sp.get("hair"), "female": sp["female"], "years": sp.get("years")}
    json.dump(looks, open(looks_path, "w", encoding="utf-8"), ensure_ascii=False, indent=0)

if preview:
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_EEVEE_NEXT" if "BLENDER_EEVEE_NEXT" in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties["engine"].enum_items] else "BLENDER_EEVEE"
    sc.render.resolution_x, sc.render.resolution_y = 1600, 900
    n = len(built)
    cx = (n - 1) * 0.75 / 2
    cam_data = bpy.data.cameras.new("Cam"); cam_data.lens = 50
    cam = bpy.data.objects.new("Cam", cam_data); sc.collection.objects.link(cam)
    dist = max(4.0, n * 0.75 * 1.35)
    cam.location = (cx, -dist, 1.0)
    cam.rotation_euler = (math.radians(90), 0, 0)
    sc.camera = cam
    for loc, e in (((cx - 3, -4, 4), 900), ((cx + 4, -2, 3), 450), ((cx, 3, 3), 400)):
        ld = bpy.data.lights.new("L", "AREA"); ld.energy = e; ld.size = 3
        lo = bpy.data.objects.new("L", ld); lo.location = loc; sc.collection.objects.link(lo)
        d = (cx - loc[0], 0 - loc[1], 1 - loc[2])
        lo.rotation_euler = (math.atan2(math.hypot(d[0], d[1]), -d[2]), 0, math.atan2(d[1], d[0]) + math.pi / 2)
    w = bpy.data.worlds.new("W"); w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.25, 0.25, 0.27, 1); sc.world = w
    sc.render.filepath = preview
    bpy.ops.render.render(write_still=True)
    print("önizleme:", preview)
