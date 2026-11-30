# Runtime asset loading and dynamic lighting

Director-selected direction, 2026-11-21. Primary 5 presentation, related 1 asset production and 7 integration. Implementation pending. See [MASTER performance targets](MASTER_GAME_ARCHITECTURE.md#11-performance).

## Current baseline

Unity 6000.3.25f1 uses Built-in rendering. The editor preview initializes assets synchronously on first draw and disposes preview objects on close. The standalone build lists only PlayRoom. The 2D stone room uses directional fill and warm point lights for 3D geometry, default sprite rendering, and separate particle VFX. Shared sprite lighting, a same-location camera transition and runtime region streaming are pending. See [editor entry](../clients/unity/Assets/Reverie/Editor/WorldVillageWindow.cs), [stone room](../clients/unity/Assets/Reverie/Editor/Dungeon2DPreview.cs) and [build settings](../clients/unity/ProjectSettings/EditorBuildSettings.asset).

## Local asset loading

- Install game content locally on SSD. Keep the current region, shared player/UI assets and bounded upcoming content in memory. Start with two connected local scenes and explicit ownership of region references.
- Load the next scene asynchronously near a predictable exit. Show transition feedback when preparation is incomplete. Keep the same region during combat and prepare the encounter's character, monster, animation and VFX assets before control is handed to combat.
- At departure, unload the previous scene, release owned references and measure asset memory recovery. Schedule any unused-asset sweep at a safe transition if profiling warrants it. Check backtracking and rapid re-entry. Consider local Addressables if independent content lifetimes or shared dependencies outgrow scene references.

## Shared environmental lighting

- Prove the approach in the existing 3D stone room. Use one region ambient color/intensity and a small set of world-space local sources. Give sprites a shared material with a bounded light response, fed by the same source positions, colors and ranges as the 3D lights. Begin with ambient and distance falloff. Preserve alpha, the pixel grid and readable silhouettes. Keep source positions and lighting stable when the camera changes.
- Evaluate the current Built-in pipeline first. If a later pipeline change is justified, validate 3D and sprite lighting together before migration. URP's 2D Lit path requires compatible 2D lights. A glowing particle by itself does not prove nearby surfaces receive light.
- Test a dark cave, a warm torch and a colored source on one sprite and nearby geometry. Then add one spell light with a reusable profile for color, range, intensity, follow behavior, impact pulse and fade. Budget and reuse transient lights. Release them with the encounter/region and keep shadows off transient lights in the first pass.
- Defer directional shading, shadow/occlusion, normal maps and material masks until visual comparison demonstrates a benefit. Validate optional maps against frame layout, facing and palette. Camera-facing geometry should not cause illumination to flip during a camera transition.

## Acceptance before scaling

Review walk → encounter → combat camera → exploration in the same region. Check sprite and geometry lighting at multiple distances and facings, stable lighting across the camera shift, and a spell light that expires cleanly. In a standalone build, measure cold entry, first attack, transition CPU/GPU frame time and peak RAM/graphics memory. Repeat the two-region round trip and confirm memory stabilizes. Use the documented minimum hardware and treat 60 FPS as a target pending measurement.
