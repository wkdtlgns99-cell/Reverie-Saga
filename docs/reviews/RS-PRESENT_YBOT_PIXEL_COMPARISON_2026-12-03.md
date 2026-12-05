# Mulbeodeul Y Bot pixel rendering comparison

Executed 2026-12-03 at base `2213e70` with the December presentation planning edits. Primary 5 presentation. Related 1 asset production and 7 integration. This is local visual evidence from the real Unity preview scene.

## Y Bot motion recheck

The director selected Y Bot again after rejecting the Paladin footage. The village uses a separate Humanoid import of the same Y Bot FBX, the original Y Bot sword idle, and Mixamo `Walking` and `Sword And Shield Slash`. The old Y Bot attack FBX's horizontal root travel exceeded the stationary sword profile limit on import. The regular strike uses the shorter-travel slash. Walking phase advances with rendered travel. Frame sampling grounds the boots and the sword mounts across the right palm. The enemy takes a visual approach step before melee while the bridge retains its authoritative tiles.

The combined clip is `tmp/ybot-motion-recheck/01-walk-and-attack.mp4`. It pairs the regular 480 × 270 camera and a zoomed view of the same frames. The export decoded all 201 frames at 60 fps. Unity's local check passed, including 46.2° knee and 79.4° elbow excursions, a stable palm socket, and an attack at committed revision 11. The Python world combat and rulebook checks passed all 17 tests. Use this clip to assess the current draft. The director's earlier reference uses the exact Y Bot attack clip sampled with `SampleDungeonPose`, hip X/Z anchoring, a 1.22-second presentation and 0.10-second per-bone fades at both ends. Its attack playback differs from the current Humanoid slash. [Mandatory motion gate](../RENDERING_AND_ASSET_LOADING_PLAN.md#3d-motion-acceptance-gate)

## Comparison scope

The capture uses the existing `Village3DPreview`, canonical village rows and the default authored world's decoration layout, mountain village prefabs and local Mixamo Y Bot. The original sword mesh stays attached. All six renders within a capture frame share the same pose, path, lighting and camera framing. The final variant applies only a subpixel camera translation. The stock field sprite is hidden in the capture.

Walking uses a procedural comparison cycle because the local rig files include sword idle and attack clips and lack a walk clip. The attack uses the installed `Sword And Shield Attack` clip sampled over 1.22 seconds, crossfaded with sword idle. The capture evaluates motion at 60 samples per second without pose stepping. The route and strike are staged in the real village preview as a presentation test, without a combat target or gameplay mutation. None of these poses enters saves or the normal player renderer.

| Variant | Changed input | Observed result |
|---|---|---|
| A | Current-style Standard-lit Y Bot at 640 × 360 | Finest silhouette in this sample. Strong blue highlights retain a visibly 3D surface. |
| B1 | 480 × 270 with A materials | Coarser pixel shapes and a still recognizable weapon and pose. |
| B2 | 320 × 180 with A materials | Larger pixel blocks merge some limb and weapon edges in the chosen camera view. |
| C | B1 plus three-band directional toon shading on Y Bot | More readable areas of light and dark and less gloss. The high-saturation blue still separates the body from the village palette. |
| D | C plus a muted navy, teal and light sage body ramp | The Y Bot reads more coherently with the village. The sword and background retain their original materials. |
| E | D plus camera alignment to the target pixel grid | The anchor lands on the target pixel center within 0.01 pixel across the capture. Camera alignment changes sampling positions and leaves motion-dependent silhouette changes. No perceptual improvement threshold or device performance claim is established. |

480 × 270 with the three-band shading and muted palette is the clearest style candidate from these captures. Actor design and walking quality still need separate work. A skeletal Y Bot with one shared surface is a controlled comparison case. A release character needs intentional body and equipment shapes at this pixel size.

## Capture and checks

- Used the existing Unity 6000.3.25f1 editor and RTX 4050 on the local Windows user session. Executed `ReverieSaga.YBotPixelStudy.Run` in batch mode with graphics enabled. Final run exited 0 and produced 216 PNGs per setting. No render-pipeline package or project setting was changed.
- The local capture harness and shader are under the ignored `clients/unity/Assets/Reverie/LocalVillageArt/PixelComparison` folder. Output and the Python/PyAV packaging script are under ignored `tmp/ybot-pixel-comparison`. The source capture is reproducible on this checkout with the existing local art.
- `01-walking-overview.png` shows all six settings at a shared output size. `02-attack-detail.png` uses an exact integer enlargement to 1080p followed by a matched crop. H.264 encode and full decode verification passed for `03-walking.mp4` (123 frames) and `04-attack.mp4` (97 frames) at 60 fps.
- Video FPS is the export cadence. Standalone performance, minimum-device acceptance, final art approval and actual walking / combat as gameplay remain outside this capture. [Rendering plan](../RENDERING_AND_ASSET_LOADING_PLAN.md#controlled-visual-comparison)
