# Bress2Unity — BRRES / CHR0 Importer (Unity UPM)

**Version 0.8.0-preview.14 — Unity 2022.3 LTS, Editor-only**

**External CHR0 rig binding (preview.7):** On animation-only BRRES such as `mot_em028.brres`, set **Animations → External Animation Rig** to the matching imported `em028.brres` model asset. If the model prefab wraps an Animator child, the imported clip binds relative to that Animator automatically (not `em028/...`). If `AR-00` / `AR-01` jump away from their rest positions, set **Translation Position Mode** to **Align First Frame To Rest Pose**, and **Align These Bones** to `AR-00, AR-01`. The alignment is opt-in and changes position only, preserving each track's frame-to-frame displacement. Press **Apply** to regenerate clips. For `mot_em029` use `em029` analogously.

Texture-only BRRES archives import their supported TEX0 images as named `Texture2D` sub-assets. Expand the BRRES in the Project window to use them in materials.

This Unity package combines two Editor tools:

1. **BRRES / MDL0 → Unity model assets:** a native C# ScriptedImporter that reads Wii model files directly without nintoolbox or GLB intermediates.
2. **CHR0 → Unity `.anim` or AnimationClip sub-assets:** the already-tested CHR0 animation converter, including CHR0 resources embedded in BRRES.

**Unity-tested milestone (23 October 2026):** The user confirmed this package's BRRES model and CHR0 animation workflows work in Unity. The [tested source snapshot](https://github.com/MusafirEx/Bress2Unity/tree/milestone/v0.3.0-preview.1-unity-tested) is preserved in a separate Git branch. The importer remains **preview/beta** for unsupported model variants, advanced Wii materials and skinning edge cases.

## Install with Unity Package Manager (UPM)

**Main BRRES / MDL0 / CHR0 package** — installs from the `main` branch at the exact folder containing `package.json`.

1. Install [Git for Windows](https://git-scm.com/download/win) (or Git for your OS) and make sure `git` is available on `PATH`.
2. In Unity 2022.3, open **Window → Package Manager → + → Add package from git URL...**
3. Copy and paste this **Git URL**, not the repository's web/browser URL:

```text
https://github.com/MusafirEx/Bress2Unity.git?path=/Packages/com.musafirex.chr0-to-unity#main
```

4. Select **Add**. The installed package ID is `com.musafirex.chr0-to-unity`.

For projects managed directly through `Packages/manifest.json`, add the dependency to the existing `dependencies` object:

```json
"com.musafirex.chr0-to-unity": "https://github.com/MusafirEx/Bress2Unity.git?path=/Packages/com.musafirex.chr0-to-unity#main"
```

The URL uses `?path=/Packages/com.musafirex.chr0-to-unity` because the Unity package is in a repository **subdirectory**, and the `#main` revision must come **after** the path. Do not omit `?path=`, which would make UPM look for `package.json` at the repository root.

For the separately maintained, optional experimental MOT/GNTA tool, use [Experimental/MOTUnity](https://github.com/MusafirEx/Bress2Unity/tree/main/Experimental/MOTUnity) and its own Git URL; MOT is **not** part of the main package.

**Upgrade notes:** If the same package is already installed under the previous Git URL without `#main`, replace the dependency rather than adding a duplicate. Refresh/Update the Git dependency as needed because Unity records its resolved commit in `packages-lock.json`. If you previously copied `CHR0ToUnityAnimConverter.cs` into `Assets`, remove the duplicate standalone script to avoid class conflicts.


### In-place / static Root Motion Position — preview.14

In **Animations**, select the model / External Animation Rig and choose **Position Lock Bone** (for ROOT/NULL/COG rigs, usually NULL). Auto Detect uses upper hierarchy conventions for external models; choose a bone manually if its root motion setting differs. For an embedded model, Auto also honors the non-empty Generic Root Motion Bone setting.

- **Original:** original animated position (default).
- **Lock XZ:** horizontal position fixed to the first selected frame, Y remains animated.
- **Lock XYZ:** all three local position axes fixed to the first selected frame.
- **Lock To Rest:** all three local axes fixed to the model bone's original rest position.

Each animation can use Global or override this mode. The operation affects only the selected bone's local translation, after scaling and rest alignment and before trim/reduction. Rotation, scale, all other bone curves, duration and loop selection are unchanged. Parent transforms may still move the bone in world space. This does not toggle Animator Apply Root Motion.

Apply/reimport the motion archive after choosing the mode; original BRRES files are not changed. Unresolved/ambiguous bones or missing model rigs skip the lock with an import warning.

### External rig refresh-loop fix — preview.13

Animation-only BRRES imports no longer call AssetImporter.GetAtPath on the linked model while Unity is importing. The importer registers an artifact dependency on the linked rig and reads its saved BRRES model Scale (unitsToMeters) from its .meta file once per archive, without loading the other importer. Normal prefab/FBX rigs retain scale 1. Missing or invalid BRRES metadata falls back to 1 with an import warning. Embedded model/CHR0 scaling is unchanged.

Update the UPM package, let Unity finish refreshing, then reimport the affected motion archive. Importer revision remains 10 to avoid forcing an entire project refresh. Unity playback and refresh behavior after installation still require verification.

### Per-animation frame range and loop — preview.11

Select a BRRES (including animation-only archives) → **Animations → Animation Clips**. Each source CHR0 has its own inclusive, zero-based Start / End frame and Loop dropdown: Global (preserve Copy Source Loop Settings), On, or Off. Full ranges remain the default; Reset restores the source range and inherited loop. The list always uses original source frame counts, not the currently trimmed clip length. CHR0 loops include the decoder's original terminal sample. The resulting range starts at Unity time zero; duration is (End − Start) / sample FPS. Apply reimports the generated AnimationClip sub-assets without modifying the BRRES source.

Clip trimming is performed after the original rest-pose alignment and quaternion conversion but before adaptive key reduction. Existing unmodified clips retain their previous behavior. Explicit loop overrides also set Legacy clip wrap mode. Loop On repeats the selected range; it does not synthesize a seamless transition.

After updating an older installation, **Reimport the BRRES once** to populate the source animation list. The importer revision is unchanged to avoid project-wide forced refresh.

### Generic Root Motion Bone — preview.10

Select the **model BRRES / MDL0 → Rig → Generic → Create From This Model → Root Motion Bone**. The dropdown lists **Auto Detect**, **None**, and actual unique bone names (shown as hierarchy paths for a single model). Archives with multiple MDL0 models offer shared, unique names. Duplicate names and mesh-only nodes are excluded because Unity's Generic Avatar API resolves by name.

Auto Detect is the default for new imports. It considers upper skeleton conventions (NULL, Y, ROOT), and checks changing horizontal translation / yaw in up to eight embedded CHR0 clips for a single model. Ambiguous animated candidates remain undefined until selected manually. Without embedded motion evidence, the hierarchy suggestion is explicitly unverified. Animation-only archives and external rigs are not scanned automatically. For rigs such as ROOT/NULL/COG, select NULL if the intended locomotion is on that bone. Do not select COG merely because it moves: it may contain body posing.

Existing explicit settings (including Y and blank/None) are kept. If an old Y setting is missing, select Auto Detect or a valid bone and click Apply. The original bone curves, adaptive reduction, skinning, rig paths and model scaling are unchanged. Animator Apply Root Motion remains off by default; enable it on the scene instance only when animation-driven movement is desired. Verify root-motion behavior in Unity after reimporting the linked motion archive.

### Adaptive CHR0 keyframe reduction — preview.9

Preview.9 restores preview.7's decoded pose sampling, including external-rig translation scaling, optional rest-pose alignment and loop endpoints. It no longer writes raw CHR0 Hermite tangents directly to Unity curves (preview.8 could introduce overshoot on a non-looping hold).

Position, scale and sign-continuous quaternion rotation are reduced as separate vector groups, retaining shared component key times within each group. The reduction checks every original frame with conservative local-space tolerances: position vector error 0.00001 Unity units, scale component error at most 0.000001 absolute and relative, quaternion component-vector error 0.0001. The first/last samples, scale sign changes and short rotation arcs are protected. Linear tangents avoid overshoot; unsafe reductions fall back to frame-sampled curves. Complex tracks may still require a key on every frame. The tolerances are local-space bounds, not a guarantee of zero accumulated skinning error.

After updating the Git dependency, right-click the affected animation-only BRRES asset and select **Reimport** (or change an importer setting and click **Apply**). The importer revision remains unchanged to avoid forcing a project-wide reimport. Verify the model is still linked in **External Animation Rig** and scrub the clips against the preview.7 pose. This does not change rig import, bind poses, model scaling or the source decoder.

## EMD2Unity-style Model Scale — v0.8.0-preview.5

The BRRES native importer uses the same uniform scale principle as EMD2Unity: imported vertex positions and bone/node translation values are multiplied by a **Scale** factor. Scale `1` preserves the source's dimensions. Scale `0.01` imports at one-hundredth of its source size. The prefab root remains at `(1,1,1)`; we do not apply scaling to the root Transform.

**Where:** select a `.brres` or `.mdl0` asset in Unity, open the **Model** tab, set **Scale** and click **Apply**. The existing serialized field name `unitsToMeters` is intentionally retained to preserve values in existing `.brres.meta` files.

**Animations:** CHR0 position keys from the same archive, bound to its imported MDL0 rig, are now scaled by the identical factor. Missing per-axis position tracks use the unscaled bind pose as their decoder fallback before applying the scale, avoiding double scaling. Bone rotation, local scale factors, and UVs remain unaffected. Standalone CHR0 tools and external-rig clips remain at their existing scale; animation-only files should be rebound to a matching rig before judging scale.

The `ScriptedImporter` revision is now `8`; editor compilation and actual mesh/animation playback after the change need validation in Unity. Full Wii unit-to-meter equivalence is not established, so use the Scale setting to choose an appropriate size for your scene.

### External .mat bump diagnostics — v0.8.0-preview.3

The BRRES **Materials → Bump Mapping Preflight** line now reports the number of decoded _MM TEX0 images, source-mapped material slots, external .mat overrides and ready copy pairs. **Copy _MM Bump To External .mat...** reports specific causes when no materials qualify; it no longer says applied when updated=0.

When there is exactly one _MM texture, **Assign sole _MM to unmapped slots (experimental)...** is an optional, explicitly confirmed batch mapping action. It does **not** guarantee original GX/TEV material connectivity and skips manually disabled or previously assigned slots.

To apply bump to existing extracted materials, select the original .brres in Project, enable Height To Normal, assign _MM Source and External Material for each intended slot, click **Apply**, verify Bump Mapping Preflight, then use **Copy _MM Bump To External .mat...**. If no _MM textures are decoded, check Import TEX0 Textures and whether the source BRRES actually contains TEX0 images.

### Numbered Monster Hunter Tri TEX0 pairs — v0.8.0-preview.4

Monster Hunter Tri textures commonly use numbered pairs: `body_BM_01` is the base texture and `body_MM_01` its grayscale bump source. A base texture ending `_BM_02` matches only the same prefix ending `_MM_02` (never `_MM_01`). The importer supports `_BM_XX` / `_MM_XX` with ASCII decimal digits (including leading zeros), as well as legacy unnumbered `_BM` / `_MM`. Prefix matching is case-insensitive.

**Workflow:** Under BRRES **Materials**, choose **Height To Normal** and click **Apply**. Numbered `_MM_XX` texture names are now detected. If a material's decoded primary source texture is `<prefix>_BM_<number>`, it will propose `<prefix>_MM_<same-number>` when present. Otherwise, select the source manually and Apply. To copy to extracted external `.mat` assets, check Bump Mapping Preflight then explicitly click **Copy _MM Bump To External .mat...**.

**Limit:** BRRES import currently reads one simplified MDL0 primary texture link, not the complete GX/TEV graph. A numbered bump may be recognized without automatically matching a particular material; manual per-material mapping is still supported.

## _MM grayscale bump mapping (Monster Hunter Tri) — v0.8.0-preview.1

**Hotfix (v0.8.0-preview.3):** Fixed Unity Inspector CS0136 local variable name collision in the _MM dropdown. No changes to how height maps or external materials are processed.

The native BRRES Materials Inspector exposes **TEX0 _MM_XX / Grayscale Bump Mapping**. Textures ending in numbered `_MM_01`, `_MM_02` (and legacy `_MM`) are treated as candidate grayscale bump maps; this does not prove the original GX/TEV material connection.

| Mode | Behavior |
|---|---|
| **Off** (**default**) | Keep previous material behavior. Preserve decoded original TEX0 textures. |
| **OriginalGrayscale** | Retain original grayscale `_MM` and assign to a shader's `_ParallaxMap` if supported. Approximate Unity parallax, not Wii bump reconstruction. |
| **HeightToNormal** | Convert grayscale intensity gradients to a linear tangent-space normal-map sub-asset, attach to `_BumpMap` (Standard / URP Lit) or `_NormalMap` (HDRP Lit) if supported, and generate mesh tangents for normal-mapped meshes with UVs. |

**Options:** Strength (0–8, default 2) and **Invert Height**. Both are set on the BRRES importer's **Materials** tab; click **Apply** to regenerate material and normal-map sub-assets. When Bump Mode is Off, no new normal maps are created. The original `_MM` Texture2D always remains a separate unchanged TEX0 sub-asset when **Import TEX0 Textures** is enabled.

**Per-material source selection:** The Inspector lists recognized `_MM` TEX0 texture names and provides an **_MM Source** dropdown for every MDL0 material: **Auto (strict name match)**, **None**, or a specific `_MM` texture. Auto matches `<stem>_BM_XX` to exactly `<stem>_MM_XX` (or legacy `<stem>_BM` to `<stem>_MM`) when the material's primary texture name or material name actually follows the `_BM` naming convention. It will **never** apply a random `_MM` texture to every material simply because only one exists. The material index sub-asset records the candidate, chosen texture, original Texture2D, generated normal map and status. External `.mat` overrides still take precedence and are not automatically modified. If you have extracted materials (such as `em003/Materials/*.mat`), first click **Apply**, then **Copy _MM Bump To External .mat...** and confirm the edit. Only selected `.mat` assets are changed; `Undo.RecordObject` makes the action undoable.

**Sample test:** Open `Assets/10/em003/em003.brres` → **Materials**. If this file contains a recognized `_MM` TEX0, select **Height To Normal**, Strength `2`, Invert Height off, choose the correct `_MM` source for each relevant MDL0 material, and click Apply. Inspect the generated Material and Normal Map sub-assets, and visually compare with the original Wii rendering in Dolphin. If the brightness/relief direction appears reversed, toggle Invert Height; compare lower Strength values to avoid excessive detail.

**Limitations:** The BRRES importer currently reads only a simplified MDL0 primary texture link, not the TEV stage graph. No automatic proof that any particular `_MM` is wired to the relevant material exists. Tangent-space normal mapping is an *approximation* of Wii bump mapping. Custom shaders may not have supported properties. Unity Editor compilation, source/slot matching on `em003.brres`, normal-map preview, and correct TEV equivalence **have not yet been verified**.

## FBX-style Materials tab — v0.7.0-preview.1

The BRRES/MDL0 `ScriptedImporter` Inspector now includes **Model / Rig / Animations / Materials** tabs, with working per-material controls.

On **Materials**, choose **Import Materials** (enabled by default) and optionally select a **Generated Material Shader**. The importer uses an appropriate built-in Standard/URP/HDRP Lit shader by default and assigns decoded TEX0 textures when available. The source format's complete Nintendo TEV shading is **not** reproduced.

Each source MDL0 material is listed with its source name, model/slot indexes, referenced source texture, its generated Material and an **External Material** field. Assign an existing `.mat` asset to replace the Material used by that slot's `MeshRenderer` or `SkinnedMeshRenderer`, then click **Apply**.

**Extract Materials...** opens a folder picker. Choose a folder **inside the current project's `Assets` folder**; Bress2Unity copies all generated materials into new editable `.mat` files, sets them as external overrides, and reimports the BRRES. Names include the model and material slot index, so duplicate MDL0 names do not collide. Use **Clear Overrides** and **Apply** to restore generated materials. Shader/texture data are copied, but extracted materials can still reference texture sub-assets from the original BRRES.

The importer keeps existing stable material sub-asset identifiers, stores per-material override keys, and now creates a `BrresMaterialManifest` sub-asset containing slot metadata. Importer revision **5** triggers a fresh asset import.

**Limitations:** Bress2Unity does not automatically translate advanced Wii TEV multi-stage shaders or PLT0 palettes. Editing extracted `.mat` files does not change the source `.brres`. This Materials tab has been committed and statically audited, but **Unity 2022.3 Editor compilation, extraction and renderer assignment still require testing**.

## FBX-style Rig import settings — v0.6.0-preview.1

Select an imported `.brres` or `.mdl0` asset in the Unity **Project** window. Bress2Unity now provides a custom Inspector with **Model**, **Rig**, and **Animations** tabs, similar to FBX Rig settings.

On the **Rig** tab, choose **Animation Type**:

| Option | Result |
|---|---|
| **Generic** (default) | Build a Unity Generic `Avatar` sub-asset for each MDL0 model; attach an `Animator` to that model's child GameObject; preserve exact Wii bone hierarchy and CHR0 transform paths |
| **Humanoid** | Attempt to build a Unity Humanoid `Avatar` with editable source-bone mappings and attach an `Animator` only if the Avatar is valid |
| **Legacy** | Add an `Animation` component and set embedded CHR0 AnimationClips to Legacy; no Avatar |
| **None** | Import model and optional CHR0 clip sub-assets without generating an Animator, Animation component, or Avatar |

**Avatar Definition:** **Create From This Model** or **Copy From Other Avatar**. The latter references an existing external Avatar asset; it must match the requested Generic/Humanoid type. Unity Avatar sub-assets appear when expanding the imported BRRES asset in the Project window. No native `ModelImporter` tab is used; this is an equivalent custom `ScriptedImporter` Inspector.

**Generic Root Motion Bone:** `Y` by default, matching `0000.brres`. Clear this field to disable root motion when creating the Avatar. `Animator.applyRootMotion` defaults to off so existing CHR0 movement behavior stays unchanged.

**Humanoid mapping:** The Inspector provides editable bone names with defaults for the selected NW4R skeleton: `hip`→Hips, `waist`→Spine, `breast`→Chest, `neck`→Neck, `head`→Head, `L_harm`/`R_harm`→Upper Arms, `L_larm`/`R_larm`→Lower Arms, `L_hand`/`R_hand`→Hands, `L_hleg`/`R_hleg`→Upper Legs, `L_lleg`/`R_lleg`→Lower Legs, and `L_foot`/`R_foot`→Feet. Shoulder defaults are `L_collar` and `R_collar`.

**Important:** Humanoid acceptance requires a human-compatible bone hierarchy, orientations and suitable T-pose; matching names alone is not enough. If Unity refuses the generated Humanoid Avatar, the model/animations still import and Unity issues a warning. CHR0 transform-property clips are **not automatically converted to humanoid muscle curves** and cannot be assumed to retarget like Unity-imported humanoid FBX clips. **Use Generic for reliable original CHR0 animations.**

The `Animator` is attached to the imported **MDL0 model child**, not the outer BRRES container, so animation paths continue to match the previously generated CHR0 clips. If an imported BRRES contains multiple MDL0 models, each model gets its own Avatar/Animator.

**To test:** Update the Git package, select `0000.brres`, choose **Rig → Generic → Create From This Model**, click **Apply**, then expand the BRRES and inspect its generated Avatar and model's Animator. After that, try **Humanoid** and check the Console for `Avatar.isValid` diagnostics. **Unity Editor compilation and real Avatar validation have not yet been performed for this update.**

## Automatic MDL0 face winding correction (v0.5.0-preview.1)

Bress2Unity now **detects reversed triangle faces separately for each mesh**, by comparing its geometric face direction against its authored vertex normals. This fixes imported `0000.brres` faces without reversing correctly oriented models such as `axe001.brres`.

After updating the package, right-click `0000.brres` and choose **Reimport**. The importer version was raised to 3 to trigger the new geometry processing. The `Reverse Face Winding` checkbox in the BRRES import Inspector is an **optional manual override**, normally left unchecked. If corrected faces are still visually wrong for a particular model, toggle it and reimport; verify from both inside and outside with a standard back-face-culling material.

Independent reference check: `0000.glb` has 26 meshes / 9,506 triangles, with all 26 meshes showing overwhelmingly opposing geometric and authored normals; `axe001.glb` has seven meshes / 1,470 triangles, all consistently aligned. The automatic-correction rule distinguishes both references without a file-specific exception. This is format-level validation; the modified Unity importer still requires an Editor/Scene visual test.

**MOT/GNTA is not part of this main UPM package.** The separately installable [experimental MOT Workbench](https://github.com/MusafirEx/Bress2Unity/tree/main/Experimental/MOTUnity) is available for research; an older prototype remains in the [archived MOT branch](https://github.com/MusafirEx/Bress2Unity/tree/archive/mot-experimental-v0.4.0-preview.2).

## Embedded CHR0 animations inside BRRES (v0.3.0-preview.1)

**Supported archive layouts:** `MDL0` only; `MDL0 + one or many CHR0`; or `CHR0` only (no model). The BRRES reader discovers every `CHR0` resource rather than assuming one animation per archive.

When you drag a BRRES into Unity's `Assets` folder, the importer creates `AnimationClip` **sub-assets** for each supported embedded CHR0 (NW4R CHR0 v5). Expand the imported BRRES in the Project window to see its clips. A BRRES containing a model will try to map CHR0 bones to its imported skeleton by name. For BRRES files containing several models, it selects the model with the most matching bone names.

**Animation-only BRRES** (for example, `mot_em001.brres`) now imports without the previous `No MDL0 resource found` error. Because it contains no skeleton hierarchy, clips are generated with **generic one-level bone paths by default**. They are visible, but they might not animate your actual model correctly until rebound.

### Export correctly bound clips for a separate model

1. Import both the animation BRRES and a compatible model into Unity.
2. Put a model instance into the Unity **Hierarchy**.
3. Select the animation BRRES in the Project window.
4. Open **Tools → MH → CHR0 from BRRES...**.
5. Assign the desired **Model root (Hierarchy)** to the model containing the correct bone tree.
6. Click **Analyze BRRES** to see every CHR0 and its matched bone count.
7. Click **Generate .anim files** to write native clips to `Assets/CHR0Animations` (configurable).

The converter reuses the existing CHR0 v5 decoder, including I4/I6/I12/L1/L2/L4 data decoding and existing position/rotation/scale logic.

**Importer Inspector settings:** `Import Animations`, `Animation Rig` (optional prefab asset when model is in a different BRRES), `Animation FPS`, `Animation Axis`, and `Animation Loop`. The Inspector rig asset can be used for automatic CHR0 binding; a **scene hierarchy model** can be assigned in the separate Editor window.

### Shared strings and format limitations

NW4R BRRES may store CHR0 bone names in its **shared string pool**, beyond the CHR0 resource's declared byte length. The importer keeps the source archive's trailing bytes available so those strings can resolve. Data parsing is bounds-checked.

Only **CHR0 v5** is supported by the CHR0 decoder. Other **BRRES animation formats** such as SRT0, PAT0 and VIS0 are not converted by this feature. MOT/GNTA is not supported by this UPM package. Animation-only files with no model cannot guarantee full bone paths without a rig.


## A. Native BRRES / MDL0 import (beta)

Just drag a `.brres` or `.mdl0` into your Unity project's `Assets/` directory. Unity detects it via `ScriptedImporter`. Inspect the generated model asset and drag it into a Scene to preview it.

The importer attempts to create:

- A GameObject model root for each embedded MDL0.
- Named bone hierarchy and original local transform data.
- Unity meshes using MDL0 vertex position, normals, UV0, GX display-list triangles.
- Bone weights and a `SkinnedMeshRenderer` when usable node influences are present.
- Texture2D assets from embedded TEX0 resources using common *non-paletted* formats including Wii CMPR.
- Basic Unity materials. Complex Wii TEV shaders are **not** reproduced.

Click a BRRES/MDL0 source asset in the Project window to adjust its importer Inspector options: `flipX`, `flipUV`, `unitsToMeters`, `importTextures`, `importSkinning`. Changing these should reimport the source.

A standalone `.mdl0` may refer to textures stored outside the file; importing only the MDL0 will not magically provide missing TEX0 resources. Import the **original BRRES** to get embedded textures where possible.

**Not fully supported:** paletted C4/C8/C14X2 TEX0 + PLT0, faithful TEV shading, uncommon GX direct vertex attributes, all possible NW4R versions, perfect geometry deformation. Unsupported meshes/resources should produce importer warnings instead of silently pretending to succeed.

## B. CHR0 → native Unity .anim (existing stable workflow)

1. Import a rigged model into Unity, either using the BRRES importer (beta) or the prior **nintoolbox → GLB → glTFast** workflow.
2. Instantiate the model and select the root of the skeleton in the **Hierarchy**.
3. Open **Tools → MH → CHR0 to Unity .anim**.
4. Select a folder containing CHR0 animation resources. Their filename extensions do **not** matter (the converter recognizes the `CHR0` signature).
5. Select FPS, coordinate conversion and loop handling.
6. Click **Analyze CHR0** then **Generate .anim files** (default: `Assets/CHR0Animations`).
7. Use the resulting AnimationClips with an Animator Controller.

For a native BRRES rig imported with `flipX = true`, test **Flip X** for CHR0 animation conversion first; check the result visually and adjust if your source rig differs. Binding requires matching bone names and hierarchy paths.

## Legacy workflow (optional): BRRES → nintoolbox → GLB

The established alternative remains available:

```text
BRRES / MDL0 → nintoolbox wmdlt DECODE → GLB → glTFast → Unity
CHR0 skeletal animations ──────────────────────→ CHR0 converter → .anim
```

Example commands:

```powershell
wmdlt DECODE character.brres --dest character.glb
wmdlt DECODE character.mdl0 --dest character.glb
```

Source: [quatric/nintoolbox](https://github.com/quatric/nintoolbox) and its [command documentation](https://github.com/quatric/nintoolbox/blob/master/docs/COMMANDS.md).

**With the new native importer, nintoolbox and glTFast are optional for importing supported BRRES/MDL0 models.** They remain useful as a reference and fallback for unsupported formats.

## Validation performed (without Unity)

Using the user's sample `axe001.brres`, geometry/display-list decoding independently reproduced the **seven mesh triangle counts** from the previous GLB conversion:

`96, 482, 352, 188, 164, 108, 80` — total **1,470 triangles**.

The same BRRES contains one MDL0 and three TEX0 textures with the expected 256×512 and 64×64 dimensions. Comparison to PNG images embedded in the reference GLB produced low mean pixel-channel error (rounding differences remain).

**Passing these format-level checks is not equivalent to passing Unity import, materials or skin deformation tests.** Test with `axe001.brres` in Unity before trying larger models.

## Project scope and licensing

- [GitHub repository](https://github.com/MusafirEx/Bress2Unity)
- [Importer beta technical notes](BRRES_IMPORTER_BETA.md)
- License: [MIT](LICENSE.md). The C# importer is an independently written managed implementation informed by public format research and verified sample files; no nintoolbox binary or GPL C source is bundled.
- MOT/GNTA is excluded from this UPM package; an obsolete prototype is kept in the separate `Experimental/MOT` repository directory and the archived branch.
