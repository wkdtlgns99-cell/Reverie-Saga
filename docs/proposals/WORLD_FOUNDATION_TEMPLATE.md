# World Foundation authoring template

Version 1.0 JSON authoring format. Director review pending. This format supports
[structured content production](../MASTER_GAME_ARCHITECTURE.md#43-structured-content).

Use the [generation prompt](../prompts/WORLD_FOUNDATION_GENERATION_PROMPT.md) to create
an example or a production draft. Use the seven domains below as the document structure.
Complete the fields relevant to the request. A downstream specification can link to an
existing world rule using its ID or source locator. Authoritative gameplay state uses
the project's [world state and replay contracts](../MASTER_GAME_ARCHITECTURE.md#3-determinism--causality).

## JSON authoring files

- [Reusable blank template](../../templates/world-foundation.template.json)
- [JSON Schema](../../templates/world-foundation.schema.json)
- [Populated reference example](../../templates/world-foundation.example.json)
- [Generation prompt](../prompts/WORLD_FOUNDATION_GENERATION_PROMPT.md)

Copy the blank template for a new foundation and fill the required fields. Remove
unused optional text fields with empty values. Empty arrays are available for optional
entry lists. Keep all seven domain keys and use an empty object for any unused domain
from WF-02 through WF-07. All three top-level objects and the four validation arrays
are required. WF-01 requires a premise and intended player experience.

The schema defines the authoring field names, types, allowed values and structural
conditions for version 1.0. Verify source support, references and causal coherence
during editorial review.

### Identity and mode

- Set `metadata.template_version` to `"1.0"` and use `metadata.scope` to identify
  the area, time or scale covered by the document. Use `metadata.id` for a stable
  identifier and `metadata.name` for the display name
  or working title. Give a Mode A draft a local ID. In Mode B, reuse a verified world
  ID when available. If the sources leave it open, keep `id` null and record the question.
- Use `"A"` with content status `"non-canonical reference"`, or `"B"` with content
  status `"production draft"`. Give Mode B confirmed records exact sources. Distinguish
  approved canon, current development data and bounded verification when naming sources.
- Record unresolved questions that matter for the requested scope. Use the project's
  existing [approval and artifact tracking](../MASTER_GAME_ARCHITECTURE.md#48-artifact-manifest)
  when promoting a draft.

### List entries

Use an object with `id`, `name` and `description` for named content entries. Include
`based_on` with relevant source locators or entry IDs when documenting a dependency.
Use the specialized fields below for laws, magic, canon, knowledge and feature records.
Store brief-specific fixed values in `WF-06.fixed_conditions`.

| List | Object fields |
|---|---|
| `fundamental_laws` | `id`, `name`, `statement`, `scope`, `rule_kind` (`constraint` or `default`), `limits`, `exceptions` |
| `magic_systems` | `id`, `name`, `capabilities`, `limits`, and relevant `costs` or `recovery` |
| `facts_and_claims` | `id`, `statement`, `classification`, `truth`, `approval`, `canonical_scope`, plus `source` for Mode B confirmed claims. Add `time_reference`, `place_reference` or `modification_authority` when relevant. |
| `knowledge_and_beliefs` | `holder`, `claim_id`, `understanding`, `information_type`, plus relevant `source`, `access` or `confidence` |
| `features` | `name`, `intended_representation` as a list of levels, `actual_status`, and `evidence` with `evidence_scope` when required |

## WF-01. World identity

Record the core premise, intended player experience and relevant creative direction.
Add genre, themes, atmosphere, regional variations and distinguishing features when useful.

## WF-02. Fundamental laws

For each rule needed in this scope, state what holds, where or when it applies,
whether it is a constraint or default, and any applicable limitations or approved
exceptions. If magic matters here, describe its capabilities and limits. Record costs
or recovery where they affect the design. A legal restriction is a separate social fact.
Use WF-03 for local conditions and WF-04 for ordinary customs and habits.

Optional extensions include cosmology, metaphysics, pantheon, advanced magic and celestial
systems. Elaborate an extension when downstream content needs it.

## WF-03. Civilization and environment

Where relevant, record environmental conditions, usable resources, technology,
transport links and dependencies among them. Explain how these influence livelihoods,
facilities, trade and routines. Mark a proposed dependency as conditional when it
relies on infrastructure, labor or resources still unconfirmed.

Reference established geography and content IDs. Write detailed continents, regions,
settlements and ecosystems in their owning documents or catalogs.

## WF-04. History and society

Where relevant, record circumstances that explain present-day institutions, habits or
relationships. History can include cooperation, discovery, ordinary work and prosperity.
Keep inherited biological traits, learned customs and individual personality distinct.
Optional extensions include detailed timelines, mythology, religion, global threats,
large-scale conflicts and historical mysteries.

## WF-05. Canon and knowledge

Use the following fields when a claim, rule or belief needs explicit tracking. The
approval status of the draft and the truth status of a claim are independent.

| Record | Fields |
|---|---|
| Fact, claim or rule | ID or stable locator, statement, truth `true / false / undetermined`, approval `draft / approved / rejected`, canonical scope where relevant, time and place if applicable, source and authority to modify. An A-mode fact may be true within its own example. |
| Knowledge or belief | Holder, referenced fact or claim, what the holder understands, information type, source, access and confidence if relevant. Several holders may interpret the same claim differently. |

A circulating rumor can be a confirmed fact even when the claim it conveys is false.
Check that each belief's `claim_id` resolves to a fact or claim and that its source
supports what the holder knows or believes. Check named entry IDs for uniqueness
and resolve any `based_on` references during review.
NPC knowledge and runtime changes follow existing [speech and world state rules](../MASTER_GAME_ARCHITECTURE.md#26-speech-consequences--director-decision-2026-11-04).

## WF-06. Generation boundaries

State what this job may propose or extend and which inputs it must preserve. Protect
approved identities, rules, geography, history and existing mechanics. Keep a settled
place definition separate from a change caused by play. Record optional secrets,
conflicts and mysteries when they serve this specific content.

## WF-07. Implementation and validation

For each relevant feature, record intended representation and the observed status
independently. Use several levels when they apply to distinct aspects of a feature.

| Level | Intended representation |
|---|---|
| L0 | Lore only |
| L1 | Text or dialogue |
| L2 | Visual or audio presentation |
| L3 | Explicit gameplay rule |
| L4 | Dynamic simulation |

For each feature give its name, intended representation levels and actual status. Use
`concept only / planned / partial / implemented / validated / unassessed` for status.
Attach evidence for `implemented` and `validated`, including the tested scope.
An interaction proposed for a building receives its own status. Record relevant system or
asset dependencies, blocking questions and the decisions requiring director approval.
