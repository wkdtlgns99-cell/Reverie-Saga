# Ownership audit from v1.1 to v1.2

The [v1.1 inventory and earlier nested audit](../world-foundation-v1.1-draft/OWNERSHIP_AUDIT.md)
remain the field-level source. The table covers the v1.1 payload and its nested
ownership changes. [Duskglass restoration register](DUSKGLASS_MIGRATION.md)

| v1.1 path or field group | v1.2 owner and linkage | Restoration and validation |
|---|---|---|
| `metadata` and `WF-01` | Retain identity, scope, Mode A/B, status, tags, premise, player experience, direction, genre, themes and distinguishing references. Rename `atmosphere` to `overall_atmosphere`, creative guidance. Local tones belong to the corresponding geographic or location owner. | Form and schema updated. Context selection preserves guidance without turning it into a binding constraint. |
| `WF-02.fundamental_laws` | World Foundation retains statement, scope, law/default kind, limits, conditions, consequences, related rules and centrally owned exceptions. | Rule structures preserved. Check applicable facts and exact exception ownership. |
| `WF-02.magic_systems` | A major system uses a typed reservation or pinned reference. Magic System owns capability and limit summaries, consequences, linked rules/resources/traditions/languages, origins, energy and access, learning, activation, costs/recovery, reliability, failures, binding, exceptions and inter-system compatibility. Skill/Ability defines concrete targeting, effects and system-derived costs. | Fields and sample contents in v1.1 and its predecessor. Future owner contracts pending. Resolve laws applicable to each expansion. |
| `WF-02.species` | Species owns constraints and rules specific to its biology, anatomy, lifecycle, growth, reproduction, senses, diet, adaptations, hybridization, limitations and innate or magical affinity. Actual distribution belongs to Region/Ecosystem. Culture and Nation links are many-to-many. | Major identity can be reserved. Shared supernatural laws remain in `fundamental_laws`; downstream schema pending. |
| `WF-02.cosmology`, `metaphysics`, `celestial_systems`, `power_scale` | Retain world-level structures, conditions and consequences, broad reach/distribution and laws. Cosmology owns nested planes, entities and phenomena. Celestial or Calendar module owns detailed bodies, cycles, calendars and dates. Effects and balance for particular abilities belong to their owners. | Retained affected links and broad natural effects. Nested v1.1 shapes remain available to owner reviews. |
| `WF-02.deities`, `pantheons` | Deity owns individual attributes and actions, Pantheon owns reusable relationships, Religion owns doctrines and worship. Nation owns legal status, Culture/Settlement local expressions and NPC personal faith. Objective existence is a scoped fact with evidence or an explicitly unresolved question. | Use typed reservations only when foundational. A deity ID, a pantheon link or a worship claim alone establishes an identity or belief, with its truth assessed separately. |
| `WF-03.world_geography`, `continents`, `nations`, `regions`, `macro_landforms` | Retain worldwide arrangement and exceptional global conditions. Continent/Nation/Region own typed placement, terrain and details; use reserved or pinned IDs where needed. | Geographic containment survives in the old example and the receiving owner handoff. Cross-border links are relationships independent of containment. |
| `WF-03.settlements`, `wonders`, `frontiers` | Settlement, Landmark, Exploration Area, Dungeon or relevant geographic owner. Preserve underlying type; use thematic classifications in its record. Optional downstream significance contract below. | Dedicated world slots removed. World-significant index will be derived when its owners exist. |
| `WF-03.civilizations`, `ecological_foundations`, `climate_zones`, `foundational_resources` | Retain optional broad technological paradigms, genuinely shared ecological/climate conditions and resource-related laws or cross-world effects. Civilization, Ecosystem/Region and Resource/Material own definitions, use relationships, deposits, production and distribution. | Details preserved for downstream restoration. Geographic proximity and resource use are separate links. |
| `WF-03.strategic_connections` | World Foundation retains world-scale endpoints and strategic significance. Transportation and geographic owners define routes, distances, access, travel times, infrastructure, methods and operating conditions. Technologies can differ across these endpoints. | Reuse the same route and strategic IDs. Validate endpoint kinds by scale and require a reason for world-critical connections. |
| `WF-03.macro_trade_dependencies` | Trade Network owns cross-border network definitions; Economy/Nation own imports, exports, policies and issuance; Region/Settlement own production/markets. Retain optional global summary and reference(s). One optional primary reserve currency reference points to a Currency owner with exchange/denomination details. | Reserve currency optional, regional and competing currencies supported by owners. Check reference kinds and move detail when schemas exist. |
| `WF-04.cultures`, `institutions`, `religions`, `factions`, `languages` | Independent Culture, Institution, Religion, Faction and Language own meaning, operation and detail. Nation/Governance owns jurisdictional policy, government, taxes and succession; Settlement owns local administration. Details of a language go with its reusable definition; usage and proficiency go to location/group/NPC. | Typed identity and pin when foundational. Culture owners can span borders and species, support origins, customs, social structure, regional variation, cuisine, dress, music, art, language, belief, rites, festivals, etiquette, games and cultural exchange. Concrete objects and gameplay belong to their respective owners. |
| `WF-04.mythology`, `historical_mysteries`, `current_era_ref`, `historical_eras`, `historical_events` | Rename initial marker to `initial_era_ref`. History/Event owns chronology, causes, participants and evidence; Calendar owns date representation; startup configuration owns exact initial date; runtime owns current tick and derived era. Culture/Religion/History owns myths; Narrative owns mysteries and possible resolutions. | Refer to foundational history by ID or keep a scoped world claim. Detailed mysteries and evidence await their contracts. |
| `WF-04.world_dynamics`, `international_agreements`, `major_relationships` | `initial_world_dynamics` records broad starting conditions and causes. Event/Narrative owns particular developments, agents and consequences during play. Diplomacy/Agreement owns memberships, obligations, applicable scope, relationships and revisions. | Initial dynamics may reference the treaty/event. Runtime transitions need verified event contracts and authority. |
| `WF-05.facts_and_claims`, `collective_knowledge` | Keep world-level claims and collective perspectives. Add public/protected visibility, editorial resolution of intentionally open facts and optional explicit baseline roster. Add typed provenance and narrative references. Personal or local records follow their own owners. | Shape supports distinct states. Accepted status, access decisions and historical consistency must be checked by owners and future integration. |
| `WF-06.declared_entities` and old per-family outline properties | One reservation with ID, kind, name, significance and visibility. Family links, summaries, tags, detail status, approved definition location and provenance live with the definition or pinned source manifest as applicable. | Schema prohibits old inline authoritative records. Same ID may resolve later through an exact pin of the same kind. An unresolved reservation does not prove object existence. |
| `WF-06.fixed_conditions`, `protected_references`, `allowed_proposals`, `reference_sources`, `local_variations`, `expansion_targets` | Companion generation inputs and job plan. Durable world constraints and facts use their owning content records; accepted source pins accompany the package. Authorized variation evidence links to its law or scoped default. | Moved with structural checks. Context resolution, proposal approval and registration are future implementation. |
| `WF-07.features` and `validation` | Companion holds L0–L4 concept intentions and editorial conflicts, assumptions, dependencies and questions. Actual status/evidence lives in engineering reviews and verification. | No model-authored implementation status in either payload. Prior evidence remains in earlier reviews. |

## Downstream world significance

The owning geographic record can optionally provide a `world_impact_level`
of none, low, moderate, high or critical. High and critical require a nonblank
`world_impact_reason` explaining actual consequences or dependencies. Optional
`impact_domains` and typed `affected_refs` identify effects in domains such as
politics, economy, history, religion, ecology, magic and transportation. Fame or
size alone does not establish impact. Candidate places can be cities, villages,
ruins, terrain, exploration areas, dungeons, sacred sites or strategic facilities.
Derive the world index from accepted owners with high/critical impact. Multiple
descriptions of one place keep one underlying identity. A world reservation is a
premise-level reason to resolve an identity and carries no second impact rating.
This is a downstream contract for review. No downstream schema, index builder
or automatic significance assessment has been qualified.

## Shared validation boundary

The [confirmed starting requirements](REVIEW.md#confirmed-fundamental-laws-review)
fix the overall genre in `WF-01.genre` and add the required
`WF-05.initial_world_facts` record. The four facts describe existence at game
start. World-specific `WF-02.fundamental_laws` govern later outcomes and own
their predeclared exceptions. Apply geographic bounds to extreme environments
in the existing world geography and downstream geographic owners.

The schema checks shape, required content fields and conditional truth,
roster and resolution fields. Exact IDs, reference types, duplicate owners,
matching companion ID, correct world/revision/locator, graph cycles and approved
upstream immutability require cross-record validation. Check condition meaning,
fictional chronology, exception applicability, coherence and significance
editorially. A pinned provider count and declared presence do not establish
content approval. Verify approval and pins at the acceptance boundary.
