# World Foundation 1.2 — director-review candidate

## Scope and baseline

This revision follows the director's World Foundation and advanced narrative
briefs. The previous [1.1 candidate](../world-foundation-v1.1-draft/REVIEW.md)
already separated several family outlines from local detail, introduced
version-pinned references and dependency edges, and passed 40 structural cases.
It kept distinct family outlines and authoring workflow fields in the world JSON.
The exact earlier drafts and [1.0 evidence](../../docs/reviews/WORLD_FOUNDATION_VALIDATION.md)
remain available for comparison.

The authoring revision is category 3 internal data. The narrative roadmap also
concerns 4 in-play AI, 2 authoritative rules and 6 persistence.
[Project categories](../../docs/GAME_STRUCTURE_GUIDE_EN.md)

## Review artifacts

| Artifact | Purpose |
|---|---|
| [World form](world-foundation.template.json) and [schema](world-foundation.schema.json) | Six content domains, Modes A/B and the World Foundation schema entry point at the root. |
| [Companion form](world-foundation.authoring.template.json) | Separate authoring record. Its schema entry point is `world-foundation.schema.json#/$defs/authoring_record`. Pair it with the same staged revision. `world_ref` must equal the world's `metadata.id`. A staged Mode B draft may use null in both and cite its unresolved identity. |
| [Generation prompt](world-foundation.generation-prompt.md) and [shared rulebook](../rulebook.md) | Ownership, inheritance, generation and review. |
| [Duskglass world](world-foundation.example.json) and [authoring record](world-foundation.authoring.example.json) | Converted non-canonical reference with stable retained IDs and six illustrative expansion jobs. |
| [Field audit](OWNERSHIP_AUDIT.md) and [example preservation](DUSKGLASS_MIGRATION.md) | Source, destination, context and restoration status. |
| [Narrative and hierarchy roadmap](NARRATIVE_ROADMAP.md) | Existing implementation audit, boundaries, phases and acceptance scenarios. |

## Decisions for the joint review

### Confirmed fundamental laws review

The director confirmed the [starting-world requirements](../../docs/MASTER_GAME_ARCHITECTURE.md#06-starting-world-requirements--2026-12-05).
`WF-01.genre` records the shared genre, `WF-05.initial_world_facts` records
the four required existence facts at game start, and `WF-02.fundamental_laws`
records only world-authored laws and their predeclared exceptions. Extreme
terrain is geographically scoped in the authored geography. An event that
ends a god's life, depletes mana or ends magic changes current state while
preserving the starting facts and the applicable laws. The Duskglass example
retains both of its existing laws. Its unresolved folklore concerns a
particular claim and leaves the starting existence of gods and souls intact.

The fundamental-laws decision is settled. The remainder of WF-02 stays open
for joint review. Continue with cosmology and metaphysics, then celestial
systems and power scale. The overall v1.2 candidate still awaits approval.

### Remaining world review

1. **World payload.** Review the single reservation structure for all downstream
   owners, the world map and strategic links, and the placement of workflow and
   representation intentions in the companion. Review the level of detail in
   cosmology, era and geography anchors.
2. **Canon and expansion.** Review explicit editorial resolution authority for
   deliberately open truths, the scoped baseline roster and protected visibility.
   Runtime authority for resolving protected questions needs a later accepted
   policy. The initial known roster remains open unless a confirmed claim
   explicitly closes it in scope and time.
3. **Example and downstream use.** Review the Duskglass handoffs, compare epic and
   contrasting examples after template review, and exercise the first cross-family
   references once their owners have schemas. Mulbeodeul's production identity
   remains a separate decision.
4. **Approval sequence.** Jointly review the revised foundation before approval.
   Use the example package workflow after selection, then make downstream contracts
   and qualify real generation. Detailed narrative templates and the runtime
   prototype have their own gates.

The prior suggestion to require law links on a world-level magic outline is
superseded by a typed identity reservation. An expansion job must select
applicable laws, and the future Magic System owner will state its binding law
links. It can supply the skill owner with system-wide limits and intrinsic costs.

## Local verification

| Local command | Scope and result |
|---|---|
| `& ./tmp/world-foundation-ownership/verify-confirmed-wf02.ps1` | PASS, 64 JsonSchema.Net evaluations. Rechecked the 49 prior shapes with the revised minimum world and added 15 cases for starting genre, existence facts, and predeclared exceptions. The bounded terrain example checks shape; assess geographic and genre consistency editorially. |
| `python tmp/world-foundation-ownership/verify-refinement-links.py` | PASS, six positive relationship probes and 16 expected rejections. Duskglass has 24 IDs and six expansion jobs. The two full world law records, fixed brief inputs, form coverage and local document links were checked. Source-pin cases are fixtures. |
| `& ./tmp/world-foundation-ownership/verify-structure.ps1` and `python tmp/world-foundation-ownership/verify-relationships.py` | PASS on the previous v1.1 artifact and its preserved comparisons. |
| `git diff --check` | PASS for tracked changes. |
| `python -m pytest -q tests/unit/test_engineering_rules.py` | PASS, 11 document and engineering guard tests on the current workstation. |

Scripts are local review aids. The example is a converted non-canonical record.
Fresh generation, real pinned downstream sources, spoiler projection, runtime
import, replay of narrative changes and human evaluation remain unqualified.
