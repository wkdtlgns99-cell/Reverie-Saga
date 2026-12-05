# Mulbeodeul environment and stepped stone chamber

2026-11-21. Primary 5 presentation with 1 external production and 7 integration. The ordinary village 3D preview adds outer cottages and woodland, a courtyard fountain with hedges, red and green market stalls, carts, chimney and anvil details at the workshop, a blue academy annex with rooftop crystals, and four ambient villagers. The academy, forge details and ambient villagers are scenery. Existing marketplace and delivery interactions still come from the committed village snapshot.

The native sprite trial now places actors on low and raised sections of a 3D stone chamber connected by stairs. Visual attack motion and ground shadows follow the changing elevation. Existing move and combat rules continue through the village bridge. The verified Torpil sheets retain their original artwork and facing. This slice adds environment depth. Rear-three-quarter actor animation and rules for elevation remain open.

## Asset intake

- [Kenney Fantasy Town Kit](https://kenney.nl/assets/fantasy-town-kit), original 2.0 ZIP SHA-256 `1a7530c09f4d2fa2cdee259876f089334f8b1f27fa86a0c4f54ef86cdd8676ef`.
- [Kenney Modular Dungeon Kit](https://kenney.nl/assets/modular-dungeon-kit), author download named `kenney_modular-dungeon-kit_1.0.zip`, SHA-256 `dd0aa6776db8912283cdca60161dee6a8839bbda3558eba2ea501419eb5b4623`.

Both downloads were free, obtained on 2026-11-21, and supplied CC0 notices. The selected meshes, textures and notices are in `clients/unity/Assets/Reverie/EnvironmentArt/`. Other supplied sources are indexed in the [asset library](../ASSET_LIBRARY.md).

## Native verification

The first separate batch launch exited before import because the project already had an active editor session. Reused that Unity 6000.3.25f1 DX12 editor and ran the temporary rendering and bridge probe through a domain reload. The final run opened a generated village snapshot and rendered four viewpoints, then exercised the normal 2D trial entry, opening attack, player attack, existing slash prefab at contact, guard retaliation and player turn return. Guard HP went 5 → 3 → 1, and player HP went 5 → 3. The optional sprite replacement also rendered. The final probe returned PASS and the captured frames were visually reviewed. Files are under `tmp/environment-remodel/`. Full regression, packaged release and other hardware were outside this presentation check.

## Village sprite and masonry pass

2026-11-21. The village viewport uses four-direction sprite animation on a 3D map. The market keeps the existing merchant interaction. The smith, school and background villagers are scenery. The 2D combat trial uses a darker stone chamber with broad flagstones, masonry piers, a barred recess, torches and stairs. It retains the existing camera and combat rules. The original 3D dungeon loads its own Y Bot rig when needed.

- [Quaternius Medieval Village Pack](https://quaternius.com/packs/medievalvillage.html), CC0 on the creator page. The creator's free archive `FBX-20261120T183807Z-1-001.zip` was retrieved on 2026-11-21. SHA-256 `8a10deabb586eb983311247c72f661575772097e88864fafce8146447d746a78`. Selected `Blacksmith.fbx`, `Bell_Tower.fbx`, `Inn.fbx`, and `House_1.fbx` through `House_4.fbx` in `clients/unity/Assets/Reverie/EnvironmentArt/VillageBuildings/`. Reused the Kenney market stalls.
- [RetroLabStudioCo Free 8-Direction Hero](https://furkan90x.itch.io/free-8-direction-hero-adventurer), `free-8-direction-hero-adventurer-v1.2.zip`, retrieved on 2026-11-21. SHA-256 `70a73bf2755adfa8b6f4431b5979452622042ebf7efff0e7af6ba545fe91c4e1`. The twelve `hero-*.png` strips in `EnvironmentArt/VillageSprites/` use the 32×32 cardinal idle, walk and attack frames, with 4, 8 and 6 frames per direction respectively. `RetroLab-LICENSE.txt` preserves the original terms. Commercial game use and edits are allowed. Credit is optional. Standalone redistribution as assets and use to train, fine-tune or evaluate AI models are prohibited.
- [Kenney Tiny Dungeon](https://kenney.nl/assets/tiny-dungeon), CC0. `merchant.png`, `smith.png`, `courier.png`, and four `neighbor*.png` assets in the same folder use the character tiles. `Kenney-LICENSE.txt` preserves the included notice. `EnvironmentArt/lane-texture.png` is an original project texture.

The local DX12 editor probe used a fresh seed, confirmed one committed step and reached the market at (6, 3) through the normal bridge. It checked the three facility labels and captured eight walking frames and four town viewpoints. The open village window showed the merchant and smith. The probe checked that the town preview does not load a Y Bot actor and rendered the separate 3D room with its legacy rig. The 2D trial confirmed the existing slash at contact, guard HP 5 → 3 → 1, player HP 5 → 3 and the next player turn. Evidence is in `tmp/environment-art-pass/`. `pytest tests/integration/test_world_dungeon.py tests/integration/test_world_village.py -q` passed 22 tests. Verification covers this editor and these integration paths.
