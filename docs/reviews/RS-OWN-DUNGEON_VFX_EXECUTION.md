# Dungeon attack effects

Local acceptance on Unity 6000.3.25f1, Built-in, DX12. Baseline `2acbbb9`. Primary 5 presentation with 1 asset acquisition. Downloaded through Unity Package Manager using the director's existing entitlements. The selected prefabs and their referenced files retain their original Unity GUIDs in `Assets/Reverie/LocalVillageArt/DungeonVfx`. This existing ignored tree keeps the Asset Store files local. The built-in Particle System module renders the effects in the existing preview scene.

| Action | Package | Prefab |
|---|---|---|
| Short sword slash | [Slash Effects FREE](https://assetstore.unity.com/packages/vfx/particles/spells/slash-effects-free-295209) | Basic Slash Blue |
| Pommel strike | [Impact and Hit – Light Version](https://assetstore.unity.com/packages/vfx/particles/vfx-impact-and-hit-light-version-335800) | VFX_Classic_01 |
| Hammer crush | Impact and Hit – Light Version | VFX_ImpactToon_1.1.0 |
| Lightning preview | [Zap VFX](https://assetstore.unity.com/packages/vfx/particles/spells/zap-vfx-303478) | VFX_Zap_02_Blue |

The Unity probe executed attack, pommel and crush through the real bridge in fresh guard trials and checked the committed damage of 2, 1 and 2 respectively. It rendered the three effects and lightning through the actual dungeon camera. The magic preview left the trial tick and opponent HP unchanged. The visible trial button was clicked and the effect rendered and cleared. Earlier capture clipped the top of the bolt. An initial layout error on opening the preview window was fixed by making the visibility condition independent of the first repaint. Final evidence is in `tmp/dungeon-vfx/cave-effects.gif` and `tmp/unity-dungeon-vfx-editor.log`.

Focused dungeon, seeded village, village and engineering tests passed 28 cases. The first invocation had 12 subprocess failures without the source path. All passed with the repository's `src` on `PYTHONPATH`. Full regression, standalone packaging and another device were outside this local presentation check.
