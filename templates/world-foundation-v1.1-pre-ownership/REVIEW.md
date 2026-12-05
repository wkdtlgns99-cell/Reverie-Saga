# World Foundation v1.1 — director review draft

Prepare the complete candidate so each category can be discussed against the same
structure. All new fields, value sets and relationships are proposed. The original
[v1.0 JSON template](../world-foundation.template.json), [schema](../world-foundation.schema.json),
[reference example](../world-foundation.example.json), [design specification](../../docs/proposals/WORLD_FOUNDATION_TEMPLATE.md)
and [validation record](../../docs/reviews/WORLD_FOUNDATION_VALIDATION.md) are the comparison baseline.

- [Blank v1.1 form](world-foundation.template.json) shows the seven domains and their optional sections.
- [Draft JSON Schema](world-foundation.schema.json) gives all field names, types and requirements.
- [Draft generation prompt](world-foundation.generation-prompt.md) applies the same structure in both modes.
- [Duskglass Straits](world-foundation.example.json) illustrates the structure with one authored reference.

## Shared design

- Retain all seven domain keys, the v1.0 authoring envelope, both modes, the
  separation of truth, approval, canonical scope and belief, and the L0–L4 evidence
  requirements. The `1.1` version identifies this draft's document shape. Fill the
  required blanks before validating a copy of the form.
- World identity still starts with `premise`, `player_experience` and relevant
  creative direction. Optional `atmosphere` describes tone. `distinguishing_refs`
  points to actual rules, phenomena, wonders, cultures or historical events and
  `themes` can hold thematic questions. The prompt reviews the premise's effects
  on the world and whether the result remains recognizable without its proper nouns.
- In `WF-02.fundamental_laws`, `conditions` lists circumstances of application.
  `consequences` describes effects and can point to affected entries through
  `affected_refs`. `related_rule_refs` points to relevant law IDs. Use `rule_kind`
  and `scope` to distinguish enforceable canon constraints from defaults and to
  decide which law applies. For example, the duskglass rule distinguishes the
  condition of direct twilight from the downstream effect on beacon locations.

## Sequential review and proposed field coverage

| Order | Proposed home | Coverage and decisions to review |
|---|---|---|
| **3-1 Magic System** | `WF-02.magic_systems` | Retain required identity, capabilities and limits. Origin, current energy source, resources, access, innate affinity, learning, casting, languages and schools are optional. Reliability and paired `failure_modes` cover triggers and outcomes. Named oaths and exceptional effects can have conditions, effects and costs. Link legal restrictions to jurisdiction records. Use consequences and affected IDs for environmental, social, technological and historical influence. Spell tuning belongs to skills and gameplay. |
| **3-2 Species** | `WF-02.species` | Named species can capture origin, physiology, perception, innate ability, limits, environment, diet, adaptations and optional `life_cycle` details. Treat biological advantages as capabilities or adaptations. Cross-reference habitats, magic and learned cultures. Personal dispositions, morality and beliefs belong to characters. |
| **3-3 Power Scale** | `WF-02.power_scale` | Optional qualitative capability bands have author-chosen names. Record scale, acquisition, progression limits, prevalence and countermeasures where useful. Reference hard world laws for absolute limits. Use evidence in the fiction to explain exceptional power and the viability of ordinary societies. Damage, levels and progression formulas belong to runtime design. |
| **3-4 History** | `WF-04.historical_eras`, `historical_events`, `historical_mysteries` | Connect eras, people and groups to events, causes and outcomes. Timed consequences distinguish immediate, long-term and ongoing effects. Perspectives reference claims in WF-05. Separately record in-world documents or testimony, disputed or concealed history, turning points and former civilizations. |
| **3-5 Culture** | `WF-04.cultures`, `languages`, `customs` | Cover origins, values, norms, traditions, internal variation, exchange and change. Typed practices can represent rites, festivals, kinship, education, magic or death attitudes, arts, music, buildings, dress, food, hospitality and taboos. Language entries can represent common, local, historical or magical usage. Detailed expressions belong to the regional, character, equipment or presentation owner. |
| **3-6 Deities, religion, souls and afterlife** | `WF-02.deities`, `pantheons`, `metaphysics` and `WF-04.religions` | Deities can have origins, domains, capabilities, limits, intervention and relationships. Religions can refer to doctrines, observances, institutions and miracle rules. Metaphysics supports souls, death, afterlife, resurrection, reincarnation and exceptional rules. WF-05 carries the truth of claims and who believes them. |
| **3-7 Cosmology and celestial systems** | `WF-02.cosmology`, `celestial_systems` | Optional formation history, structure, planes, entities, phenomena and boundary laws. Celestial bodies, cycles, calendars, seasons and their effects belong here when they matter. Creation myths remain attributed accounts in `WF-04.mythology` with related WF-05 claims. |
| **3-8 Geography, civilization, resources and economy** | `WF-03`, `WF-04.factions`, `legal_conventions` | Support continent, nation, region, settlement and faction outlines, political and ecological overlap, resources and their distribution, technology and communication, transport, trade and currencies. Include jurisdiction for law, treaty or contraband. Keep the local livelihood and facility paths from v1.0. Detailed polity records and starting content belong to their own templates. |
| **3-9 Global threats and world dynamics** | `WF-04.global_threats`, `large_scale_conflicts`, `world_dynamics` | Existential threats may reference antagonists and consequences. Regional tensions, opportunities, global challenges, prosperity, ideologies and uncertainties have distinct kinds. Unresolved histories can use `historical_mysteries`. The scale and character motivations for an individual story belong to narrative authoring. |

## Linking and expansion rules for review

| Relationship | Authoring rule |
|---|---|
| Identity | Named entries own their IDs. Require uniqueness within a world or explicitly scoped package. Pin the revision and locator of external approved context under `reference_sources`. |
| Outline and detail | An outline declares an ID and name for later expansion. `detail_status` distinguishes `outline` from `detailed`. A detailed outline needs `definition_locator`. The separate `approval` field records editorial disposition. An unresolved target remains an open question. |
| Relationship types | A typed field identifies the intended relation. `religion_refs` means association, and an official state religion would be a separate nation-level relationship with evidence. `based_on` retains general support. Tags aid retrieval and filtering. |
| Inheritance | Apply a hard constraint only within the law's scope and conditions. Applicable defaults may support a justified variation. Protect accepted definitions, and record approved exceptions or local variations with their authority and scope. A nation, settlement and individual can each express a different relationship to the same custom. |
| Expansion context | For an `expansion_targets` entry, resolve `target_ref` to a declared entity and compare its type to `template`. Select applicable `context_refs`. Copy verified IDs and facts, then propose local detail within `allowed_proposals`. Validate entity existence, type, scope, authority and references before acceptance. |
| Order | Keep `generation_dependency_refs` for actual generation prerequisites. Allow mutual semantic references, including bilateral diplomacy and related laws. Check only generation prerequisites for cycles. |

These are authoring contracts for future consumers. The project's
[world-wide baseline and local-detail decision](../../docs/MASTER_GAME_ARCHITECTURE.md#04-director-clarification--2026-11-03)
and existing state, save and replay contracts govern any later runtime integration.

## Review gates

Review 3-1 through 3-9 in order. For each category, decide the required, optional
and conditional fields, ownership, overlaps and reference semantics. Record the
director's decisions before the next category. After the integrated design is
approved, synchronize the four authoring artifacts and project validation records.

For content qualification, compare v1.0 and v1.1 on the same world-scale briefs.
Use one epic world and one whose distinction comes from exploration, exchange or
prosperity. Review originality, consequences, scope, proportion, time and the amount
of editorial repair. Hold advanced modules optional in the quieter brief.

For linking qualification, pin one accepted test world and expand a small chain
from nation to region or settlement, facility, NPC and one relevant equipment,
item or skill draft. Check correct references and independent local choices, then
test missing, mistyped, wrong-scope and rejected targets, unauthorized overrides
and generation dependency cycles. Distinguish structural schema conformance from
correctness of sources and relationships.

## Checks completed for this draft

JsonSchema.Net checked the draft schema and 16 positive or negative cases. The
checks include required world identity, optional modules, the three law additions,
magic failure pairing, detailed outline locators, jurisdiction, Mode B sources and
approved variation sources. The v1.0 reference still validates with its original
schema, and its content fits the draft after changing the version tag in memory.

The authored Duskglass example passes the draft schema. A separate temporary
check verified its 36 unique IDs, typed references and two expansion targets. It
rejected duplicate IDs, missing targets, incorrect target types and cyclic
generation prerequisites in mutated copies. These checks cover the draft shape
and this reference. Larger creative comparisons and downstream generation remain
review gates.
