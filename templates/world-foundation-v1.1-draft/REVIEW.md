# World Foundation v1.1 — ownership review candidate

Status is director review. The [v1.0 baseline](../world-foundation.template.json)
and [pre-ownership v1.1 draft](../world-foundation-v1.1-pre-ownership/REVIEW.md)
remain available for comparison. The [ownership-pass snapshot](../history/world-foundation-v1.1-ownership.snapshot.json)
preserves the seven files from immediately before the nested-family revision.
This is category 3 internal data authoring, with category 1 content production as
its immediate use. Shared instructions live in the [content rulebook](../rulebook.md).

- [Blank JSON form](world-foundation.template.json) and [JSON Schema](world-foundation.schema.json)
- [Generation prompt](world-foundation.generation-prompt.md) and [revised Duskglass example](world-foundation.example.json)
- [Full field audit](OWNERSHIP_AUDIT.md) and [downstream preservation register](DUSKGLASS_MIGRATION.md)

## Independent findings

The previous form reused generic named records for everything from a civilization
to a work shift. Its examples encouraged the model to materialize local work and
individual beliefs in a world-level document. Parallel definitions also invited
contradictions. A nation and a faction could each independently assert the faction's
scope. A resource and a magic system could each describe the same use relationship.
A magic record could repeat a jurisdiction's prohibition. A detailed facility was
allowed to become the only evidence for a world rule's consequences.

The corrected candidate preserves creative depth at the owner that can make it
authoritative. Foundational detail such as a magical effect's trigger, intrinsic
recovery or cost, and a species' maturation can be specific. A work shift, NPC
affiliation or road alignment belongs with its operating context even when phrased
in one short sentence. A locally occurring phenomenon can stay foundational when
its effect is important at world scale. Its physical manifestation has another owner.

## Ownership by level

| Authoring level | Owns | Receives from above |
|---|---|---|
| World Foundation | Identity, physical and magical laws, foundational metaphysics and natural cycles, world-scale causes, strategic links, shared accords, scoped claims and salient entity outlines. | Approved briefs, governing canon and source packages. |
| Macro and reused definitions | Continent, Nation, Civilization, Magic System, Species, Culture, Religion, Faction, Institution, Transportation and Trade Network detail. A shared route or accord can connect several polities through one owning record. | Foundational map, law, major entity IDs, obligations and applicable context. |
| Region and ecosystem | Local terrain, climate, ecology, distribution and extraction, trails and regional transport, exploration areas, fauna and local factions. | World constraints and the applicable continent and polity. |
| Settlement and facility | Community work, ordinary professions in aggregate, local services and roads, market hours, buildings, institutional procedure, facilities and shops. | Nation or regional context, applicable agreements and regulation. |
| Character and creature | Occupation, social status, political office, family or faction role, initial opinions and knowledge, schedules, personal histories and creature behavior. | Environment, culture, organizations, roles and interaction context. |
| Materials, equipment and abilities | Material detail, item properties, equipment, Skills, recipes, runes and enchantments. | Relevant material, available technology, magic access, limits and cultures. |
| Cross-cutting work | Narrative, scenarios, events, quests, dialogue, puzzles, legendary content and audiovisual expression use the appropriate geographic and actor scope. | The applicable laws and IDs, including myths as attributed beliefs. |

The levels describe content ownership. Links can cross them and can span borders.
`WF-07` representation levels L0–L4 still describe intended realization. The
[world-wide baseline and local detail decision](../../docs/MASTER_GAME_ARCHITECTURE.md#04-director-clarification--2026-11-03)
and existing state and replay contracts govern runtime ingestion. The current
[world catalog](../../src/app/world_catalog.py) loads separate development data,
and its [settlement materializer](../../src/engines/world_population.py) elaborates
arrivals from that catalog. The files here are authoring data.

## Main changes and decisions

| Previous path or overlap | Candidate decision |
|---|---|
| `routes` also allowed village roads and footpaths. | `strategic_connections` gives broad endpoints and significance. The transportation owner provides route references, alignments, distances, travel conditions and any runtime binding. A world-critical connection requires explicit significance. |
| `livelihoods`, `facilities`, `resident_occupations`, `daily_routines`, `customs`. | Assign descriptions to Nation, Region, Settlement, Facility, Culture or NPC according to what each describes. Preserve world-scale causes and only declare exceptional entity identities in the foundation. |
| `geography`, `world_geography`, `climates`, regional supply. | One macro map summary and optional named macro landforms and climate zones. Material properties can stay in `foundational_resources`; deposits and extraction belong to Resource or Region. |
| `technology`, `civilizations`, `magic_systems`, `power_scale`. | Civilization summarizes the paradigm. A world law owns the fundamental constraint. A magic outline summarizes capabilities and limits. Individual Magic System records own operational rules. Power summarizes practical scale. Device design, spells and balancing belong below. |
| Facility, institution and faction overlaps. | Institution and faction records declare major identities and functions. Facility owns the physical place and operation. Faction owns its scope. Nations hold their own policy or opinion. |
| `trade_networks`, `currency_systems`, `legal_conventions`, nested diplomacy. | Name strategic trade dependencies and a shared relationship or agreement once. Separate exact trade network, currency, law, jurisdictional policy and enforcement. The magic record owns possibility and the jurisdiction owns permission. |
| Rituals, cultural practices, language distribution, species cultural associations. | Keep doctrine, values, meaningful differences and biological constraints. Use Culture or Nation associations to express language, religion or species links. Actual practices and specific populations are lower-level detail. |
| `historical_context`, `historical_events`, threats, conflicts and dynamics. | Eras and significant events own causal history. Major mysteries reference events and claims. A single dynamic owns current change, including optional conflict and existential threat kinds. A regional tension requires world significance. |
| `knowledge_and_beliefs` stored one apprentice in world canon. | Use `collective_knowledge` for registered groups and preserve source, access and confidence where material. Initial personal knowledge belongs to NPC; gameplay-acquired beliefs and memory remain with runtime. |
| Free descriptions of hard-rule exceptions and missing continent expansion. | An exception has an ID, conditions and outcome. A proposed variation names its basis and cannot invent a hard-rule exception. A single `content_kind` vocabulary drives planned expansion, including continents. |
| Foundational lists also contained complete family details. | Magic, species, deity, culture, religion, language, civilization and major historical event records are now outlines. Exact system operation, species life cycles, deity interventions, cultural formation, source artifacts and applied supernatural procedures have downstream owners. |

The audit records every prior top-level and nested property. In particular,
`conditions`, `consequences` and `related_rule_refs` stay attached to foundational
laws. Use a registered ID when an affected entity exists. Use a consequence
summary when the lower-level entity has yet to be declared. See the
[nested-field register](OWNERSHIP_AUDIT.md).

## References and expansion

- Resolve identities in the same world or in a pinned, verified package. Names
  and tags support discovery. Typed reference properties express actual relation.
  `based_on` links supporting entities; provenance uses the source fields.
- A typed outline supplies the world-facing identity once. A world-defining
  facility or another family without a dedicated outline slot can be declared
  under `WF-06.declared_entities` with a reason for world-level relevance. A
  `detailed` outline binds a locator. A pinned provided entity is external context,
  and a matching bound outline is its projection rather than a competing owner.
- Keep distinct editorial outcomes for a resolved entity, a declared outline
  awaiting expansion, an intentionally open question and a broken reference.
  Proposals to extend a default and claims about explicit hard-rule exceptions
  must be checked against scope, conditions, authority and the owning rule.
- Compare `expansion_targets[].template` with the target kind. `context_refs`
  selects context. `generation_dependency_refs` describes actual prerequisites.
  Mutual diplomatic references and related laws are legal relationships;
  dependency cycles are generation-plan errors. An unfinished prerequisite outline
  needs a target in the plan. A resolved foundation can be a prerequisite without
  another job. Accepted context can contain laws, species and other foundations
  even when they have no downstream generation job.

## Director review sequence and open decisions

Review 3-1 magic, 3-2 species, 3-3 power, 3-4 history, 3-5 culture, 3-6 religion and
metaphysics, 3-7 cosmology, 3-8 civilization and geography, then 3-9 world dynamics.
Decide the proposed field requirements and each ownership boundary before promoting
the draft. Additional decisions include the permitted package workflow and when
each downstream authoring schema is justified. A separate later review owns NPC
psychology and cognition.

For creative qualification, compare an epic world and a contrasting world on
matched v1.0 and v1.1 briefs. For link qualification, expand a pinned test world's
nation, region or settlement, facility, NPC and one item or skill through their
own contracts. The current Duskglass reference demonstrates the world structure
and its handoff, with prior local details retained for that later work.

## Hierarchical generation direction

Use a shared rulebook and family-specific contracts. The first useful chain is
World Foundation → Magic System → Skill, or World Foundation → Nation/Region →
Settlement → Facility/NPC. The coordinator should resolve exact accepted inputs,
select applicable rules, pass a read-only context, stage a candidate and check
identity, shape and references. Editorial review still determines fictional
consistency and approval. Dependencies can lead across families. Register or
convert accepted content at the existing gameplay boundary.

Independent Magic System, Species, Culture and Religion templates are justified
as future authoring work by repeated references and detail needed across families.
Continent, Nation, Region, Settlement, Facility, NPC, Item/Equipment, Skill and
Narrative each have their own meaningful scope. Deity, Language, history and
cosmology detail can begin in the owning domain or an attached module. Create a
standalone contract when repeated use, independent ownership or required detail
justifies it. A registered target kind alone does not establish a working template.

Quilltale's read-only `C:/Quilltale/src/world/generator.py` selects cosmology and
region inspirations for `generate_new_world` and retrieves a region example or
fallback for `generate_dynamic_region`. The latter uses the current world name,
genre, player location and inspiration fields, then parses repaired JSON. Those
paths show staged inspiration and some world context. They provide no evidence
here of a pinned, owner-typed approval chain. Reverie Saga's current world catalog
and settlement materializer are bounded deterministic runtime paths. The proposed
authoring coordinator has a separate integration and acceptance scope.

## Previous ownership-pass verification

- JsonSchema.Net passed 28 structural checks. These covered both modes, required
  identity, optional sections, local ownership restrictions, scope and outline
  conditions, whole-world references as sourced context, and hard-rule exception
  shape. The archived example passes its original schema and requires conversion
  for the new candidate.
- A separate temporary review passed all 32 example identities and all five
  expansion targets, including continents. Ten invalid cases were rejected,
  including duplicates, dangling IDs, mistyped links, incorrect strategic scope,
  foreign sources, unplanned or circular prerequisites and unauthorized hard-rule
  variation. An exception reference linked to its owning law in the positive probe.
- The baseline hashes, all 60 prior schema definitions and their 437 field paths,
  seven domain keys, fixed conditions, hard law statements, most important moved
  sample records and local document links were checked. Editorial review also
  traced the physical lighting constraint through the crossing, agreement and
  lower-level handoff. The format remains a director-review candidate. Automatic
  downstream generation and runtime ingestion were outside these checks.

## Nested-family revision verification

- JsonSchema.Net passed 40 cases. New probes rejected system operation, species
  life history, deity interventions, local rites and artifact evidence inside
  world outlines. A short cosmological anchor passed; its detailed internal
  locations were rejected. The previous snapshot still validates under its own
  schema, and all seven archived file hashes match.
- The Duskglass reference passed with 32 resolved or declared identities and six
  expansion targets, including a Magic System target bound to the two applicable
  laws and duskglass resource. The ten invalid reference and dependency probes
  from the ownership review still fail as expected. The governing laws and their
  conditions, truth/approval distinction and fixed inputs are preserved.
- The shared rulebook and draft prompt are connected by local document references.
  These checks qualify the authoring revision and the reviewed example. Actual
  cross-family generation, context size reduction and runtime import require
  separate evidence when those workflows are implemented.
