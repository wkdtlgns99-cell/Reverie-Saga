# Art Rules

Required before selecting, sourcing or using game assets, including models, rigging, motions, equipment, textures, shaders, effects and audio. Use the [rendering plan](RENDERING_AND_ASSET_LOADING_PLAN.md) for the current project direction.

## Asset preflight and source reporting

Director required 2026-12-04. These checks apply whenever a requested game deliverable needs assets.

1. Before building, list the assets required by the requested work. Check the actual local project files and source archives through the [asset library](ASSET_LIBRARY.md). Report to the director which usable assets are on hand, which require adaptation or verification, and which are missing. Name the specific missing asset or requirement and what the affected feature needs it for. For a village this can include building and forge meshes, rigged residents and idle clips, rocks, stairs and riverside fixtures. A storefront listing alone does not establish local availability.
2. If a required asset is missing, tell the director before building that part. Use a substitute when the request or an approved design authorizes it. Proceed with independent work and keep any unresolved choice visible.
3. In the user-facing handoff, identify the assets actually placed, bound or otherwise used and where they appear. For each external asset, name the asset or pack, creator, source site and listing URL, and record the local file and license in the relevant receipt or asset library. Identify project-made or generated assets by origin. Trace director-supplied files to their original source when known and disclose any source still unknown. Group assets from the same pack when the source and usage remain clear. Archive-only candidates belong in the inventory.

## Mandatory skinning update

Whenever a model, rig, motion or equipment binding changes, verify that the rendered skinned mesh updates from the final bone pose in the same frame. Check the real game view through the whole action and a close view of the joints and grip. Confirm that the elbows, knees, pelvis and torso articulate as authored and that the body, hand and weapon follow the same pose. A character that moves as one rigid piece, a mesh that lags behind its bones, or a weapon that separates from the visible hand fails acceptance. A valid rig, changing bone coordinates or a moving socket alone cannot pass this check. Where there is an automated check, measure the rendered geometry alongside the joint and socket positions.

For effects, verify the intended attachment, onset, contact or release timing and cleanup from the normal game entry point. Use the authoritative action outcome when an effect represents a gameplay result.

## Living actor motion is mandatory

Drive the final skinned pose from the repeated idle loop even when a living actor's position and facing stay fixed. Gaze or facing updates must coexist with that loop and may affect only the joints required for the intended motion. Verify breathing or another authored idle movement with the player and camera held still. Read the approved [animation system requirements](work_orders/RS-PRESENT_GAMEPLAY_ANIMATION_SYSTEM.md) before integrating motion assets.

Applies to every living actor displayed in the world, including the player, NPCs, background residents, monsters and animals. An awake stationary actor loops its species- and role-appropriate idle. An actor that walks uses its species-appropriate walking motion. Select the pose for the current activity and anatomy. For example, a bird perched on a branch keeps its wings folded and may breathe, blink or make a small head movement. Wingbeats belong to an action such as takeoff or powered flight. Preserve purposeful stillness for authored states such as sleep, stun or petrification. Offset ambient loop phases so groups do not move in unison.

Verify the full sequence from settled idle through the action, recovery and a visibly active idle again. Verify movement starts and stops where supported. Show enough idle on both sides of the recording to distinguish a running idle from a held pose. For attacks use the actual committed action and confirm the mesh follows the final joint pose and the held items through the transitions. A pose that freezes after a walk or attack, invisible deformation at gameplay scale, rigid sliding, or a render that lags behind the skeleton blocks approval. A loaded idle clip or a passed player-only check cannot qualify the rest of the cast.

The rule is about visible animation. Offscreen evaluation may be suspended when the actor resumes a valid current pose on re-entry. Check each active rig family and actor binding before approval, including stationary scene residents and non-humanoid rigs when present.

## 3D motion acceptance gate

Director required 2026-12-03. Apply this gate whenever the model, rig, clip, root treatment, motion speed, weapon binding or equipment changes. A failed or missing check leaves the affected combination UNVERIFIED or rejected. Preserve a known working binding or its established fallback until the new combination passes. Record the result in the review receipt before marking the milestone DONE or handing off the combination as working.

1. Record the exact source FBX and take, target Avatar and equipment, intended action and motion categories, and whether gameplay or the clip owns displacement. Inspect the source take on its source rig and the result on the target rig when debugging a mismatch. Validate the Avatar and skin deformation with the real model. A root or socket moving in world space does not prove limb articulation.
2. Exercise the normal game entry point with its actual camera, equipment, timing and authoritative commands. Verify motion relative to the avatar root at multiple frames. Check gait, planted foot height and sliding, turns and start/stop, recovery to idle, and matching attack contact. Allow intended airtime and displacement only for actions that call for them. Ensure grip and blade direction stay with the palm across the sequence, with compatible hand closure and visible clearance. Include supported facings for the changed binding.
3. Require the existing native check, or a check for the affected path, to fail on missing input or invalid observed geometry. For the local Mulbeodeul player, `ReverieSaga.VillageMotionCheck.Run` checks deformation, floor error, palm alignment and a committed hit. Capture normal-speed video in the actual game camera and a readable side or close view showing feet and the hilt. Watch the complete movement and recovery sequence. Reject rigid-body drift, visible levitation, repeated foot sliding, detached or incorrectly oriented equipment and unreadable transitions even when the automated check passes. A static screenshot, a changed HP number, export FPS or a compiled project is insufficient evidence.

When the director identifies an earlier motion as the reference, retain its exact take, sampling method, root treatment, playback duration and transition timings. Show the reference and candidate at normal speed when changing any of these. The same avatar and a passing geometry check alone do not establish motion parity.
