# Reverie Saga — Agent Entry Point

## Authority and entry

- MUST read [ENGINEERING_RULES.md](ENGINEERING_RULES.md) from disk at the start of EVERY assistant turn, including chat/status turns and after compaction; apply relevant actions before work or response. Session discovery or remembered text does not replace this read.
- Work in this repository. Task entry/resume: read [handoff](SESSION_HANDOFF.md), [backlog](BACKLOG.md), and the applicable READY order.
- For task-required tools on either computer, follow [workstation setup](docs/WORKSTATION_SETUP.md): discover/reuse local installations, install missing approved prerequisites under director2026-10-12 authorization, and verify per-device readiness. One computer's DONE does not qualify the other.
- Engineering/governance authority: [v2.6 prompt](docs/ASTRA_ENGINE_ARCHITECTURE_PROMPT_v2.6_AI_PRODUCED_RPG_EN.md).
- Product authority: [MASTER](docs/MASTER_GAME_ARCHITECTURE.md). Historical v1 rules are reference only.
- Execution/repair authority: [turn rulebook](ENGINEERING_RULES.md); architecture/product contracts retain authority. This file is the entry router, not another checklist.
- Use [work-order template](docs/prompts/SOL_CODING_WORK_ORDER.md) for concrete scope/contracts/acceptance; [README](README.md#verification) owns actual commands, [enforcement map](docs/ENGINEERING_ENFORCEMENT.md) owns active/deferred control routing.

These routes alone authorize no automatic next task,agent launch,publication or remote administration.
Explicitly requested automatic work follows the [execution policy](docs/AUTONOMOUS_EXECUTION.md);
reading it does not activate or resume a paused goal.

## Task Rules

Read every matching file from disk before starting work. Reapply this routing when the scope changes.

- Gameplay and internal game design: [Game Design Rules](docs/GAME_DESIGN_RULES.md).
- Code, tests and executable configuration: [Coding Rules](docs/CODING_RULES.md).
- Game asset selection, sourcing and use, including models, rigging, animation, equipment binding, textures, shaders, effects and audio: [Art Rules](docs/ART_RULES.md).

Tasks crossing disciplines require all applicable rules. A Unity code change to weapon animation requires both Coding Rules and Art Rules.
