# World Foundation 1.2 generation prompt

Director-review candidate. Use the [world form](world-foundation.template.json),
[authoring record form](world-foundation.authoring.template.json),
[schema](world-foundation.schema.json), [ownership audit](OWNERSHIP_AUDIT.md)
and [shared rulebook](../rulebook.md).

## Task and inputs

Establish the initial world-wide structure, the laws that constrain growth, and
the causes that make this setting distinctive. Use the brief's language, scope,
creative direction, accepted inputs and exact source pins.

Apply the [starting-world requirements](../../docs/MASTER_GAME_ARCHITECTURE.md#06-starting-world-requirements--2026-12-05).
Keep the overall genre in `WF-01` as classic medieval sword-and-sorcery fantasy.
Dark fantasy and science fantasy are excluded as the overall starting genre.
Bound extreme flooded or lava-dominated terrain to identified continents,
regions or landforms in the geography. Record objective starting existence of
magic, gods, souls and mana in `WF-05.initial_world_facts`. Let the setting
determine their visibility, availability and particulars. Independent magic
systems may use resources other than mana if applicable laws allow.

Author setting-specific `WF-02.fundamental_laws` where useful. Keep their
statements and exceptions fixed during play. A world law's exception must be
defined before play and apply to the case. Initial existence stays true as a
historical fact even when a lawful later event kills a god, removes mana or
ends magic. Report a contradictory initial fact or incompatible genre in the
companion and leave the candidate in review.

- **Mode A** creates an independent `non-canonical reference` with a stable
  world ID. Fictional truth within the example can be confirmed while approval
  stays draft.
- **Mode B** creates a `production draft`. Reuse verified world and entity
  identities and exact accepted revisions. Cite sources for confirmed claims.
  Stage new content as proposals. A missing world identity uses `null` and a
  matching authoring record with a question. Resolve the ID before acceptance.

Tie the premise to tangible consequences in relevant domains. Contrast the
dominant tone with local atmospheres where that serves the setting. Include
threats, secrets and unresolved questions only if they fit the brief. Leave
compatible room for peaceful work, discovery, diplomacy and other stories.

## World payload

| Domain | Include |
|---|---|
| `WF-01` Identity | Required common starting genre, premise and player experience. Optionally add creative direction, themes, overall atmosphere and key references. |
| `WF-02` Laws | Foundational constraints and defaults, scoped conditions, limits, consequences and explicit exceptions. Include world-scale cosmology, metaphysics, natural cycles and qualitative power where useful. System-specific magic, species biology, deity identity details and calendars go to their respective owners. |
| `WF-03` Geography and civilization | Broad arrangement, exceptional connections, technological paradigms or shared ecology/climate. Summarize world-scale trade dependencies and cite their owners. Cite a primary reserve currency only when established. Leave routes, local significance classifications and economics to their owners. |
| `WF-04` Initial era and dynamics | Optional era ID and world-scale conditions at the baseline. Refer to the appropriate owners for detailed history, social definitions, diplomacy, exact dates and later events. |
| `WF-05` Canon and knowledge | Provide all four required initial existence facts. Distinguish objective truth, editorial approval, visibility and attributed collective perspectives. Keep deliberately open questions undetermined and assign editorial resolution authority. |
| `WF-06` Foundational references | Reserve exact typed IDs with name, foundational reason and visibility only where the baseline needs the identity before detail exists. Cite already resolved IDs through the correct relationship and pin their sources in the companion. |

Only declare a closed initial roster when an authorized confirmed fact explicitly
requires it. Give its scope, temporal anchor, member kind and IDs. The roster
describes completeness at that time. A timeless impossibility belongs to a law.
Silence and partial lists leave room for compatible additions. A public belief or
a named deity identity does not establish a deity's existence.

## Companion authoring record

Use the same world ID and template version. Record brief inputs, protected
references, permitted proposals, pinned sources, scoped variation proposals and
actual expansion jobs only when relevant. Use exact IDs for context references
and graph edges only for missing prerequisites. For Magic System → Skill, pass
the applicable law and resource pins to the system and the accepted system pin
to the skill. A reference between two definitions may be reciprocal. Resolve an
unavailable prerequisite before generating its dependents.

Represent L0–L4 intentions as design inputs. Record conflicts, assumptions and
open editorial questions in the companion. Keep implementation evidence in the
existing project review records. Carry useful local details in the handoff to
their owner and preserve the original IDs.

## Review and output

Draft the world and its companion as distinct JSON documents. Use
`template_version: "1.2"`. Include all world domain keys `WF-01` through
`WF-06`, with `{}` for unused domains that have no required fields. Use required fields and omit unused
optional fields. The companion requires `world_ref` and `validation`; use
empty arrays for the review fields with no entries.

Validate both documents with their schema entry points. Resolve identities,
types, source/revision scope, exact exception ownership and dependency cycles
across both. Check the world-scale reason for each reserved identity and the
causal grounding of major claims. Before downstream context is prepared,
filter protected facts, IDs and links according to the intended viewpoint and
check the resulting text for indirect spoilers. Preserve staged material and
keep reference review separate from production approval.
