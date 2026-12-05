# World Foundation v1.1 field and ownership audit

## Nested-family revision

The earlier 60-definition inventory below is historical. This pass also checked
the [65 definitions and 443 field paths in the preceding ownership candidate](../history/world-foundation-v1.1-ownership.snapshot.json).
The decisions below supersede the earlier retention of complete magic, species,
deity and other nested domain records. The previous rule, scope, source and runtime
distinctions still apply. The current [schema](world-foundation.schema.json) gives
each field's structural requirement.

| Prior definition and fields | Result and owning record |
|---|---|
| `magic_system.id`, `name`, `resource_refs`, `tradition_refs`, `language_refs`, `consequences`, `related_rule_refs` | Retain these identity/context and macro impact links. The new outline adds `summary`, `based_on`, `tags`, `detail_status`, `approval` and a conditional `definition_locator`. Replace `capabilities` and `limits` with `capability_summary` and `limit_summary`. |
| `magic_system.costs`, `recovery`, `scope`, `origin`, `energy_source`, `access_requirements`, `innate_affinity`, `reliability`, `failure_modes`, `learning_requirements`, `activation_methods`, `binding_rules`, `exceptional_capabilities` | Magic System owns system-specific details. World law continues to own a shared source requirement, universal limitation or cross-system impossibility. An origin story significant to the world can be referenced through history or a canon claim. |
| `magic_failure.conditions`, `consequences`; `magical_agreement.id`, `name`, `description`, `based_on`, `conditions`, `consequences`; `exceptional_magic.id`, `name`, `description`, `based_on`, `conditions`, `costs`, `limits`, `consequences` | Preserve these shapes as downstream concepts. Magic System owns intrinsic operation and shared patterns. Jurisdiction owns legal contracts and permission. Skill or Item owns a particular ability, tool or applied technique. |
| `species.id`, `name`, `description`, `based_on`, `origin`, `physical_traits`, `biological_traits`, `life_cycle`, `sensory_traits`, `innate_abilities`, `magic_system_refs`, `limitations`, `habitat_preferences`, `dietary_requirements`, `adaptations` | Keep stable identity and context. The outline includes a concise `summary`, inherited `foundational_constraints` and applicable `related_rule_refs`. Species owns descriptive physiology, specific aptitudes and habitat detail. Region and Ecosystem own actual distribution. |
| `life_cycle.lifespan`, `maturation`, `reproduction`, `stages`, `hybridization_rules` | Species owns full life history and compatibility. A universally applicable biological constraint may be established in the world outline or law. |
| `deity.id`, `name`, `description`, `based_on`, `origin`, `divine_domains`, `capabilities`, `limits`, `intervention`, `relationships`, `claim_refs` and `deity_relationship.deity_ref`, `description` | Keep identity, domains, claims and applicable law refs in a major outline. Deity dossier owns attributed detail and relations. A world-wide restriction on intervention remains a law. Narratives and religions keep their accounts distinct from truth. |
| `metaphysics.soul_nature`, `death_rules`, `afterlife`, `resurrection_rules`, `reincarnation`, `exception_rule_refs` | Keep the foundational frame and cite `rule_refs` and `claim_refs`. Authorities for actual death, resurrection and exceptions remain in their foundational laws. Applied abilities, rituals and narrative events move below. |
| `cosmology.creation_history`, `reality_structure`, `planes_and_dimensions`, `cosmic_entities`, `cosmic_phenomena`, `boundary_rule_refs`; `celestial_system.celestial_bodies`, `seasonal_cycles` | Narrative cosmological history belongs in major events or attributed myths. Retain the reality model and boundary laws. Subordinate cosmic and celestial anchors carry `id`, `name`, `summary` and optional rule refs. Detailed planes, residents, conditions and exploration belong to a region, cosmology module or narrative. Natural periods and causality remain where they are needed as foundations. |
| `power_scale.power_acquisition`, `progression_limits`, `countermeasures` | Move detailed acquisition and countermeasures to the relevant Magic System, skill, institution, gear or gameplay owner. World prohibitions remain cited law. Keep qualitative capability bands, distribution and destructive scale. |
| `historical_event.description`, `in_world_evidence`, `turning_point`; `historical_mystery.in_world_evidence` | Use an event outline with major cause, consequence, era and perspective references. Importance is supplied by its summary and use in the world. Exact artifacts, clues and sequences belong to History, Narrative or Region. Authoring evidence and claim sources keep their existing roles. |
| `culture.description`, `origins`, `core_values`, `internal_variation`; `religion.description`; `language.description`; `civilization.description` | Use outlines with `summary` and selected world-relevant associations. Complete origins, values, variation, rituals and grammar belong to their owners. Keep doctrine claim refs, major language purposes, systemic technological/economic paradigms and civilization scope. |
| `content_kind`, `reference_kind`, `deferred_outline.kind` | Add future expansion routes for Magic System, Species, Deity, Language and Historical Event. Their typed outline definitions supply a single local identity. Reuse type names for source pinning. Reserve generic declarations for families without a dedicated slot. |

Every unchanged definition retains the scoped ownership recorded in the inventory
below. In particular, the root envelope, metadata, Mode A/B branches, law conditions,
structured consequences and exceptions, reference packages, claim truth and approval,
variation checks, L0–L4 status and validation arrays remain the same. Independent
downstream definitions are planned authoring work. The current implementation adds
world-side outlines and checked target types.

The [preserved pre-ownership draft](../world-foundation-v1.1-pre-ownership/world-foundation.schema.json) is the audit baseline.
See [REVIEW](REVIEW.md) for decisions and the [migration handoff](DUSKGLASS_MIGRATION.md) for local example material.

## Scope of inventory

The old draft has 72 metadata, domain and validation fields.
The inventory covers all 60 definitions and all 437 declared properties, including seven domain keys.
The root envelope, mode checks and unresolved identity condition are retained. Detailed outline locators remain conditional.

Changed names below are the exact old paths within their named schema record.
Retained fields share the disposition in their row. The [candidate schema](world-foundation.schema.json) gives exact revised types.

## `text`

Shared nonblank text primitive. Review prose scope separately.

## `id`

Shared stable identifier. Review entity uniqueness and existence separately.

## `text_list`

Shared ordered prose array. Owned entity links use ID fields.

## `named_entry`

Stable identity, concise foundational description and optional supporting IDs.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered entity IDs | Provenance locators belong in source fields. Entity relationships use IDs. |

## `named_entries`

Array of named foundational entries. Assign detailed records to their scope owner.

## `metadata`

Document identity and workflow context. A narrow scope grants no ownership override.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `template_version`, `id`, `name`, `mode`, `scope`, `content_status`, `tags` | Retain | Same field within its scoped owner | Retain capability with the scope above. |

## `domains`

Seven required keys with optional scoped content.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `WF-01`, `WF-02`, `WF-03`, `WF-04`, `WF-05`, `WF-06`, `WF-07` | Retain | Same field within its scoped owner | Retain capability with the scope above. |

## `world_identity`

World identity and thematic promise. Narrative owns detailed protagonist objectives.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `premise`, `player_experience`, `creative_direction`, `genre`, `themes`, `atmosphere`, `distinguishing_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |

## `fundamental_laws`

Foundational physical, magical, species, divine and cosmological definitions.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `fundamental_laws`, `magic_systems`, `cosmology`, `metaphysics`, `pantheons`, `celestial_systems`, `species`, `power_scale`, `deities` | Retain | Same field within its scoped owner | Retain capability with the scope above. |

## `law`

Applicable rule, scope, constraint or default, limits and causal consequences.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `statement`, `scope`, `rule_kind`, `limits` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `exceptions` | Expand | law.exceptions[].id / conditions / outcome | A hard-rule exception has an identity and explicit conditions. A regional draft cannot invent a waiver. |
| `conditions`, `consequences`, `related_rule_refs` | Retain / scope | Foundational rule and affected targets | Keep conditions and causal links even when a manifestation is deferred. |

## `magic_system`

Transferable system-wide origin, access, operation, limits and costs.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `capabilities`, `limits`, `costs`, `recovery`, `scope`, `origin`, `energy_source`, `resource_refs`, `language_refs`, `failure_modes`, `related_rule_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `access_requirements`, `innate_affinity`, `reliability`, `consequences` | Narrow | System-wide access, aptitude, reliability and consequences | Local eligibility, service reliability and specific operations are downstream. |
| `learning_methods` | Rename / narrow | magic_system.learning_requirements | Keep general acquisition requirements. Courses, mentors and apprentices belong to organizations and NPCs. |
| `casting_methods` | Rename / narrow | magic_system.activation_methods | Keep system-wide operation. Detailed spell procedures and timing belong to Skill or Item. |
| `schools` | Reference | tradition_refs → Culture / Faction | Schools and traditions own membership, practices and training. |
| `oaths_and_contracts` | Rename / narrow | magic_system.binding_rules | Keep rules of binding; contracts, parties and enforcement belong to their owners. |
| `legal_convention_refs` | Move | International agreement subjects / Nation law | Magic controls possibility. Jurisdictions control permission. |
| `exceptional_magic` | Rename / narrow | magic_system.exceptional_capabilities | Keep rare foundational effects and intrinsic costs. Individual spells and items belong downstream. |

New fields in this definition include `learning_requirements`, `activation_methods`, `tradition_refs`, `binding_rules`, `exceptional_capabilities`.

## `civilization_and_environment`

Macro map, resources, strategic links and declared identities.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `geography` | Merge | world_geography / macro_landforms / geographical outlines | The world owns the broad map and major features. Exact terrain belongs to Continent or Region. |
| `climates` | Rename / narrow | civilization_and_environment.climate_zones | Keep macro climate zones. Local climate, seasons and weather belong downstream. |
| `resources` | Rename / narrow | civilization_and_environment.foundational_resources | Keep material properties important to the world. Deposits and extraction belong downstream. |
| `technology` | Move | civilizations[].technological_paradigm and Nation / Technology / Crafting | Describe shared technological capacity. Individual methods and devices belong with their detailed owners. |
| `routes` | Replace | strategic_connections → Transportation / Continent / Nation / Region | The world owns strategic endpoints and importance. Alignments, access, costs and local paths belong below. |
| `livelihoods` | Move | Nation economy / Region / Settlement | World dependencies inform locally authored occupations and production patterns. |
| `facilities` | Move | Settlement / Facility; optional WF-06 declaration | Facility owns layout, services and schedules. A world-defining facility can have an ID and outline. |
| `resident_occupations` | Move | Nation / Settlement / NPC / optional Role | Separate workforce patterns, occupation, political office, social status, membership and actual activities. |
| `daily_routines` | Move | Settlement / Facility / NPC / Ecosystem | Daily routines derive from world rules and local conditions. |
| `world_geography`, `civilizations`, `ecological_foundations` | Retain / narrow | World-scale framework and patterns | Keep ecological invariants and civilizational capabilities. Their local applications have separate owners. |
| `continents`, `nations`, `regions`, `settlements` | Narrow | Typed identities and summaries | Keep salient facts and IDs. Detailed operations and place content belong to their respective owners. |
| `trade_networks` | Replace | macro_trade_dependencies → Trade Network / Nation economy | Record cross-polity dependency. Tariffs, network operations, volumes and production belong below. |
| `currency_systems` | Move | International agreement for a monetary pact / Nation for currencies | The pact sets shared obligations. Circulation, prices and issues are jurisdiction records. |
| `wonders`, `frontiers` | Narrow | Named headline and world significance | Region, Landmark, Dungeon and Narrative own terrain layouts, encounters, puzzles and rewards. |

New fields in this definition include `climate_zones`, `foundational_resources`, `macro_landforms`, `strategic_connections`, `macro_trade_dependencies`.

## `history_and_society`

World-shaping events, cultures, religion, organizations and change.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `historical_context` | Merge | historical_eras / historical_events and premise references | Record each historical identity and cause once. A premise can cite the founding event. |
| `cultures`, `institutions`, `factions` | Narrow | Cultural foundations and organization outlines | Preserve important identities. Expanded governance, members and buildings belong downstream. |
| `customs` | Move | Culture / Nation / Settlement / Event | The owners establish actual traditions, local customs and participation. |
| `mythology`, `religions`, `current_era_ref`, `historical_eras`, `languages` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `global_threats`, `large_scale_conflicts` | Merge | world_dynamics kinds existential_threat and large_scale_conflict | Keep one authoritative development with kind, participants, scope and consequences. |
| `historical_mysteries`, `historical_events`, `world_dynamics` | Narrow | World-shaping history or developments | Local histories, clues, disputes and personal accounts belong with Event / Region / Narrative. |
| `legal_conventions` | Replace | international_agreements → Nation / Institution law | World keeps cross-jurisdiction obligations. Statutes, prohibitions and penalties belong to jurisdictions. |

New fields in this definition include `international_agreements`, `major_relationships`.

## `canon_and_knowledge`

Scoped claims and collective views. Individual knowledge is downstream.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `facts_and_claims` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `knowledge_and_beliefs` | Rename / narrow | canon_and_knowledge.collective_knowledge | Collective views stay here. Personal knowledge and mutable memory belong to Character and runtime. |

New fields in this definition include `collective_knowledge`.

## `claim`

Truth, approval, scope, locators and supporting evidence remain separate.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `classification`, `truth`, `approval`, `canonical_scope`, `source`, `modification_authority` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `statement`, `time_reference`, `about_refs` | Retain / scope | Material canon claim and subject references | Record meaningful claims without restating all world rules. Fictional evidence and authoring sources remain separate. |
| `place_reference` | Rename / narrow | claim.place_ref | Use a registered entity for scoped canon. Rehome granular place-specific facts. |

New fields in this definition include `place_ref`.

## `knowledge`

Scope epistemic dimensions by their owner.

Previous definition moves to **collective_knowledge / NPC**. Retain group views at world scope and personal views in character data.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `holder` | Move / narrow | NPC / Character or collective holder ID | Use a registered group for collective beliefs. Retain the same epistemic dimensions with their respective owners. |
| `claim_id`, `understanding`, `information_type`, `source`, `access`, `confidence`, `holder_ref` | Move / narrow | collective_knowledge for groups; NPC for personal views | Use a registered group for collective beliefs. Retain the same epistemic dimensions with their respective owners. |

## `generation_boundaries`

Work planning, sources and constraints separate from authored facts.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `fixed_conditions`, `protected_references`, `allowed_proposals`, `reference_sources`, `local_variations`, `expansion_targets` | Retain / scope | World job boundaries and scoped downstream planning | Separate job metadata from canonical entity detail. Give local briefs to the actual owner. |

New fields in this definition include `declared_entities`.

## `implementation_and_validation`

World-level intended representation and actual evidence.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `features` | Retain | Same field within its scoped owner | Retain capability with the scope above. |

## `feature`

Retain L0–L4 and evidence. Detailed implementations have separate owners.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `name`, `intended_representation`, `actual_status`, `evidence`, `evidence_scope` | Retain | Same field within its scoped owner | Retain capability with the scope above. |

## `validation`

Preserve the four editorial diagnostic lists and independent review.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `material_conflicts`, `assumptions`, `dependencies`, `unresolved_questions` | Retain | Same field within its scoped owner | Retain capability with the scope above. |

## `id_refs`

Unique reference tokens. Resolve target identity, type and scope separately.

## `effect`

World-level effect summary and optional registered downstream IDs.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `description`, `affected_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |

## `magic_failure`

Pair systemic triggers and outcomes. Individual spell failures are downstream.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `conditions`, `consequences` | Retain | Same field within its scoped owner | Retain capability with the scope above. |

## `magical_agreement`

Foundational binding rules. Actual agreements and parties are downstream.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `conditions`, `consequences` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |

## `exceptional_magic`

Rare intrinsic reach and costs. Do not define individual spells or items here.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `conditions`, `costs`, `limits`, `consequences` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |

## `life_cycle`

Species-wide biology. Character owns individual age and development.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `lifespan`, `maturation`, `reproduction`, `stages`, `hybridization_rules` | Retain | Same field within its scoped owner | Retain capability with the scope above. |

## `species`

Biology, origin and capabilities. Culture and distribution are separate.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `origin`, `physical_traits`, `biological_traits`, `life_cycle`, `sensory_traits`, `magic_system_refs`, `limitations` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `innate_abilities`, `habitat_preferences`, `dietary_requirements`, `adaptations` | Retain / scope | Intrinsic species capability and ecology | Local habitats, NPC affinities and behavior are downstream. |
| `distribution_refs` | Move | Region / Ecosystem species references | Regions own population and distribution. Species owns biology and habitat constraints. |
| `culture_refs` | Reverse reference | culture.species_refs | Cultural participation is a learned relationship. |

## `capability_band`

Qualitative evidence of reach and prevalence.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `name`, `availability`, `reach` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `capabilities`, `based_on` | Narrow | Qualitative benchmark and governing references | Source systems define precise capability. The scale summarizes availability and reach. |

## `power_scale`

Fictional power framework. Numerical combat and progression are downstream.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `summary`, `capability_bands`, `power_distribution`, `destructive_scale`, `absolute_rule_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `power_acquisition`, `progression_limits`, `countermeasures` | Narrow | World-scale qualitative patterns | Specific skills, items and numerical progression have separate owners. |

## `historical_effect`

Timed world-shaping outcome and affected entity references.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `description`, `affected_refs`, `timing` | Retain | Same field within its scoped owner | Retain capability with the scope above. |

## `historical_event`

Major causes, participants, eras, attribution and interpretations.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `era_ref`, `time_reference`, `causes`, `cause_refs`, `participant_refs`, `consequences`, `perspective_claim_refs`, `in_world_evidence`, `turning_point`, `lost_civilization_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |

## `historical_mystery`

World-scale uncertainty. Local clues and puzzles belong to Narrative and Region.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `kinds`, `event_refs`, `claim_refs`, `in_world_evidence` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |

## `cultural_practice`

Preserve the detail vocabulary with lower-level owners.

Previous definition moves to **Culture / Nation / Settlement / Event**. Preserve the practice vocabulary. Detailed rites and local participation have their own owners.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `based_on`, `kind` | Move / merge | Culture / Nation / Settlement / Event | Preserve the practice vocabulary. Detailed rites and local participation have their own owners. |

## `culture`

Major identities, values and variations with scoped affinities.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `core_values`, `language_refs`, `religion_refs`, `historical_event_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `origins`, `internal_variation` | Narrow | Foundational origins and cultural diversity | Historical facts cite their event. Regional differences are authored locally. |
| `social_norms`, `traditions`, `practices`, `cultural_exchange`, `historical_changes` | Move / reference | Culture / Nation / Settlement; world-scale events and dynamics | Keep core values, origins and diversity. Detailed customs and the evolution of local practice have separate owners. |

New fields in this definition include `species_refs`.

## `language`

Identity and important uses. Local usage and instruction are downstream.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `use_contexts` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `distribution_refs` | Reverse reference | Nation / Culture / Region language references | Communities own adoption and usage. The language owns its fundamental identity and relevant functions. |

## `deity_relationship`

Material relation between divine identities.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `deity_ref`, `description` | Retain | Same field within its scoped owner | Retain capability with the scope above. |

## `deity`

Major divine identity and reach. Doctrine and membership are separate.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `origin`, `divine_domains`, `relationships`, `claim_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `capabilities`, `limits`, `intervention` | Retain / scope | Divine reach supported by relevant claims | Doctrine, local clergy and a particular intervention remain separate. |

## `pantheon`

Divine groups through stable IDs.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `deity_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |

## `religion`

Foundational doctrine, references and religious identity.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `deity_refs`, `doctrine_claim_refs`, `miracle_rule_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `worship_practices`, `institution_refs` | Move / reverse reference | Religion / Culture / Settlement observances; institution_outline.religion_refs | Ritual, organization and affiliation are separate from doctrine. |

## `metaphysics`

Foundational existence, death, soul and afterlife rules.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `exception_rule_refs`, `claim_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `soul_nature`, `death_rules`, `afterlife`, `resurrection_rules`, `reincarnation` | Retain / cross-reference | Metaphysical model and governing rule_refs | Keep foundational depth. A separately declared law owns the operative rule. Rites and abilities are downstream. |

New fields in this definition include `rule_refs`.

## `cosmology`

Formation, reality structure, planes, phenomena and boundary references.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `creation_history`, `reality_structure`, `planes_and_dimensions`, `cosmic_entities`, `cosmic_phenomena`, `boundary_rule_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |

## `celestial_cycle`

Natural period, celestial reference and material world effects.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `period`, `body_refs`, `consequences` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |

## `celestial_system`

Natural sky and seasons. Civic clocks belong downstream.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `celestial_bodies`, `celestial_cycles` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `calendar_system` | Move | Culture / Nation calendar | Physical cycles belong here. Civil calendars and dates derive below. |
| `seasonal_cycles`, `consequences` | Narrow | World-significant natural cycles and effects | Local weather, activity and schedules are downstream. |

## `myth`

Attributed account of major significance with group and claim links.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `topic`, `claim_refs`, `culture_refs`, `religion_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |

## `diplomatic_relationship`

Shared world relation or polity-owned perspective.

Previous definition moves to **World major relationships / Nation policy**. One shared relation. The nation authors its unilateral attitude and policies.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `nation_ref`, `description` | Move / merge | World major relationships / Nation policy | One shared relation. The nation authors its unilateral attitude and policies. |

## `continent_outline`

Major geographic identity. Detailed terrain and routes belong to Continent.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `tags` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `description` | Rename / narrow | continent_outline.summary | Retain identity and world relevance. Expanded content has a separate owner. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `detail_status`, `approval`, `definition_locator` | Retain / bind | Identity with independent detail and approval | A resolved locator can attach expanded detail without creating a second authoritative entity. |
| `region_refs` | Reverse reference | region_outline.continent_refs | The region records its geographical membership. A reverse index avoids conflicting lists. |

New fields in this definition include `summary`.

## `nation_outline`

Polity and salient affiliations. Government, economy and offices belong to Nation.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `tags`, `continent_refs`, `culture_refs`, `religion_refs`, `language_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `description` | Rename / narrow | nation_outline.summary | Retain identity and world relevance. Expanded content has a separate owner. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `detail_status`, `approval`, `definition_locator` | Retain / bind | Identity with independent detail and approval | A resolved locator can attach expanded detail without creating a second authoritative entity. |
| `faction_refs` | Reverse reference | faction_outline.scope_refs | The faction owns where it operates. |
| `diplomatic_relationships` | Merge | WF-04 major_relationships or international_agreements | Record the shared relationship once. The nation owns its own policies and attitudes. |

New fields in this definition include `summary`.

## `region_outline`

Major region and its geographic links. Detailed travel and ecology belong to Region.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `tags`, `continent_refs`, `nation_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `description` | Rename / narrow | region_outline.summary | Retain identity and world relevance. Expanded content has a separate owner. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `detail_status`, `approval`, `definition_locator` | Retain / bind | Identity with independent detail and approval | A resolved locator can attach expanded detail without creating a second authoritative entity. |

New fields in this definition include `summary`.

## `settlement_outline`

World-relevant settlement identity and location.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `tags`, `region_ref`, `nation_ref` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `description` | Rename / narrow | settlement_outline.summary | Retain identity and world relevance. Expanded content has a separate owner. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `detail_status`, `approval`, `definition_locator` | Retain / bind | Identity with independent detail and approval | A resolved locator can attach expanded detail without creating a second authoritative entity. |

New fields in this definition include `summary`, `world_significance`.

## `faction_outline`

Major organization identity and scope. Ranks and members are downstream.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `tags`, `role` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `description` | Rename / narrow | faction_outline.summary | Retain identity and world relevance. Expanded content has a separate owner. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `detail_status`, `approval`, `definition_locator` | Retain / bind | Identity with independent detail and approval | A resolved locator can attach expanded detail without creating a second authoritative entity. |
| `nation_refs`, `region_refs` | Merge | faction_outline.scope_refs | A faction can span different geographical levels. Its operating scope is not state authority. |

New fields in this definition include `scope_refs`, `summary`.

## `civilization`

Civilization identity, status and systemic capability.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `status`, `technological_paradigm`, `scope_refs` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `civilization_level`, `technology_refs`, `communications`, `transportation` | Move / merge | technological_paradigm / Nation / Technology / Transportation | Replace duplicated broad ratings with the shared paradigm. Particular methods and networks belong lower. |

New fields in this definition include `economic_foundation`.

## `resource`

Properties or significance relevant to the foundation.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `rarity`, `distribution_refs` | Move | Resource / Material / Region | Rarity and distribution depend on regional and economic conditions. |
| `magic_system_refs` | Reverse reference | magic_system.resource_refs | The magic system declares the material it uses. The reverse relation can be derived. |

New fields in this definition include `intrinsic_properties`.

## `trade_network`

Detailed Trade Network and Nation economy ownership.

Previous definition moves to **Trade Network / Nation economy**. Detailed trade networks own routes, commodity flows and participant roles.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `based_on`, `route_refs`, `resource_refs`, `participant_refs` | Move / merge | Trade Network / Nation economy | Detailed trade networks own routes, commodity flows and participant roles. |

## `currency`

Nation/Economy ownership of currencies and supply.

Previous definition moves to **Nation / Economy**. Official and unofficial currencies and circulation move below. A shared monetary pact remains available above.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `based_on`, `jurisdiction_refs`, `circulation` | Move / merge | Nation / Economy | Official and unofficial currencies and circulation move below. A shared monetary pact remains available above. |

## `legal_convention`

Split shared international commitments from jurisdiction regulation.

Previous definition moves to **International agreement / Nation law**. Separate binding shared commitments from local regulation and enforcement.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `based_on`, `jurisdiction_refs`, `kind`, `regulated_refs`, `prohibited_refs` | Move / merge | International agreement / Nation law | Separate binding shared commitments from local regulation and enforcement. |

## `global_threat`

Consolidate under world dynamics.

Previous definition moves to **world_dynamic kind existential_threat**. Keep scope, antagonists and consequences with a single world dynamic.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description`, `based_on`, `scope`, `antagonist_refs`, `consequences` | Move / merge | world_dynamic kind existential_threat | Keep scope, antagonists and consequences with a single world dynamic. |

## `world_dynamic`

Significant ongoing developments, effects and participants.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `id`, `name`, `description` | Retain | Same field within its scoped owner | Retain capability with the scope above. |
| `based_on` | Narrow | Registered support IDs | Use a source field for a locator. |
| `scope`, `kind`, `consequences` | Expand / narrow | One scoped record per world-significant development | Keep peaceful and conflict-driven dynamics. A regional tension must state world significance. |

New fields in this definition include `scope_refs`, `involved_refs`, `antagonist_refs`, `world_significance`.

## `reference_source`

Pinned provenance and existing entity identity for a bounded job.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `package_ref`, `revision`, `source` | Expand | Pinned same-world provenance and optional entity locators | Explicit context can provide an existing definition without inventing a file or duplicating data. |

New fields in this definition include `world_ref`, `provided_entities`.

## `local_variation`

Scoped local variation or stated exception.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `rule_ref`, `scope_refs`, `description`, `approval`, `source` | Expand | Same fields plus basis and applicable exception_ref | A local proposal may vary a default or use an explicit exception. An approval flag alone cannot waive a hard rule. |

New fields in this definition include `basis`, `exception_ref`.

## `expansion_target`

A job against a declared target with separate context and prerequisites.

| Previous fields | Decision | Revised owner or path | Rationale |
|---|---|---|---|
| `target_ref`, `context_refs`, `generation_dependency_refs` | Retain / distinguish | Typed target, relevant source context and generation prerequisites | A legal semantic relation and a required generation order have different meanings. |
| `template` | Expand | Shared content_kind vocabulary including continent | Planned type identifiers are maintained once. Actual generation capability needs separate evidence. |

## New definitions

New ownership and reference records are `law_exception`, `strategic_connection`, `macro_trade_dependency`, `landmark_outline`, `institution_outline`, `content_kind`, `deferred_outline`, `international_agreement`, `major_relationship`, `collective_knowledge`, `reference_kind`, `provided_entity`.
Each record belongs to an explicit world-level owner or bounded authoring job.

## Generation instruction audit

| Earlier instructions | Revised instruction and owner |
|---|---|
| Task and inputs allowed a flexible scale and asked for coherent fantasy. | Preserve the creative brief and scope. Scope describes which foundation is under review; forward a purely local brief and applicable constraints to its owner. |
| Mode A original, fixed inputs, local ID and concepts. | Preserve all four. Select optional modules according to the premise and keep approval separate from truth. |
| Mode B established facts, source verification and proposals. | Preserve mode and claims. Pin the context to its world and revision. Use unresolved questions when the evidence is missing. |
| Creative direction reviewed originality, variety, ordinary life and bias toward catastrophe. | Preserve distinctive premises, optional escalation, peaceful change, diversity and natural consequences. Assess originality without relying on proper names. |
| Controlled comparison asked the world output to materialize affected facilities, jobs and routines. | Preserve fixed inputs, changed conditions and the dependent causal chain via consequences and records at their real owners. A regional comparison belongs in regional content. |
| The seven domain descriptions permitted broad and detailed content side by side. | Preserve all seven headings and ownership boundaries. Write intrinsic facts or major outlines. Move actual local content and personal belief to their owners. |
| Cross-template context selected IDs and dependencies. | Distinguish declared, bound, unresolved and invalid identity; semantic relation versus generation prerequisite; canon constraint, default and exception. Pin sources and require unresolved prerequisites to be scheduled. |
| Output workflow generated, reviewed, corrected and revalidated. | Keep all four steps and distinguish schema checks from source, reference, scope and creative review. Keep the JSON envelope, required world identity and validation arrays. Record local handoff separately. |
