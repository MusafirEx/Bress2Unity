# Bress2Unity

**Native BRRES / MDL0 model and CHR0 animation importer for Unity 2022.3 LTS**

[![Unity 2022.3](https://img.shields.io/badge/Unity-2022.3%20LTS-222222)](https://unity.com/releases/editor/whats-new/2022.3)
[![UPM Git package](https://img.shields.io/badge/UPM-Git%20package-blue)](https://docs.unity3d.com/2022.3/Documentation/Manual/upm-ui-giturl.html)
[![Version](https://img.shields.io/badge/version-0.8.0--preview.14-orange)](Packages/com.musafirex.chr0-to-unity/package.json)

Import Nintendo Wii **BRRES / MDL0** models, their embedded **TEX0** textures, skeletons, basic materials, and **CHR0** animations directly into Unity. Bress2Unity is an **Editor-only preview** package: some Wii formats and exact GX/TEV rendering are not yet supported.

## Install with Unity Package Manager

**Recommended: main BRRES / MDL0 / CHR0 package.** In Unity, open **Window → Package Manager → + → Add package from git URL...** and paste this exact address:

```text
https://github.com/MusafirEx/Bress2Unity.git?path=/Packages/com.musafirex.chr0-to-unity#main
```

The Git URL above is **for Unity Package Manager, not a web page to open in the browser**. You must have [Git](https://git-scm.com/downloads) installed and accessible on `PATH`.

**Package ID:** `com.musafirex.chr0-to-unity` · **Unity:** 2022.3 LTS · **Package version:** `0.8.0-preview.14`

Alternatively, add this entry **inside the existing `dependencies` object** in your Unity project's `Packages/manifest.json`:

```json
"com.musafirex.chr0-to-unity": "https://github.com/MusafirEx/Bress2Unity.git?path=/Packages/com.musafirex.chr0-to-unity#main"
```

> **Why the subfolder?** The repository contains multiple Unity packages. The main package's `package.json` is at `Packages/com.musafirex.chr0-to-unity/package.json`, **not** the repository root. Keep `?path=/Packages/com.musafirex.chr0-to-unity` before `#main`. Cloning the GitHub repository page URL alone will not install the right package.
>
> **Already installed?** Update the existing Git dependency rather than adding a second copy. Unity may keep the previously resolved commit in `packages-lock.json`; use Package Manager's **Update** action or re-add the Git URL if necessary.

**Package resources:** [UPM package folder](Packages/com.musafirex.chr0-to-unity) · [Package README](Packages/com.musafirex.chr0-to-unity/README.md) · [Changelog](Packages/com.musafirex.chr0-to-unity/CHANGELOG.md) · [BRRES technical notes](Packages/com.musafirex.chr0-to-unity/BRRES_IMPORTER_BETA.md)

## Features

| Feature | What it does |
| --- | --- |
| **Model** | Imports supported BRRES and MDL0 meshes, skeleton hierarchy, UVs and skin weights; Model tab offers EMD2Unity-style **Scale** |
| **Textures** | Imports common TEX0 formats from model and texture-only BRRES archives. Expand the asset to find the textures. Palette-indexed TEX0 requires a PLT0 decoder and is currently unsupported. |
| **Rig** | Options for None, Legacy, Generic or experimental Humanoid Avatar generation |
| **Animations** | Imports supported CHR0 v5 clips embedded in BRRES, including animation-only archives |
| **Materials** | Generates basic Standard/URP/HDRP Lit materials; supports external `.mat` assignments and extraction |
| **Grayscale bump** | Optional `_BM_01 ↔ _MM_01` matching and conversion of `_MM_XX` height textures into normal maps |

All BRRES importer settings are available by selecting a `.brres` or `.mdl0` asset and using its **Model / Rig / Animations / Materials** Inspector tabs.

### Model Scale — same approach as EMD2Unity

The BRRES Model tab now shows **Scale** (default `1`), matching the EMD2Unity import workflow. `Scale = 0.01` imports a model at 1% of its source dimensions; `Scale = 2` doubles its source dimensions. This changes **imported geometry**, not the prefab root's Transform scale:

- Model vertices and MDL0 bone translations (including node-matrix translation) use the same scale factor.
- Original bone rotations, local bone scale multipliers, normals, UVs and materials are not scaled.
- Embedded CHR0 **position keys** bound to a model inside the same BRRES use the same scale; position fallback values for partially animated bones are handled without double-scaling.
- Standalone CHR0, animation-only archives and clips assigned to **external** rigs retain their existing behavior. Match the external rig's scale manually when needed.

The underlying serialized property is still `unitsToMeters`, so previously configured `.brres.meta` values remain compatible. Click **Apply** to reimport and compare the resulting rig and animations at `Scale = 1` and your preferred size. This is not a claim that Wii and PS3 game-world unit sizes are identical.

### Quick start — BRRES model

1. Add the UPM package above to your Unity project.
2. Copy a source `model.brres` (or supported `model.mdl0`) into `Assets/`.
3. Select it in the **Project** window. In **Model**, configure scale, UVs, textures and skinning.
4. In **Rig**, start with **Generic** for original Wii skeletons, then click **Apply**.
5. Expand the imported asset for generated meshes, textures, materials, Avatar and clips. Drag the model into the Scene to inspect it.

### Quick start — CHR0 animations

- **Embedded CHR0:** Expand a model BRRES in Project to see generated `AnimationClip` sub-assets.
- **Animation-only BRRES:** The clips can import without MDL0, but may need binding to a separate rig.
- **Separate model/animation files:** Place the model in a Scene and use **Tools → MH → CHR0 from BRRES...**; select the appropriate model hierarchy, analyze the clips, then export `.anim` files.

Only supported **CHR0 v5** animations are decoded by the current importer; SRT0, PAT0 and VIS0 are not automatically converted.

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

### Animation-only BRRES with a matching external model

For `mot_em028.brres` / `em028.brres` (and similarly `mot_em029` / `em029`), choose the animation BRRES asset → **Animations** → assign the matching imported model asset to **External Animation Rig**. The importer now resolves a single nested Animator automatically, so clip paths are relative to that Animator instead of incorrectly beginning with the model name.

If position curves force `AR-00` or `AR-01` away from the imported model's rest pose, enable **Translation Position Mode → Align First Frame To Rest Pose** and set **Align These Bones** to `AR-00, AR-01`, then click **Apply**. Frame 0 matches the model's original local rest position, and the subsequent per-frame CHR0 movement is preserved as an offset. This correction is **opt-in**; normal absolute CHR0 animation remains unchanged. The external BRRES model's Scale is also used for those position keys.

### Quick start — Monster Hunter Tri `_MM_XX` textures

Some textures use numbered pairs such as `body_BM_01` (base) and `body_MM_01` (grayscale bump). The importer matches **the same prefix and numeric suffix only**; it will not pair `_BM_01` with `_MM_02`.

Select the BRRES → **Materials** → set **Height To Normal** (optional) → choose the correct `_MM Source` if not automatically identified → click **Apply**. If you previously extracted external `.mat` assets, check **Bump Mapping Preflight**, then use **Copy _MM Bump To External .mat...** to update those assets explicitly.

This conversion approximates bump mapping in Unity; it is **not** a faithful emulation of the Wii GX/TEV shader.

## Optional: experimental MOT / GNTA Workbench

The MOT decoder is **not included** in the main BRRES/CHR0 UPM package. If you want to test MOT animation decoding separately, install this **additional experimental package**:

```text
https://github.com/MusafirEx/Bress2Unity.git?path=/Experimental/MOTUnity#main
```

**Package ID:** `com.musafirex.mot-workbench` · [MOT Workbench README](Experimental/MOTUnity/README.md). Its 2-component rotation decoding is still experimental; previewed motion must be verified.

## Troubleshooting

- **UPM says `package.json` is missing:** Use the complete Git URL above, including `?path=...` **before** `#main`. Do not install the repository root as a package.
- **Git executable not found:** Install Git and restart Unity so the Editor picks up the updated `PATH`.
- **Old code after an update:** Confirm the resolved Git revision and use **Update** in Package Manager; reimport the affected `.brres` file if necessary.
- **Duplicate C# classes:** Remove any old manually copied `Assets/.../CHR0ToUnityAnimConverter.cs` if you previously installed the standalone converter.
- **Missing `_MM_XX` or no bump copied:** Enable texture import, verify the material's `_MM Source`, click **Apply**, and check the **Bump Mapping Preflight** counts.
- **Unexpected mesh, bone or shading results:** Check the [technical limitations](Packages/com.musafirex.chr0-to-unity/BRRES_IMPORTER_BETA.md) and compare against the game or a separate BRRES reader. Full TEV effects, all paletted formats and all skinning arrangements are not guaranteed.

## Compatibility, source and license

- **Unity version:** 2022.3 LTS, Editor-only package.
- **Main package:** `Packages/com.musafirex.chr0-to-unity`.
- **Experimental MOT package:** `Experimental/MOTUnity`, installed separately.
- **Alternative conversion workflow:** [nintoolbox](https://github.com/quatric/nintoolbox) BRRES → GLB → Unity, if a source asset is not supported by the native importer.
- **License:** [MIT](LICENSE).
- **Preserved Unity-tested baseline:** [v0.3.0-preview.1 milestone](https://github.com/MusafirEx/Bress2Unity/tree/milestone/v0.3.0-preview.1-unity-tested).

This is a community-developed tool. Support for some model variants, materials, shaders, rigs and advanced animations is experimental; no guarantee of 1:1 rendering or animation fidelity is implied.
