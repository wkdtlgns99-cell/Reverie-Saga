# AI asset production tools and evaluation

Recorded 2026-12-03 for [the modular 3D and pixel rendering plan](RENDERING_AND_ASSET_LOADING_PLAN.md). These are candidates for scoped trials. The [asset library](ASSET_LIBRARY.md) records installed art and provenance. Provider documentation links are starting points for checking current versions, commercial/API eligibility, licenses, quotas, rates, and redistribution rights before adoption.

## Models, rigs and motion

| Candidate | Role and first comparison |
|---|---|
| [Meshy](https://www.meshy.ai/) · [Animation API](https://docs.meshy.ai/en/api/animation) · [Text to Motion](https://docs.meshy.ai/en/api/text-to-motion) | Text/image to 3D, textures, rigging and motion, FBX/GLB. Compare it first for model-to-clip integration. The API covers compatible biped and quadruped rigs. Check fit against our skeleton and qualify other anatomies independently. |
| [Tripo](https://www.tripo3d.ai/) | Compare asset generation, segmentation and retopology on the same meshes. Start with a weapon, a separable part and an environment prop. Check topology, part separation, material count, rig/weights and actual correction time. |
| [DeepMotion SayMotion](https://www.deepmotion.com/saymotion-api) · [Animate 3D](https://www.deepmotion.com/) | Text motion, clip editing/inpainting and video motion capture candidates. Compare against Meshy on a cast, attack and occupational action. SayMotion API access depends on partner eligibility. Use owned or licensed video references. |
| [Adobe Mixamo](https://www.mixamo.com/) | Reuse licensed humanoid base clips and auto-rigging for idle, walk, run, guard, attack, hit and death. Review terms for shipped use and raw-file sharing. Compare generated clips to this baseline. |
| [Cascadeur](https://cascadeur.com/) | Assisted posing and physics-oriented motion cleanup. Try it for weight, balance, jumps and difficult attack recovery once the amount of operator work is clear. |
| [Blender](https://www.blender.org/) | Python-driven normalization, topology and weight checks, axis/scale/pivot conversion, retargeting, clip cleanup and optional sprite baking. |
| [Unity glTFast](https://docs.unity.com/en-us/asset-transformer-sdk/2025.7/manual/sdktips/export-guidelines) | Candidate for bounded GLB runtime import. Start with a rigid prop and separately qualify skins, morphs, materials and clips. Use FBX in the production import pipeline where appropriate. |

## Portraits, 2D art and audio

| Candidate | Role and first comparison |
|---|---|
| Stable Diffusion 1.5 + project LoRA + ADetailer | Existing [portrait production baseline](MASTER_GAME_ARCHITECTURE.md#44-2d-images--fixed). Record model, weight, settings and asset provenance. |
| ChatGPT ImageGen | Candidate for portrait concepts, style references and source textures for flame, smoke, lightning, circles and slashes. Check identity, alpha, native pixel grid and frame consistency before use. |
| [PixelLab](https://www.pixellab.ai/pixel-art-vfx-generator) | Compare style-conditioned pixel flipbooks for slashes, impacts, fire, lightning and auras. Check export/API/MCP access and exact output constraints. |
| [Retro Diffusion](https://retrodiffusion.ai/) | Compare dedicated pixel VFX and animated particle textures against PixelLab. Confirm output size, frames, alpha and REST/MCP availability. |
| [SpriteCook](https://www.spritecook.ai/) | General pixel-art and animation candidate for equipment art, props, projectiles, icons and effects. An existing adventurer experiment has separate Unity evidence. [Manifest](../2D-Sprites/SpriteCook-Blond-Adventurer/manifest.md) |
| [ParticleFX Studio](https://particlefx.studio/) | Candidate for editable 2D emitters and sprite-sheet export. Evaluate parameter editing, repeatability and export before relying on API/MCP claims. |
| Licensed pre-generated audio services and libraries | Curate tagged regional/combat BGM, crossfades, SFX variants and short voices or gibberish. Choose vendors independently of visuals. Full-sentence live TTS is outside the baseline. |

## Rendering and effects systems

| Candidate | Role |
|---|---|
| Unity Built-in Render Pipeline | Current comparison baseline. Preserve representative screenshots, behavior and measurements for the migration. |
| [Unity URP Universal Renderer](https://docs.unity3d.com/Manual/urp/urp-introduction.html), Shader Graph and custom shaders | Planned renderer. Compare spatial pixel treatment, cel lighting, alignment, palette, optional outline and dithering while preserving smooth character animation and display-resolution portraits/UI. [Controlled comparison](RENDERING_AND_ASSET_LOADING_PLAN.md#controlled-visual-comparison) |
| Unity Particle System, Trail Renderer and Line Renderer | Baseline tools for ordinary spells, motes, weapon trails and bolt shapes. Combine sprites, billboards, ground planes and mesh particles with timed light/audio/impact cues. |
| [Unity VFX Graph](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.3/manual/System-Requirements.html) | Optional GPU effect system for high-count or spatially complex effects. Test a representative effect alongside Particle System and qualify the fallback on the target iGPU. HDRP was discussed as a high-end pipeline and stays outside the target path. |
| Codex, Unity editor/C# tools and [Unity-MCP Particle System extension](https://github.com/IvanMurzak/Unity-MCP/tree/main/extensions/ParticleSystem) | Codex assembles and verifies reusable prefabs, authored shaders, graphs, trails, lights and timing. Qualify the optional connector before using it. Generated visual assets still need game-screen review. |
| Unity Addressables | Optional local loading candidate after the two-region trial demonstrates a need for independently managed asset lifetimes. |
| Blender or Unity sprite baking and [PixelOver](https://docs.pixelover.io/tutorials/sprite_sheet_8_directions/) | Pre-render 3D to directional sprites for fixed appearances or special effects. Consider atlas size and cost of resampling new motions or equipment. |
| [Spine](https://esotericsoftware.com/) · [Unity 2D Animation](https://docs.unity.cn/Packages/com.unity.2d.animation@9.0/manual/index.html) | 2D skeletal animation alternatives where view and outfit scope are bounded. Compare direction art, weight and draw order. |
| [Universal LPC Spritesheet Generator](https://liberatedpixelcup.github.io/Universal-LPC-Spritesheet-Character-Generator/) · frame-by-frame 2D | Layered paper-doll example and native sprite alternative for fixed rosters. Audit each asset's terms and the direction/pose cost of new parts. |

Use the [modular asset and skill presentation plan](RENDERING_AND_ASSET_LOADING_PLAN.md#modular-characters-and-skill-presentation) to compare tools against identical briefs. Save elapsed production and correction time, candidate/retry count, accepted output cost, target import and visual/game-screen evidence. A model trial measures skinning and clipping as well as appearance. A motion trial measures foot contact, loop seams, hand fit, impact and recovery. An effect trial measures alpha, timing, readability, budget and reuse.

Related runtime systems follow the [approved product policy](PRODUCT_DIRECTION_2026-11-05.md). Python owns typed gameplay actions and SQLite owns canonical persisted state. Gemini/provider adapters support the existing bounded dialogue work. A local LLM needs quality and shared-machine resource checks. Qdrant remains a deferred, rebuildable retrieval index candidate.

## Reference notes

- Prior fit scores are subjective session notes. Models: Meshy 93, Tripo 93. Motion: DeepMotion 93, Meshy 90, Mixamo 90, Cascadeur 85. Effects: Codex + Particle System 95, Shader Graph 93, VFX Graph 90, PixelLab 91, Retro Diffusion 90, SpriteCook 85, ParticleFX Studio 88. Identical-input comparisons remain pending.
- Visual and gameplay references: **Threads of Time** for detailed pixels, depth and fluid motion, **Moonlighter (2018)** for pixel shapes and palette, **Octopath Traveler** for lighting, **Baldur's Gate 3** for exploration/combat flow and consequences, **Kenshi** for autonomous society, **Disco Elysium** for field/portrait separation, **Dead Cells** and **Project Zomboid** for sprite and model production comparisons. Audio references include **Zelda** and **Animal Crossing** short chatter. Each reference is an art or design comparison.
- Provider-funded or developer-operated paid generation, user consent, and library redistribution remain commercial review topics. Check the exact API agreement and [Steam content survey](https://partner.steamgames.com/doc/gettingstarted/contentsurvey?l=english) before adoption. See [optional runtime assets](RENDERING_AND_ASSET_LOADING_PLAN.md#optional-runtime-assets).
