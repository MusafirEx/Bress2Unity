# Changelog

## [0.8.0-preview.14] - 2026-12-26

- Add optional in-place position lock for a selected root motion bone in Animations, with Original, Lock XZ, Lock XYZ and Lock To Rest plus per-clip overrides.
- Preserve original translation by default; lock only the chosen bone's local translation after coordinate conversion and rest alignment, before trim/reduction. Preserve rotation, scale, other bones, duration, loops and source BRRES.
- Reuse the already assigned rig and skip missing/ambiguous bones without loading other importers. External Auto Detect is a hierarchy heuristic; select the corresponding motion bone manually when necessary.
- Keep importer revision 10. Update and apply/reimport affected motion archives; Unity compile/playback verification remains pending.

## [0.8.0-preview.13] - 2026-12-26

- Fix external BRRES rig loading during the Unity refresh loop (observed on em010.brres): remove AssetImporter.GetAtPath from OnImportAsset and register a rig artifact dependency.
- Read the model's existing saved unitsToMeters from its .meta file once per motion archive, using invariant numeric parsing and the original scale clamp. Preserve embedded clip scaling and ordinary non-BRRES rig scale 1.
- Add Edit Mode regression tests for external scale metadata parsing. Keep clip reduction, frame range, loop behavior, rig settings and importer revision unchanged. Reimport affected motion archives after updating; actual Unity refresh verification is pending.

## [0.8.0-preview.12] - 2026-12-26

- Fix invalid 33-character GUID in Tests.meta (Unity requires 32 hexadecimal characters). No importer, rig, animation or test code changes.
- Unity RTS Editor log confirmed preview.11's main Editor assembly compiled successfully; update to this package to resolve the metadata error.

## [0.8.0-preview.11] - 2026-12-26

- Add a filterable source CHR0 animation list to Animations with per-clip inclusive Start / End frame, duration, Global/On/Off loop and Reset controls.
- Store source metadata separately from generated clip lengths and keep overrides in importer settings keyed by source resource name and occurrence. Preserve existing clip subasset identifiers and default behavior.
- Crop decoded pose samples after existing rest-pose alignment and rotation conversion, before adaptive reduction. Preserve selected endpoint poses and time zero; explicit loop overrides also support Legacy wrap mode.
- Keep importer revision 10; manually reimport once after updating so the original source clip list is populated. Unity compilation and actual BRRES playback remain to be verified.

## [0.8.0-preview.10] - 2026-12-26

- Replace the Generic Root Motion Bone text field with Auto Detect, None and valid unique skeleton bone choices. Old serialized explicit names remain unchanged; missing names require selection.
- Auto mode checks upper hierarchy conventions and up to eight embedded CHR0 clips for horizontal translation/yaw evidence on a single model. External MOT archives are not scanned; ambiguous motion candidates require manual selection.
- Keep Animator Apply Root Motion disabled by default. Preserve CHR0 curves, adaptive keyframe reduction, hierarchy, scale and skinning. Importer revision remains 10; apply/reimport the model and linked animation archive after updating.
- Add Edit Mode regression tests for candidate selection and invalid names. Unity compilation/playback verification remains pending.

## [0.8.0-preview.9] - 2026-12-26

- Replace preview.8 direct source-key/tangent conversion with adaptive reduction of preview.7's fully decoded and rig-adjusted samples to avoid non-loop tail overshoot and off-pose interpolation.
- Use shared vector/quaternion key times, linear segment tangents, strict local-space error bounds, scale sign-change protection, and dense fallback when Unity curve evaluation exceeds the tolerance. Preserve first/last samples, duration and loop settings.
- No BRRES decoder, skeleton, rig, bind-pose, shader or importer revision changes. Reimport affected BRRES assets manually after the Git UPM update.
- Add Unity Edit Mode regression tests for position, scale, rotation, endpoints and non-loop holds. Independent numeric simulation passed; Unity compilation and playback of real BRRES assets still require verification.

## [0.8.0-preview.8] - 2026-12-26

- Preserve source CHR0 I4/I6/I12 key times, values, and Hermite tangents when building Unity scale and translation curves.
- Dense CHR0 L1/L2/L4 source curves retain frame-sampled behavior; quaternion rotations retain sampled conversion to avoid incorrect Euler-to-quaternion tangent mapping.
- Version bumped for UPM update detection. Importer settings remain unchanged; source-key conversion needs testing against a real BRRES clip.

## [0.8.0-preview.7] - 2026-11-24

- Fix CHR0-only BRRES external-rig binding when an imported BRRES prefab wraps a single Animator on its nested MDL0 child: generate curve paths relative to that Animator, avoiding an extra `em028/` path prefix.
- Add opt-in **Align First Frame To Rest Pose** translation correction for specified bones (default filter `AR-00, AR-01`). At frame 0 the curve matches the external rig's bone rest position; subsequent translation deltas are preserved. Absolute CHR0 values remain the default.
- Use the linked external BRRES rig's Scale for CHR0 translation keys, and track that rig asset as an import dependency.
- Increase ScriptedImporter revision to 10 to regenerate affected clips. Validate `mot_em028` with `em028` and `mot_em029` with `em029` in Unity after package update; preview status is not a Unity playback guarantee.

## [0.8.0-preview.6] - 2026-11-24

- Import supported TEX0 textures from BRRES archives without a model or animation. Expand the asset in the Project window to find its named textures.
- Report individual TEX0 decoding failures and keep any textures that decoded successfully. If every texture fails, the import error includes the decoder messages.
- Raise the BRRES importer revision to 9 so Unity retries previously failed archives after updating the package.

## [0.8.0-preview.5] - 2026-11-20

- Align the BRRES **Model → Scale** control with EMD2Unity's model importer. Keep the serialized `unitsToMeters` field to preserve values in existing `.brres.meta` files; the Inspector now labels it **Scale** (default `1`).
- Continue scaling source mesh vertex coordinates and MDL0 bone translation / node-matrix translation at import time. Bone rotation and local scale multipliers remain unchanged, and the imported root Transform stays at unit scale.
- Fix embedded CHR0 position animation scale when bound to a model in the **same BRRES**: scale source translation keyframes using the same effective factor as geometry and bone rest positions. Correctly recover unscaled bind-pose fallback values for missing position channels to prevent double-scaling.
- Do not alter standalone CHR0 conversion, animation-only BRRES clips, or clips bound to external rigs (which may have a different import scale). Default `Scale=1` preserves existing behavior.
- Increase native BRRES ScriptedImporter revision to **8** so existing assets reimport consistently.
- Source-level verification completed; Unity Editor compilation, rig deformation and animation playback after reimport still require live testing.


## [0.8.0-preview.4] - 2026-11-01

- Fix Monster Hunter Tri **numbered TEX0 textures**: `_MM_01`, `_MM_02`, etc. correspond to the same-prefix `_BM_01`, `_BM_02` textures.
- Correct `_MM_XX` recognition and exact prefix + decimal suffix pairing; retain unnumbered `_MM` compatibility, case-insensitive matching and leading-zero distinctions.
- Update material Inspector text, detected _MM list and diagnostics. Manual _MM selection remains available when source MDL0 material links are ambiguous.
- Bump BRRES ScriptedImporter revision from 6 to 7 to refresh existing imports. Original TEX0 data, CHR0, rigging, material override keys and face winding are preserved.
- Unity Editor compile / visual verification is still pending.


## [0.8.0-preview.3] - 2026-11-01

- Fix misleading **External Materials updated: 0; skipped: 0** result. Material slots without an assigned _MM source or external Material were silently ignored.
- Add **Bump Mapping Preflight** counts for recognized _MM TEX0 textures, material slots, source assignments, external .mat assets and ready pairs.
- The external material copy action now reports specific reasons: missing _MM, missing generated normal, missing external .mat, uneditable asset path and incompatible shader. No candidates produces **No bump mapping was applied** rather than success.
- Add an optional, explicitly confirmed **Assign sole _MM to unmapped slots (experimental)...** action for archives containing exactly one _MM texture. Respect manual assignments and disabled slots.
- No changes to CHR0, rigging, face-winding, original TEX0 textures or other render settings. Unity Editor compilation and live visual tests remain pending.


## [0.8.0-preview.2] - 2026-11-01

- Fix Unity 2022.3 error `CS0136` in `BrresImporterEditor.cs:244`. The _MM texture dropdown local `current` shadowed the external-material variable. Renamed the dropdown index to `currentBumpIndex`.
- No changes to BRRES decoding, CHR0 animation conversion, generated normal textures or material overrides.
- Source fix committed; recompile in Unity required to verify no further diagnostics.


## [0.8.0-preview.1] - 2026-11-01

- Add optional **_MM Grayscale Bump Mapping** to the existing BRRES **Materials** tab: **Off** (safe default), **Original Grayscale** (shader-supported parallax) or **Height To Normal** (generated tangent-space normal).
- Add **Strength**, **Invert Height**, and a per-material **_MM Source** dropdown with strict auto stem match / none / manual selection. Do not attach a random `_MM` to every mesh just because one is present.
- Preserve original grayscale TEX0 texture sub-assets. Read back only `_MM` pixels when HeightToNormal is requested, generate normal-map sub-assets, add `_NORMALMAP` shader binding, and compute missing mesh tangents for normal-mapped meshes.
- Retain stable imported mesh/material keys and existing external Material overrides. Extend the material manifest with candidate/source/normal-map diagnostics.
- Bump the native BRRES ScriptedImporter revision to **6** to reimport existing assets; CHR0 decoder, rig importer and winding repair are unchanged. MOT remains outside the package.
- **Limitations:** material-to-`_MM` name match is heuristic rather than decoded Wii GX/TEV. The conversion is a Unity approximation; live Unity 2022.3 compilation and rendering on `em003.brres` have not been validated.


## [0.7.0-preview.1] - 2026-10-23

- Add a fully functional **Materials** Inspector tab alongside Model, Rig and Animations for imported BRRES/MDL0 assets.
- Add **Import Materials** toggle and optional **Generated Material Shader** override, preserving the prior default Standard/URP/HDRP shader behavior.
- Generate a material manifest sub-asset recording original MDL0 material names, TEX0 names, model/material slot indices, stable import keys and generated Unity materials.
- Expose **External Material** fields for assigning independent Unity `.mat` files to individual MDL0 material slots; use them directly on MeshRenderer and SkinnedMeshRenderer without replacing or editing embedded materials.
- Add **Extract Materials...** button that clones generated materials to a user-selected folder under `Assets`, assigns them as external overrides, and reimports. Also add **Clear Overrides** to restore generated defaults.
- Keep stable preexisting material sub-asset identifiers and support repeated material names across different MDL0 models. Register source-asset dependencies for assigned external material/shader files.
- Bump the BRRES ScriptedImporter revision to **5** to reimport existing assets. CHR0 conversion logic, Rig/Avatar support, face-winding correction and MOT exclusion remain unchanged.
- **Not yet verified in a live Unity Editor:** package compilation, actual extraction workflow, external override assignment, and visual material results. Full Wii TEV shading remains unsupported.


## [0.6.0-preview.2] - 2026-10-23

- Fix the two Unity 2022.3 compilation errors in `BrresRigBuilder.cs`: `HumanDescription.legTwist` is replaced with `HumanDescription.lowerLegTwist`, and the unavailable `HumanDescription.rootMotionBoneName` assignment is removed.
- Preserve the Model / Rig / Animations importer tabs, Generic/Humanoid/Legacy/None options, CHR0 decoder and BRRES face-winding repair.
- **Verification pending:** recompile the updated Git UPM package in Unity 2022.3 and validate generated Avatar behavior.


## [0.6.0-preview.1] - 2026-10-23

- Add an FBX-style **Model / Rig / Animations** Inspector to the native BRRES/MDL0 ScriptedImporter, with Apply / Revert controls.
- Implement **None, Legacy, Generic (default), Humanoid** Rig modes for imported models.
- Build and embed Unity Generic Avatar sub-assets from the imported skeleton; optionally create Humanoid Avatar sub-assets using editable name mappings for NW4R human bones.
- Add **Avatar Definition: Create From This Model / Copy From Other Avatar**, including compatible-Avatar type validation and external source dependency tracking.
- Attach Mecanim Animator to the MDL0 model child, keeping existing CHR0 Transform curve paths compatible. For Legacy, attach Animation and create legacy CHR0 clips.
- Validate generated Avatars; invalid Humanoid rigs give warnings and leave models/CHR0 assets intact.
- Leave the BRRES triangle-winding correction in place and preserve CHR0 binary decoding code.
- Bump the BRRES importer revision to 4. Package identifier remains unchanged. MOT/GNTA remains excluded.
- **Unverified:** Unity compile and run, actual Humanoid Avatar valid-T-pose acceptance, and humanoid retargeting of CHR0 clips. The CHR0 transform curves are not automatically converted to humanoid muscle animation.


## [0.5.0-preview.1] - 2026-10-23

- **Remove the experimental MOT/GNTA importer completely from the installable Unity package** (all `Editor/MOT` scripts, corresponding `.meta` files, and MOT beta notes). The failed attempt is preserved in [the MOT archive branch](https://github.com/MusafirEx/Bress2Unity/tree/archive/mot-experimental-v0.4.0-preview.2); the pre-existing `Experimental/MOT` prototype remains outside the UPM package.
- Fix inside-out faces on some BRRES models (including the `0000.brres` reference) by automatically checking triangle winding against authored vertex normals **per mesh**. Previously-correct `axe001.brres` meshes remain unchanged.
- Add an optional **Reverse Face Winding** importer Inspector override for atypical models where manual correction is needed.
- Bump the BRRES ScriptedImporter from version 2 to 3 to trigger reimport of assets with updated geometry logic.
- Independent reference geometry tests: **26/26 `0000.glb` meshes identified for correction**, **0/7 `axe001.glb` meshes changed**; 9,506 and 1,470 reference triangles respectively.
- This is reference-format verification only; the repaired importer still needs in-Editor confirmation on `0000.brres`.
- Preserve the previously tested BRRES/CHR0 animation decoding and conversion logic; package identifier stays `com.musafirex.chr0-to-unity` for installation compatibility.


## [0.4.0-preview.2] - 2026-10-23

- Fix MOT import failure in Unity 2022.3: `InvalidOperationException: Failed to add object of type MotArchiveInfo` at `MotNativeImporter.cs:62`.
- Move the public `MotArchiveInfo : ScriptableObject` to its matching `MotArchiveInfo.cs` script, with new Unity GUID metadata.
- Move serializable `MotSlotInfo` alongside the manifest class.
- Keep MOT parsing/clip creation behavior unchanged, and leave the tested BRRES/CHR0 importer untouched.
- After installing this patch, **Reimport** affected `.mot` assets to regenerate their archive manifest and AnimationClip sub-assets.
- Rotation decoding remains experimental; successful import does not yet establish accurate original game rotations.


## [0.4.0-preview.1] - 2026-10-23

- Add experimental native `.mot` ScriptedImporter for Eighting MOT archives containing GNTA animation slots.
- Produce `MOT_slot_XXXX` AnimationClip sub-assets when a compatible skeleton asset is available; otherwise import an archive manifest for manual rig assignment.
- Automatically look for a same-stem BRRES/MDL0 model, e.g. `0000.mot` and `0000.brres`, or allow an explicit Animation Rig.
- Add **Tools > MH > MOT to Unity .anim (Experimental)** for using a scene-rig reference, optional mapping CSV, and exporting standalone `.anim` files.
- Include conservative rotation defaults: unverified 0x0202 rotations skipped; optional experimental X/Y/Z rotation modes.
- Validate MOT headers and track structure against sample files containing 55, 7 and 2 clips.
- Preserve all existing BRRES/CHR0 importer source and the first Unity-tested v0.3 milestone branch unchanged.
- New MOT importer has not yet passed Unity compilation/visual playback and remains experimental.


## [0.3.0-preview.1] - 2026-10-23

### Unity-tested milestone — confirmed 2026-10-23

User confirmed the current Unity 2022.3 project workflow works after installing this Git UPM package, including native BRRES model import and CHR0 animation import from BRRES archives. This includes the model/animation importer workflow and separate animation-only BRRES support discussed for `mot_em001.brres`.

- **Milestone:** first user-confirmed working Unity version.
- **Frozen code snapshot:** [`milestone/v0.3.0-preview.1-unity-tested`](https://github.com/MusafirEx/Bress2Unity/tree/milestone/v0.3.0-preview.1-unity-tested).
- **Snapshot commit:** `cd543e5a85324ad30a53bafb58519f2d47a32c76`.
- **Scope:** successful testing in the user's project; **not** a claim that all Wii game variants, GX/TEV materials, shader pipelines, or skinning edge cases have been exhaustively validated.
- No converter/parser source code changed as part of marking this milestone.

- Recognize CHR0 animation resources in BRRES alongside MDL0, TEX0 and PLT0.
- Permit animation-only BRRES files (with no MDL0) to import instead of throwing an error.
- Import multiple CHR0 v5 AnimationClip sub-assets directly from a BRRES archive.
- Automatically bind clips to a model in the same BRRES by choosing the highest matching bone-name count, or to an optional external prefab rig.
- Add **Tools > MH > CHR0 from BRRES...** for converting an animation-only BRRES against a target model in the Hierarchy.
- Retain access to BRRES shared string pools for CHR0 bone names.
- Add missing Unity .meta files for package documentation/manifest and the new Editor window.
- Keep standalone CHR0 decoder and animation generation logic unchanged; only expose reusable internal entrypoints.
- Supported animation type remains **CHR0 v5**; skinning/materials of the native model importer remain experimental.


## [0.2.0-preview.1] - 2026-10-23

- Added first-pass native `.brres` / `.mdl0` `ScriptedImporter` to the **same Unity package**.
- Reads BRRES resource groups, MDL0 v8–v11, common GX mesh primitives, named skeleton hierarchies and node influences.
- Decodes supported TEX0 textures in managed C#, including CMPR, with no external nintoolbox process.
- Builds GameObject/model assets using Unity Mesh, SkinnedMeshRenderer (experimental), Texture2D and Material.
- Added beta validation notes based on `axe001.brres` compared against existing `axe001.glb`.
- CHR0 converter source is unchanged. MOT/GNTA is still excluded.
- This is a **preview** release; Unity Editor compilation, visual comparison and deformation validation are still required.

## [0.1.0] - 2026-10-23

- Packaged the previously tested Unity 2022.3 CHR0 converter as an Editor-only Git-based UPM package.
- Kept CHR0 decoding and AnimationClip generation logic unchanged.
- Added installation, BRRES > nintoolbox > GLB and CHR0 > .anim documentation.
- Excluded the non-working experimental MOT/GNTA converter.
