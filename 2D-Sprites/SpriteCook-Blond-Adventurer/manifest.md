# Blond adventurer turnaround candidate

SpriteCook output asset `768b9b7d-7400-42cd-9d31-543ea878f162`. Local PNG SHA-256 prefix `c41504fda52d`. Reference asset `23f8fae3-238a-4dc0-9b2f-13b2e7ba661a`, source SHA-256 prefix `49a0f8ff71ce`.

Requested a newly drawn low top-down pixel-art adventurer based on the reference's blond hair, cream laced tunic, belt, trousers and boots. Eight standing views in a 3×3 grid, with the last cell empty. Target 64×64 per sprite with consistent footing and no equipment or background.

The exported transparent PNG is a 200×200 candidate sheet. It contains eight figures. The bottom two figures measure 65 visible pixels tall, so the source cannot be sliced into compliant 64×64 frames without adjustment. Direction labels and pivots need visual approval before import. This is a static turnaround. A 16-frame motion has not been generated.

The normalized Unity atlas is [adventurer-idle-eight.png](../../clients/unity/Assets/Reverie/Dungeon2DArt/adventurer-idle-eight.png). It is 256×128 with 64×64 cells and an aligned bottom-center pivot at (32, 2). Reading rows left to right from the top, the order is S, SW, W, NW followed by N, NE, E, SE. All figures were reduced by approximately the same nearest-neighbor scale to preserve consistent proportions.

The prototype sword swing uses the split NE body and arm in `adventurer-sword-parts.png`, the existing [Kenney Tiny Dungeon sword](https://kenney.nl/assets/tiny-dungeon) (CC0), and the installed slash effect. The arm rotates about the shoulder and carries the sword by its grip. This is a procedural presentation test.

## Unity verification

Unity 6000.3.25f1 graphics batch logged `REVERIE_ADVENTURER_NATIVE_PASS`. It validated eight imported 64×64 sprites at pivot (32, 2), rendered the new player with the sword through the existing preview, confirmed the slash VFX at contact and checked the return to idle. Captures are in `tmp/adventurer-native/`. The bound EditorWindow button was not clicked interactively during this batch.
