# Game Design Rules

Required before proposing or changing gameplay, progression, combat rules, economy, NPC behavior or world systems.

- Read the applicable section of [MASTER](MASTER_GAME_ARCHITECTURE.md), which owns product decisions, and the relevant [work order](prompts/SOL_CODING_WORK_ORDER.md). Identify what the player can do, when they can do it, what it costs, and the observable result.
- Define inputs, limits, exceptions, ordering and state ownership. Describe interactions with existing systems, older saves, and recovery whenever they apply. Give concrete examples of normal, boundary and rejected actions.
- Keep unresolved choices explicit and resolve material conflicts through the [clarification policy](CLARIFICATION_POLICY.md) before implementation. Record approved behavior with its owning contract and link to it from progress documents.
- Identify which layer computes the result, which layer presents it, and what persists. Use the [game structure guide](GAME_STRUCTURE_GUIDE_EN.md) for boundaries.

## Causality in generic content templates

- For generic template and example authoring, apply the [shared content generation rulebook](../templates/rulebook.md) and the target template's scope and validation instructions.
- Treat causality as a shared authoring principle. Check that causes and consequences make sense within each content category and agree with approved facts and supported gameplay. Keep the current redesign scoped to authoring templates and validating their examples.
- In World Foundation examples, check how geography and resources shape livelihoods and facilities. Apply the same consistency check to the relevant relationships in narrative, ecosystem and economy examples. Any gameplay effect must follow its existing rules.
- Review NPC emotional causality with personality, emotion and behavior design. Consider how an NPC perceives and interprets an event in light of their personality, values, memories, relationships and current circumstances before reasoning about emotion and behavior. Follow the existing [NPC response principles](MASTER_GAME_ARCHITECTURE.md#26-speech-consequences--director-decision-2026-11-04).
