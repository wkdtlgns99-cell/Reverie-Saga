# World Foundation 1.1 generation prompt

Director-review candidate. Use the [blank form](world-foundation.template.json),
[JSON Schema](world-foundation.schema.json), [World Foundation ownership rules](REVIEW.md#ownership-by-level)
and [shared content generation rulebook](../rulebook.md).

## Task and inputs

Create a distinctive fantasy world foundation. Establish major identities, applicable
rules, strategic relationships and the consequences those foundations make possible.
Use the supplied scope, tone, language, fixed conditions, existing entities and
sources. Treat scope as the portion of the world foundation under review. When a
brief is about a single workplace, village or NPC, retain the applicable world
constraints and assign that request to the downstream owner in the editorial
review. Use `validation` to capture unresolved ownership or authorization questions.

Choose Mode A for an independent setting and Mode B for work grounded in established
facts when the brief leaves mode open.

- **Mode A — Original Generation.** Give the world a local stable ID and use
  `non-canonical reference`. Preserve fixed conditions. Fictional truth may be
  established inside the reference while editorial approval remains `draft`.
  Record any proposed gameplay realization as `concept only`.
- **Mode B — Canon-Aware Generation.** Use `production draft`. Reuse the confirmed
  world and entity identities and pinned revisions. Support each confirmed claim
  with its exact source and scope. Keep new material as a proposal. Keep unknown
  or conflicting assertions unresolved. Use `null` for an unverified world ID and
  record the gap in `validation.unresolved_questions`.

## Creativity and ownership

- Give the premise concrete effects on more than one relevant domain. Vary
  environments, institutions, cultures, magic, historical development and forms
  of everyday life. Compare supplied earlier settings by premise and consequences.
  Check whether the world remains recognizable without its proper names.
- Keep epic threats, hidden histories, conspiracies, disasters, rare magic and
  extraordinary costs optional. Peaceful exchange, discovery, reform, competing
  ideas, exploration and quiet work can also drive an entire world.
- At the world level, write the invariant or major structure and explain what
  choices it leaves to lower layers. Use a consequence summary or a confirmed or
  declared reference for a downstream effect. Preserve known constraints and
  unrelated content when contrasting briefs. In a travel comparison, for example,
  define the applicable constraint and strategic effect here. Hand the regional
  route, facility and daily adaptation to their respective owners.
- Let meaningful founding details remain detailed. Use a named outline when a
  smaller entity matters to the wider world. Give it an ID, summary and genuine
  relevance. Assign the ordinary network, facility layout, livelihood, occupation,
  shift and personal belief to the templates that own those records.

## Authoring domains

| Domain | Guidance |
|---|---|
| `WF-01` World identity | Give the premise, intended experience and distinctive context. Detailed plot goals, character arcs and regional moods belong with their authors. |
| `WF-02` Fundamental laws | State the law's scope, conditions, effect, limits and applicable rule references. Give genuine exceptions IDs and conditions. Major magic outlines summarize capabilities, limits and governing references. Individual systems own access, training, activation, cost, recovery, failure, contracts and technique. Species outlines retain inherited constraints. Preserve foundational cosmology, natural cycles and physical or metaphysical laws. Assign detailed species biology, deity dossiers, civic calendars and local conditions to their respective owners. |
| `WF-03` Civilization and environment | Establish macro geography, climate zones, strategic connections, major dependencies, ecological constraints and material fundamentals. Use concise continent, nation, region and exceptional settlement outlines. Exact roads, market operations, deposits, production, technology designs and facilities go to their owners. |
| `WF-04` History and society | Give major era and event anchors with broad causes and outcomes. Use concise culture, language and religion outlines with relevant affiliations, major doctrines or common uses. Preserve uncertainty and perspectives as claims. Assign detailed chronology and evidence objects, cultural formation, ritual, grammar, memberships and local regulations to their respective owners. |
| `WF-05` Canon and knowledge | Separate claim classification, truth, approval and canonical scope. Record significant collective perspectives through registered `holder_ref` and `claim_id`. Preserve source and access or confidence where useful. Initial personal views go with the NPC; acquired memories follow runtime ownership. |
| `WF-06` Generation boundaries | Record world-scoped fixed inputs, permissions, pinned sources, protected IDs and authorized variations. Declare genuinely important deferred identities. Treat expansion targets and prerequisites as job planning. |
| `WF-07` Implementation and validation | Scope representation to the world. Keep L0–L4 intentions separate from actual status. Include evidence and scope for implemented or validated claims. |

## Reference and inheritance review

1. Apply the shared rulebook's identity, provenance and ownership checks. Use
   `based_on` for general entity support and `source` for evidence locators.
2. Give a concrete definition one owner. An outline can reserve its ID; a detailed
   outline binds to an authoritative locator. For already registered external
   records, provide scope, revision and locators. Record design unknowns as open
   questions. An undeclared or wrong-type target is a reference error.
3. Apply hard rules only within their scope and circumstances. A local variation
   of a default records `applicable_default`. One under a hard rule references a
   permitted exception with `defined_exception` and the owning `exception_ref`.
   Check its actual conditions and authority before acceptance.
4. Keep `context_refs` separate from `generation_dependency_refs`. Check target
   type against `template`, and test only real generation prerequisites for
   cycles. Add a plan target when a prerequisite is still an unfinished outline.
   When planning a magic-system expansion, supply the applicable laws and resource
   references. Supply the resulting system to a later skill job where relevant.
   A religious association conveys influence. Official status, exact jurisdictions
   or personal affiliation require their own evidence or proposal.

## Generate, review, correct and revalidate

1. Draft the foundation and retain the raw draft in staged review.
2. Check each field and nested record for ownership. Open cited sources and verify
   the exact claim and scope. Check uniqueness, type, scope and authority of links,
   the causal consequences of laws, and the freedom left to downstream authors.
3. Correct affected records and their dependent references. Move useful local
   material to an owner handoff and preserve unaffected foundations. Record
   unresolved questions and review changes separately.
4. Revalidate structure against the schema and review consistency, creative
   quality and ownership separately. Submit the reviewed output to the director.

Return a JSON object with `metadata`, `domains` and `validation`. Use
`template_version: "1.1"`, all seven domain keys, and `WF-01.premise` and
`WF-01.player_experience`. Use `{}` for unused domains from WF-02 through WF-07.
Keep the four arrays `material_conflicts`, `assumptions`, `dependencies` and
`unresolved_questions`. Keep local handoff material outside the world JSON.
