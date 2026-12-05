# Reverie Saga asset library

Inventory baseline 2026-11-21. Updated planning links 2026-12-03. Use creator pages to reacquire packs and record exact files, terms and provenance when importing. Only selected assets are installed. Preserve included notices and Unity metadata. Use authorized Unity Asset Store accounts for reacquisition.

The current art remains the comparison baseline for the [real-time 3D pixel-art plan](RENDERING_AND_ASSET_LOADING_PLAN.md). The [AI asset production catalog](AI_ASSET_PRODUCTION_CATALOG.md) records tool candidates separately from acquired assets. Before URP conversion, identify the local prefabs actually used and preserve their original materials, shaders and metadata. See the [migration draft](work_orders/RS-PRESENT-URP_MIGRATION.md).

## Local Fab source archives

The December 4 Fab intake verified 30 local files across all 26 director-selected listings. See `local-archives/Fab/index.csv` for the exact archive paths, checksums, creators, original listings, license tiers and NoAI flags. The archive is outside version control. The Unity packages and selected separate audio and supplemental files are candidates for the [asset preflight](ART_RULES.md#asset-preflight-and-source-reporting).

- Most entries use [Fab Standard License](https://www.fab.com/eula). [Weapon Bundle by Andrew Ermakov](https://www.fab.com/listings/2e2241e7-b6be-496e-8c71-f55ac78e8a21) is listed as CC BY. Retain its creator, source, license and modification notices for attribution when used.
- [Free Pack - Basic Motions](https://www.fab.com/listings/6c1ce1a7-51a5-4ed7-ba6c-de49dc25363c) includes Unity Humanoid `Idle.anim` and `Walk.anim`. Both downloaded clips have Loop Time disabled. For looping states, enable looping in the project's copies and check the seam, target Avatar and visible skinning under the [3D motion gate](ART_RULES.md#3d-motion-acceptance-gate).
- [Inferno World Free](https://www.fab.com/listings/de629205-4662-42b9-939a-3c783c63fdf2) includes a Unity 6 Built-in conversion package for a small lava-area art comparison. [Ancient Village Pack](https://www.fab.com/listings/81d0200f-825e-45f2-9fe8-ae4ee18708be) and [Free Slash VFX](https://www.fab.com/listings/192cfced-5884-4104-98ec-adf39fd2a88f) are URP candidates. Verify material and shader compatibility before selection.
- [MapMagic 2](https://www.fab.com/listings/94f02067-7728-4fb1-a39d-d6372a6161a7) is a Unity terrain authoring candidate. A future trial can evaluate exporting a terrain chunk for an authored region. The game's [world and persistence contracts](MASTER_GAME_ARCHITECTURE.md#3-determinism--causality) own authoritative terrain-related data, navigation and reloading state.

## Local Quaternius source archives

The December 4 intake verified 19 distinct ZIPs on this workstation. The 14 official Google Drive folder ZIPs and five free itch.io Standard ZIPs are under `local-archives/Quaternius/`, outside version control. The adjacent `index.csv` records each creator page, distribution source, archive location, included notice paths, model formats and SHA-256. The creator lists the 19 packs as [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). New entries are source candidates awaiting Unity selection and integration.

The complete [Medieval Village Pack](https://quaternius.com/packs/medievalvillage.html) includes both buildings and props. Seven building FBXs in the archive byte-match the existing Unity files. [Medieval Village MegaKit](https://quaternius.itch.io/medieval-village-megakit) is a separate release. The [Stylized Nature MegaKit](https://quaternius.com/packs/stylizednaturemegakit.html) archive contains the Mulbeodeul boundary rock sources `Rock_Medium_1.fbx` and `Rock_Medium_2.fbx`.

For the river approach, the [Animated Cute Fish Pack](https://quaternius.com/packs/cutefish.html) supplies `Dock_Stairs.fbx`, `Dock_Long.fbx`, `Dock_Wide.fbx`, `Dock_Long_NoRope.fbx` and `Boat.fbx`. These are prop candidates. The original archive also retains its fish models. See the [Ships Pack](https://quaternius.com/packs/ships.html) for additional boats.

## 3D environment models

| Creator and source | Scope and license |
|---|---|
| [Kay Lousberg — KayKit Dungeon Pack](https://kaylousberg.itch.io/kaykit-dungeon-pack) | CC0. Candidate for stairs, furniture, crates, traps and furnishings. Creator requests that unmodified copies stay out of resale. |
| [Quaternius — Ultimate Modular Ruins](https://quaternius.com/packs/ultimatemodularruins.html) | CC0. Candidate for ruined masonry, exterior ruins and architectural variants. |
| [Quaternius — Modular Dungeons](https://quaternius.com/packs/modulardungeon.html) | CC0. Alternative modular dungeon pack. |
| [AUSTIN-IO — Voxel Dungeon Set](https://austin-io.itch.io/voxel-dungeon-set) | CC0 on the creator page. Candidate for voxel props, dungeon floors, furniture and gear. |
| [Kenney — Modular Dungeon Kit](https://kenney.nl/assets/modular-dungeon-kit) | CC0. Selected FBX meshes and atlas installed in `clients/unity/Assets/Reverie/EnvironmentArt/Dungeon/`. |
| [1CAMOU — Dungeon Starter / BlockImagine](https://1camou.itch.io/dungeon-starter-blockimagine) | CC0 on the creator page. Candidate for stylized props and monsters. GLB importer compatibility requires checking before Unity intake. |
| [Poly Pizza](https://poly.pizza/explore) | Model catalog. Record creator, exact model URL and its individual license. |
| [Devil’s Workshop — Low Poly 3D and Pixel 2D RPG Assets](https://devilsworkshop.itch.io/low-poly-3d-and-pixel-2d-rpg-game-assets) | CC0 on the creator page. Candidate for props, models and 2D directional art. |
| [Kenney — Fantasy Town Kit](https://kenney.nl/assets/fantasy-town-kit) | CC0. Selected additional FBX meshes installed in `clients/unity/Assets/Reverie/EnvironmentArt/Town/`. [Earlier imported town and Mini Dungeon files](../clients/unity/VILLAGE_ART_SOURCES.md). |
| [Quaternius — Medieval Village Pack](https://quaternius.com/packs/medievalvillage.html) | CC0. Blacksmith, four houses, inn and bell tower installed in `EnvironmentArt/VillageBuildings/`. [Exact files and source archive](reviews/RS-OWN-ENVIRONMENT_REMODEL_EXECUTION.md#village-sprite-and-masonry-pass). |

### Mountain village production checklist

Recorded 2026-11-22 from the director's selected mountain village image. Layout reference: lower approach, well plaza with a shop on the left and smithy on the right, upper school terrace. Plan for eight placements and seven prefab variants: three homes from two variants, one shop, one smithy, one school, one possible woodshed and one possible coop. The last two uses and the bridge approach remain inferred. This checklist does not resume the village art hold.

- **Unity base:** lower approach, flat plaza and building pads, school terrace, surrounding terrain and valley, dirt paths, paved plaza, water plane, and collision boundaries. Block out plaza-to-school stairs and entrances before fitting final meshes.
- **Free Standard archives (CC0):** [Medieval Village MegaKit](https://quaternius.itch.io/medieval-village-megakit) for timber walls, door/window openings, posts, gabled roofs, stone-base or floor modules and stairs. [Stylized Nature MegaKit](https://quaternius.itch.io/stylized-nature-megakit) for two conifer silhouettes, one broadleaf tree, shrubs, and small and large rocks. [Fantasy Props MegaKit](https://quaternius.itch.io/fantasy-props-megakit) for a market stall or counter, crates, baskets or sacks, and vegetables. These are selection targets. Confirm the exact FBX names and Standard-tier availability after extracting the archives, and retain their source textures and licenses.
- **Reverie prefab work:** straight cliff faces, outside corners and end caps, retaining walls, stairs and landings, a ramp, and a footbridge with approaches if used for traversal. Standardize building widths, door placement, terrain connection points, and material scale. Use shared walls, beams, doors, windows, gables, roofs and foundations across both home variants and other buildings.
- **Distinct silhouettes:** shop with a striped awning and counter, smithy with an open gable, forge and anvil, and school with a round tower, tall arched window, emblem and banners. Reuse matching prop meshes once verified. Trade opens from the entrance with a portrait, interior backdrop and UI. Add the roofed well, gardens, woodshed and coop as follow-up props. Forge fire, smoke and running water are effects.
- **First playable layout:** lower approach → plaza → shop/smithy entrances → school stairs → upper landing. Validate walking and entrance access with a 2D character and check the cliff silhouette and material density in the exploration camera before expanding the scene.

## Local Mixamo characters and animation

The December 3 intake uses the 83 FBXs in the local `local-archives/Mixamo/inventory.csv`. The village uses Paladin J Nordstrom from `Assets/Reverie/LocalVillageArt/Mixamo/`, with the original Generic Y Bot sword attack from the parent folder as the joint-motion reference. The village also uses Humanoid idle and walking clips under `Mixamo/`. The archive and source FBXs stay outside Git. [Paladin attack evidence](reviews/RS-PRESENT_PALADIN_PIXEL_COMPARISON_2026-12-03.md#reference-strike-on-paladin)

## 2D characters, equipment, maps and effects

The public source uses Kenney fallback sprites when the locally acquired RetroLab player strips are absent. The optional PixelLab guard and SpriteCook adventurer images are local. Source ZIPs, paid effects and restricted resident sheets are excluded from the public checkout. Quaternius CC0 mountain village prefabs and their referenced art are shared with their notices.

The mountain village sprite fallback uses three eight-direction idle sheets from [Nooboo Work — 3 Character Starter Kit](https://nooboo-work.itch.io/free-3-character-starter-kit), downloaded 2026-11-29. The adapted 64×64 cells and accompanying license are local under `clients/unity/Assets/Reverie/LocalVillageArt/NoobooResidents/`. The license allows use and modification in commercial games and prohibits standalone distribution of original or modified files.

| Source | Status |
|---|---|
| [itch.io CC0 pixel sprites](https://itch.io/game-assets/free/tag-cc0/tag-pixel-art/tag-sprites) and [OpenGameArt](https://opengameart.org/) | Catalogs. Confirm the exact item and creator terms. |
| [Torpil Studio free animated fantasy characters](https://torpilstudio.itch.io/free-pixel-art-characters) and [Kenney Tiny Dungeon](https://kenney.nl/assets/tiny-dungeon) | Imported in the 2D stone room. [Files, archive hashes and terms](reviews/RS-OWN-DUNGEON_2D_EXECUTION.md#assets). |
| [willYEE Dark Fantasy](https://willyee.itch.io/dark-fantasy-pixel-pack-54-characters-25-monsters-455-weapons) | CC0 creator listing. AI-assisted characters, enemies, bosses and weapon icons. |
| [SpriteCanvas Fantasy Sprites and Effects](https://spritecanvas.itch.io/free-cc0-fantasy-sprite-sheets) | CC0 creator listing. AI-assisted fantasy sprites and slash, fire, lightning and ice effects. |
| [Pixel Frog Pixel Adventure](https://pixelfrog-assets.itch.io/pixel-adventure-1) | CC0 creator listing. Platformer characters and environment. |
| [CraftPix freebies](https://craftpix.net/freebies/) and [CraftPix license](https://craftpix.net/file-licenses/) | Commercial game use under the applicable terms. Source redistribution and AI-related uses have separate restrictions. |
| [SpriteCook free pixel sprites](https://www.spritecook.ai/free-pixel-art-sprites) | Official animated characters use a sample license. Props, icons and certain other packs use CC0. Check the exact file. |
| [RetroLabStudioCo — Free 8-Direction Hero](https://furkan90x.itch.io/free-8-direction-hero-adventurer) | Four directions from the free demo installed for the village player and bandit. Bundled license permits commercial game use and edits. Standalone asset redistribution and use for AI training, fine-tuning and evaluation are prohibited. [Exact files and source archive](reviews/RS-OWN-ENVIRONMENT_REMODEL_EXECUTION.md#village-sprite-and-masonry-pass). |
| [Kenney — Tiny Dungeon](https://kenney.nl/assets/tiny-dungeon) | CC0. Individual 16×16 character tiles in `EnvironmentArt/VillageSprites/` for the merchant, courier, smith and village residents. |
| [Hormelz 8-Directional Melee](https://hormelz.itch.io/8-directional-melee-character) | Candidate pack for rear-facing allies. Confirm the exact direction and clip before intake. |

## Unity VFX

Installed subsets are under `clients/unity/Assets/Reverie/LocalVillageArt/DungeonVfx/`. The folder is Git-ignored. Use the [checkpoint restore guide](../docs/FOLLOW_UP_3D_GAME_HANDOFF.md#recovery-reference-and-local-dependencies) or reacquire through Unity Package Manager. These packages use applicable Unity Asset Store terms.

- [Slash Effects FREE](https://assetstore.unity.com/packages/vfx/particles/spells/slash-effects-free-295209)
- [Impact and Hit – Light Version](https://assetstore.unity.com/packages/vfx/particles/vfx-impact-and-hit-light-version-335800)
- [Zap VFX](https://assetstore.unity.com/packages/vfx/particles/spells/zap-vfx-303478)
- [Magic VFX – Ice (FREE)](https://assetstore.unity.com/packages/vfx/particles/spells/magic-vfx-ice-free-170242)
- [Free Fire VFX — Built-in edition](https://marketplace.unity.com/packages/vfx/particles/fire-explosions/free-fire-vfx-266227)
- [Wind VFX — Built-in edition](https://assetstore.unity.com/packages/vfx/wind-vfx-398180)

[Attack prefab mappings](reviews/RS-OWN-DUNGEON_VFX_EXECUTION.md) and [elemental prefab verification](reviews/RS-OWN-DUNGEON_ELEMENTS_EXECUTION.md).
