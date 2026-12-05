# Mulbeodeul forge art prototype

2026-12-03. Primary 5 presentation, related 1 asset production and 7 integration. The director approved the [release art direction](../RENDERING_AND_ASSET_LOADING_PLAN.md#release-art-direction). The forge is the first quality target. Director review and the repeatability check come before extending the style.

In Unity, open **Reverie → 마을 걷기**, enable **3D 도트 화면**, then toggle **대장간 아트 시안**. The alternative uses the local village asset kit. The comparison holds the map tiles, 480 × 270 Built-in camera and original approved Paladin attack. The candidate uses a new timber forge with a staggered point-filtered shingle texture, distinct chimney, open firebox, anvil and tool rack, dark stone paving, a leather apron for the smith and cool armor colors for the player.

## Evidence

The local graphics batch `ReverieSaga.ForgeArtEvidence.Run` rendered both variants through the normal `Village3DPreview` and actual isolated world commands and exited 0. It captured exploration at tile `(8, 7)`, then the same-map ambush and committed attack at revision 11. The existing player motion checks passed with identical measurements on both sides. The combat video decoded all 98 frames at 60 fps. Deliverables in `tmp/forge-art-study/` include `01-forge-comparison.png`, `02-combat-comparison.png`, `03-forge-study.png` and `04-forge-comparison.mp4`.

The new architecture and materials improve the distinct roof, work area and entrance at game scale. Character proportions and the rest of the village still use the current prototype models. This comparison covers one area under its existing camera. Final art acceptance, repeatability with a second resident and weapon, and standalone CPU/GPU performance remain pending.

## Director review and next comparison

The director retained the perimeter rocks and approved Paladin strike. The forge, other village assets and resident presentation require replacement before the next visual review. Hold camera, resolution, shader, lighting and upscale settings constant. Use a shared concept and palette for one smith, the forge exterior and a few representative fixtures. Compare quality on imported, animated source assets before reopening the rendering choice.

The local idle audit rendered each of the seven residents separately at a fixed camera and root. All seven showed visible pixel changes across nine samples at close range. This establishes animated output in that audit. It does not qualify the idle as readable or convincing from the gameplay camera. The complete Paladin capture is `tmp/paladin-complete-action/01-idle-attack-idle.mp4`. It includes an additional 1.2 seconds of idle on each side of the committed strike. The live motion check passed. [Mandatory living actor motion](../ART_RULES.md#living-actor-motion-is-mandatory)
