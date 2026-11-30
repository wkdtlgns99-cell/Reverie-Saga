# Native 2D stone room prototype

2026-11-21. Primary 5 presentation, with 1 asset intake and 7 integration through the existing 2 simulation and 6 persistence paths. Implemented as a Unity editor trial on the existing guard encounter. The **Reverie → 2D 석굴 전투** menu creates a fresh isolated guard save. The player chooses the opening strike and the basic sword attack. A focused trial window advances the guard's turn after the attack presentation. The original village, 3D trials, meshes and archive are retained.

## Assets

| Source | Files and terms |
|---|---|
| [Torpil Studio free sampler](https://torpilstudio.itch.io/free-pixel-art-characters) | Downloaded 2026-11-21 through itch.io without payment. Player `f3_grandmasternoshrak`, opposing unit `f2_tier2general`. PNG strips and adapted metadata retain original frame sizes. The creator permits commercial use, modification and use without attribution, and identifies the source artwork as CC0 1.0. The original pack README is included in the asset folder. Source archive SHA-256 `2B196F2353255A01C71032ABB8B6D848287DC8833AB3241DD3F851F09AD88D2D`. |
| [Kenney Tiny Dungeon](https://kenney.nl/assets/tiny-dungeon) | Downloaded 2026-11-21 with its CC0 license. Selected sword, hammer and spear icons and a 384 × 216 composite from recolored tiles. The sword icon appears in the trial HUD. Source archive SHA-256 `C109438AB06F65FD80F9B2686A4CF9C7C11DC64444B47333EC71D602F8BB5FC7`. |
| Director's PixelLab rotation GIF | Local `Idle_rotations_8dir.gif`, eight 64 × 64 directional stills. Selected the left-facing diagonal still and removed the pure-green matte. The optional guard skin uses this still with positional lunge, recoil and hit tint. Record the original generation provenance and terms before shipping the skin. Source SHA-256 `D3AA0875DC56FD30CCD26FC9C73A7577641754B2B754F749267A6034FC9AE5BC`. |
| [Existing Unity attack effect](RS-OWN-DUNGEON_VFX_EXECUTION.md) | Existing local Basic Slash Blue particle prefab plays at contact using the 2D preview camera. The asset remains in the ignored, locally installed art directory and is also described in the 3D archive. |

The Unity texture importer uses point filtering and uncompressed, non-mipped textures. Sprite strips are sliced from validated cell metadata and anchored at the baseline. The preview uses flat sprites and an orthographic camera in the existing Built-in pipeline. The prototype uses source character strips that include drawn equipment and some effects. Equipment icons are separate assets. The trial is focused on the basic attack, with spell and equipment-switch presentation outside this slice.

## Verification

- On Unity 6000.3.25f1 with DX12, opened the visible editor menu and clicked the opening attack and normal sword attack. The UI showed guard HP 5 → 3 → 1 and player HP 5 → 3 after the reply, with the player turn available again. Toggling the PixelLab skin displayed the supplied armor sprite at the same guard position.
- A temporary Unity graphics batch drove the trial window through its normal command bridge, asserted pre-impact and post-impact HP, verified the existing slash prefab was active at impact, captured both attack sequences, and asserted the separate committed retaliation and player turn. It logged `DUNGEON_2D_NATIVE_PASS` and exited successfully. The temporary harness and captures are in `tmp/dungeon-2d/`.
- `python -m pytest tests/integration/test_world_dungeon.py tests/integration/test_world_village.py -q` passed 22 tests. `git diff --check` passed. Standalone build, full regression and another workstation were outside this local editor check.
