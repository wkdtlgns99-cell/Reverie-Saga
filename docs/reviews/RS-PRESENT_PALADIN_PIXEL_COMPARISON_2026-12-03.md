# Mulbeodeul Paladin pixel comparison and art pass

2026-12-03. Primary 5 Presentation, related 1 asset production and 7 integration. Local prototype on `codex/current-game-snapshot-20261130`. [Presentation plan](../RENDERING_AND_ASSET_LOADING_PLAN.md) · [Earlier Y Bot comparison](RS-PRESENT_YBOT_PIXEL_COMPARISON_2026-12-03.md)

## Reference strike on Paladin

The selected source is the exact Generic `Y Bot@Sword And Shield Attack.fbx` take from the original Y Bot footage. The preview samples its bone rotations directly, transfers them to the corresponding Paladin joints in their rest axes, and preserves the 1.22-second duration and 0.10-second blends. Committed tiles own planar movement. The editor-only Paladin surface evaluates the final joint matrices before rendering so the visible hand, sword and armor follow the same pose. The 3D village uses this binding for its player sword attack.

Unity `ReverieSaga.PaladinReferenceVideo.Run` exited 0 on an isolated live route. The committed strike reached revision 11. The attack measured 119.7° knee, 178.4° torso and 101.3° elbow excursion. The largest tested joint step was 17.7° at 60 Hz and the measured grip distance to the rendered skin was 0.009 world units. The game view and close view are paired in `tmp/paladin-reference-strike/paladin-sword-attack.mp4` and all 98 frames decoded at 60 fps. Standalone performance and director visual approval remain pending.

## Interim Paladin walk and sword repair

The director rejected the motion quality of the six-setting capture below. The old capture confirmed rendering and committed damage. Those checks missed visible sliding and the sword grip. The authored Mixamo take `Sword And Shield Attack` in that capture travels and turns substantially on its original rig. The avatar had animated knees and elbows. The old viewport played the traveling animation from a fixed tile, used wall-clock gait against 0.16-second tile interpolation, and attached the blade along the wrist axis.

The interim Paladin repair used `Sword And Shield Slash`, advanced `Walking` by distance, sampled sole heights from the skin, and mounted the hilt across the palm. The director then selected Y Bot. [Current Y Bot binding](RS-PRESENT_YBOT_PIXEL_COMPARISON_2026-12-03.md#y-bot-motion-recheck)

Run `ReverieSaga.VillageMotionCheck.Run` with graphics and the local FBXs. The editor check drives the live bridge through eight eastward committed steps, the opening ambush, an enemy turn and the player's committed hit. It also verifies the leg and elbow articulation, visual root at the committed path, animated sole height and palm position and blade angle. Normal-speed captures with the actual village camera and a closer view of the same pose are under `tmp/paladin-motion-fix/` as `01-walk-corrected.mp4` and `02-attack-corrected.mp4`. [Required motion acceptance gate](../RENDERING_AND_ASSET_LOADING_PLAN.md#3d-motion-acceptance-gate)

## Village art in the Paladin capture

**Reverie → 마을 걷기 → 3D 도트 화면** uses a 480 × 270 point-filtered preview when the local Humanoid kit is available. The existing right-oblique view renders a Paladin J Nordstrom explorer and seven 3D residents. The corrected player uses the downloaded Mixamo `Sword And Shield Idle`, `Walking` and `Sword And Shield Slash` clips. The palm socket carries the existing sword. Movement and damage draw on the committed world state. The 3D kit uses the existing sprite fallback when a required model or clip is missing.

| Cast role | Local model |
|---|---|
| Smith and merchant | `Ch40_nonPBR` |
| Two neighbors | `Erika Archer` |
| Courier and one neighbor | `Kachujin G Rosales` |
| One neighbor and the encounter bandit | `Ganfaul M Aure` |

Residents use the retargeted Mixamo `Idle` clip with separate phase offsets. The look uses three directional light bands, warm upper faces and cool lower faces, restrained material texture detail and contact shadows. Grass edges, earthen lanes and paved service areas have distinct colors. Lanterns and shrubs define the market and courtyard edges. These are presentation changes around the existing landmarks. The cast is a model and motion test. Release characters still need consistent proportions, role-specific shapes and gear fit at the target camera distance.

## Historical six-setting art comparison

Unity uses the same layout, meshes, sword, fixed camera angle and motion timing for every variant. Capture samples the actual imported Humanoid clips at 60 Hz. The comparison stages the path and swing in the village. The separate live check below drives the world bridge and renders the result.

| Variant | Change | Visual result |
|---|---|---|
| A | 640 × 360 and Standard materials | Fine ornament and limb edges are most visible. Smooth material gradients read as 3D. |
| B1 | A at 480 × 270 | Pixel shapes read more clearly while the sword and hands remain legible. |
| B2 | A at 320 × 180 | Some thin parts of the character and weapon occupy the same pixels during movement. |
| C | B1 with the village and cast cel material | Broader tonal areas on roofs, rocks, tree crowns and bodies reduce smooth plastic highlights. |
| D | C with the warm and cool color ramp | Greens, sand and cast shadows separate the ground surfaces. This is the local editor default. |
| E | D with an aligned camera pixel anchor | The world anchor passed a tolerance of 0.01 pixel. Moving limbs still change their edge coverage. The alignment remains a capture option. |

The art references are readable color and silhouette grouping in Moonlighter and the deliberate character and environment art in Threads of Time. Riyo Games uses hand-crafted 2D characters. Matching that clarity in a real-time 3D village requires styling the actual bodies, props and materials along with the render pass. [Moonlighter developer listing](https://store.steampowered.com/app/606150/Moonlighter/) · [Threads of Time developer listing](https://store.steampowered.com/app/2090210/Threads_of_Time/)

## Local verification and media

- All 83 local archive FBXs matched their SHA-256 entries. Unity already had three matching Y Bot FBXs. The other 80 are in `clients/unity/Assets/Reverie/LocalVillageArt/Mixamo/`.
- Unity 6000.3.25f1 ran `ReverieSaga.PaladinPixelStudy.Run` in a graphics-enabled batch. It compiled and rendered both Built-in shaders, verified the nine actor roles, and wrote six sets of 216 PNGs. The comparison asserts that all six settings produce distinct frames.
- A fresh bridge save reached `(9, 7)` at revision 9 after eight eastward steps. The newly rendered player and bandit were active in the village preview. After the bandit turn, the committed player sword attack brought bandit HP to 3 at revision 11. The grip moved and the impact effect activated. This is an automated editor preview check. Standalone build, retail art and target-device performance are pending.
- The existing `tests/integration/test_world_combat.py` regression passed all six tests. `git diff --check` passed and the Unity package and project settings had no diff.
- Local output under `tmp/paladin-pixel-comparison/` includes `01-walking-overview.png`, `02-attack-detail.png`, `03-walking.mp4`, `04-attack.mp4`, `05-mulbeodeul-art.png` and `06-live-impact.png`. The two H.264 exports decoded through 123 and 97 frames respectively at 60 fps. This cadence describes the exports.

The capture harness is under the ignored `Assets/Reverie/LocalVillageArt/PixelComparison/Editor/` directory, with packaging in `tmp/paladin-pixel-comparison/package.py`. Unity used the existing Built-in render pipeline throughout. [Unity editor guide](../../clients/unity/README.md)
