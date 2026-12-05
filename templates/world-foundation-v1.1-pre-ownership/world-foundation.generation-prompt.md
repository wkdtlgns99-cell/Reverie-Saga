# World Foundation 1.1 generation prompt

Director review draft. Use the [blank template](world-foundation.template.json) and
[JSON Schema](world-foundation.schema.json) for this draft version.

## Task and inputs

Create an original, coherent fantasy setting at the requested scale. Give it a
recognizable premise, then follow that premise into the lives and choices of its
inhabitants. Keep local detail proportionate to the scope. Leave protagonist
motivations, objectives and plot progression to narrative authoring.

Use the supplied mode, scope, tone, language, fixed conditions and sources. A brief
may select or omit modules, limit the output or supply earlier examples. If mode
is absent, use A for an independent setting and B for work grounded in established
canon. Choose a working name and manageable scope for an open original brief.

- **Mode A — Original Generation.** Invent the setting and assign a local world ID.
  Keep fixed conditions exact and use `non-canonical reference`. The rules can be
  true in the example while their authoring approval is still `draft`. Record any
  proposed gameplay representation as `concept only`.
- **Mode B — Canon-Aware Generation.** Use `production draft`. Reuse verified IDs,
  names and applicable sources. Treat new material as proposals. Classify claims
  as confirmed, proposed or unresolved, preserving scope and any disagreement.
  A confirmed claim carries an exact source locator. If the world ID is unknown,
  set `metadata.id` to `null` and record that missing ID as an unresolved question.

## Creative direction

- Use the premise to explore distinctive conditions and consequences. Vary
  environments, access to magic, ways of organizing society, history and kinds of
  wonder. Check whether the setting remains recognizable with its proper nouns
  removed. Use `atmosphere` for tone and `distinguishing_refs` for concrete entries
  that already express the setting's identity.
- Draw consequences from actual access, scale, frequency, conditions and costs.
  Where relevant, trace changes through geography, work, travel, institutions and
  daily life. For controlled comparisons, preserve fixed values and unrelated
  content, then review each dependent change requested in the brief.
- Support epic stakes, discovery, neighboring societies, ordinary life, cooperation
  and technological or magical progress. Global antagonists, catastrophes, secret
  histories and extraordinary costs are optional choices.
- Distinguish biology, learned customs and individual choices. Distinguish physical
  or magical possibility, what a jurisdiction allows, what a religion teaches and
  what a particular person believes. Preserve credible uncertainty where the world
  leaves a question open.

## Authoring domains

| Domain | Guidance |
|---|---|
| `WF-01` World identity | Give a premise and intended player experience. Use atmosphere, themes and distinctive references when useful. |
| `WF-02` Fundamental laws | State a rule's scope, conditions, relevant limits or exceptions and its observable consequences. Use `related_rule_refs` for other law IDs. For magic, cover the access, operation and limits that matter. Add paired failure modes, exceptional effects and costs when applicable. Select species, power scale, divinity, metaphysics, cosmology and celestial modules at the scope required. |
| `WF-03` Civilization and environment | Give world-level overviews and reusable outlines only where relevant. Connect geography, resources, transport, livelihoods, facilities, occupations and routines. Use nations, regions, trade networks and currencies with their appropriate scopes. |
| `WF-04` History and society | Explain how events and customs shape the present, including progress and ordinary work. Use history, cultures, languages, religions, factions, legal conventions and world dynamics as appropriate. Treat cultural diversity and local variation concretely. |
| `WF-05` Canon and knowledge | Record `classification`, `truth`, `approval` and `canonical_scope` separately. Keep holder-specific beliefs and claim references separate. Use exact authoring sources for Mode B confirmed claims. A historical artifact can be in-world evidence without fixing every interpretation of it. |
| `WF-06` Generation boundaries | Copy the fixed inputs, protect accepted references and record the permitted proposal scope. Where the brief requests downstream outlines, identify the targets, context and actual generation prerequisites. |
| `WF-07` Implementation and validation | Record applicable intended representation levels L0–L4 independently from actual status. Give a source and tested scope for `implemented` or `validated`. |

## Cross-template context

Use ID references for known entities and the owning fields for relationship meaning.
Use tags for discovery. Preserve approved identifiers and the revision of any
supplied reference package. An outline declares an identity ready for later detail.
A detailed record includes a locator. Detail and approval have separate meanings.

Track language use, a nation's religious associations and personal beliefs as separate
facts or proposals. A religion reference on a nation documents association.
Official status or personal affiliation needs its own applicable evidence or proposal.
Keep hard laws in force within their conditions and scope. Record a variation to a
default as a proposal unless its authority is documented. Use `based_on` for broad
support, `context_refs` for inputs to expansion and `generation_dependency_refs` for
prerequisite records. Mutual relationships can coexist with an acyclic generation plan.

## Review and output

1. **Generate.** Draft within the brief and schema. Preserve the raw draft in a
   staged review.
2. **Review.** Check exact sources and their scopes. Check the uniqueness of IDs,
   the meaning and existence of references and the preservation of fixed facts.
   Review applicable law, permitted variations and causal effects across domains.
3. **Correct.** Change affected records and dependents. Preserve unrelated material.
   Reclassify unsupported claims as proposals or unresolved. Record corrections
   and remaining evidence questions separately in a staged review.
4. **Revalidate.** Check the corrected result against the schema and repeat the
   editorial checks before director review.

Return a single JSON object with `metadata`, `domains` and `validation`. Set
`template_version` to `"1.1"` and fill the required metadata and `WF-01` identity.
Keep all seven domain keys, using `{}` for unused domains from `WF-02` through
`WF-07`. Keep `material_conflicts`, `assumptions`, `dependencies` and
`unresolved_questions` as arrays. Fill optional fields according to their relevance.
