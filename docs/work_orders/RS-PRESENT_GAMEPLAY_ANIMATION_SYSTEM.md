# Gameplay animation system

Director request 2026-12-03. Status HOLD. Recorded for later implementation on explicit request. Primary 5 presentation, related 1 asset production and 7 integration. [Art rules](../ART_RULES.md#living-actor-motion-is-mandatory)

## Asset inventory and selection

Audit every previously supplied motion, starting with the local Mixamo archive and current Unity imports. Record the exact source and take, existing consumer or unused status, compatible rig and equipment, motion type, root travel, looping suitability, and fit in gameplay. Assign usable clips to the states and roles they support. Record specific reasons and missing coverage for unused clips that are incompatible, redundant or visually unsuitable.

## Gameplay integration

Director clarification 2026-12-03. Every eligible living actor must loop its idle continuously while stationary. Preserve interpolation and verify a smooth seam through multiple complete loops in the actual game view. Treat ordinary idle and combat idle as distinct states and animation roles. If a suitable separate clip is unavailable, record the missing role for later authoring and leave the asset requirement open. An attack must transition from the applicable idle into the attack, then recover into the idle for the current context. In ongoing combat this is combat idle → attack → combat idle. The director explicitly requested that these requirements be recorded only. Implementation remains on HOLD.

Build an animation state machine through the actual gameplay entry points. Select animations automatically for ordinary idle, movement, combat idle, attack, hit reaction, defense, casting, death and relevant actor-specific actions. Scope actions to the roles and mechanics that support them. The state machine owns presentation transitions and blends. Committed gameplay state supplies action outcomes, interruption and life state.

- Keep ordinary and combat idle looping continuously while eligible. Every awake living actor, including background villagers, monsters and animals, must have a readable role-appropriate idle in the normal game camera. Stationary residents must continue breathing or showing other authored motion even while nobody looks at them. Verify actual skin deformation from the final bone pose on the same frame. Facing or gaze rotation alone does not constitute idle animation.
- Define transitions into and out of actions, resumption after interruption, action priority and death behavior. Demonstrate idle → action → recovery → active idle and movement start/stop. Finish or interrupt one-shot attacks, reactions and casting cleanly. Preserve the approved Paladin strike and use appropriate weapon stances, grips and attack clips.
- Apply the [living actor defaults](../ART_RULES.md#living-actor-motion-is-mandatory), including stationary idle and walking where supported, without requesting routine approval. Choose ordinary loop points, blends, transition timing and recovery within the agreed scope. Ask the director before adding an action of uncertain intent, materially changing gameplay or art direction, or substituting an unsuitable motion where no appropriate clip exists.

## Acceptance

Run the ordinary gameplay flow in Unity. Capture extended idle at fixed camera and facing for representative stationary actors of every supported living rig family, including off-focus residents and animals where present. Verify activity-appropriate movement, such as walking on foot and folded-wing idle while perched. Check movement starts and stops, combat transitions, interruption, equipment poses and return to idle wherever supported. Verify the skinned body, hands and equipment in the same rendered frame. Apply the [mandatory 3D motion gate](../ART_RULES.md#3d-motion-acceptance-gate). Asset import by itself does not qualify as integrated gameplay.
